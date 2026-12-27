using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Model-specific X3 vehicle counters. Speeds are in 1/256 pixel per
/// update, with positive Y pointing down in the engine.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3RideArmorMotion
{
    private int waterTimer;
    private int thrustTicks;
    private int strokes;
    private int frogSpeed;

    internal bool Flooded => waterTimer >= 0;
    internal bool Submerged { get; private set; }
    // $03:A216 compares the complete +$34 word. A dry left leap stores
    // -$130. A swimming stroke keeps the class from before it started.
    internal bool FastFrogExit => frogSpeed != 0x130;
    internal void BeginFrogGround(bool walking) => frogSpeed = walking ? 0x40 : 0x130;

    internal X3RideArmorMotion() => Reset();

    internal void Reset()
    {
        waterTimer = -1;
        thrustTicks = strokes = frogSpeed = 0;
        Submerged = false;
    }

    // $03:A7BF samples Y-16 every dispatch. Only the submersion bit is
    // cleared each frame. The short circuit and its timer survive surfacing.
    internal bool UpdateWater(RideArmorModels model, bool submerged, bool overheating)
    {
        Submerged = submerged;
        if (!submerged || model == RideArmorModels.Frog || overheating || waterTimer == 0) return false;
        if (!Flooded)
        {
            waterTimer = 255;
            return true;
        }
        return (--waterTimer & 63) == 0;
    }

    // $03:9D79, $03:9E14. Fuel is spent on held updates only.
    internal void BeginFall() => thrustTicks = 40;

    internal FixedSingle FallImpulse(RideArmorModels model, bool jump, FixedSingle vy)
    {
        if (model != RideArmorModels.Hawk || !jump || thrustTicks == 0 || Flooded) return vy;
        thrustTicks--;
        return -1;
    }

    internal static bool CutAscent(RideArmorModels model, bool jump) =>
        model == RideArmorModels.Hawk && !jump;

    // $03:98DA and $03:9913 lock dry horizontal velocity to the launch facing.
    internal Vector Leap(int facing, bool hop) => FrogImpulse(facing, hop, swimming: false);

    private Vector FrogImpulse(int facing, bool hop, bool swimming)
    {
        int stride = hop ? 0x178 : 0x130;
        if (!swimming) frogSpeed = Submerged ? stride : facing * stride;
        return new(FixedSingle.FromSubpixels(facing * stride), FixedSingle.FromSubpixels(hop ? -0x340 : -0x553));
    }

    internal FixedSingle Steer(FixedSingle launchSpeed, int horizontal) =>
        Submerged ? FixedSingle.FromSubpixels(horizontal * System.Math.Abs(frogSpeed)) : launchSpeed;

    // $03:982B, $03:9840 and $03:98A5. Repeated strokes are only available
    // during descent. A new stroke renews the window but not the stroke count.
    internal Vector StartSwim(int facing)
    {
        strokes = 5;
        return Stroke(facing);
    }

    private Vector Stroke(int facing)
    {
        thrustTicks = 16;
        return FrogImpulse(facing, hop: true, swimming: true);
    }

    internal bool Swim(int facing, bool dashEdge, ref Vector velocity)
    {
        // $03:98A7 BPL includes zero. The first downward movement does
        // not consume the window or test whether the Frog is still wet.
        if (velocity.Y <= 0) return true;
        if (!Submerged || strokes == 0) return false;
        if (thrustTicks == 0)
            strokes = 0;
        else
        {
            thrustTicks--;
            if (dashEdge)
            {
                strokes--;
                velocity = Stroke(facing);
            }
        }
        return true;
    }
}
