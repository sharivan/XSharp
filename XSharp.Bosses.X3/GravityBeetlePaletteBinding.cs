using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

public sealed partial class GravityBeetlePalette
{
    /// <summary>Publish the body and projectile row, leaving atlas index zero transparent.</summary>
    public void Apply(Palette? target)
    {
        if (target == null)
            return;

        Span<Color> visible = stackalloc Color[15];
        for (int i = 0; i < visible.Length; i++)
        {
            int word = this[i + 1];
            visible[i] = new Color((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);
        }
        target.SetColors(1, visible);
    }
}
