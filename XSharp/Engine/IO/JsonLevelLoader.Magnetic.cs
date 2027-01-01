using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Engine.IO;

internal sealed partial class JsonLevelLoader
{
    private AtlasTransfer magneticTiles;

    internal void UpdateMagneticTiles(BaseEngine engine, int page)
    {
        if (Game != Content.OriginalGame.X2 || Stage != 1 || !package.NativeControllersEnabled ||
            !NativeBackdrop.HasValue || !tilemaps.TryGetValue("ForegroundTilemap", out var map))
            return;
        magneticTiles ??= AtlasTransfer.Magnetic(map, tilesets[map.GetProperty("tileset").GetString()]);
        SelectTransfer(engine, magneticTiles, page);
    }

    private sealed partial class AtlasTransfer
    {
        // $06:BB43 transfers sixteen 4bpp characters to VRAM word $2800.
        // The packaged tile IDs follow first use, not the order in VRAM.
        private const int FirstMagneticTile = 641;

        internal static AtlasTransfer Magnetic(JsonElement map, JsonElement tileset)
        {
            var tiles = tileset.GetProperty("tiles").EnumerateArray().Skip(FirstMagneticTile).Take(16).ToArray();
            if (tiles.Length != 16) return null;
            var first = new byte[16 * 64];
            for (int i = 0; i < tiles.Length; ++i)
            {
                int at = i * 64;
                foreach (var value in LevelPackage.Matrix(tiles[i].GetProperty("data"), 8, 8))
                    first[at++] = value.GetByte();
            }
            // Leave authored replacements alone.
            if (Convert.ToHexString(SHA256.HashData(first)) !=
                "CF10B12A51D5336BF206D50996B065B8AE0F9C791F2B4DC7F0F10F81AF10B0FE")
                return null;

            // $2B:F500 scrolls the rows of $2B:F300 up one pixel. The
            // bottom edge of the last two strips repeats a solid row.
            ReadOnlySpan<int> below = [3, 4, 9, 11, 12, 6, 12, 8, 12, 10, 15, 13, 14, 14, 14, 14];
            var second = new byte[first.Length];
            for (int i = 0; i < tiles.Length; ++i)
            {
                Array.Copy(first, i * 64 + 8, second, i * 64, 56);
                int row = i is 13 or 14 ? 4 : 0;
                Array.Copy(first, below[i] * 64 + row * 8, second, i * 64 + 56, 8);
            }
            return new AtlasTransfer(map.GetProperty("maps"), first, second);
        }

        private AtlasTransfer(JsonElement source, byte[] first, byte[] second)
        {
            tilemap = "ForegroundTilemap";
            // $18:9D20 map words referencing characters $180..18F.
            maps = [593, 594, 595, 596, 597, 598, 599, 600, 601, 602, 605, 606, 607, 657, 658, 659, 980, 982];
            mask = new bool[maps.Length * 4];
            pixels = [new byte[maps.Length * 256], new byte[maps.Length * 256]];
            for (int i = 0; i < maps.Length; ++i)
            {
                if (maps[i] >= source.GetArrayLength()) continue;
                var cells = source[maps[i]].GetProperty("cells");
                for (int j = 0; j < 4; ++j)
                {
                    var cell = cells[j / 2][j % 2];
                    int tile = cell.GetProperty("tile").GetInt32() - FirstMagneticTile;
                    if ((uint)tile >= 16) continue;
                    mask[4 * i + j] = true;
                    int dx = cell.GetProperty("mirrored").GetBoolean() ? 7 : 0;
                    int dy = cell.GetProperty("flipped").GetBoolean() ? 7 : 0;
                    int bank = 16 * cell.GetProperty("palette").GetInt32();
                    int start = i * 256 + j / 2 * 128 + j % 2 * 8;
                    for (int y = 0; y < 8; ++y)
                        for (int x = 0; x < 8; ++x)
                        {
                            int at = tile * 64 + (y ^ dy) * 8 + (x ^ dx);
                            pixels[0][start + y * 16 + x] = (byte)(bank | first[at]);
                            pixels[1][start + y * 16 + x] = (byte)(bank | second[at]);
                        }
                }
            }
        }
    }
}
