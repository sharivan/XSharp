using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace XSharp.LevelEditing;

/// <summary>Editable source document. Runtime packages are build products; media/resources remain external files.</summary>
public sealed class LevelProject
{
    public const string Extension = ".xproject";
    internal const int MaxEntities = 1788;
    // Custom document commands can update connections without replacing their owners.
    internal long EntityIndexRevision { get; set; }
    // Keep the on-disk version paired with the bytes that were deserialized.
    // Resolving editor classes and opening assets can take place much later.
    [JsonIgnore] internal (string Path, byte[] Version)? SourceManifest { get; set; }
    public string Format { get; set; } = "xsharp.level-project";
    public int Version { get; set; } = 1;
    public string Name { get; set; } = "Untitled";
    public int Width { get; set; } = 64;
    public int Height { get; set; } = 32;
    public JsonObject Metadata { get; set; } = new() { ["version"] = 1, ["game"] = "X1", ["stageId"] = 8 };
    public List<ProjectAsset> Assets { get; set; } = [];
    public List<TileLayer> Layers { get; set; } = [];
    public List<ProjectEntity> Entities { get; set; } = [];
    /// <summary>Public editor classnames and their runtime adapters, independent of CLR type names.</summary>
    public List<EntityClassDefinition> EntityClasses { get; set; } = [];
    public List<TerrainSet> Terrains { get; set; } = [];
    public List<TileComposition> Compositions { get; set; } = [];
    public JsonArray Checkpoints { get; set; } = [];
    public static JsonSerializerOptions JsonOptions
    {
        get;
    } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };
    public static T Clone<T>(T value)
    {
        return JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, JsonOptions), JsonOptions)!;
    }

    private static void Need(bool condition, string message)
    {
        if (!condition)
            throw new InvalidDataException(message);
    }

    public void Validate()
    {
        Need(Format == "xsharp.level-project" && Version == 1, "Unsupported level project format.");
        Need(!string.IsNullOrWhiteSpace(Name), "A project name is required.");
        Need(Width is > 0 and <= 4096 && Height is > 0 and <= 4096 && (long) Width * Height <= 1048576, "Invalid or oversized map dimensions.");
        Need(Assets != null && Layers != null && Entities != null && Terrains != null && Metadata != null && Checkpoints != null, "Incomplete level project.");
        Need(Layers!.Count > 0 && Layers.Any(l => l.Name == "ForegroundLayout"), "A foreground layout is required.");
        Need(Layers.Select(l => l.Name).Distinct().Count() == Layers.Count, "Duplicate layer name.");
        foreach (var layer in Layers)
        {
            Need(!string.IsNullOrWhiteSpace(layer.Name) && !string.IsNullOrWhiteSpace(layer.Tilemap), "Invalid layer identity.");
            Need(layer.ParentLayout is "ForegroundLayout" or "BackgroundLayout" &&
                Layers.Any(l => l.Name == layer.ParentLayout), "A tile layer must belong to an existing foreground/background layout.");
            Need(layer.Name is not ("ForegroundLayout" or "BackgroundLayout") || layer.Name == layer.ParentLayout, "Base layouts must own their native priority planes.");
            Need(float.IsFinite(layer.Opacity) && layer.Opacity is >= 0 and <= 1, "Invalid layer opacity.");
            int lw = layer.Width == 0 ? Width : layer.Width, lh = layer.Height == 0 ? Height : layer.Height;
            Need(lw is > 0 and <= 4096 && lh is > 0 and <= 4096 && (long) lw * lh <= 1048576, "Invalid layer dimensions.");
            Need(layer.Cells != null && layer.Cells.Length == lw * lh && layer.Cells.All(v => v >= -1), "Invalid layer cells.");
            Need(layer.TerrainCells.Keys.All(i => i >= 0 && i < layer.Cells!.Length), "Terrain cell is outside the layer.");
        }
        var entries = Assets!.Select(a => a.Entry).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Need(entries.Count == Assets.Count, "Duplicate asset entry.");
        foreach (var asset in Assets)
        {
            Need(IsEntryName(asset.Entry) && !string.IsNullOrWhiteSpace(asset.File), "Invalid external asset reference.");
            for (int i = asset.Entry.IndexOf('/'); i >= 0; i = asset.Entry.IndexOf('/', i + 1))
                Need(!entries.Contains(asset.Entry[..i]), "An asset entry cannot also be a directory.");
        }
        ValidateEntities(Entities!, EntityClasses);
        Need(Terrains!.Select(t => t.Id).Distinct().Count() == Terrains.Count, "Duplicate terrain IDs.");
        Need(Compositions != null && Compositions.Select(c => c.Id).Distinct().Count() == Compositions.Count, "Duplicate composition IDs.");
        foreach (var composition in Compositions!)
            Need(composition.Id != Guid.Empty && !string.IsNullOrWhiteSpace(composition.Name) && !string.IsNullOrWhiteSpace(composition.Tilemap) &&
                composition.Size is 2 or 16 && composition.Cells.Length == composition.Size * composition.Size && composition.Cells.All(v => v >= -1), "Invalid block or scene composition.");
        foreach (var terrain in Terrains)
            Need(terrain.Id != Guid.Empty && !string.IsNullOrWhiteSpace(terrain.Name) && terrain.Tiles.All(p => p.Key is >= 0 and <= 15 && p.Value >= 0), "Invalid four-edge terrain set.");
    }

    // Validate proposed placements before publishing an edit without scanning every tile.
    internal static void ValidateEntities(IReadOnlyList<ProjectEntity> entities, IReadOnlyList<EntityClassDefinition> entityClasses)
    {
        Need(entities!.Count <= MaxEntities && entities.Select(e => e.Id).Distinct().Count() == entities.Count, "Duplicate entity IDs or too many entities.");
        Need(entityClasses != null && entityClasses.Select(c => c.Name).Distinct(StringComparer.Ordinal).Count() == entityClasses.Count, "Duplicate entity class definitions.");
        foreach (var definition in entityClasses!)
        {
            Need(!string.IsNullOrWhiteSpace(definition.Name) && definition.Name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.')
                && !string.IsNullOrWhiteSpace(definition.RuntimeClass) && definition.Defaults != null, "Invalid entity class definition.");
            Need(definition.KeyValues != null && definition.KeyValues.Select(k => k.Name).Distinct().Count() == definition.KeyValues.Count, "Duplicate entity keyvalues.");
            int used = 0;
            foreach (var key in definition.KeyValues)
            {
                Need(!string.IsNullOrWhiteSpace(key.Name) && key.Mask is > 0 and <= 255 && key.Shift is >= 0 and <= 7 && (used & key.Mask) == 0
                    && key.Type is "bool" or "choice" or "integer", "Invalid native keyvalue binding.");
                used |= key.Mask;
                Need(key.Choices != null && (key.Type != "choice" || key.Choices.Count != 0), "A choice keyvalue must declare its choices.");
                foreach (var choice in key.Choices)
                {
                    long bits = key.Nonzero ? choice.Value == 0 ? 0 : key.Mask & -key.Mask : (long) choice.Value << key.Shift;
                    Need(!string.IsNullOrWhiteSpace(choice.Key) && choice.Value >= 0 && (!key.Nonzero || choice.Value <= 1) && (bits & ~key.Mask) == 0, "Invalid entity keyvalue choice.");
                }
            }
        }
        foreach (var entity in entities)
        {
            Need(entity.Id != Guid.Empty && !string.IsNullOrWhiteSpace(entity.ClassName) && entity.Properties != null && entity.RuntimeProperties != null, "Invalid entity.");
            Need(double.IsFinite(entity.X) && double.IsFinite(entity.Y) && System.Math.Abs(entity.X) <= 65536 && System.Math.Abs(entity.Y) <= 65536, "Entity position is outside engine bounds.");
            Need(entity.Outputs != null, "Missing entity outputs.");
            foreach (var output in entity.Outputs)
                Need(output != null && output.Id != Guid.Empty && double.IsFinite(output.Delay) && output.Delay is >= 0 and <= 86400 &&
                    (output.MaxFireCount is null or -1 or > 0) && (output.Parameter?.Length ?? 0) <= 16384, "Invalid entity output.");
        }
        var outputIds = entities.SelectMany(e => e.Outputs).Select(o => o.Id).ToArray();
        Need(outputIds.Length <= 4096 && outputIds.Distinct().Count() == outputIds.Length, "Duplicate output IDs or too many outputs.");
    }

    // Save As stages a detached reference list. Layers and authored objects remain read-only.
    internal LevelProject WithAssets(List<ProjectAsset> assets)
    {
        var copy = (LevelProject)MemberwiseClone();
        copy.Assets = assets;
        return copy;
    }

    internal static bool IsEntryName(string path)
    {
        // Runtime archives are also editable on Windows. Reject names which alias a
        // different path or a device when extracted, even if built on another OS.
        static bool ValidPart(string part)
        {
            if (part.Length == 0 || part[^1] is '.' or ' ' ||
                part.Any(c => c < ' ' || c is '\\' or ':' or '"' or '<' or '>' or '|' or '?' or '*')) return false;
            int dot = part.IndexOf('.');
            string name = (dot < 0 ? part : part[..dot]).TrimEnd(' ').ToUpperInvariant();
            return name is not ("CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$") &&
                !(name.Length == 4 && (name[..3] is "COM" or "LPT") && "123456789\u00B9\u00B2\u00B3".Contains(name[3]));
        }
        return !string.IsNullOrWhiteSpace(path) && !Path.IsPathRooted(path) && path.Split('/').All(ValidPart);
    }
}

