using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 $08:DD85 followed by the 32-direction speed table.</summary>
internal static class X2AimedVelocity
{
    internal static int Angle(Vector origin, Vector target) => NativeAim32.Select((ushort) origin.X.Floor(), (ushort) origin.Y.Floor(),
        (ushort) target.X.Floor(), (ushort) target.Y.Floor(), Octant);

    // $06:B04F folds the four slope steps around each octant boundary.
    private static byte Octant(int index)
    {
        int step = index & 7;
        int angle = (index & 8) == 0 ? step : 8 - step;
        if ((index & 16) != 0)
            angle = 16 - angle;
        if ((index & 32) != 0)
            angle = -angle;
        return (byte) (angle & 31);
    }

    internal static Vector Velocity(int angle)
    {
        // $06:F324 is symmetric. Values are signed 8.8, positive up in the source.
        static int Component(int direction)
        {
            ReadOnlySpan<int> quarter = [0, 99, 195, 284, 361, 425, 472, 501, 512];
            int step = direction & 15;
            int value = quarter[step <= 8 ? step : 16 - step];
            return (direction & 16) == 0 ? value : -value;
        }
        return new(FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8)));
    }
}
