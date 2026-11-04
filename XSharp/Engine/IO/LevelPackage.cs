using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;

namespace XSharp.Engine.IO;

/// <summary>A validated, graphics-independent snapshot of the JSON level archive.</summary>
public sealed class LevelPackage
{
    private const long MaxEntryBytes = 64 * 1024 * 1024;
    private const long MaxArchiveBytes = 256 * 1024 * 1024;
    public IReadOnlyDictionary<string, JsonElement> Entries { get; }

    private LevelPackage(Dictionary<string, JsonElement> entries)
    {
        Entries = new ReadOnlyDictionary<string, JsonElement>(entries);
        Validate();
    }

    public static LevelPackage Read(string path)
    {
        using var stream = File.OpenRead(path);
        return Read(stream);
    }

    public static LevelPackage Read(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        return ReadArchive(archive);
    }

    internal static LevelPackage ReadArchive(ZipArchive archive)
    {
        if (archive.Entries.Count > 4096)
            throw new InvalidDataException("The level archive has too many entries.");

        var entries = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        long total = 0;
        foreach (var entry in archive.Entries)
        {
            total = checked(total + entry.Length);
            if (entry.Length > MaxEntryBytes || total > MaxArchiveBytes)
                throw new InvalidDataException("The level archive exceeds the supported size.");
            if (!entry.FullName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                continue;
            if (entries.ContainsKey(entry.FullName))
                throw new InvalidDataException($"Duplicate level entry '{entry.FullName}'.");

            try
            {
                using var input = entry.Open();
                using var document = JsonDocument.Parse(input);
                entries.Add(entry.FullName, document.RootElement.Clone());
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException($"Invalid JSON in '{entry.FullName}'.", exception);
            }
        }

        try
        {
            return new LevelPackage(entries);
        }
        catch (Exception exception) when (exception is KeyNotFoundException or InvalidOperationException or FormatException or OverflowException)
        {
            throw new InvalidDataException("The level archive contains invalid or missing data.", exception);
        }
    }

    internal IEnumerable<JsonElement> Resources(string directory) => Entries
        .Where(entry => entry.Key.StartsWith(directory + "/", StringComparison.Ordinal))
        .Select(entry => entry.Value);

    private Dictionary<string, JsonElement> NamedResources(string directory)
    {
        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var resource in Resources(directory))
        {
            string name = resource.GetProperty("name").GetString();
            Require(!string.IsNullOrWhiteSpace(name) && !name.Contains('/') && !name.Contains('\\'), "Invalid resource name.");
            Require(result.TryAdd(name, resource), $"Duplicate resource '{name}'.");
        }
        return result;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidDataException(message);
    }

    private static JsonElement[] IdArray(JsonElement array)
    {
        var items = array.EnumerateArray().ToArray();
        for (int index = 0; index < items.Length; index++)
            Require(items[index].GetProperty("id").GetInt32() == index, "Resource IDs must be consecutive and ordered from zero.");
        return items;
    }

    internal static IEnumerable<JsonElement> Matrix(JsonElement value, int rows, int columns)
    {
        Require(value.GetArrayLength() == rows, "Invalid matrix row count.");
        foreach (var row in value.EnumerateArray())
        {
            Require(row.GetArrayLength() == columns, "Invalid matrix column count.");
            foreach (var cell in row.EnumerateArray())
                yield return cell;
        }
    }

    private static void References(JsonElement matrix, int rows, int columns, int count)
    {
        foreach (var cell in Matrix(matrix, rows, columns))
        {
            int id = cell.GetInt32();
            Require(id >= -1 && id < count, $"Invalid resource reference {id}.");
        }
    }

