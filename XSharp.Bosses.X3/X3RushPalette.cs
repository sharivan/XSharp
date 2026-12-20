using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

// Shared $13:F7DA and $13:F800 routines. Entry zero remains transparent.
internal static class X3RushPalette
{
    internal static void Rotate(ushort[] colors)
    {
        ushort last = colors[15];
        Array.Copy(colors, 1, colors, 2, 14);
        colors[1] = last;
    }

    internal static bool Restore(ushort[] colors, ReadOnlySpan<ushort> original)
    {
        bool matched = true;
        for (int i = 0; i < colors.Length; i++)
        {
            int source = colors[i], goal = original[i];
            if (source == goal)
                continue;
            matched = false;
            for (int shift = 0; shift <= 10; shift += 5)
            {
                int delta = ((goal >> shift) & 31) - ((source >> shift) & 31);
                source += System.Math.Sign(delta) << shift;
            }
            colors[i] = (ushort)source;
        }
        return matched;
    }

    internal static void Apply(Palette? target, ReadOnlySpan<ushort> row)
    {
        if (target == null)
            return;

        Span<Color> visible = stackalloc Color[15];
        for (int i = 0; i < visible.Length; i++)
        {
            int word = row[i + 1];
            visible[i] = new Color((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);
        }
        target.SetColors(1, visible);
    }
}
