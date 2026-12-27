using System;
using System.IO;
using XSharp.Graphics;

namespace XSharp.Engine.IO;

internal sealed partial class JsonLevelLoader
{
    private VolcanoPage surfaceTiles, risingTiles;
    private byte[] volcanoBuffer;

    // X2 loads the map before the dynamic characters in VRAM $4000
    // and $4100. The exported atlas coalesces initially identical tiles.
    // Recover the destination cells from their original map words once.
    private sealed class VolcanoPage
    {
        private readonly int[] maps;
        private readonly byte[][] pixels;
        private readonly string tilemap;
        internal int Selected = -1;

        private VolcanoPage(BinaryReader input, bool rising)
        {
            tilemap = rising ? "BackgroundTilemap" : "ForegroundTilemap";
            maps = new int[rising ? 27 : 6];
            var words = new ushort[4 * maps.Length];
            for (int i = 0; i < maps.Length; i++)
            {
                maps[i] = input.ReadUInt16();
                for (int j = 0; j < 4; j++) words[i * 4 + j] = input.ReadUInt16();
            }

            int first = rising ? 0x310 : 0x300;
            int size = rising ? 1024 : 480;
            pixels = new byte[3][];
            for (int page = 0; page < pixels.Length; page++)
            {
                byte[] tiles = input.ReadBytes(size);
                if (tiles.Length != size) throw new EndOfStreamException();
                var image = pixels[page] = new byte[maps.Length * 256];
                for (int cell = 0; cell < words.Length; cell++)
                {
                    int word = words[cell];
                    if (word == 0) continue;
                    int tile = (word & 1023) - first;
                    if ((uint)tile >= size / 32)
                        throw new InvalidDataException("Unexpected Flame Stag tile in a volcano transfer.");
                    int start = cell / 4 * 256 + (cell & 2) * 64 + (cell & 1) * 8;
                    int bank = word >> 6 & 0x70;
                    for (int y = 0; y < 8; y++)
                    {
                        int line = 32 * tile + ((word & 0x8000) == 0 ? y : 7 - y) * 2;
                        for (int x = 0; x < 8; x++)
                        {
                            int bit = (word & 0x4000) == 0 ? 7 - x : x;
                            int color = (tiles[line] >> bit & 1) | ((tiles[line + 1] >> bit & 1) << 1) |
                                ((tiles[line + 16] >> bit & 1) << 2) | ((tiles[line + 17] >> bit & 1) << 3);
                            image[start + y * 16 + x] = (byte)(bank | color);
                        }
                    }
                }
            }
            if (input.BaseStream.ReadByte() != -1)
                throw new InvalidDataException("Unexpected volcano transfer size.");
        }

        internal static VolcanoPage Read(BaseEngine engine, bool rising)
        {
            string path = rising ? "Objects/X2/StagLavaRise.bin" : "Objects/X2/StagLavaSurface.bin";
            if (!engine.AssetExistsForPrecache(path)) return null;
            using var stream = engine.OpenAssetForPrecache(path);
            using var input = new BinaryReader(stream);
            return new VolcanoPage(input, rising);
        }

        internal void Draw(ITexture texture, LevelAtlas atlas, byte[] target)
        {
            if (texture == null || Selected < 0 || !atlas.MapOffsets.TryGetValue(tilemap, out int offset)) return;
            atlas.Pixels.CopyTo(target, 0);
            for (int i = 0; i < maps.Length; i++)
            {
                int id = offset + maps[i];
                if ((uint)id >= atlas.MapCount) return;
                int start = id / 32 * 16 * LevelAtlas.Width + id % 32 * 16;
                for (int row = 0; row < 16; row++)
                    Array.Copy(pixels[Selected], i * 256 + row * 16, target, start + row * LevelAtlas.Width, 16);
            }
            Upload(texture, target);
        }
    }

    private void PrepareVolcanoTransfers(BaseEngine engine)
    {
        surfaceTiles ??= VolcanoPage.Read(engine, false);
        risingTiles ??= VolcanoPage.Read(engine, true);
    }

    internal void UpdateVolcanoTiles(BaseEngine engine, int page, bool rising)
    {
        var transfer = rising ? risingTiles : surfaceTiles;
        if (transfer == null || (uint)page >= 3) return;
        transfer.Selected = page;
        UploadVolcanoTiles(engine, rising);
    }

    private void UploadVolcanoTiles(BaseEngine engine, bool rising)
    {
        var transfer = rising ? risingTiles : surfaceTiles;
        if (transfer is not { Selected: >= 0 } || activeGraphics == null) return;
        string name = rising ? "BackgroundLayout" : "ForegroundLayout";
        foreach (var layer in activeGraphics)
            if (layer.Name == name)
            {
                transfer.Draw(rising ? engine.BackgroundTilemap : engine.ForegroundTilemap,
                    layer.Atlas, volcanoBuffer ??= new byte[LevelAtlas.Width * LevelAtlas.Height]);
                return;
            }
    }
}
