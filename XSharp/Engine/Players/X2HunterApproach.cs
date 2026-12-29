using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

/// <summary>X2 action $3A, requested after the water and camera have
/// converged. Actor movement uses the preceding terrain contact.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X2HunterApproach
{
    internal enum Phase { Initial, Air, ChooseSide, Walk, Ready }

    internal Phase State { get; private set; }
    internal bool FacingRight { get; private set; }

    internal PlayerControlFrame Advance(int x, int cameraX, Vector velocity, bool supported)
    {
        switch (State)
        {
            case Phase.Initial:
                if (!supported)
                {
                    State = Phase.Air;
                    return new(default, default, PlayerState.FALL, true);
                }
                State = Phase.ChooseSide;
                return new(velocity, default, PlayerState.STAND, true);
            case Phase.Air:
                if (supported)
                {
                    State = Phase.ChooseSide;
                    return new(velocity, default, PlayerState.FALL, AnimationStart: -1);
                }
                // $08:BE74 selects row $3A. Its horizontal speed and
                // vertical launch speed are zero and gravity is $40.
                var falling = velocity + new Vector(0, FixedSingle.FromSubpixels(64));
                return new(falling, falling, PlayerState.FALL, AnimationStart: -1);
            case Phase.ChooseSide:
                State = Phase.Walk;
                FacingRight = (ushort)(x - cameraX) < 48;
                return new(new(FixedSingle.FromSubpixels(FacingRight ? 376 : -376), velocity.Y),
                    default, PlayerState.WALK);
            case Phase.Walk:
                if (System.Math.Abs(x - cameraX - 48) >= 2)
                    return new(velocity, new(velocity.X, 0), PlayerState.WALK, AnimationStart: -1);
                State = Phase.Ready;
                FacingRight = true;
                return new(velocity, default, PlayerState.STAND);
            default:
                return new(velocity, default, PlayerState.STAND, AnimationStart: -1);
        }
    }
}
