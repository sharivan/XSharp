using System;
using System.IO;
using XSharp.Graphics;

namespace XSharp.Engine.IO;

internal sealed partial class JsonLevelLoader
{
    private AtlasTransfer surfaceTiles, risingTiles, windTiles, propellerTiles;
    private AtlasTransfer dopplerFloorTiles, dopplerBackgroundTiles;
    internal int DopplerFloorPage => dopplerFloorTiles?.Selected ?? -1;
    private byte[] transferBuffer;

    // The exporter coalesces initially identical tiles. Recover the cells from
    // their original map words, including flips and palette, before replacing
    // their character data. Leave the map, priority and collision intact.
    private sealed partial class AtlasTransfer
    {
        private readonly int[] maps;
        private readonly bool[] mask;
        private readonly byte[][] pixels;
        private readonly string tilemap;
        internal bool Background { get; }
        internal int Selected { get; private set; } = -1;

        private AtlasTransfer(BinaryReader input, int count, int first, int size, int frames, bool background, bool sparse)
        {
            Background = background;
            tilemap = background ? "BackgroundTilemap" : "ForegroundTilemap";
            maps = new int[count];
            var words = new ushort[4 * maps.Length];
            for (int i = 0; i < maps.Length; i++)
            {
                maps[i] = input.ReadUInt16();
                for (int j = 0; j < 4; j++) words[i * 4 + j] = input.ReadUInt16();
            }

            if (sparse) mask = Array.ConvertAll(words, word => word != 0);
            pixels = new byte[frames][];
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
                        throw new InvalidDataException("Unexpected tile in a stage transfer.");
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
                throw new InvalidDataException("Unexpected stage transfer size.");
        }

        internal bool Select(int page)
        {
            if ((uint)page >= pixels.Length || page == Selected) return false;
            Selected = page;
            return true;
        }

        internal static AtlasTransfer Read(BaseEngine engine, string path, int count, int first, int size,
            int frames, bool background = false, bool sparse = false)
        {
            if (!engine.AssetExistsForPrecache(path)) return null;
            using var stream = engine.OpenAssetForPrecache(path);
            using var input = new BinaryReader(stream);
            return new AtlasTransfer(input, count, first, size, frames, background, sparse);
        }

        internal void Draw(ITexture texture, LevelAtlas atlas, byte[] target)
        {
            if (texture != null && Fill(atlas, tilemap, target)) Upload(texture, target);
        }

        internal bool Fill(LevelAtlas atlas, string mapName, byte[] target)
        {
            if (Selected < 0 || !atlas.MapOffsets.TryGetValue(mapName, out int offset)) return false;
            atlas.Pixels.CopyTo(target, 0);
            for (int i = 0; i < maps.Length; i++)
            {
                int id = offset + maps[i];
                if ((uint)id >= atlas.MapCount) return false;
                int start = id / 32 * 16 * LevelAtlas.Width + id % 32 * 16;
                for (int row = 0; row < 16; row++)
                {
                    int source = i * 256 + row * 16, destination = start + row * LevelAtlas.Width;
                    if (mask == null)
                        Array.Copy(pixels[Selected], source, target, destination, 16);
                    else
                    {
                        // A Doppler BG2 map combines one animated and
                        // one static column. Preserve the other tile.
                        int cell = i * 4 + row / 8 * 2;
                        if (mask[cell]) Array.Copy(pixels[Selected], source, target, destination, 8);
                        if (mask[cell + 1]) Array.Copy(pixels[Selected], source + 8, target, destination + 8, 8);
                    }
                }
            }
            return true;
        }
    }

    private void PrepareVolcanoTransfers(BaseEngine engine)
    {
        surfaceTiles ??= AtlasTransfer.Read(engine, "Objects/X2/StagLavaSurface.bin", 6, 0x300, 480, 3);
        risingTiles ??= AtlasTransfer.Read(engine, "Objects/X2/StagLavaRise.bin", 27, 0x310, 1024, 3, background: true);
    }

    private void PrepareWindTransfer(BaseEngine engine)
    {
        if (!package.NativeControllersEnabled || windTiles != null) return;
        windTiles = AtlasTransfer.Read(engine, "Objects/X2/OstrichWind.bin", 10, 0x3EE, 576, 4, sparse: true);
        SelectTransfer(engine, windTiles, 3);
    }

    internal void UpdateWindTiles(BaseEngine engine, int page) => SelectTransfer(engine, windTiles, page);

    private void PreparePropellerTransfers(BaseEngine engine)
    {
        if (Game == Content.OriginalGame.X3 && package.NativeControllersEnabled &&
            package.Entries["level.json"].TryGetProperty("sourceSha1", out var sha) &&
            sha.ValueKind == System.Text.Json.JsonValueKind.String && StagePaletteWriteMasks.IsSupported(Game, sha.GetString()))
        {
            if (Stage == 4)
                propellerTiles ??= AtlasTransfer.Read(engine, "Objects/X3/ToxicPropellers.bin", 4, 0x10, 480, 6);
            else if (Stage == 13)
            {
                dopplerFloorTiles ??= AtlasTransfer.Read(engine, "Objects/X3/DopplerFloor.bin", 7, 0x11E, 416, 3, sparse: true);
                dopplerBackgroundTiles ??= AtlasTransfer.Read(engine, "Objects/X3/DopplerBackground.bin", 8, 0x26A, 512, 8,
                    background: true, sparse: true);
            }
        }
    }

    internal void UpdateVolcanoTiles(BaseEngine engine, int page, bool rising) =>
        SelectTransfer(engine, rising ? risingTiles : surfaceTiles, page);

    internal void UpdateDopplerTiles(BaseEngine engine, byte program, int page) =>
        SelectTransfer(engine, program == 5 ? dopplerFloorTiles : dopplerBackgroundTiles, page);

    internal void UpdatePropellerTiles(BaseEngine engine, int page) =>
        SelectTransfer(engine, propellerTiles, page);

    private void SelectTransfer(BaseEngine engine, AtlasTransfer transfer, int page)
    {
        if (transfer == null || !transfer.Select(page)) return;
        UploadTransfer(engine, transfer);
    }

    private void UploadTransfer(BaseEngine engine, AtlasTransfer transfer)
    {
        if (transfer is not { Selected: >= 0 } || activeGraphics == null) return;
        string name = transfer.Background ? "BackgroundLayout" : "ForegroundLayout";
        foreach (var layer in activeGraphics)
            if (layer.Name == name)
            {
                transfer.Draw(transfer.Background ? engine.BackgroundTilemap : engine.ForegroundTilemap,
                    layer.Atlas, transferBuffer ??= new byte[LevelAtlas.Width * LevelAtlas.Height]);
                return;
            }
    }
}
