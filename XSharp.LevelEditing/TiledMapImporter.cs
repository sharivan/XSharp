using System.Text.Json;
using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed record TiledMapImportResult(LevelProject Project, IReadOnlyList<string> Warnings);

/// <summary>Imports an orthogonal TMJ, JSON or TMX document into a new, self-contained editable project.</summary>
public sealed partial class TiledMapImporter
{
    internal const int MaxSourceBytes = 32 * 1024 * 1024;
    internal const int MaxSourceCells = 4 * 1024 * 1024;
    // BackgroundLayout and CameraPreview otherwise apply half-speed parallax.
    internal const int WorldAlignedScroll = 0x02;
    private const string Foreground = "ForegroundLayout";
    private const string Background = "BackgroundLayout";

    private readonly string mapPath;
    private readonly JsonElement map;
    private readonly int tileWidth, tileHeight;
    private readonly List<string> warnings = [];
    private readonly List<Grid> grids = [];
    private readonly List<(JsonElement Source, LayerState State)> objects = [];
    private readonly JsonObject source = [];
    private long remainingBytes = 128 * 1024 * 1024;
    private int remainingCells = MaxSourceCells;
    private int layerCount;

    private TiledMapImporter(string path)
    {
        mapPath = path;
        map = ReadDocument(path, true);
        if (Text(map, "type", "map") != "map" || Text(map, "orientation") != "orthogonal")
            throw new InvalidDataException("Choose an orthogonal Tiled map.");
        tileWidth = Integer(map, "tilewidth");
        tileHeight = Integer(map, "tileheight");
        if (tileWidth is < 1 or > 4096 || tileHeight is < 1 or > 4096)
            throw new InvalidDataException("Tiled tile width and height must be between 1 and 4096 pixels.");
    }

    public static void ValidateDestination(string projectPath)
    {
        string path = Path.GetFullPath(projectPath);
        if (!Path.GetExtension(path).Equals(LevelProject.Extension, StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(path)))
            throw new InvalidDataException("Choose a new .xproject file for the imported map.");
        if (Path.Exists(path) || Path.Exists(Path.ChangeExtension(path, ".assets")))
            throw new IOException("The project or its asset folder already exists. Choose a new project name.");
    }

    public static TiledMapImportResult Import(string mapPath, string projectPath, string game = "X1")
    {
        ValidateDestination(projectPath);
        if (game is not ("X1" or "X2" or "X3"))
            throw new InvalidDataException("Choose X1, X2 or X3 for the imported level.");
        try
        {
            return new TiledMapImporter(Path.GetFullPath(mapPath)).Create(Path.GetFullPath(projectPath), game);
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or KeyNotFoundException
            or FormatException or OverflowException or EndOfStreamException)
        {
            throw new InvalidDataException($"Invalid Tiled map '{Path.GetFileName(mapPath)}'. {error.Message}", error);
        }
    }

