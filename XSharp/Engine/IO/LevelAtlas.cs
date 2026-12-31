using System;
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
    public IReadOnlyDictionary<string, int> MapOffsets
    {
        get;
    }
    public string PaletteName
    {
        get;
    }

    internal int MapCount { get; }
    internal bool ReservesEmptyMap { get; }

    public LevelAtlas(LevelPackage package, IEnumerable<string> tilemapNames)
        : this(package, tilemapNames, false)
    {
    }

    internal LevelAtlas(LevelPackage package, IEnumerable<string> tilemapNames, bool reserveEmptyMap)
    {
        var offsets = new Dictionary<string, int>();
        var tilemaps = package.Resources("tilemaps").ToDictionary(value => value.GetProperty("name").GetString());
        var tilesets = package.Resources("tilesets").ToDictionary(value => value.GetProperty("name").GetString());
        var palettes = package.Resources("palettes").ToDictionary(value => value.GetProperty("name").GetString());
        int nextMap = reserveEmptyMap ? 1 : 0;
        ReservesEmptyMap = reserveEmptyMap;
        foreach (string name in tilemapNames.Distinct())
        {
            var tilemap = tilemaps[name];
            var tileset = tilesets[tilemap.GetProperty("tileset").GetString()];
            var paletteName = tileset.GetProperty("palette").GetString();
            if (PaletteName != null && PaletteName != paletteName)
                throw new InvalidDataException("All tilemaps in a layout must use the same palette.");
            PaletteName = paletteName;
            var maps = tilemap.GetProperty("maps");
            // JsonElement array indexing scans preceding elements. Materialize once
            // because thousands of map cells repeatedly reference arbitrary tile IDs.
            var tiles = tileset.GetProperty("tiles").EnumerateArray().ToArray();
            if (nextMap == 0 && maps.GetArrayLength() > 0 && !IsTransparent(tiles, maps[0].GetProperty("cells"), palettes[paletteName].GetProperty("colors")))
            {
                ReservesEmptyMap = true;
                nextMap = 1;
            }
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
        MapCount = nextMap;
    }

    // A resident character transfer changes the index image alone.
    internal LevelAtlas(LevelAtlas layout)
    {
        MapOffsets = layout.MapOffsets;
        MapCount = layout.MapCount;
        ReservesEmptyMap = layout.ReservesEmptyMap;
        PaletteName = layout.PaletteName;
    }

    // Only internal prepared layers share pixels. Public atlas construction
    // still owns its mutable byte array. All snapshots of a layout use the
    // same reservation if even one variant needs the extra empty map.
    internal LevelAtlas ForSnapshot(LevelPackage snapshot, bool sameTileData)
    {
        if (!sameTileData)
            return new LevelAtlas(snapshot, MapOffsets.Keys);
        if (ReservesEmptyMap || MapCount == 0)
            return this;

        // An identical index image can become visible when palette alpha
        // changes. Do not let this move map zero in only one snapshot.
        var colors = snapshot.Resources("palettes").First(value =>
            value.GetProperty("name").GetString() == PaletteName).GetProperty("colors");
        for (int row = 0; row < MAP_SIZE; row++)
            for (int col = 0; col < MAP_SIZE; col++)
                if (!colors[Pixels[row * Width + col]].GetString().AsSpan(1, 2).SequenceEqual("00"))
                    return new LevelAtlas(snapshot, MapOffsets.Keys);
        return this;
    }

    private static bool IsTransparent(JsonElement[] tiles, JsonElement cells, JsonElement colors)
    {
        // A native empty map can use any palette bank. Check all four cells and
        // their actual alpha, preserving map IDs instead of inserting a false offset.
        foreach (var cell in LevelPackage.Matrix(cells, SIDE_TILES_PER_MAP, SIDE_TILES_PER_MAP))
        {
            int tile = cell.GetProperty("tile").GetInt32();
            if (tile < 0)
                continue;
            int bank = cell.GetProperty("palette").GetInt32() * 16;
            foreach (var pixel in LevelPackage.Matrix(tiles[tile].GetProperty("data"), TILE_SIZE, TILE_SIZE))
                if (colors[bank + pixel.GetByte()].GetString().Substring(1, 2) != "00")
                    return false;
        }
        return true;
    }

    private void WriteTile(JsonElement[] tiles, JsonElement cell, int mapId, int tileRow, int tileCol)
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
                Pixels[(y + row) * Width + x + col] = (byte) (palette | data[sourceRow][sourceCol].GetByte());
            }
    }
}
