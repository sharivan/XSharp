using XSharp.Engine.Collision;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum PararoidS38OpeningPhase { Waiting, Assembling, Rising, Falling, Settling, Handoff }

/// <summary>The subtype-0 opening before control passes to the linked junk actor.</summary>
[XSharp.Serialization.Serializable]
internal sealed class PararoidS38Opening(Vector placement)
{
    private const int FlightSpeed = 0x140;
    private const int Gravity = 0x30;
    private static readonly OriginalAnimationMetadata Scripts = PararoidS38.Data.Art.OriginalAnimation;
    private readonly Vector placement = placement;
    private readonly NativeSpriteAnimation animation = new();
    private int upwardSpeed;
    private int settlingUpdates;

    internal PararoidS38OpeningPhase Phase { get; private set; }
    internal Vector Placement => placement;
    internal Vector Origin { get; private set; } = placement;
    internal Vector Velocity => Phase == PararoidS38OpeningPhase.Waiting ? Vector.NULL_VECTOR :
        (FixedSingle.FromSubpixels(FlightSpeed), FixedSingle.FromSubpixels(-upwardSpeed));
    internal NativeSpriteAnimation Animation => animation;

    internal byte Advance(FixedSingle? playerX, FixedSingle cameraX, Func<Vector, CollisionData> collisionAt)
    {
        byte cue = 0;
        switch (Phase)
        {
            case PararoidS38OpeningPhase.Waiting:
                if (playerX is not { } x || x <= placement.X - 128 || cameraX < placement.X - 160)
                    return 0;
                // $01:C834 initializes motion, then advances the animation twice.
                Phase = PararoidS38OpeningPhase.Assembling;
                Origin = placement - (32, 0);
                upwardSpeed = 0x400;
                Set(0x13);
                cue = 0x75;
                AdvanceAnimation();
                break;
            case PararoidS38OpeningPhase.Assembling:
                if ((animation.Flags & 0x40) != 0) cue = 0x75;
                if ((animation.Flags & 0x80) != 0)
                {
                    Phase = PararoidS38OpeningPhase.Rising;
                    Set(0x0D);
                    cue = 0x2C;
                }
                AdvanceAnimation();
                break;
            case PararoidS38OpeningPhase.Rising:
                Move();
                if (upwardSpeed < 0 || collisionAt(Origin.RoundToFloor() + (0, -5)) == CollisionData.SOLID)
                {
                    upwardSpeed = 0;
                    Phase = PararoidS38OpeningPhase.Falling;
                }
                break;
            case PararoidS38OpeningPhase.Falling:
                Move();
                // $08:CB5C probes the integer actor position plus its foot offset.
                if (collisionAt(Origin.RoundToFloor() + (0, 5)) == CollisionData.SOLID)
                {
                    Phase = PararoidS38OpeningPhase.Settling;
                    settlingUpdates = 60;
                }
                break;
            case PararoidS38OpeningPhase.Settling:
                if (--settlingUpdates == 0) Phase = PararoidS38OpeningPhase.Handoff;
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

    private void Set(int selector) => animation.Set(Scripts.Table, selector, Scripts.Read);
    private void AdvanceAnimation() => animation.Advance(Scripts.Table & 0xFF0000, Scripts.Read);
}
