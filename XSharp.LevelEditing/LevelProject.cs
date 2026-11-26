using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace XSharp.LevelEditing;

/// <summary>Editable source document. Runtime packages are build products; media/resources remain external files.</summary>
public sealed class LevelProject
{
    public const string Extension = ".xproject";
    public string Format { get; set; } = "xsharp.level-project";
    public int Version { get; set; } = 1;
    public string Name { get; set; } = "Untitled";
    public int Width { get; set; } = 64;
    public int Height { get; set; } = 32;
    public JsonObject Metadata { get; set; } = new() { ["version"] = 1, ["game"] = "X1", ["stageId"] = 8 };
    public List<ProjectAsset> Assets { get; set; } = [];
    public List<TileLayer> Layers { get; set; } = [];
    public List<ProjectEntity> Entities { get; set; } = [];
    public List<TerrainSet> Terrains { get; set; } = [];
    public JsonArray Checkpoints { get; set; } = [];
    public static JsonSerializerOptions JsonOptions { get; } = new()
    { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    public static T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, JsonOptions), JsonOptions)!;

    public void Validate()
    {
        void Need(bool condition, string message) { if (!condition) throw new InvalidDataException(message); }
        Need(Format == "xsharp.level-project" && Version == 1, "Unsupported level project format.");
        Need(!string.IsNullOrWhiteSpace(Name), "A project name is required.");
        Need(Width is > 0 and <= 4096 && Height is > 0 and <= 4096 && (long)Width * Height <= 1048576, "Invalid or oversized map dimensions.");
        Need(Assets != null && Layers != null && Entities != null && Terrains != null && Metadata != null && Checkpoints != null, "Incomplete level project.");
        Need(Layers!.Count is > 0 and <= 2 && Layers.Any(l => l.Name == "ForegroundLayout"), "A foreground layer is required; the engine supports foreground/background layouts.");
        Need(Layers.Select(l => l.Name).Distinct().Count() == Layers.Count, "Duplicate layer name.");
        foreach (var layer in Layers)
        {
            Need(layer.Name is "ForegroundLayout" or "BackgroundLayout" && !string.IsNullOrWhiteSpace(layer.Tilemap), "Invalid layer identity.");
            int lw = layer.Width == 0 ? Width : layer.Width, lh = layer.Height == 0 ? Height : layer.Height;
            Need(lw is > 0 and <= 4096 && lh is > 0 and <= 4096 && (long)lw * lh <= 1048576, "Invalid layer dimensions.");
            Need(layer.Cells != null && layer.Cells.Length == lw * lh && layer.Cells.All(v => v >= -1), "Invalid layer cells.");
            Need(layer.TerrainCells.Keys.All(i => i >= 0 && i < layer.Cells!.Length), "Terrain cell is outside the layer.");
        }
        Need(Assets!.Select(a => a.Entry).Distinct(StringComparer.OrdinalIgnoreCase).Count() == Assets.Count, "Duplicate asset entry.");
        foreach (var asset in Assets)
            Need(IsEntryName(asset.Entry) && !string.IsNullOrWhiteSpace(asset.File), "Invalid external asset reference.");
        Need(Entities!.Count <= 1788 && Entities.Select(e => e.Id).Distinct().Count() == Entities.Count, "Duplicate entity IDs or too many entities.");
        foreach (var entity in Entities)
        {
            Need(entity.Id != Guid.Empty && !string.IsNullOrWhiteSpace(entity.ClassName) && entity.Properties != null, "Invalid entity.");
            Need(double.IsFinite(entity.X) && double.IsFinite(entity.Y) && System.Math.Abs(entity.X) <= 65536 && System.Math.Abs(entity.Y) <= 65536, "Entity position is outside engine bounds.");
            foreach (var output in entity.Outputs)
                Need(output.Id != Guid.Empty && !string.IsNullOrWhiteSpace(output.Output) && !string.IsNullOrWhiteSpace(output.Target) && !string.IsNullOrWhiteSpace(output.Input)
                    && double.IsFinite(output.Delay) && output.Delay is >= 0 and <= 86400, "Invalid entity output.");
        }
        Need(Terrains!.Select(t => t.Id).Distinct().Count() == Terrains.Count, "Duplicate terrain IDs.");
        foreach (var terrain in Terrains)
            Need(terrain.Id != Guid.Empty && !string.IsNullOrWhiteSpace(terrain.Name) && terrain.Tiles.All(p => p.Key is >= 0 and <= 15 && p.Value >= 0), "Invalid four-edge terrain set.");
    }
    internal static bool IsEntryName(string path) => !string.IsNullOrWhiteSpace(path) && !Path.IsPathRooted(path)
        && !path.Contains('\\') && !path.Contains(':') && path.Split('/').All(p => p.Length != 0 && p is not "." and not "..");
}

public sealed class ProjectAsset { public string Entry { get; set; } = ""; public string File { get; set; } = ""; }
public sealed class TileLayer
{
    public string Name { get; set; } = "ForegroundLayout";
    public int Width { get; set; }
    public int Height { get; set; }
    public string Tilemap { get; set; } = "ForegroundTilemap";
    public bool Visible { get; set; } = true;
    public bool Locked { get; set; }
    public float Opacity { get; set; } = 1;
    public int[] Cells { get; set; } = [];
    public Dictionary<int, Guid> TerrainCells { get; set; } = [];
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
    public double X { get; set; }
    public double Y { get; set; }
    public JsonObject Properties { get; set; } = [];
    public List<EntityOutput> Outputs { get; set; } = [];
    [JsonIgnore] public string TargetName => Properties["targetname"]?.GetValue<string>() ?? "";
}
public sealed class EntityOutput
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Output { get; set; } = "";
    public string Target { get; set; } = "";
    public string Input { get; set; } = "";
    public string Parameter { get; set; } = "";
    public double Delay { get; set; }
    public bool Once { get; set; }
}
