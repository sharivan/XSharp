using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed partial class TiledMapImporter
{
    private readonly Dictionary<uint, JsonElement> objectTiles = [];

    private void CheckFileSize(string path)
    {
        long length = new FileInfo(path).Length;
        if (length > MaxSourceBytes || (remainingBytes -= length) < 0)
            throw new InvalidDataException("Tiled sources exceed 32 MiB per file or 128 MiB combined.");
    }

    private JsonElement ReadDocument(string path, bool isMap)
    {
        CheckFileSize(path);
        string extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension == (isMap ? ".tmx" : ".tsx"))
            return isMap ? TiledXmlReader.ReadMap(path) : TiledXmlReader.ReadTileset(path);
        if (extension != ".json" && extension != (isMap ? ".tmj" : ".tsj"))
            throw new InvalidDataException(isMap ? "Choose a .tmx, .tmj or .json map." : "Expected a .tsx, .tsj or .json tileset.");
        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<JsonElement>(stream);
    }

    // A TSX/TSJ can refer to a sibling directory with "../". Normalize against
    // its owner first, then confine the result to the selected map's directory.
    private string ResourcePath(string owner, string reference)
    {
        string local = reference.Replace('\\', '/');
        if (string.IsNullOrWhiteSpace(local) || local.StartsWith('/') || local.Contains(':') || local.Any(char.IsControl))
            throw new InvalidDataException($"Expected a local, relative Tiled resource path: '{reference}'.");
        string root = Path.GetDirectoryName(mapPath)!;
        string path = Path.GetFullPath(local, Path.GetDirectoryName(owner)!);
        string relative = Path.GetRelativePath(root, path);
        if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException($"Tiled resource '{reference}' is outside the map folder.");
        string current = root;
        foreach (string segment in relative.Split(Path.DirectorySeparatorChar))
        {
            current = Path.Combine(current, segment);
            if (!Path.Exists(current))
                throw new InvalidDataException($"Missing Tiled resource '{reference}' referenced by '{Path.GetFileName(owner)}'.");
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"Tiled resource '{reference}' traverses a symbolic link or junction.");
        }
        if (!File.Exists(path))
            throw new InvalidDataException($"Expected a file for Tiled resource '{reference}'.");
        return path;
    }

    private static string ImageEntry(TiledAtlas atlas) => $"images/tiled-{atlas.FirstGid:D4}.png";

    private List<TiledAtlas> ReadAtlases()
    {
        var result = new List<TiledAtlas>();
        if (!map.TryGetProperty("tilesets", out var tilesets)) return result;
        if (tilesets.GetArrayLength() > 256)
            throw new InvalidDataException("Tiled maps may reference at most 256 tilesets.");
        var descriptions = new JsonArray();
        source["tilesets"] = descriptions;
        foreach (var reference in tilesets.EnumerateArray())
        {
            uint first = reference.GetProperty("firstgid").GetUInt32();
            if (first is 0 or > 0x0FFFFFFF || result.Any(a => a.FirstGid == first))
                throw new InvalidDataException($"Invalid or duplicate tileset firstgid {first}.");
            string owner = mapPath;
            var tileset = reference;
            if (reference.TryGetProperty("source", out var external))
            {
                owner = ResourcePath(mapPath, external.GetString() ?? "");
                tileset = ReadDocument(owner, false);
            }
            string name = Text(tileset, "name", $"Tileset {first}");
            if (Text(tileset, "type", "tileset") != "tileset" || !tileset.TryGetProperty("image", out var image))
                throw new InvalidDataException($"Tileset '{name}' must use a single PNG sheet. Image collections are unsupported.");
            if (Integer(tileset, "tilewidth") != tileWidth || Integer(tileset, "tileheight") != tileHeight)
                throw new InvalidDataException($"Tileset '{name}' must match the map grid of {tileWidth} × {tileHeight} pixels.");
            if (tileset.TryGetProperty("tileoffset", out var offset) && (Number(offset, "x") != 0 || Number(offset, "y") != 0))
                throw new InvalidDataException($"Tileset '{name}' has a drawing offset. Use layer offsets instead.");
            string png = ResourcePath(owner, image.GetString() ?? "");
            if (!Path.GetExtension(png).Equals(".png", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Tileset '{name}' requires a PNG sheet.");
            CheckFileSize(png);
            int count = Integer(tileset, "tilecount", 0);
            int columns = Integer(tileset, "columns", 0);
            int margin = Integer(tileset, "margin", 0);
            int spacing = Integer(tileset, "spacing", 0);
            int imageWidth = Integer(tileset, "imagewidth", 0);
            int imageHeight = Integer(tileset, "imageheight", 0);
            if (count < 0 || columns < 0 || margin < 0 || spacing < 0 || imageWidth < 0 || imageHeight < 0)
                throw new InvalidDataException($"Invalid dimensions in tileset '{name}'.");
            uint? key = null;
            if (tileset.TryGetProperty("transparentcolor", out var color))
            {
                string rgb = color.GetString() ?? "";
                if (rgb.StartsWith('#')) rgb = rgb[1..];
                if (rgb.Length != 6 || !uint.TryParse(rgb, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint value))
                    throw new InvalidDataException($"Invalid transparent color in tileset '{name}'. Expected #RRGGBB.");
                key = value;
            }
            var atlas = new TiledAtlas(first, name, File.ReadAllBytes(png), tileWidth, tileHeight, columns,
                count, margin, spacing, key, ReadCollisions(tileset, name, count, first), imageWidth, imageHeight);
            result.Add(atlas);
            descriptions.Add(new JsonObject
            {
                ["name"] = name, ["firstGid"] = first, ["image"] = ImageEntry(atlas),
                ["margin"] = margin, ["spacing"] = spacing
            });
        }
        result.Sort((left, right) => left.FirstGid.CompareTo(right.FirstGid));
        return result;
    }

    private Dictionary<int, int> ReadCollisions(JsonElement tileset, string name, int count, uint firstGid)
    {
        var result = new Dictionary<int, int>();
        WarnProperties($"Tileset '{name}'", Properties(tileset));
        if (tileset.TryGetProperty("terrains", out _) || tileset.TryGetProperty("wangsets", out _))
            Warn($"Tileset '{name}' terrain and Wang rules were not imported.");
        if (tileset.TryGetProperty("tileproperties", out _))
            Warn($"Tileset '{name}' uses legacy tile properties. Resave in a recent Tiled version to import collision properties.");
        if (!tileset.TryGetProperty("tiles", out var tiles)) return result;
        var seen = new HashSet<int>();
        foreach (var tile in tiles.EnumerateArray())
        {
            int id = Integer(tile, "id");
            if (id < 0 || count > 0 && id >= count || !seen.Add(id))
                throw new InvalidDataException($"Invalid or duplicate local tile {id} in '{name}'.");
            if (tile.TryGetProperty("image", out _))
                throw new InvalidDataException($"Tileset '{name}' contains individual tile images.");
            if (tile.TryGetProperty("animation", out _))
                Warn($"Animated tiles in '{name}' use the static atlas image.");
            var properties = Properties(tile);
            bool hasCode = properties.Remove("collision", out var code);
            bool hasSolid = properties.Remove("solid", out var solid);
            if (hasCode && hasSolid)
                throw new InvalidDataException($"Tile {id} in '{name}' must use either collision or solid.");
            int collision = hasCode ? code.GetByte() : hasSolid && solid.GetBoolean() ? 0x3B : 0;
            if (tile.TryGetProperty("objectgroup", out var group))
            {
                var shapes = group.GetProperty("objects");
                if (!hasCode && !hasSolid && shapes.GetArrayLength() == 1 && IsFullTile(shapes[0]))
                {
                    collision = 0x3B;
                    Warn($"Full tile collision rectangles in '{name}' became solid blocks.");
                }
                else if (shapes.GetArrayLength() != 0)
                    Warn($"Collision shapes in '{name}' were skipped unless a single full tile rectangle supplied the collision. Use collision or solid to specify it explicitly.");
            }
            if (collision != 0) result.Add(id, collision);
            // Only placed tile objects inherit class and keyvalues. Painting a tile
            // in a grid never instantiates an entity.
            if (properties.Count != 0 || Text(tile, "class").Length != 0 || Text(tile, "type").Length != 0)
            {
                if (objects.Count != 0 && !objectTiles.TryAdd(firstGid + (uint)id, tile))
                    throw new InvalidDataException($"Overlapping tile definitions in '{name}'.");
                Warn($"Tile classes and custom properties in '{name}' apply to tile objects. Use collision or solid for the grid.");
            }
        }
        return result;
    }

    private bool IsFullTile(JsonElement shape) =>
        Number(shape, "x") == 0 && Number(shape, "y") == 0 && Number(shape, "rotation") == 0
        && Number(shape, "width") == tileWidth && Number(shape, "height") == tileHeight
        && !Flag(shape, "ellipse") && !Flag(shape, "capsule") && !Flag(shape, "point")
        && !shape.TryGetProperty("template", out _)
        && !shape.TryGetProperty("polygon", out _) && !shape.TryGetProperty("polyline", out _)
        && !shape.TryGetProperty("gid", out _) && !shape.TryGetProperty("text", out _);
}