    private void Validate()
    {
        if (Entries.TryGetValue("level.json", out var metadata))
        {
            Require(metadata.GetProperty("version").GetInt32() == 1, "Unsupported level format version.");
            foreach (string key in new[] { "spawn", "camera" })
                if (metadata.TryGetProperty(key, out var position))
                {
                    var vector = JsonLevelLoader.Position(position);
                    Require(double.IsFinite((double)vector.X) && double.IsFinite((double)vector.Y), "Invalid level position.");
                }
        }
        var palettes = NamedResources("palettes");
        var tilesets = NamedResources("tilesets");
        var tilemaps = NamedResources("tilemaps");
        foreach (var palette in palettes.Values)
        {
            var colors = palette.GetProperty("colors");
            Require(colors.GetArrayLength() is > 0 and <= 256, "Invalid palette size.");
            foreach (var color in colors.EnumerateArray())
            {
                string text = color.GetString();
                Require(text != null && text.Length == 9 && text[0] == '#' && uint.TryParse(text.AsSpan(1), System.Globalization.NumberStyles.HexNumber, null, out _), "Expected a packed #AABBGGRR color.");
            }
        }

        foreach (var tileset in tilesets.Values)
        {
            Require(palettes.ContainsKey(tileset.GetProperty("palette").GetString()), "Tileset references an unknown palette.");
            foreach (var tile in IdArray(tileset.GetProperty("tiles")))
                foreach (var pixel in Matrix(tile.GetProperty("data"), Consts.TILE_SIZE, Consts.TILE_SIZE))
                    Require(pixel.TryGetByte(out byte index) && index < 16, "Tiles must contain 4-bit indexed pixels.");
        }

        foreach (var tilemap in tilemaps.Values)
        {
            string tilesetName = tilemap.GetProperty("tileset").GetString();
            Require(tilesets.TryGetValue(tilesetName, out var tileset), "Tilemap references an unknown tileset.");
            int tileCount = tileset.GetProperty("tiles").GetArrayLength();
            int paletteSize = palettes[tileset.GetProperty("palette").GetString()].GetProperty("colors").GetArrayLength();
            foreach (var map in IdArray(tilemap.GetProperty("maps")))
            {
                Require(map.GetProperty("collision").TryGetByte(out _), "Invalid collision value.");
                foreach (var cell in Matrix(map.GetProperty("cells"), Consts.SIDE_TILES_PER_MAP, Consts.SIDE_TILES_PER_MAP))
                {
                    int tile = cell.GetProperty("tile").GetInt32();
                    int palette = cell.GetProperty("palette").GetInt32();
                    Require(tile >= -1 && tile < tileCount, "Invalid tile reference.");
                    Require(palette >= 0 && palette * 16 < paletteSize, "Invalid palette bank.");
                    cell.GetProperty("flipped").GetBoolean();
                    cell.GetProperty("mirrored").GetBoolean();
                    cell.GetProperty("upLayer").GetBoolean();
                }
            }
        }

        var blocks = IdArray(Entries["blocks/blocks.json"]);
        foreach (var block in blocks)
        {
            Require(tilemaps.TryGetValue(block.GetProperty("tilemap").GetString(), out var tilemap), "Block references an unknown tilemap.");
            References(block.GetProperty("maps"), Consts.SIDE_MAPS_PER_BLOCK, Consts.SIDE_MAPS_PER_BLOCK, tilemap.GetProperty("maps").GetArrayLength());
        }
        var scenes = IdArray(Entries["scenes/scenes.json"]);
        foreach (var scene in scenes)
            References(scene.GetProperty("blocks"), Consts.SIDE_BLOCKS_PER_SCENE, Consts.SIDE_BLOCKS_PER_SCENE, blocks.Length);

        var layouts = Entries["layouts/layouts.json"].EnumerateArray().ToArray();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var layout in layouts)
        {
            string name = layout.GetProperty("name").GetString();
            Require(name is "ForegroundLayout" or "BackgroundLayout" && names.Add(name), "Unknown or duplicate layout.");
            int width = layout.GetProperty("width").GetInt32();
            int height = layout.GetProperty("height").GetInt32();
            Require(width is > 0 and <= 256 && height is > 0 and <= 256, "Invalid layout dimensions.");
            References(layout.GetProperty("scenes"), height, width, scenes.Length);
        }
        Require(names.Contains("ForegroundLayout"), "A foreground layout is required.");
        if (Entries.TryGetValue("entities/entities.json", out var entities))
        {
            Require(entities.GetArrayLength() <= Consts.MAX_ENTITIES - 260, "The package contains too many entities.");
            foreach (var entity in entities.EnumerateArray())
            {
                Require(!string.IsNullOrWhiteSpace(entity.GetProperty("ClassName").GetString()), "Invalid entity class.");
                Require(entity.GetProperty("Properties").ValueKind == JsonValueKind.Object, "Invalid entity properties.");
            }
        }
        if (Entries.TryGetValue("checkpoints/checkpoints.json", out var checkpoints))
            Require(checkpoints.GetArrayLength() <= 256, "The package contains too many checkpoints.");
    }
}
