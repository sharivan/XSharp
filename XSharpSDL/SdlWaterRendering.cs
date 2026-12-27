using System.Drawing;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Rendering;

namespace XSharp.Engine;

public abstract partial class SdlEngine
{
    protected override void DrawWaterRegion(ITexture texture, Rectangle region, SnesWaterColor? water)
        => Device.DrawWaterRegion((SdlTexture)texture, region, water);

    protected override void DrawWaterRegions(ITexture texture, ReadOnlySpan<Rectangle> regions, SnesWaterColor? water)
        => Device.DrawWaterRegions((SdlTexture)texture, regions, water);
}
