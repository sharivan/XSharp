using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed record TilesheetImport(string Tilemap, IReadOnlyDictionary<string, byte[]> Assets, TileStamp Stamp);

/// <summary>Converts ARGB art into editable native indexed resources, without image codecs or a render device.</summary>
public static class IndexedTilesheet
{
    public static TilesheetImport Import(uint[] pixels, int width, int height, string name)
    {
        return Import(pixels, width, height, name, null);
    }

    internal static TilesheetImport Import(uint[] pixels, int width, int height, string name, IReadOnlyList<int>? collisions)
    {
        if (width < 16 || height < 16 || width % 16 != 0 || height % 16 != 0 || (long) width * height != pixels.Length || (long) width * height > 262144)
            throw new InvalidDataException("A tilesheet must have dimensions divisible by 16 and contain at most 1024 maps.");
        if (collisions != null && (collisions.Count != pixels.Length / 256 || collisions.Any(c => c is < 0 or > 255)))
            throw new InvalidDataException("Each 16x16 map needs one native collision byte.");
        if (string.IsNullOrWhiteSpace(name) || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_'))
            throw new ArgumentException("Use an ASCII letters/digits/underscore resource name.");
        var banks = new List<List<uint>>();
        var tiles = new JsonArray();
        var maps = new JsonArray();
        var tileIds = new Dictionary<string, int>();
        string Pack(uint argb) => "#" + ((argb & 0xFF00FF00) | ((argb & 255) << 16) | ((argb >> 16) & 255)).ToString("X8");
        for (int my = 0; my < height / 16; my++)
            for (int mx = 0; mx < width / 16; mx++)
            {
                var rows = new JsonArray();
                for (int cy = 0; cy < 2; cy++)
                {
                    var cells = new JsonArray();
                    rows.Add(cells);
                    for (int cx = 0; cx < 2; cx++)
                    {
                        var raw = new uint[64];
                        for (int y = 0; y < 8; y++)
                            for (int x = 0; x < 8; x++)
                            {
                                uint value = pixels[(my * 16 + cy * 8 + y) * width + mx * 16 + cx * 8 + x];
                                raw[y * 8 + x] = (value >> 24) < 128 ? 0 : value | 0xFF000000;
                            }
                        var colors = raw.Where(c => c != 0).Distinct().ToArray();
                        if (colors.Length > 15)
                            throw new InvalidDataException($"8x8 tile at ({mx * 16 + cx * 8},{my * 16 + cy * 8}) exceeds fifteen opaque colors. Reduce the source palette before importing.");
                        int bank = banks.FindIndex(b => b.Union(colors).Count() <= 15);
                        if (bank < 0)
                        {
                            if (banks.Count == 16)
                                throw new InvalidDataException("The tilesheet exceeds sixteen 16-color banks.");
                            bank = banks.Count;
                            banks.Add([]);
                        }
                        foreach (uint color in colors)
                            if (!banks[bank].Contains(color))
                                banks[bank].Add(color);
                        int[] indexed = raw.Select(c => c == 0 ? 0 : banks[bank].IndexOf(c) + 1).ToArray();
                        string key = string.Join(',', indexed);
                        if (!tileIds.TryGetValue(key, out int tile))
                        {
                            tile = tiles.Count;
                            if (tile >= 1024)
                                throw new InvalidDataException("The tilesheet exceeds 1024 distinct 8x8 indexed tiles.");
                            tileIds[key] = tile;
                            var data = new JsonArray();
                            for (int y = 0; y < 8; y++)
                                data.Add(new JsonArray(indexed.Skip(y * 8).Take(8).Select(i => JsonValue.Create(i)).ToArray()));
                            tiles.Add(new JsonObject { ["id"] = tile, ["data"] = data });
                        }
                        cells.Add(new JsonObject { ["tile"] = tile, ["palette"] = bank, ["flipped"] = false, ["mirrored"] = false, ["upLayer"] = false });
                    }
                }
                maps.Add(new JsonObject { ["id"] = maps.Count, ["cells"] = rows, ["collision"] = collisions?[maps.Count] ?? 0 });
            }
        var palette = new JsonArray();
        foreach (var bank in banks)
        {
            palette.Add("#00000000");
            for (int i = 0; i < 15; i++)
                palette.Add(i < bank.Count ? Pack(bank[i]) : "#FF000000");
        }
        var resources = new Dictionary<string, byte[]>
        {
            [$"palettes/{name}.json"] = ProjectCompiler.Bytes(new JsonObject { ["name"] = name + "Palette", ["colors"] = palette }),
            [$"tilesets/{name}.json"] = ProjectCompiler.Bytes(new JsonObject { ["name"] = name + "Tiles", ["palette"] = name + "Palette", ["tiles"] = tiles }),
            [$"tilemaps/{name}.json"] = ProjectCompiler.Bytes(new JsonObject { ["name"] = name + "Maps", ["tileset"] = name + "Tiles", ["maps"] = maps })
        };
        return new(name + "Maps", resources, new(width / 16, height / 16, Enumerable.Range(0, maps.Count).ToArray()));
    }
}