public sealed class ProjectAsset
{
    public string Entry { get; set; } = ""; public string File { get; set; } = "";
}
public sealed class EntityClassDefinition
{
    public string Name { get; set; } = "";
    public string RuntimeClass { get; set; } = "";
    public JsonObject Defaults { get; set; } = [];
    public List<EntityKeyValueDefinition> KeyValues { get; set; } = [];
}
public sealed class EntityKeyValueDefinition
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Type { get; set; } = "choice";
    public int Mask
    {
        get; set;
    }
    public int Shift
    {
        get; set;
    }
    public Dictionary<string, int> Choices { get; set; } = [];
    public bool Nonzero
    {
        get; set;
    }
}
public sealed class TileLayer
{
    public string Name { get; set; } = "ForegroundLayout";
    /// <summary>Additional grids are decorative; collision remains owned by the foreground layout.</summary>
    private string? parentLayout;
    public string ParentLayout { get => parentLayout ?? (Name == "BackgroundLayout" ? "BackgroundLayout" : "ForegroundLayout"); set => parentLayout = value; }
    /// <summary>Additional grids render below actors (0) or above actors (1), in list order.</summary>
    public bool AboveActors { get; set; }
    public bool DownLayerVisible { get; set; } = true;
    public bool UpLayerVisible { get; set; } = true;
    public int Width
    {
        get; set;
    }
    public int Height
    {
        get; set;
    }
    public string Tilemap { get; set; } = "ForegroundTilemap";
    public bool Visible { get; set; } = true;
    public bool Locked
    {
        get; set;
    }
    public float Opacity { get; set; } = 1;
    public int[] Cells { get; set; } = [];
    public Dictionary<int, Guid> TerrainCells { get; set; } = [];

