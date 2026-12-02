using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using static SDL2.SDL;
using static XSharp.Engine.Consts;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

internal sealed class SdlScene(int id) : Scene(id)
{
    private const int VertexCount = SIDE_BLOCKS_PER_SCENE * SIDE_BLOCKS_PER_SCENE * SIDE_MAPS_PER_BLOCK * SIDE_MAPS_PER_BLOCK * SIDE_TILES_PER_MAP * SIDE_TILES_PER_MAP * 6;
    private readonly float[][] layers = new float[2][];

    protected override void RefreshLayersImpl(int startRow, int startCol, int endRow, int endCol)
    {
        TesselateImpl();
    }

    protected override void TesselateImpl()
    {
        int length = VertexCount * 4 * sizeof(float);
        var down = Marshal.AllocHGlobal(length);
        var up = Marshal.AllocHGlobal(length);
        try
        {
            using var downStream = new NativeDataStream(down, length, true, true);
            using var upStream = new NativeDataStream(up, length, true, true);
            for (int col = 0; col < SIDE_BLOCKS_PER_SCENE; col++)
            {
                for (int row = 0; row < SIDE_BLOCKS_PER_SCENE; row++)
                {
                    var block = blocks[row, col];
                    var position = new Vector(col * BLOCK_SIZE, -row * BLOCK_SIZE);
                    if (block != null)
                    {
                        TesselateBlock(block, downStream, upStream, position);
                        continue;
                    }
                    for (int tileRow = 0; tileRow < SIDE_TILES_PER_MAP * SIDE_MAPS_PER_BLOCK; tileRow++)
                    {
                        for (int tileCol = 0; tileCol < SIDE_TILES_PER_MAP * SIDE_MAPS_PER_BLOCK; tileCol++)
                        {
                            var tilePos = new Vector(position.X + tileCol * TILE_SIZE, position.Y - tileRow * TILE_SIZE);
                            Engine.WriteSquare(downStream, Vector.NULL_VECTOR, tilePos, World.TILE_FRAC_SIZE_VECTOR, World.TILE_SIZE_VECTOR);
                            Engine.WriteSquare(upStream, Vector.NULL_VECTOR, tilePos, World.TILE_FRAC_SIZE_VECTOR, World.TILE_SIZE_VECTOR);
                        }
                    }
                }
            }
            downStream.Position = upStream.Position = 0;
            layers[0] = downStream.ReadRange<float>(VertexCount * 4);
            layers[1] = upStream.ReadRange<float>(VertexCount * 4);
        }
        finally
        {
            Marshal.FreeHGlobal(down);
            Marshal.FreeHGlobal(up);
        }
    }

    protected override void RenderLayer(int layer, ITexture tilemap, Palette palette, FadingControl fadingControl, Box sceneBox)
    {
        if (layer >= layers.Length || layers[layer] == null)
            return;
        var engine = (SdlEngine) Engine;
        var scale = engine.GetDrawScale();
        var dest = engine.WorldBoxToScreen(sceneBox, false);
        var vertices = new SDL_Vertex[VertexCount];
        var data = layers[layer];
        for (int i = 0; i < vertices.Length; i++)
        {
            int offset = i * 4;
            vertices[i] = SdlRenderDevice.Vertex((dest.Left + data[offset]) * (float) scale.X,
                (dest.Top - data[offset + 1]) * (float) scale.Y, data[offset + 2], data[offset + 3], Color.White);
        }
        engine.Device.Draw((SdlTexture) tilemap, vertices, palette, fadingControl);
    }

    public override void Dispose()
    {
        Array.Clear(layers);
        Tessellated = false;
        base.Dispose();
    }
}
