using static SDL2.SDL;
using static XSharp.Engine.Consts;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

/// <summary>Compacts visible scene blocks into a reusable vertex buffer.
/// SDL copies the submitted prefix before the next instance of this scene.</summary>
internal sealed class SdlSceneMesh
{
    private const int TilesPerSide = SIDE_MAPS_PER_BLOCK * SIDE_TILES_PER_MAP;
    private const int VerticesPerBlock = TilesPerSide * TilesPerSide * 6;
    private readonly float[] source;
    private readonly SDL_Vertex[] vertices;
    private (float Left, float Top, float ScaleX, float ScaleY, float Width, float Height)? lastTransform;

    internal int Count { get; private set; }

    internal SdlSceneMesh(float[] source)
    {
        this.source = source;
        vertices = new SDL_Vertex[source.Length / 4];
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = SdlRenderDevice.Vertex(0, 0, 0, 0, Color.White);
    }

    // Check the same transformed edges SDL receives. Division and rounding
    // back into world coordinates could discard part of a fractional edge.
    private static (int First, int End) VisibleRange(float origin, float scale, float extent)
    {
        int first = 0, end = SIDE_BLOCKS_PER_SCENE;
        while (first < end && (origin + (first + 1) * BLOCK_SIZE) * scale <= 0) first++;
        while (end > first && (origin + (end - 1) * BLOCK_SIZE) * scale >= extent) end--;
        return (first, end);
    }

    internal SDL_Vertex[] Update(float left, float top, float scaleX, float scaleY,
        float width = float.PositiveInfinity, float height = float.PositiveInfinity)
    {
        var transform = (left, top, scaleX, scaleY, width, height);
        if (lastTransform == transform) return vertices;
        lastTransform = transform;
        Count = 0;
        if (float.IsPositiveInfinity(width) || float.IsPositiveInfinity(height) || scaleX <= 0 || scaleY <= 0)
        {
            Append(0, vertices.Length, left, top, scaleX, scaleY);
            return vertices;
        }

        // SdlScene writes columns of consecutive blocks, including empty
        // blocks. Preserve order and UVs even when tile zero is not transparent.
        var (leftCol, rightCol) = VisibleRange(left, scaleX, width);
        var (topRow, bottomRow) = VisibleRange(top, scaleY, height);
        for (int col = leftCol; col < rightCol; col++)
            Append((col * SIDE_BLOCKS_PER_SCENE + topRow) * VerticesPerBlock,
                (bottomRow - topRow) * VerticesPerBlock, left, top, scaleX, scaleY);
        return vertices;
    }

    private void Append(int start, int length, float left, float top, float scaleX, float scaleY)
    {
        for (int i = start * 4, end = (start + length) * 4; i < end; i += 4)
        {
            ref var vertex = ref vertices[Count++];
            vertex.position.x = (left + source[i]) * scaleX;
            vertex.position.y = (top - source[i + 1]) * scaleY;
            vertex.tex_coord.x = source[i + 2];
            vertex.tex_coord.y = source[i + 3];
        }
    }
}
