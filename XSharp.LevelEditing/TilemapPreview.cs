using System.Globalization;
using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

/// <summary>CPU-only reconstruction of native 16x16 maps. Packed source colors use AABBGGRR.</summary>
public sealed class TilemapPreview
{
    public string Name
    {
        get;
    }
    public string Entry
    {
        get;
    }
    public int Count => Maps.Count;
    public JsonArray Maps
    {
        get;
    }
    public JsonObject Tileset
    {
        get;
    }
    public JsonObject Palette
    {
        get;
    }
    public string TilesetEntry
    {
        get;
    }
    public string PaletteEntry
    {
        get;
    }
    public static TilemapPreview Empty(string name) => new(name);
    private TilemapPreview(string name)
    {
        Name = name; Entry = "tilemaps/" + name + ".json"; Maps = [];
        TilesetEntry = ""; PaletteEntry = "";
        Tileset = new() { ["tiles"] = new JsonArray() }; Palette = new() { ["colors"] = new JsonArray() };
    }
    public TilemapPreview(IReadOnlyDictionary<string, byte[]> assets, string name)
    {
        (string Key, JsonObject Value) Find(string prefix, string wanted) => assets.Where(a => a.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .Select(a => (a.Key, ProjectStorage.ReadJsonAsset(a.Value))).First(a => a.Item2["name"]?.ToString() == wanted);
        var map = Find("tilemaps/", name);
        Name = name;
        Entry = map.Key;
        Maps = map.Value["maps"]!.AsArray();
        var tiles = Find("tilesets/", map.Value["tileset"]!.ToString());
        Tileset = tiles.Value;
        TilesetEntry = tiles.Key;
        var palette = Find("palettes/", Tileset["palette"]!.ToString());
        Palette = palette.Value;
        PaletteEntry = palette.Key;
    }
    public int Collision(int map)
    {
        return map >= 0 && map < Count ? Maps[map]?["collision"]?.GetValue<int>() ?? 0 : 0;
    }

    internal static uint ToArgb(JsonNode color)
    {
        uint packed = uint.Parse(color.ToString().TrimStart('#'), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return (packed & 0xFF00FF00) | ((packed & 255) << 16) | ((packed >> 16) & 255);
    }

    public uint[] Pixels(int map, bool downLayer = true, bool upLayer = true, IReadOnlyList<uint?>? overrides = null)
    {
        var output = new uint[256];
        if (map < 0 || map >= Count)
            return output;
        var tiles = Tileset["tiles"]!.AsArray();
        var colors = Palette["colors"]!.AsArray();
        var cells = Maps[map]!["cells"]!.AsArray();
        for (int cy = 0; cy < 2; cy++)
            for (int cx = 0; cx < 2; cx++)
            {
                var cell = cells[cy]![cx]!;
                bool upper = cell["upLayer"]?.GetValue<bool>() ?? false;
                if (upper ? !upLayer : !downLayer) continue;
                int tile = cell["tile"]!.GetValue<int>(), bank = cell["palette"]?.GetValue<int>() ?? 0;
                if (tile < 0 || tile >= tiles.Count)
                    continue;
                bool mirror = cell["mirrored"]?.GetValue<bool>() ?? false, flip = cell["flipped"]?.GetValue<bool>() ?? false;
                var data = tiles[tile]!["data"]!;
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++)
                    {
                        int index = data[flip ? 7 - y : y]![mirror ? 7 - x : x]!.GetValue<int>();
                        int colorIndex = bank * 16 + index;
                        if (index == 0 || colorIndex < 0 || colorIndex >= colors.Count)
                            continue;
                        if (overrides != null && colorIndex < overrides.Count && overrides[colorIndex] is uint animated)
                        {
                            output[(cy * 8 + y) * 16 + cx * 8 + x] = animated;
                            continue;
                        }
                        output[(cy * 8 + y) * 16 + cx * 8 + x] = ToArgb(colors[colorIndex]!);
                    }
            }
        return output;
    }
}
