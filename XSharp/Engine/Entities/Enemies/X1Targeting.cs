namespace XSharp.Engine.Entities.Enemies;

/// <summary>Native integer targeting shared by X1 weapons and bosses.</summary>
public static class X1Targeting
{
    // $80:CEB0 returns the scaled integer distance. Callers choose
    // their own postprocessing (Chameleon increments, Rangda halves).
    public static int Distance(int dx, int dy)
    {
        int x = System.Math.Abs(dx), y = System.Math.Abs(dy);
        int scale = 0;
        while (x > 255 || y > 255)
        {
            x >>= 1;
            y >>= 1;
            scale++;
        }
        int length = System.Math.Max(x, y);
        int candidate = length * length;
        int square = unchecked((ushort) (x * x + y * y));
        do
        {
            // $80:CF21..CF2B keeps carry between the two additions and
            // wraps the increment before comparing, even for 255 -> 256.
            int first = candidate + length;
            candidate = (first + (first >> 16) + length + 1) & 0xFFFF;
            length++;
        }
        while (candidate < square);
        return (length - 1) << scale;
    }
}