    internal TileLayer DetachedCopy()
    {
        var copy = (TileLayer)MemberwiseClone();
        copy.Cells = (int[])Cells.Clone();
        copy.TerrainCells = new(TerrainCells);
        return copy;
    }
}
public sealed class TerrainSet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "Terrain";
    public string Tilemap { get; set; } = "ForegroundTilemap";
    /// <summary>North=1, east=2, south=4, west=8. All sixteen patterns can be defined independently.</summary>
    public Dictionary<int, int> Tiles { get; set; } = [];
}
public sealed class ProjectEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ClassName { get; set; } = "point_console";
    public double X
    {
        get; set;
    }
    public double Y
    {
        get; set;
    }
    public JsonObject Properties { get; set; } = [];
    /// <summary>Opaque adapter data retained from imports; never presented as authoring keyvalues.</summary>
    public JsonObject RuntimeProperties { get; set; } = [];
    public List<EntityOutput> Outputs { get; set; } = [];
    /// <summary>Move the marker and its world-space volumes as one edit. Local Bounds stay relative.</summary>
    public void MoveTo(double x, double y)
    {
        foreach (var pair in Properties)
        {
            if (pair.Value is not JsonObject box ||
                !(pair.Key.Equals("Hitbox", StringComparison.OrdinalIgnoreCase) ||
                  pair.Key is "boundingBox" or "boudingBox")) continue;
            var origin = box["origin"];
            box["origin"] = ProjectTemplate.Position(
                LevelSettingsEditor.Number(origin?["x"]) + x - X,
                LevelSettingsEditor.Number(origin?["y"]) + y - Y);
        }
        X = x;
        Y = y;
    }

    [JsonIgnore] public string TargetName => Properties["targetname"]?.GetValue<string>() ?? "";
}
public sealed class EntityOutput
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Output { get; set; } = "";
    public string Target { get; set; } = "";
    public string Input { get; set; } = "";
    public string? Parameter { get; set; } = "";
    public double Delay
    {
        get; set;
    }
    public bool Once
    {
        get; set;
    }
    /// <summary>Null preserves the old Once property; -1 is unlimited, positive values are finite.</summary>
    public int? MaxFireCount
    {
        get; set;
    }
    public bool OverrideParameter
    {
        get; set;
    }
    [JsonIgnore] public int FireLimit => MaxFireCount ?? (Once ? 1 : -1);
}