    private TiledMapImportResult Create(string projectPath, string game)
    {
        ReadLayers(map.GetProperty("layers"), new LayerState());
        var atlases = ReadAtlases();
        var (x, y, width, height) = Bounds(atlases);
        var project = new LevelProject { Name = Path.GetFileNameWithoutExtension(mapPath), Width = width, Height = height };
        source["tileWidth"] = tileWidth;
        source["tileHeight"] = tileHeight;
        source["originX"] = x;
        source["originY"] = y;
        project.Metadata["tiled"] = source;
        project.Metadata["game"] = game;
        project.Metadata["nativeControllers"] = false;
        project.Metadata["spawn"] = ProjectTemplate.Position(System.Math.Min(64, width * 16 - 8), System.Math.Min(112, height * 16 - 8));
        project.Metadata["camera"] = ProjectTemplate.Position(0, 0);
        project.Checkpoints.Add(new JsonObject
        {
            ["id"] = 0,
            ["spawn"] = project.Metadata["spawn"]!.DeepClone(),
            ["camera"] = ProjectTemplate.Position(0, 0),
            ["boundingBox"] = new JsonObject
            {
                ["origin"] = ProjectTemplate.Position(0, 0), ["mins"] = ProjectTemplate.Position(0, 0),
                ["maxs"] = ProjectTemplate.Position(width * 16, height * 16)
            }
        });
        ReadSettings(project);
        var graphics = new TiledGraphics(tileWidth, tileHeight, atlases);
        ValidateAnimations(graphics);
        WriteLayers(project, graphics, x, y);
        var objectWarnings = new List<string>();
        var objectReader = new TiledObjects(project, objectWarnings, objectTiles);
        foreach (var (layer, state) in objects)
            objectReader.Import(layer, state.X - x, state.Y - y, state.Visible);
        objectReader.Finish();
        // A spawn can replace checkpoint zero. Apply the Tiled default to every final checkpoint.
        foreach (var checkpoint in project.Checkpoints)
            checkpoint!["scroll"] = WorldAlignedScroll;

        var sheet = graphics.Build("Tiled");
        if (graphics.HasPartialAlpha)
            Warn("Tiles with partial opacity were converted using an alpha threshold of 128.");
        if (graphics.HasFlippedCollision)
            Warn("Flipped graphics retain the original collision code. Check directional collisions in the editor.");
        foreach (var layer in project.Layers)
            layer.Tilemap = sheet.Tilemap;
        AddAnimations(project, sheet.Tilemap);
        var assets = new Dictionary<string, byte[]>(sheet.Assets, StringComparer.Ordinal);
        var definitions = TileDefinitions.FromTilemap(assets, sheet.Tilemap);
        var collisionIds = definitions.Categories.Where(c => c.Name != "Decoration").SelectMany(c => c.Tiles).ToHashSet();
        foreach (var layer in project.Layers)
        {
            bool collision = layer.Cells.Any(collisionIds.Contains);
            if (layer.Name == Foreground && !collision)
                Warn("The foreground has no collision. Set tile collisions before playtesting.");
            if (layer.Name != Foreground && collision)
                Warn($"Layer '{layer.Name}' contains collision tiles. Only the foreground layout controls gameplay collision.");
            if (layer.Name == Foreground && collision && (!layer.Visible || layer.Opacity == 0))
                Warn("The foreground contains invisible collision tiles. Check visibility before playtesting.");
        }
        foreach (var atlas in atlases)
        {
            if (atlas.Images is { } images)
            {
                foreach (var (id, image) in images)
                    assets.Add(CollectionEntry(atlas.FirstGid, id), image.Png);
            }
            else
                assets.Add(ImageEntry(atlas), atlas.Png);
        }
        if (atlases.Count == 1 && atlases[0].Images == null)
            definitions.SourceImage = ImageEntry(atlases[0]);
        assets.Add("authoring/tiles/Tiled" + TileDefinitions.Extension, definitions.Bytes());

        // Validate the actual runtime package, including object adapters and atlas limits,
        // before publishing either the source file or any of its portable assets.
        ProjectCompiler.Compile(project, assets);
        ProjectStorage.CreateProject(project, projectPath, assets);
        return new(project, warnings.Concat(objectWarnings).Distinct(StringComparer.Ordinal).ToArray());
    }

    private void ReadSettings(LevelProject project)
    {
        var properties = Properties(map);
        if (properties.Remove("name", out var name))
            project.Name = name.GetString() ?? "";
        if (properties.Remove("stageId", out var stage))
            project.Metadata["stageId"] = (int)stage.GetUInt16();
        if (properties.Remove("game", out var game) && game.GetString() != project.Metadata["game"]!.GetValue<string>())
            Warn("The selected game overrides the Tiled game property.");
        WarnProperties("Map", properties);
        if (map.TryGetProperty("backgroundcolor", out var color))
        {
            source["backgroundColor"] = color.GetString();
            Warn("The Tiled background color is recorded in metadata only.");
        }
        if (Text(map, "class") is { Length: > 0 } mapClass)
            source["class"] = mapClass;
    }

    private static Dictionary<string, JsonElement> Properties(JsonElement owner)
    {
        var result = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        if (owner.TryGetProperty("properties", out var properties))
            foreach (var property in properties.EnumerateArray())
            {
                string name = Text(property, "name");
                if (string.IsNullOrWhiteSpace(name) || !result.TryAdd(name, property.GetProperty("value")))
                    throw new InvalidDataException($"Missing or duplicate Tiled property name '{name}'.");
            }
        return result;
    }

    private void Warn(string message)
    {
        if (warnings.Count < 100)
        {
            if (message.Length > 512) message = message[..509] + "...";
            if (!warnings.Contains(message)) warnings.Add(message);
        }
        else if (warnings.Count == 100)
            warnings.Add("Further Tiled import warnings omitted. Check the source map for additional unsupported features.");
    }

    private void WarnProperties(string context, Dictionary<string, JsonElement> properties)
    {
        if (properties.Count != 0)
            Warn($"{context} properties were not imported: {string.Join(", ", properties.Keys)}.");
    }

    private static string Text(JsonElement item, string name, string fallback = "") =>
        item.TryGetProperty(name, out var value) ? value.GetString() ?? throw new InvalidDataException($"Expected text for '{name}'.") : fallback;
    private static int Integer(JsonElement item, string name, int? fallback = null) =>
        item.TryGetProperty(name, out var value) ? value.GetInt32() : fallback ?? throw new InvalidDataException($"Missing Tiled field '{name}'.");
    private static bool Flag(JsonElement item, string name, bool fallback = false) =>
        item.TryGetProperty(name, out var value) ? value.GetBoolean() : fallback;
    private static double Number(JsonElement item, string name, double fallback = 0)
    {
        double number = item.TryGetProperty(name, out var value) ? value.GetDouble() : fallback;
        return double.IsFinite(number) ? number : throw new InvalidDataException($"Invalid Tiled number '{name}'.");
    }
}
