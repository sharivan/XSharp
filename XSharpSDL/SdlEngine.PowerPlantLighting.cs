using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Rendering;
using static SDL2.SDL;
using Color = XSharp.Graphics.Color;

namespace XSharp.Engine;

public abstract partial class SdlEngine
{
    private readonly SDL_Vertex[] powerPlantVertices = new SDL_Vertex[6 * 64];

    protected override void DrawPowerPlantBands(ITexture texture, ReadOnlySpan<PowerPlantBand> bands)
    {
        SDL_Vertex Vertex(int x, int y) =>
            SdlRenderDevice.Vertex(x, y, (float)x / texture.Width, (float)y / texture.Height, Color.White);

        var vertices = powerPlantVertices;
        int count = 0;
        foreach (var band in bands)
        {
            vertices[count] = Vertex(band.Left, band.Top);
            vertices[count + 1] = Vertex(band.Right, band.Top);
            vertices[count + 2] = Vertex(band.Right, band.Bottom);
            vertices[count + 3] = vertices[count];
            vertices[count + 4] = vertices[count + 2];
            vertices[count + 5] = Vertex(band.Left, band.Bottom);
            count += 6;
            if (count < vertices.Length) continue;
            Device.Draw((SdlTexture)texture, vertices, count, null, null);
            count = 0;
        }
        if (count != 0) Device.Draw((SdlTexture)texture, vertices, count, null, null);
    }
}
