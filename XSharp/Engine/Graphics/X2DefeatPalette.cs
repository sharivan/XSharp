using System;
using XSharp.Graphics;

namespace XSharp.Engine.Graphics;

// X2 $00:93A8. Count completed waits from task entry. These samples assume
// $1F72 stays at stableControl for the entire task. The eight Mavericks and
// the shared X3 callers use the ordinary clock (zero).
internal readonly record struct X2DefeatPalette(int Red, int Green, int Blue, int Darken = 0, int Rise = 0)
{
    internal static byte Status(int count, byte stableControl = 0) => count switch
    {
        < 62 => 0,
        < 154 => 1,
        < RedRampEnd => 2,
        // $00:945D increments to 3. A nonzero $1F72 goes straight to
        // $00:948C and retires at 4 before another actor can observe 3.
        _ when stableControl != 0 => 4,
        < 368 => 3,
        < 488 => 4,
        < 520 => 5,
        _ => 0xFF
    };

    internal static (X2DefeatPalette Tiles, X2DefeatPalette Actors) At(int count, byte stableControl = 0)
    {
        if (stableControl != 0)
            count = System.Math.Min(count, RedRampEnd);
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
        var tiles = new X2DefeatPalette(red, green, blue);
        // $00:93E4 and $00:9442 skip the second range. The two calls
        // to $00:95FA above still flash both ranges.
        if (stableControl != 0)
            return (tiles, default);

        int rise = System.Math.Clamp((count - 306) / 2, 0, 31);
        // Blue saturates before subtraction. Once all three channels are
        // black, the second ramp raises them together from zero.
        var actors = new X2DefeatPalette(0, 0, blue, red, rise);
        return (tiles, actors);
    }

    // X2 $2A:C0C7 -> $06:8539, X3 $3F:E2D3 -> $06:8541.
    // OBJ index zero is transparent even though CGRAM contains a color.
    internal static void LoadEffectColors(Palette palette)
    {
        ReadOnlySpan<ushort> words = [0x7FFF, 0x7FB3, 0x7B49, 0x7A8D, 0x7A27, 0x7C62,
            0x5294, 0x7F45, 0x61E5, 0x5903, 0x031F, 0x051A, 0x6318, 0x4631, 0x0C63];
        Span<Color> colors = stackalloc Color[16];
        colors[0] = Color.Transparent;
        for (int i = 0; i < words.Length; i++)
        {
            int w = words[i];
            colors[i + 1] = new Color((w & 31) << 3, (w >> 5 & 31) << 3, (w >> 10 & 31) << 3, 255);
        }
        palette.SetColors(0, colors);
    }

    private const int RedRampEnd = 246;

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
