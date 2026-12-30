using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    internal ushort WeatherSlot(Entity actor) =>
        enemySlots != null && enemySlots.TryGetOwnedSlot(actor.Index, out var record) ? record.Address : (ushort)0;

    // $02:CA22 walks the active enemy records, not the list of map
    // placements. A later spawn can occupy a lower address than a survivor.
    internal Rightod FindRightod(int playerX, ushort required, out ushort address, out int distance)
    {
        address = 0;
        distance = 0x7FFF;
        Rightod winner = null;
        if (enemySlots is not { UsesNativeSlots: true })
            return null;
        foreach (var candidate in Engine.Entities.OfType<Rightod>())
        {
            if (candidate.MarkedToRemove || !candidate.Alive && !candidate.Spawning ||
                !enemySlots.TryGetOwnedSlot(candidate.Index, out var record))
                continue;
            // $02:C967 rechecks that same address and ID only. Do not
            // rank again or reject a replacement with the same selector.
            if (required != 0)
            {
                if (record.Address == required)
                    return candidate;
                continue;
            }

            int dx = unchecked((short)(candidate.Origin.X.Floor() - playerX));
            int separation = System.Math.Abs(dx);
            if (separation > distance || separation == distance && record.Address >= address)
                continue;
            winner = candidate;
            distance = separation;
            address = record.Address;
        }
        return winner;
    }
}

/// <summary>$02:C5FF. The three countdowns belong to the receiver.</summary>
[XSharp.Serialization.Serializable]
internal struct RightodMarker
{
    internal bool Marked;
    internal byte Block;
    internal byte Reload;
    internal byte Divider;
    internal bool Masked;

    internal void Start()
    {
        Marked = Masked = false;
        Block = 20;
        Reload = Divider = 5;
    }

    internal void Visit()
    {
        Masked = false;
        if (!Marked)
            return;
        if (--Block == 0)
        {
            Block = 20;
            if (Reload < 2)
            {
                Marked = false;
                Reload = 5;
            }
            else Reload -= 2;
            Divider = Reload;
        }
        else if (Divider == 0)
        {
            Divider = Reload;
            return;
        }
        else --Divider;
        Masked = true;
    }
}

public sealed partial class X2RightodLightning : IX2StormLight
{
    byte? IX2StormLight.FixedLight => phase is 2 or 6 ? brightness : null;
    [NamedSnapshotOnly] private byte phase;
    [NamedSnapshotOnly] private ushort target;
    [NamedSnapshotOnly] private ushort distance;
    [NamedSnapshotOnly] private byte hold;
    [NamedSnapshotOnly] private byte brightness;
    [NamedSnapshotOnly] private short verticalSpeed;

    internal object DescribeLightning() => new
    {
        phase = WaitKnown || phase != 0 ? phase : (byte?)null,
        step = WaitKnown ? Step : (byte?)null,
        remaining = WaitKnown && Step == 2 ? Remaining : (byte?)null,
        attackStep = phase == 0 ? (byte?)null : Step,
        distance = phase == 0 || phase == 4 && Step == 0 ? (ushort?)null : distance,
        target = target == 0 ? (ushort?)null : target,
        hold = phase is 2 or 6 && Step == 4 ? hold : (byte?)null,
        brightness,
        struckReceiver,
        energized = animation != null,
        grounded,
        verticalSpeed,
        drawRequested,
        imageIndex = image?.Target?.Index,
        animationFrame = animation?.Frame,
        animationFlags = animation?.Flags,
        animationScript = animation?.ScriptAddress,
        animationRemaining = animation?.Remaining,
        Skipped
    };

    private void StartPhase(byte next)
    {
        phase = next;
        Step = 0;
        WaitKnown = phase == 0;
    }

    private void SelectOrFollow(int playerX)
    {
        if (IX2WeatherEffects.Find(this) is not X2ActorDispatcher dispatcher)
            return;
        if (Step == 0)
        {
            var winner = dispatcher.FindRightod(playerX, 0, out var address, out int closest);
            distance = (ushort)closest;
            if (winner == null)
            {
                // $02:CA60 leaves the previous +$3A intact on failure.
                StartPhase(2);
                return;
            }

            target = address;
            winner.MarkForLightning();
            Step = 2;
        }
        else if (Step == 2)
        {
            var candidate = dispatcher.FindRightod(playerX, target, out _, out _);
            if (candidate == null)
                StartPhase(2);
            else if (!candidate.Marker.Marked)
                BeginDischarge(candidate);
        }
        else
            AdvanceDischarge();
        if (animation != null)
        {
            ResolveStrike(dispatcher);
            UpdateVisibility();
        }
    }

