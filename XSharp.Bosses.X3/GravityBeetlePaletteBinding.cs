using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

public sealed partial class GravityBeetlePalette
{
    /// <summary>Publish the body and projectile row, leaving atlas index zero transparent.</summary>
    public void Apply(Palette? target) => X3RushPalette.Apply(target, colors);
}
