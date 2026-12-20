using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

public sealed partial class ToxicSeahorsePalette
{
    private static Color Decode(int word) =>
        new((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);

    // $13:EA2B adds 2 to the parent's normal OBJ attributes for projectile $23.
    // Keep this row fixed while the body's animated row changes underneath it.
    public static Color[] LiquidColors()
    {
        var result = new Color[16];
        for (int i = 1; i < result.Length; i++)
            result[i] = Decode(Liquid[i]);
        return result;
    }

    public void Apply(Palette? target) => Publish(target, colors);
    public static void ApplyLiquid(Palette? target) => Publish(target, Liquid);

    private static void Publish(Palette? target, ReadOnlySpan<ushort> row)
    {
        if (target == null) return;
        Span<Color> visible = stackalloc Color[15];
        for (int i = 0; i < visible.Length; i++)
            visible[i] = Decode(row[i + 1]);
        target.SetColors(1, visible);
    }
}
