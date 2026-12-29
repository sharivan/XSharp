using System.Buffers.Binary;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>$08:98EE copies four colors. $02:E016 compares each
/// component before advancing it, including the last confirmation.</summary>
[XSharp.Serialization.Serializable]
internal sealed class MosquitusPalette
{
    private ushort[] original, current, goal;

    internal void Select(MosquitusControl control, Palette palette, ReadOnlySpan<byte> table)
    {
        if (control.Action is not (12 or 14 or 16)) return;
        if (original == null)
        {
            original = new ushort[4];
            if (palette != null)
                for (int i = 0; i < 4; i++)
                {
                    var color = palette.GetColor(3 + i);
                    original[i] = (ushort)(color.R >> 3 | color.G >> 3 << 5 | color.B >> 3 << 10);
                }
            current = original.ToArray();
            goal = new ushort[4];
        }

        if (control.Action == 12)
        {
            int start = 8 * (control.HeldType - 1);
            for (int i = 0; i < 4; i++)
                goal[i] = BinaryPrimitives.ReadUInt16LittleEndian(table[(start + 2 * i)..]);
        }
        else if (control.Step == 2) original.CopyTo(goal, 0);
    }

    internal bool Advance(MosquitusControl control, Palette palette)
    {
        if (control.Action is not (12 or 14 or 16) || control.Step != 2 ||
            control.Timer != 1 || current == null) return false;
        bool same = true;
        for (int i = 0; i < current.Length; i++)
            for (int shift = 0; shift < 15; shift += 5)
            {
                int delta = ((goal[i] >> shift) & 31) - ((current[i] >> shift) & 31);
                if (delta == 0) continue;
                same = false;
                current[i] = (ushort)(current[i] + (System.Math.Sign(delta) << shift));
            }
        if (!same) Apply(palette, current);
        return same;
    }

    internal void Restore(Palette palette)
    {
        if (original != null) Apply(palette, original);
    }

    private static void Apply(Palette palette, ushort[] row)
    {
        if (palette == null) return;
        Span<Color> colors = stackalloc Color[4];
        for (int i = 0; i < colors.Length; i++)
        {
            int word = row[i];
            colors[i] = new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3);
        }
        palette.SetColors(3, colors);
    }
}
