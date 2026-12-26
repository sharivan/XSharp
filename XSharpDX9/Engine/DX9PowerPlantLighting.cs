using SharpDX.Direct3D9;
using SharpDX.Mathematics.Interop;
using XSharp.Engine.Levels;
using XSharp.Graphics;

namespace XSharp.Engine;

public partial class DX9Engine
{
    protected override void DrawPowerPlantBands(ITexture texture, ReadOnlySpan<PowerPlantBand> bands)
    {
        var previous = Device.ScissorRect;
        bool enabled = Device.GetRenderState(RenderState.ScissorTestEnable) != 0;
        try
        {
            Device.SetRenderState(RenderState.ScissorTestEnable, true);
            foreach (var band in bands)
            {
                Device.ScissorRect = new RawRectangle(band.Left, band.Top, band.Right, band.Bottom);
                DrawSnesComposedTexture(texture);
            }
        }
        finally
        {
            Device.ScissorRect = previous;
            Device.SetRenderState(RenderState.ScissorTestEnable, enabled);
        }
    }
}
