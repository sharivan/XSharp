using System;

namespace XSharp.Engine.Parity;

/// <summary>Idle Gravity Well platform, X3 $01:CBA9, routine 02/00.
/// The script, draw window and $04:CC5C pair are charged separately.</summary>
internal readonly record struct X3IdlePlatformClock(ushort Page, byte Health)
{
    public int Work(X3PairResult? pair)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        if ((Health & 127) == 0)
        {
            if (pair.HasValue) throw new ArgumentException("Unexpected platform pair.", nameof(pair));
            return 1004 + 5 * extra;
        }
        if (pair is not { } test) throw new ArgumentNullException(nameof(pair));
        if (!test.Hit) return 1100 + 5 * extra;
        if (test.OverlapX is not short x || test.OverlapY is not short y || x == 0 || y == 0)
            throw new ArgumentException("A platform hit needs both signed depths.", nameof(pair));

        // $04:BFAE. At depth eight the same pair takes the side path.
        // The cap branch runs only beyond seven sideways or three vertically.
        int depth = System.Math.Abs((int)y);
        if (depth >= 8)
            return (x < 0 ? 1924 : 1868) + 5 * extra + (System.Math.Abs((int)x) > 7 ? 18 : 0);
        int vertical = y < 0 ? 2706 + 10 * extra : 1928 + 6 * extra;
        return vertical + (depth > 3 ? 18 : 0);
    }
}
