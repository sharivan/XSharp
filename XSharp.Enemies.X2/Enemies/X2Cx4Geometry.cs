using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The Cx4 heading and velocity calculations used for Sea Canthller's waypoints.</summary>
internal static class X2Cx4Geometry
{
    private const int QuarterTurn = 128;
    private const int HalfTurn = 256;
    private const int AngleMask = 511;
    private static readonly int[] Sine = Enumerable.Range(0, QuarterTurn)
        .Select(i => (int) (System.Math.Sin(i * System.Math.PI / HalfTurn) * (1 << 24))).ToArray();
    private static readonly int[] ArcSine = Enumerable.Range(0, QuarterTurn)
        .Select(i => (int) (System.Math.Asin(i / (double) QuarterTurn) * HalfTurn / System.Math.PI)).ToArray();

    internal static int Heading(int dx, int up)
    {
        // The DSP normalizes the vertical component using the truncated integer
        // length. Its restoring division uses a strict comparison on equality.
        int length = (int) System.Math.Sqrt((long) dx * dx + (long) up * up);
        int index = up == 0 ? 0 : System.Math.Min(QuarterTurn - 1, (System.Math.Abs(up) * QuarterTurn - 1) / length);
        int angle = ArcSine[index];
        if (dx < 0)
            angle = HalfTurn - angle;
        if (up < 0)
            angle = -angle;
        return ((angle + HalfTurn) & AngleMask) - HalfTurn;
    }

    internal static Vector Velocity(int heading, int speed)
    {
        int x = (speed * Component(heading + QuarterTurn)) >> 16;
        int up = (speed * Component(heading)) >> 16;
        return (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(-up));
    }

    private static int Component(int heading)
    {
        // The folded quadrant uses the complemented seven-bit index. Apply
        // the sign before reducing the coefficient to the multiplication width.
        int index = heading & (QuarterTurn - 1);
        if ((heading & QuarterTurn) != 0)
            index = QuarterTurn - 1 - index;
        int value = Sine[index];
        return ((heading & HalfTurn) == 0 ? value : -value) >> 8;
    }
}
