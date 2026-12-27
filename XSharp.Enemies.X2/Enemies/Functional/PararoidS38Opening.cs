using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum PararoidS38OpeningPhase
{
    Waiting, Assembling, Rising, Falling, Settling, Handoff
}

/// <summary>The subtype-0 opening before control passes to the linked junk actor.</summary>
[XSharp.Serialization.Serializable]
internal sealed class PararoidS38Opening(Vector placement)
{
    private const int FlightSpeed = 0x140;
    private const int Gravity = 0x30;
    // $06:C325 movement rectangle mirrored by the opening's right-facing flag.
    private const int Center = 4, Left = Center - 9, Right = Center + 9, HalfHeight = 5;
    private static readonly OriginalAnimationMetadata Scripts = PararoidS38.Data.Art.OriginalAnimation;
    private int upwardSpeed;
    private int settlingUpdates;
    [XSharp.Serialization.NamedSnapshotOnly] private Vector lastProbe;

    internal PararoidS38OpeningPhase Phase
    {
        get; private set;
    }
    internal Vector Placement { get; } = placement;
    internal Vector Origin { get; private set; } = placement;
    internal Vector Velocity => Phase == PararoidS38OpeningPhase.Waiting ? Vector.NULL_VECTOR :
        (FixedSingle.FromSubpixels(FlightSpeed), FixedSingle.FromSubpixels(-upwardSpeed));
    internal NativeSpriteAnimation Animation { get; } = new();

    internal static bool CrossedEntrance(Vector placement, FixedSingle? playerX) =>
        playerX is { } x && x.Floor() > placement.X.Floor() - 128;

    internal static bool Aligned(Vector placement, FixedSingle cameraX) =>
        cameraX.Floor() == placement.X.Floor() - 160;

    internal byte Advance(FixedSingle? playerX, FixedSingle cameraX, Func<Vector, CollisionData> collisionAt,
        bool lockRequested = false)
    {
        byte cue = 0;
        switch (Phase)
        {
            case PararoidS38OpeningPhase.Waiting:
                if ((!lockRequested && !CrossedEntrance(Placement, playerX)) || !Aligned(Placement, cameraX))
                    return 0;
                // $01:C834 initializes motion, then advances the animation twice.
                Phase = PararoidS38OpeningPhase.Assembling;
                Origin = Placement - (32, 0);
                upwardSpeed = 0x400;
                Set(0x13);
                cue = 0x75;
                AdvanceAnimation();
                break;
            case PararoidS38OpeningPhase.Assembling:
                if ((Animation.Flags & 0x40) != 0)
                    cue = 0x75;
                if ((Animation.Flags & 0x80) != 0)
                {
                    Phase = PararoidS38OpeningPhase.Rising;
                    Set(0x0D);
                    cue = 0x2C;
                }
                AdvanceAnimation();
                break;
            case PararoidS38OpeningPhase.Rising:
                Move();
                if (ResolveFlightContacts(collisionAt) || upwardSpeed < 0)
                {
                    upwardSpeed = 0;
                    Phase = PararoidS38OpeningPhase.Falling;
                }
                break;
            case PararoidS38OpeningPhase.Falling:
                Move();
                // $01:C8F5 reuses +$29/+2A. Older saves lack the pair and use the clear apex's last foot.
                var offset = lastProbe == Vector.NULL_VECTOR ? new Vector(Right, HalfHeight) : lastProbe;
                if (collisionAt(Origin.RoundToFloor() + offset) == CollisionData.SOLID)
                {
                    Phase = PararoidS38OpeningPhase.Settling;
                    settlingUpdates = 60;
                }
                break;
            case PararoidS38OpeningPhase.Settling:
                if (--settlingUpdates == 0)
                    Phase = PararoidS38OpeningPhase.Handoff;
                break;
            case PararoidS38OpeningPhase.Handoff:
                return 0;
        }
        AdvanceAnimation();
        return cue;
    }

    private void Move()
    {
        upwardSpeed -= Gravity;
        Origin += Velocity;
    }

    private bool ResolveFlightContacts(Func<Vector, CollisionData> collisionAt)
    {
        // $08:CE4C runs first. Flight always advances at least one pixel right.
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        const int insetEdge = HalfHeight - 2;
        ReadOnlySpan<int> sides = [0, -insetEdge, insetEdge];
        foreach (int dy in sides)
        {
            if (((int) collisionAt((x + Right, y + dy)) & 0x3F) < 0x33)
                continue;
            int correction = ((x + Right) & 15) + 1;
            Origin -= (correction, 0);
            x -= correction;
            break;
        }

        // $08:CD8D also runs on the apex visit, before $01:C8E4 clears speed.
        bool ceiling = upwardSpeed > 0;
        int dyProbe = ceiling ? -HalfHeight : HalfHeight;
        int localY = (y + dyProbe) & 15;
        ReadOnlySpan<int> offsets = [Center, Left, Right];
        foreach (int dx in offsets)
        {
            lastProbe = (dx, dyProbe);
            var material = (CollisionData) ((int) collisionAt((x + dx, y + dyProbe)) & 0x3F);
            if (!material.IsSolidBlock() && (ceiling || material != CollisionData.TOP_LADDER))
                continue;
            // Only integer coordinates are corrected. A wall alone does not end ascent.
            Origin += (0, ceiling ? 16 - localY : -1 - localY);
            return ceiling;
        }
        return false;
    }

    private void Set(int selector)
    {
        Animation.Set(Scripts.Table, selector, Scripts.Read);
    }

    private void AdvanceAnimation()
    {
        Animation.Advance(Scripts.Table & 0xFF0000, Scripts.Read);
    }
}
