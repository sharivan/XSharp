using System;
using XSharp.Graphics;

namespace XSharp.Engine.Graphics;

// X2 $00:93A8, ordinary defeat task ($1F72 clear). The clock is the number
// of waits completed since task entry, independent of display refreshes.
internal readonly record struct X2DefeatPalette(int Red, int Green, int Blue, int Darken = 0, int Rise = 0)
{
    internal static byte Status(int count) => count switch
    {
        < 62 => 0,
        < 154 => 1,
        < 246 => 2,
        < 368 => 3,
        < 488 => 4,
        < 520 => 5,
        _ => 0xFF
    };

    internal static (X2DefeatPalette Tiles, X2DefeatPalette Actors) At(int count)
    {
        if (count < 2 || count >= 520)
            return default;
        if (count >= 489)
        {
            // $00:94AC copies the saved words back before every addition.
            int add = 520 - count;
            var restore = new X2DefeatPalette(add, add, add);
            return (restore, restore);
        }
        if (count is 70 or 71 or 80 or 81 or 90 or 91 or 162 or 163 or 172 or 173 or 182 or 183)
        {
            var flash = new X2DefeatPalette(31, 31, 31);
            return (flash, flash);
        }

        int blue = System.Math.Min(count / 2, 31);
        int green = System.Math.Clamp((count - 92) / 2, 0, 31);
        int red = System.Math.Clamp((count - 184) / 2, 0, 31);
        int rise = System.Math.Clamp((count - 306) / 2, 0, 31);
        var tiles = new X2DefeatPalette(red, green, blue);
        // Blue saturates before subtraction. Once all three channels are
        // black, the second ramp raises them together from zero.
        var actors = new X2DefeatPalette(0, 0, blue, red, rise);
        return (tiles, actors);
    }

    internal void Apply(Span<Color> colors)
    {
        if (this == default)
            return;
        for (int i = 0; i < colors.Length; i++)
        {
            Color c = colors[i];
            if (c.A == 0) continue;
            colors[i] = new Color(Channel(c.R, Red), Channel(c.G, Green), Channel(c.B, Blue), c.A);
        }
    }

    private int Channel(int color, int add) =>
        (System.Math.Max(0, System.Math.Min(31, (color >> 3) + add) - Darken) + Rise) << 3;
}
