using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.IO;

/// <summary>The map atlas consumed by the engine's existing scene geometry.</summary>
public sealed class LevelAtlas
{
    public const int Width = 512;
    public const int Height = 512;
    public byte[] Pixels { get; } = new byte[Width * Height];
    public IReadOnlyDictionary<string, int> MapOffsets { get; }
    public string PaletteName { get; }

    public LevelAtlas(LevelPackage package, IEnumerable<string> tilemapNames)
    {
        var offsets = new Dictionary<string, int>();
        var tilemaps = package.Resources("tilemaps").ToDictionary(value => value.GetProperty("name").GetString());
        var tilesets = package.Resources("tilesets").ToDictionary(value => value.GetProperty("name").GetString());
        int nextMap = 0;
        foreach (string name in tilemapNames.Distinct())
        {
            var tilemap = tilemaps[name];
            var tileset = tilesets[tilemap.GetProperty("tileset").GetString()];
            var paletteName = tileset.GetProperty("palette").GetString();
            if (PaletteName != null && PaletteName != paletteName)
                throw new InvalidDataException("All tilemaps in a layout must use the same palette.");
            PaletteName = paletteName;
            var maps = tilemap.GetProperty("maps");
            var tiles = tileset.GetProperty("tiles");
            if (nextMap == 0 && maps.GetArrayLength() > 0 && !IsTransparent(tiles, maps[0].GetProperty("cells")[0][0]))
                nextMap = 1;
            offsets.Add(name, nextMap);
            if (nextMap + maps.GetArrayLength() > 1024)
                throw new InvalidDataException("A layout supports at most 1024 maps.");
            foreach (var map in maps.EnumerateArray())
            {
                int mapId = nextMap++;
                var cells = map.GetProperty("cells");
                for (int row = 0; row < SIDE_TILES_PER_MAP; row++)
                    for (int col = 0; col < SIDE_TILES_PER_MAP; col++)
                        WriteTile(tiles, cells[row][col], mapId, row, col);
            }
        }
        MapOffsets = offsets;
    }

    private static bool IsTransparent(JsonElement tiles, JsonElement cell)
    {
        int tile = cell.GetProperty("tile").GetInt32();
        return tile < 0 || cell.GetProperty("palette").GetInt32() == 0 &&
            LevelPackage.Matrix(tiles[tile].GetProperty("data"), TILE_SIZE, TILE_SIZE).All(pixel => pixel.GetByte() == 0);
    }

    private void WriteTile(JsonElement tiles, JsonElement cell, int mapId, int tileRow, int tileCol)
    {
        int tileId = cell.GetProperty("tile").GetInt32();
        if (tileId < 0)
            return;
        var data = tiles[tileId].GetProperty("data");
        bool flipped = cell.GetProperty("flipped").GetBoolean();
        bool mirrored = cell.GetProperty("mirrored").GetBoolean();
        int palette = cell.GetProperty("palette").GetInt32() * 16;
        int x = mapId % 32 * MAP_SIZE + tileCol * TILE_SIZE;
        int y = mapId / 32 * MAP_SIZE + tileRow * TILE_SIZE;
        for (int row = 0; row < TILE_SIZE; row++)
            for (int col = 0; col < TILE_SIZE; col++)
            {
                int sourceRow = flipped ? TILE_SIZE - row - 1 : row;
                int sourceCol = mirrored ? TILE_SIZE - col - 1 : col;
                Pixels[(y + row) * Width + x + col] = (byte)(palette | data[sourceRow][sourceCol].GetByte());
            }
    }
}
