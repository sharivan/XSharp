using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

internal static class X3Aim32
{
    // $04:D308 and $06:B42C select an angle. $06:E18E stores X and positive-up Y.
    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    private static int Component(int angle)
    {
        ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int step = angle & 15;
        int value = quarter[step > 8 ? 16 - step : step];
        return (angle & 16) == 0 ? value : -value;
    }

    internal static int Select(Vector origin, Vector target) =>
        NativeAim32.Select((ushort)origin.X.Floor(), (ushort)origin.Y.Floor(),
            (ushort)target.X.Floor(), (ushort)target.Y.Floor(), static index => Octants[index]);

    internal static Vector Velocity(int angle) =>
        new(FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8)));
}
