using XSharp.Graphics;
using static SDL2.SDL;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

/// <summary>Precached scene geometry. Texture coordinates/colors are invariant
/// until retessellation; presentation only updates positions when the camera or
/// scale changes. SDL copies submitted geometry, so the storage can be reused.</summary>
internal sealed class SdlSceneMesh
{
    private readonly float[] source;
    private readonly SDL_Vertex[] vertices;
    private (float Left, float Top, float ScaleX, float ScaleY)? lastTransform;

    internal SdlSceneMesh(float[] source)
    {
        this.source = source;
        vertices = new SDL_Vertex[source.Length / 4];
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = SdlRenderDevice.Vertex(0, 0, source[i * 4 + 2], source[i * 4 + 3], Color.White);
    }

    internal SDL_Vertex[] Update(float left, float top, float scaleX, float scaleY)
    {
        var transform = (left, top, scaleX, scaleY);
        if (lastTransform == transform) return vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            // Keep the original operation order for fractional camera/scale values.
            vertices[i].position.x = (left + source[i * 4]) * scaleX;
            vertices[i].position.y = (top - source[i * 4 + 1]) * scaleY;
        }
        lastTransform = transform;
        return vertices;
    }
}
