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
        var document = JsonSerializer.Deserialize<JsonElement>(stream);
        ValidateJsonFields(document);
        return document;
    }

    // JsonElement.GetProperty returns the last match. Check the original
    // members before a second array or object can hide a layer or resource.
    private static void ValidateJsonFields(JsonElement node)
    {
        if (node.ValueKind == JsonValueKind.Array)
        {
            foreach (var child in node.EnumerateArray())
                if (child.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                    ValidateJsonFields(child);
        }
        else if (node.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var field in node.EnumerateObject())
            {
                if (!names.Add(field.Name))
                    throw new InvalidDataException($"Duplicate Tiled field '{field.Name}'.");
                ValidateJsonFields(field.Value);
            }
        }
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

    // Tiled collection IDs may be sparse. Keep only authored records and
    // copy each original image directly into the portable project.
    private int imagesRemaining = 4096;

    private static string CollectionEntry(uint first, int id) => $"images/tiled-{first:D4}-{id:D4}.png";

    private byte[] ReadPng(string owner, JsonElement image, string name)
    {
        if (--imagesRemaining < 0)
            throw new InvalidDataException("A map can reference at most 4096 Tiled images.");
        string path = ResourcePath(owner, image.GetString() ?? "");
        if (!Path.GetExtension(path).Equals(".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Tileset '{name}' requires PNG images.");
        CheckFileSize(path);
        return File.ReadAllBytes(path);
    }

    private static uint? TransparentColor(JsonElement record, string name)
    {
        if (!record.TryGetProperty("transparentcolor", out var color)) return null;
        string rgb = color.GetString() ?? "";
        if (rgb.StartsWith('#')) rgb = rgb[1..];
        if (rgb.Length != 6 || !uint.TryParse(rgb, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint value))
            throw new InvalidDataException($"Invalid transparent color in tileset '{name}'. Expected #RRGGBB.");
        return value;
    }

    private TiledAtlas Collection(JsonElement set, string owner, string name, uint first, JsonArray descriptions)
    {
        if (!set.TryGetProperty("tiles", out var entries) || entries.GetArrayLength() == 0)
            throw new InvalidDataException($"Tileset '{name}' has no PNG images.");
        if (entries.GetArrayLength() > imagesRemaining)
            throw new InvalidDataException("A map can reference at most 4096 Tiled images.");
        var images = new Dictionary<int, TiledImage>();
        var entriesById = new JsonObject();
        var key = TransparentColor(set, name);
        foreach (var tile in entries.EnumerateArray())
        {
            int id = Integer(tile, "id");
            if (id < 0 || id > TiledGraphics.GidMask - first || images.ContainsKey(id))
                throw new InvalidDataException($"Invalid or duplicate local tile {id} in '{name}'.");
            if (!tile.TryGetProperty("image", out var image))
                throw new InvalidDataException($"Tile {id} in '{name}' is missing its PNG.");
            int Dimension(string axis)
            {
                int declared = Integer(tile, "image" + axis, 0);
                int extent = Integer(tile, axis, declared);
                if (declared < 0 || extent < 0 || declared != 0 && declared != extent ||
                    extent == 0 && tile.TryGetProperty(axis, out _))
                    throw new InvalidDataException($"Tile {id} in '{name}' must use a whole image.");
                // If imagewidth/imageheight are absent, compare the explicit
                // tile rectangle with the decoded PNG instead.
                return extent;
            }
            int w = Dimension("width"), h = Dimension("height");
            if (Integer(tile, "x", 0) != 0 || Integer(tile, "y", 0) != 0)
                throw new InvalidDataException($"Tile {id} in '{name}' must use a whole image.");
            images.Add(id, new(ReadPng(owner, image, name), w, h, TransparentColor(tile, name) ?? key));
            entriesById[id.ToString(CultureInfo.InvariantCulture)] = CollectionEntry(first, id);
        }
        descriptions.Add(new JsonObject { ["name"] = name, ["firstGid"] = first, ["images"] = entriesById });
        return new(first, name, [], tileWidth, tileHeight, Images: images);
    }

    private (List<TiledAtlas> Atlases, TiledGraphics Graphics) ReadAtlases()
    {
        var result = new List<TiledAtlas>();
        var declarations = new List<(JsonElement Set, TiledAtlas Atlas, Dictionary<int, int> Codes)>();
        if (!map.TryGetProperty("tilesets", out var tilesets))
            return (result, new TiledGraphics(tileWidth, tileHeight, result));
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
                string path = external.GetString() ?? "";
                if (reference.EnumerateObject().Any(p => p.Name is "image" or "tiles" or "tileoffset"
                    or "properties" or "tileproperties"))
                    throw new InvalidDataException($"External tileset '{path}' cannot also contain inline tileset data.");
                owner = ResourcePath(mapPath, path);
                tileset = ReadDocument(owner, false);
                if (tileset.TryGetProperty("source", out _))
                    throw new InvalidDataException($"External tileset '{path}' cannot specify another source.");
            }
            string name = Text(tileset, "name", $"Tileset {first}");
            if (Text(tileset, "type", "tileset") != "tileset")
                throw new InvalidDataException($"Invalid tileset '{name}'.");
            bool sheet = tileset.TryGetProperty("image", out var image);
            bool scale = Text(tileset, "tilerendersize", "tile") switch
            {
                "tile" => false,
                "grid" => true,
                _ => throw new InvalidDataException($"Invalid tilerendersize in tileset '{name}'.")
            };
            bool fit = Text(tileset, "fillmode", "stretch") switch
            {
                "stretch" => false,
                "preserve-aspect-fit" => true,
                _ => throw new InvalidDataException($"Invalid fillmode in tileset '{name}'.")
            };
            int w = Integer(tileset, "tilewidth"), h = Integer(tileset, "tileheight");
            if (w is < 1 or > 65_536 || h is < 1 or > 65_536)
                throw new InvalidDataException($"Invalid tile dimensions in tileset '{name}'.");
            if (tileset.TryGetProperty("tileoffset", out var offset) && (Number(offset, "x") != 0 || Number(offset, "y") != 0))
                throw new InvalidDataException($"Tileset '{name}' has a drawing offset. Use layer offsets instead.");
            int count = Integer(tileset, "tilecount", 0);
            int columns = Integer(tileset, "columns", 0);
            int margin = Integer(tileset, "margin", 0);
            int spacing = Integer(tileset, "spacing", 0);
            int imageWidth = Integer(tileset, "imagewidth", 0);
            int imageHeight = Integer(tileset, "imageheight", 0);
            if (count < 0 || columns < 0 || margin < 0 || spacing < 0 || imageWidth < 0 || imageHeight < 0)
                throw new InvalidDataException($"Invalid dimensions in tileset '{name}'.");
            TiledAtlas atlas;
            if (!sheet)
                atlas = Collection(tileset, owner, name, first, descriptions);
            else
            {
                atlas = new TiledAtlas(first, name, ReadPng(owner, image, name), w, h, columns, count, margin,
                    spacing, TransparentColor(tileset, name), ImageWidth: imageWidth, ImageHeight: imageHeight);
                descriptions.Add(new JsonObject
                {
                    ["name"] = name, ["firstGid"] = first, ["image"] = ImageEntry(atlas),
                    ["margin"] = margin, ["spacing"] = spacing
                });
            }
            var collisions = new Dictionary<int, int>();
            atlas = atlas with { Collisions = collisions, ScaleToGrid = scale, PreserveAspectFit = fit };
            result.Add(atlas);
            declarations.Add((tileset, atlas, collisions));
        }
        result.Sort((left, right) => left.FirstGid.CompareTo(right.FirstGid));

        // Resolve IDs and full-tile rectangles against the decoded dimensions.
        // The sheet's tilecount and a collection image's dimensions can be omitted.
        var graphics = new TiledGraphics(tileWidth, tileHeight, result);
        foreach (var (tileset, atlas, codes) in declarations)
            ReadTileDefinitions(tileset, atlas, codes, graphics);
        return (result, graphics);
    }

    private void ReadTileDefinitions(JsonElement tileset, TiledAtlas atlas, Dictionary<int, int> result, TiledGraphics graphics)
    {
        string name = atlas.Name;
        uint firstGid = atlas.FirstGid;
        WarnProperties($"Tileset '{name}'", Properties(tileset));
        if (tileset.TryGetProperty("terrains", out _) || tileset.TryGetProperty("wangsets", out _))
            Warn($"Tileset '{name}' terrain and Wang rules were not imported.");
        if (tileset.TryGetProperty("tileproperties", out _))
            Warn($"Tileset '{name}' uses legacy tile properties. Resave in a recent Tiled version to import collision properties.");
        if (!tileset.TryGetProperty("tiles", out var tiles)) return;
        var seen = new HashSet<int>();
        foreach (var tile in tiles.EnumerateArray())
        {
            int id = Integer(tile, "id");
            if (id < 0 || !graphics.HasTile(firstGid, id) || !seen.Add(id))
                throw new InvalidDataException($"Invalid or duplicate local tile {id} in '{name}'.");
            if (atlas.Images == null && tile.TryGetProperty("image", out _))
                throw new InvalidDataException($"Tileset '{name}' contains individual tile images.");
            if (tile.TryGetProperty("animation", out var animation))
                ReadAnimation(firstGid, id, animation);
            var properties = Properties(tile);
            bool hasCode = properties.Remove("collision", out var code);
            bool hasSolid = properties.Remove("solid", out var solid);
            if (hasCode && hasSolid)
                throw new InvalidDataException($"Tile {id} in '{name}' must use either collision or solid.");
            int collision = hasCode ? code.GetByte() : hasSolid && solid.GetBoolean() ? 0x3B : 0;
            if (tile.TryGetProperty("objectgroup", out var group))
            {
                var shapes = group.GetProperty("objects");
                if (!hasCode && !hasSolid && shapes.GetArrayLength() == 1 && IsFullTile(shapes[0], atlas, id, graphics))
                {
                    collision = 0x3B;
                    Warn($"Full tile collision rectangles in '{name}' became solid blocks.");
                }
                else if (shapes.GetArrayLength() != 0)
                    Warn($"Collision shapes in '{name}' were skipped unless a single full tile rectangle supplied the collision. Use collision or solid to specify it explicitly.");
            }
            if (collision != 0) result.Add(id, collision);
            // Only placed tile objects inherit class and keyvalues. Painting a tile
            // in a grid never instantiates the tile object class.
            if (properties.Count != 0 || Text(tile, "class").Length != 0 || Text(tile, "type").Length != 0)
            {
                if (objects.Count != 0 && !objectTiles.TryAdd(firstGid + (uint)id, tile))
                    throw new InvalidDataException($"Overlapping tile definitions in '{name}'.");
                Warn($"Tile classes and custom properties in '{name}' apply to tile objects. Use collision or solid for the grid.");
            }
        }
    }

    private bool IsFullTile(JsonElement shape, TiledAtlas atlas, int id, TiledGraphics graphics)
    {
        if (Number(shape, "x") != 0 || Number(shape, "rotation") != 0 ||
            Flag(shape, "ellipse") || Flag(shape, "capsule") || Flag(shape, "point") ||
            shape.TryGetProperty("template", out _) || shape.TryGetProperty("polygon", out _) ||
            shape.TryGetProperty("polyline", out _) || shape.TryGetProperty("gid", out _) ||
            shape.TryGetProperty("text", out _))
            return false;

        var size = graphics.TileSize(atlas.FirstGid + (uint)id);
        double y = Number(shape, "y"), width = Number(shape, "width"), height = Number(shape, "height");
        if (!atlas.ScaleToGrid)
        {
            // A native image with the cell's dimensions reversed can only fit
            // after a diagonal flip. Its rectangle is in source coordinates.
            if (tileWidth != tileHeight && size.Width == tileHeight && size.Height == tileWidth)
                return y == 0 && width == size.Width && height == size.Height;
            return y == size.Height - tileHeight && width == tileWidth && height == tileHeight;
        }
        return y == 0 && width == size.Width && height == size.Height &&
            (!atlas.PreserveAspectFit || (long)size.Width * tileHeight == (long)size.Height * tileWidth);
    }
}
