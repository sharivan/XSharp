using System;

namespace XSharp.Engine.Parity;

/// <summary>Command $22 on X2 and X3. Generates the two 256-byte window pages before the host copies rows.</summary>
public static class Cx4Window
{
    public const int PageSize = 256;
    private static readonly int[] Slopes = BuildSlopes();

    private static int[] BuildSlopes()
    {
        var slopes = new int[256];
        for (int i = 0; i < 128; i++)
        {
            // $02:D9 reflects the upper half around 255. Apply the sign
            // before converting the device's Q16 tangent to 8 fractional bits.
            int tangent = i == 64 ? 65536 : (int) (System.Math.Tan(i * System.Math.PI / 256) * 65536);
            slopes[i] = tangent >> 8;
            slopes[255 - i] = -tangent >> 8;
        }
        return slopes;
    }

    /// <summary>World-space pixels, two angle words (low bytes used) and an 8.8 right-edge bias.
    /// Each row is inclusive on both sides. Left greater than right disables that row.</summary>
    public static void Generate(Span<byte> pages, int scrollX, int scrollY, int sourceX, int sourceY,
        int leftAngle, int rightAngle, int rightBias)
    {
        var left = pages[..PageSize];
        var right = pages.Slice(PageSize, PageSize);
        left.Fill(255);
        right.Clear();

        // $04:16 counts through zero. A positive height disables the anchor
        // row as well. A negative one advances 1 - height times before row 0.
        int height = sourceY - scrollY;
        int first = height == 0 ? 0 : height + System.Math.Sign(height);
        int x1 = Signed24(sourceX << 8);
        int x2 = Signed24(x1 + rightBias);
        int dx1 = Slopes[leftAngle & 255], dx2 = Slopes[rightAngle & 255];
        // $04:6F overwrites rows 223..255 with the disabled pair.
        for (int row = first; row < 223; row++)
        {
            x1 = System.Math.Max(0, Signed24(x1 + dx1));
            x2 = System.Math.Max(0, Signed24(x2 + dx2));
            if (row < 0 || (x1 <= (scrollX << 8) && x2 <= (scrollX << 8)) || x1 >= ((scrollX + 256) << 8))
                continue;
            left[row] = (byte) System.Math.Clamp((x1 >> 8) - scrollX, 0, 255);
            right[row] = (byte) System.Math.Clamp((x2 >> 8) - scrollX, 0, 255);
        }
    }

    private static int Signed24(int value) => (value << 8) >> 8;
}
