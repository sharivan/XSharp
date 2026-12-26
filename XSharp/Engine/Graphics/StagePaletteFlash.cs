using System;
using XSharp.Graphics;

namespace XSharp.Engine.Graphics;

/// <summary>Flash the stage and the two participating actor banks without touching the HUD.</summary>
public interface IStagePaletteFlash
{
    int WhiteSteps { get; }
}

public static class StagePaletteFlash
{
    public static int Distance(Palette palette, int first, int count)
    {
        if (palette == null) return 0;
        int length = System.Math.Min(first + count, palette.Capacity);
        if (first >= length) return 0;
        Span<Color> colors = stackalloc Color[length];
        palette.CopyColors(colors);
        return Distance(colors[first..]);
    }

    // $02:E016 visits all the words, including palette keys not drawn as pixels.
    public static int Distance(ReadOnlySpan<Color> colors)
    {
        int lowest = 31;
        foreach (Color color in colors)
            lowest = System.Math.Min(lowest, System.Math.Min(color.R, System.Math.Min(color.G, color.B)) >> 3);
        return 31 - lowest;
    }

    internal static void Apply(Span<Color> colors, int steps)
    {
        int Advance(byte value) => System.Math.Min(31, (value >> 3) + steps) << 3;
        for (int i = 0; i < colors.Length; i++)
        {
            var c = colors[i];
            if (c.A != 0)
                colors[i] = new Color(Advance(c.R), Advance(c.G), Advance(c.B), c.A);
        }
    }
}