    [NamedSnapshotOnly] private EntityReference<X2RightodBoltImage>? image;
    [NamedSnapshotOnly] private bool grounded;
    internal bool Grounded => grounded;
    [NamedSnapshotOnly] private bool drawRequested;
    [NamedSnapshotOnly] private RightodStrikeAnimation animation;

    private void BeginDischarge(Rightod candidate)
    {
        // $02:C97E samples both coordinates on this visit and writes
        // whole words only. $00:D211 copies those words before the
        // next movement, so there is no horizontal terrain correction.
        Origin = new Vector(candidate.Origin.X.Floor(), Engine.Camera.EventScroll.Y.Floor() - 32)
            + (Origin - Origin.RoundToFloor());
        verticalSpeed = -0x800;
        animation = new();
        animation.Set(3);
        image = X2RightodBoltImage.Create(nativeSlot);
        Engine.PlayNativeSound(OriginalGame.X2, 0x2B, "Rightod lightning", GetType().FullName);
        X2RightodTrail.Launch(this);
        Step = 4;
    }

    private void AdvanceDischarge()
    {
        if (Step == 4)
        {
            // $00:D98D uses a signed positive-up velocity. The falling
            // image and its duration stay fixed until the floor contact.
            verticalSpeed = unchecked((short)(verticalSpeed - 0x40));
            Origin += (0, FixedSingle.FromSubpixels(-verticalSpeed));
            if (ReachFloor())
            {
                grounded = true;
                animation.Set(10);
                Step = 6;
            }
        }
        else
        {
            animation.Advance();
            if (animation.EndMarker) StartPhase(6);
        }
    }

    private bool ReachFloor()
    {
        int center = Origin.X.Floor() - 1;
        int y = Origin.Y.Floor();
        // $08:CDE2. +$2F=4 suppresses the extra vertical advance.
        // Only the middle probe may follow a slope or its base.
        int sample = y + 8;
        ReadOnlySpan<int> sides = [0, -6, 6];
        foreach (int dx in sides)
        {
            int x = center + dx;
            var material = Tile(x, sample);
            int kind = (int)material & 63;
            int height = kind is 0x3E or 0x3F ? 2 : 0;
            if (dx == 0 && kind is 0x39 or 0x3A &&
                SnesSlopeSurface.TryGetHeight(Tile(x, sample - 16), x & 15, out int upper))
                height = upper - 16;
            else if (kind is >= 1 and <= 12)
            {
                if (dx != 0 || !SnesSlopeSurface.TryGetHeight(material, x & 15, out height)
                    || (sample & 15) < height)
                    continue;
            }
            else if (kind != (int)CollisionData.TOP_LADDER && kind < 0x33)
                continue;
            Origin += (0, (sample & ~15) + height - 9 - y);
            return true;
        }
        return false;

        static CollisionData Tile(int x, int y) =>
            Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData
                ?? CollisionData.NONE;
    }

    private void UpdateVisibility()
    {
        var camera = Engine.Camera.EventScroll;
        drawRequested = X2ActorCulling.IsInsideDrawWindow(
            Origin.X.Floor(), Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
        image?.Target?.Show(Origin, animation.Frame, drawRequested);
    }

    private void RetireImage()
    {
        if (image?.Target is { } head)
        {
            head.Visible = false;
            head.Kill();
        }
        image = null;
    }

    private void AdvanceFlash()
    {
        RetireImage();
        drawRequested = false;
        // $02:C8F4 and $02:C9E6 share the black interval, but use
        // different peaks and different decrements after the second pulse.
        switch (Step)
        {
            case 0:
            case 6:
                brightness = phase == 2 ? (byte)16 : (byte)31;
                Step += 2;
                break;
            case 2:
                brightness = 0;
                hold = 6;
                Step = 4;
                break;
            case 4:
                if (--hold == 0) Step = 6;
                break;
            case 8:
                int decrement = phase == 2 ? 2 : 4;
                if (brightness < decrement)
                {
                    brightness = 0;
                    StartPhase(0);
                }
                else brightness -= (byte)decrement;
                break;
        }
    }
}

/// <summary>Group $2D. Loading the last entry triggers $02:C9DF immediately.</summary>
[XSharp.Serialization.Serializable]
internal sealed class RightodStrikeAnimation : X2AnimationCursor
{
    private static readonly X2AnimationScript Falling = new(0xB805, [new(16, 0x80, 11)], 0);
    private static readonly X2AnimationScript Impact = new(0xB828,
        [new(3, 0, 11), new(5, 0, 14), new(3, 0x80, 15)], 0);

    protected override X2AnimationScript Script(byte id) => id == 3 ? Falling : Impact;
}
