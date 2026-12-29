using System;
using XSharp.Graphics;

namespace XSharp.Engine.Graphics;

/// <summary>Change selected stage and actor banks independently of the HUD.</summary>
public interface IStagePaletteFlash
{
    int WhiteSteps => 0;
    StagePaletteFlashStep Flash => new(WhiteSteps);
}

public enum StagePaletteDirection { ToWhite, FromBlack, FromWhite, ToBlack, FromBlackStage }

[XSharp.Serialization.Serializable]
public readonly record struct StagePaletteFlashStep(int Steps,
    StagePaletteDirection Direction = StagePaletteDirection.ToWhite, bool Background = true)
{
    public bool Active => Direction is StagePaletteDirection.ToWhite or StagePaletteDirection.ToBlack ? Steps > 0 : Steps < 31;
    public bool IncludesObject(byte? bank) => Direction != StagePaletteDirection.ToBlack &&
        (bank == 4 || bank == 5 && Direction != StagePaletteDirection.FromBlack);
}

public static class StagePaletteFlash
{
    public static int Distance(Palette palette, int first, int count) => Distance(palette, first, count, false);
    public static int FromBlackDistance(Palette palette, int first, int count) => Distance(palette, first, count, true);

    private static int Distance(Palette palette, int first, int count, bool rising)
    {
        if (palette == null) return 0;
        int length = System.Math.Min(first + count, palette.Capacity);
        if (first >= length) return 0;
        Span<Color> colors = stackalloc Color[length];
        palette.CopyColors(colors);
        return Distance(colors[first..], rising);
    }

    // $02:E016 visits all the words, including palette keys not drawn as pixels.
    public static int Distance(ReadOnlySpan<Color> colors) => Distance(colors, false);

    private static int Distance(ReadOnlySpan<Color> colors, bool rising)
    {
        int distance = 0;
        foreach (Color color in colors)
        {
            int component = rising ? System.Math.Max(color.R, System.Math.Max(color.G, color.B)) >> 3
                : 31 - (System.Math.Min(color.R, System.Math.Min(color.G, color.B)) >> 3);
            distance = System.Math.Max(distance, component);
        }
        return distance;
    }

    internal static void Apply(Span<Color> colors, int steps) => Apply(colors, new StagePaletteFlashStep(steps));

    internal static void Apply(Span<Color> colors, StagePaletteFlashStep step)
    {
        // Each component stops on its own target. A replacement OBJ bank
        // can have completely different targets from the outgoing bank.
        int Advance(byte value)
        {
            int target = value >> 3;
            return (step.Direction switch
            {
                StagePaletteDirection.ToBlack => System.Math.Max(0, target - step.Steps),
                StagePaletteDirection.FromBlack or StagePaletteDirection.FromBlackStage => System.Math.Min(target, step.Steps),
                StagePaletteDirection.FromWhite => System.Math.Max(target, 31 - step.Steps),
                _ => System.Math.Min(31, target + step.Steps)
            }) << 3;
        }
        for (int i = 0; i < colors.Length; i++)
        {
            var c = colors[i];
            if (c.A != 0)
                colors[i] = new Color(Advance(c.R), Advance(c.G), Advance(c.B), c.A);
        }
    }
}
