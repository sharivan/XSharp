using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

public readonly record struct X1ArmBusterState(byte Variant, byte Routine, byte State, byte Substate,
    byte DamageFlags, byte Timer, byte Mode, byte TrailIndex, byte RenderClass,
    byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>X1 projectile02, $83:898E..8C3D. Three independently delayed wave
/// components share the projectile family but retain their own motion/history.</summary>
[Serializable]
public sealed class X1ArmBusterControl
{
    private byte variant, routine, state, substate, damageFlags, timer, mode, trailIndex, renderClass;
    private byte selector, entry, remaining;
    private bool animationInitialized, right, inBounds;
    private int x, y, hitX, hitY;
    private short vx, vy;
    private readonly int[] historyX = new int[64], historyY = new int[64];
    private readonly bool[] historyWritten = new bool[64];
    private readonly bool[] historyFlip = new bool[64];
    public bool Alive
    {
        get; private set;
    }
    public bool CanDamage => Alive && routine is 2 or 6 && damageFlags == 0;
    public bool SpawnChildren
    {
        get; private set;
    }
    public bool StartTrail
    {
        get; private set;
    }
    public bool ImpactEffect
    {
        get; private set;
    }
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public X1ArmBusterState OriginalState => new(variant, routine, state, substate, damageFlags, timer, mode,
        trailIndex, renderClass, remaining, Flags, (byte) (Frame | (variant != 0 && animationInitialized ? 128 : 0)),
        animationInitialized ? (ushort) (Script.Address + entry * 3) : (ushort) 0);
    private X1ArmBusterData.Script Script => X1ArmBusterData.Get(selector);
    private byte Flags => animationInitialized ? Script.Entries[entry].Flags : (byte) 0;
    private byte Frame => animationInitialized ? Script.Entries[entry].Frame : (byte) 0;
    public Box Hitbox => new(Vector.NULL_VECTOR, (-9, -9), (9, 9));

    /// <summary>$81:9415 and $81:9492 convert the shoot-animation base and low
    /// flag nibble to the byte-pair index stored in weapon+3C.</summary>
    public static byte GunPose(byte animationBase, byte flags)
    {
        int index = (animationBase + (flags & 15)) * 2;
        if (index + 1 >= X1ArmBusterData.GunOffsets.Length)
            throw new ArgumentOutOfRangeException(nameof(animationBase));
        return (byte) index;
    }

    public static Vector GunOrigin(Vector player, byte pose, bool facingRight, Vector retainedSlot = default)
    {
        if ((pose & 1) != 0 || pose + 1 >= X1ArmBusterData.GunOffsets.Length)
            throw new ArgumentOutOfRangeException(nameof(pose));
        int dx = X1ArmBusterData.GunOffsets[pose], dy = (sbyte) X1ArmBusterData.GunOffsets[pose + 1];
        return new(FixedSingle.FromSubpixels(((player.X.Floor() + (facingRight ? dx : -dx)) << 8) | ((retainedSlot.X.RawValue >> 8) & 255)),
            FixedSingle.FromSubpixels(((player.Y.Floor() + dy) << 8) | ((retainedSlot.Y.RawValue >> 8) & 255)));
    }

    /// <param name="position">Core gun origin or child allocation's retained coordinate fractions.</param>
    /// <param name="retainedVelocity">Initialization does not clear recycled slot velocities.</param>
    public void Initialize(byte child, bool facingRight, Vector position, Vector retainedVelocity = default)
    {
        if (child is not (0 or 2 or 4))
            throw new ArgumentOutOfRangeException(nameof(child));
        variant = child;
        right = facingRight;
        Alive = inBounds = true;
        routine = 2;
        state = child == 0 ? (byte) 0 : (byte) 2;
        substate = 0;
        damageFlags = 2;
        timer = mode = trailIndex = renderClass = selector = entry = remaining = 0;
        animationInitialized = false;
        x = Wrap(position.X.RawValue >> 8);
        y = Wrap(position.Y.RawValue >> 8);
        vx = (short) (retainedVelocity.X.RawValue >> 8);
        vy = (short) (-retainedVelocity.Y.RawValue >> 8);
        Array.Clear(historyX);
        Array.Clear(historyY);
        Array.Clear(historyWritten);
        Array.Clear(historyFlip);
        SpawnChildren = StartTrail = ImpactEffect = false;
    }

    /// <summary>Native root initialization reads Player XY after the player's
    /// movement pass. General hosts may finish that pass after late spawning;
    /// correct only the newborn root, without restarting its clock or children.</summary>
    public void CompleteInitialPlayerMotion(Vector player, byte pose)
    {
        if (!Alive || variant != 0 || state != 0 || substate != 0)
            return;
        var position = GunOrigin(player, pose, right, Origin);
        x = Wrap(position.X.RawValue >> 8);
        y = Wrap(position.Y.RawValue >> 8);
    }

    public void Reflect(Vector contact)
    {
        if (!CanDamage)
            return;
        hitX = contact.X.Floor();
        hitY = contact.Y.Floor();
        routine = 4;
        state = 0;
    }

    public void Hit(bool lethal, Vector contact)
    {
        if (!CanDamage)
            return;
        hitX = contact.X.Floor();
        hitY = contact.Y.Floor();
        routine = lethal ? (byte) 6 : (byte) 8;
        if (!lethal)
        {
            state = 0;
            damageFlags++;
        }
    }

    public void Step(Vector player, byte pose, int cameraX, int cameraY)
    {
        SpawnChildren = StartTrail = ImpactEffect = false;
        if (!Alive)
            return;
        if (routine == 8)
        {
            if (state == 0)
            {
                state = 2;
                ImpactEffect = true;
                return;
            }
            if (state == 2)
            {
                state = 4;
                timer = 16;
                historyWritten[trailIndex / 4] = false;
                trailIndex = unchecked((byte) (trailIndex + 4));
                return;
            }
            timer = unchecked((byte) (timer - 1));
            if (timer == 0)
            {
                Alive = false;
                return;
            }
            trailIndex = unchecked((byte) (trailIndex + 4));
            return;
        }
        if (routine == 4)
        {
            if (state == 0)
            {
                x = (hitX << 8) | (x & 255);
                y = (hitY << 8) | (y & 255);
                state = 2;
                damageFlags++;
                SetAnimation(8);
            }
            if ((Flags & 128) != 0)
            {
                routine = 8;
                state = 2;
                return;
            }
            AdvanceAnimation();
            trailIndex = unchecked((byte) (trailIndex + 4));
            UpdateBounds(cameraX, cameraY);
            return;
        }
        if (routine == 6)
        {
            routine = 2;
            ImpactEffect = true;
        }
        if (!inBounds)
        {
            routine = 8;
            state = 2;
            damageFlags++;
            return;
        }
        if (state == 0)
        {
            if (substate == 0)
            {
                substate = 1;
                SetAnimation(9);
            }
            if ((Flags & 128) != 0)
            {
                SpawnChildren = true;
                SetAnimation(4);
                state = 2;
                substate = 0;
            }
            else
            {
                AdvanceAnimation();
                x = GunOrigin(player, pose, right, Origin).X.RawValue >> 8;
            }
        }
        else if (substate == 0)
        {
            substate = 2;
            damageFlags = 0;
            timer = X1ArmBusterData.Delays[variant / 2];
            SetAnimation(4);
        }
        else
        {
            if (substate == 2)
            {
                timer = unchecked((byte) (timer - 1));
                if (timer != 0)
                {
                    UpdateBounds(cameraX, cameraY);
                    return;
                }
                substate = 4;
                int i = variant / 2;
                y = Wrap(y + (X1ArmBusterData.VerticalOffsets[i] << 8));
                vy = X1ArmBusterData.VerticalSpeeds[i];
                vx = (short) (right ? 0x600 : -0x600);
                mode = X1ArmBusterData.FlightModes[variant];
                timer = X1ArmBusterData.FlightModes[variant + 1];
                StartTrail = true;
            }
            renderClass = vy < 0 ? (byte) 2 : (byte) 0;
            int index = trailIndex / 4;
            historyX[index] = x & ~255;
            historyY[index] = y & ~255;
            historyWritten[index] = true;
            historyFlip[index] = renderClass != 0;
            trailIndex = unchecked((byte) (trailIndex + 4));
            timer = unchecked((byte) (timer - 1));
            if (mode == 0)
            {
                if (timer == 0)
                {
                    mode = 1;
                    vy = -0x54A;
                    timer = 8;
                }
                vy = unchecked((short) (vy - 0xC0));
            }
            else
            {
                if (timer == 0)
                {
                    mode = 0;
                    vy = 0x54A;
                    timer = 8;
                }
                vy = unchecked((short) (vy + 0xC0));
            }
            x = Wrap(x + vx);
            y = Wrap(y - vy);
        }
        UpdateBounds(cameraX, cameraY);
    }

    public bool TryHistory(byte offset, out Vector position)
    {
        return TryHistory(offset, out position, out _);
    }

    // $86:BDD3, indexed by the small actor's subid. Bit4000 in history is
    // render-queue selection ($81:A19D), never a vertical sprite flip.
    public static byte TrailHistoryOffset(int subid)
    {
        return subid is >= 0 and < 4 ? X1ArmBusterData.TrailHistoryOffsets[subid] :
        throw new ArgumentOutOfRangeException(nameof(subid));
    }

    public bool TryHistory(byte offset, out Vector position, out bool alternateRenderQueue)
    {
        int index = unchecked((byte) (trailIndex - offset)) / 4;
        position = new(FixedSingle.FromSubpixels(historyX[index]), FixedSingle.FromSubpixels(historyY[index]));
        alternateRenderQueue = historyFlip[index];
        return historyWritten[index];
    }
    // Keep the SNES 24-bit wrap, sign extending when projecting it into the
    // host's signed fixed-point world (not saturating negative coordinates).
    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }

    private void UpdateBounds(int cameraX, int cameraY)
    {
        inBounds =
            (ushort) ((x >> 8) - cameraX + 32) < 320 && (ushort) ((y >> 8) - cameraY + 16) < 256;
    }

    private void SetAnimation(byte id)
    {
        selector = id;
        entry = 0;
        remaining = Script.Entries[0].Duration;
        animationInitialized = true;
    }
    private void AdvanceAnimation()
    {
        remaining = unchecked((byte) (remaining - 1));
        if (remaining != 0)
            return;
        entry = (Flags & 128) != 0 ? (byte) Script.Loop : (byte) (entry + 1);
        remaining = Script.Entries[entry].Duration;
    }
}
