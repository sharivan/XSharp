using System.Text;
using System.Text.Json;
using XSharp.Engine.Collision;

namespace XSharp.LevelEditing;

/// <summary>Reusable editor tile definitions. Graphics stay in referenced native JSON resources.</summary>
public sealed class TileDefinitions
{
    public const string Extension = ".xtileset.json";
    public string Format { get; set; } = "xsharp.tile-definitions";
    public int Version { get; set; } = 1;
    public string Name { get; set; } = "Tiles";
    public string Tilemap { get; set; } = "ForegroundTilemap";
    public List<ProjectAsset> Resources { get; set; } = [];
    public List<string> Notices { get; set; } = [];
    public string? SourceImage
    {
        get; set;
    }
    public List<TileCategory> Categories { get; set; } = [];
    public Dictionary<int, string> Names { get; set; } = [];
    public void Validate(int? mapCount = null)
    {
        if (Format != "xsharp.tile-definitions" || Version != 1 || string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Tilemap)
            || Categories == null || Names == null || Resources == null || Notices == null || Categories.Count > 1024 || Names.Count > 1024)
            throw new InvalidDataException("Invalid tile-definition document.");
        if (Categories.Any(c => c == null || string.IsNullOrWhiteSpace(c.Name) || c.Tiles == null || c.Tiles.Any(id => id < 0 || id >= (mapCount ?? 1024)))
            || Categories.Select(c => c.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Categories.Count
            || Names.Any(n => n.Key < 0 || n.Key >= (mapCount ?? 1024) || string.IsNullOrWhiteSpace(n.Value))
            || Resources.Any(a => a == null || !LevelProject.IsEntryName(a.Entry) || !a.Entry.StartsWith("palettes/") && !a.Entry.StartsWith("tilesets/") && !a.Entry.StartsWith("tilemaps/") && !a.Entry.StartsWith("licenses/") && !a.Entry.StartsWith("images/") || string.IsNullOrWhiteSpace(a.File))
            || Notices.Any(n => !LevelProject.IsEntryName(n) || !n.StartsWith("licenses/"))
            || SourceImage != null && (!LevelProject.IsEntryName(SourceImage) || !SourceImage.StartsWith("images/"))
            || Resources.Select(a => a.Entry).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Resources.Count)
            throw new InvalidDataException("Invalid category, tile ID or resource reference in tile definitions.");
    }
    public static TileDefinitions Read(byte[] data)
    {
        var document = JsonSerializer.Deserialize<TileDefinitions>(Encoding.UTF8.GetString(data).TrimStart('\uFEFF'), LevelProject.JsonOptions)
            ?? throw new InvalidDataException("Empty tile definitions.");
        document.Validate();
        return document;
    }
    public static TileDefinitions Load(string path)
    {
        return Read(File.ReadAllBytes(path));
    }

    public byte[] Bytes()
    {
        Validate();
        return JsonSerializer.SerializeToUtf8Bytes(this, LevelProject.JsonOptions);
    }
    public static string Category(int collision)
    {
        var data = (CollisionData) collision;
        if (data.IsSlope())
            return "Terrain/Slopes";
        return data switch
        {
            CollisionData.NONE => "Decoration",
            CollisionData.LADDER or CollisionData.TOP_LADDER => "Interaction/Ladders",
            CollisionData.WATER or CollisionData.WATER_SURFACE => "Environment/Water",
            CollisionData.MUD or CollisionData.TOP_MUD => "Environment/Mud",
            CollisionData.LAVA or CollisionData.LETHAL_SPIKE or CollisionData.NON_LETHAL_SPIKE => "Hazards",
            CollisionData.LEFT_CONVEYOR or CollisionData.RIGHT_CONVEYOR => "Terrain/Conveyors",
            CollisionData.DOOR => "Interaction/Doors",
            _ => data.IsSolidBlock() ? "Terrain/Solid" : "Collision/Other"
        };
    }
    public static TileDefinitions FromTilemap(IReadOnlyDictionary<string, byte[]> assets, string name)
    {
        var preview = new TilemapPreview(assets, name);
        var result = new TileDefinitions { Name = name, Tilemap = name };
        foreach (var group in Enumerable.Range(0, preview.Count).GroupBy(i => Category(preview.Collision(i))).OrderBy(g => g.Key))
            result.Categories.Add(new()
            {
                Name = group.Key,
                Tiles = group.ToArray()
            });
        return result;
    }
    /// <summary>Exports a standalone library plus its palette, pixels and map definitions.</summary>
    public void Export(string path, IReadOnlyDictionary<string, byte[]> assets)
    {
        var preview = new TilemapPreview(assets, Tilemap);
        Validate(preview.Count);
        path = Path.GetFullPath(path);
        string resourceRoot = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path) + ".assets");
        if (Directory.Exists(resourceRoot) && Directory.EnumerateFileSystemEntries(resourceRoot).Any())
            throw new IOException("The tile library's resource directory is not empty.");
        var copy = LevelProject.Clone(this);
        copy.Resources.Clear();
        foreach (string entry in new[] { preview.Entry, preview.TilesetEntry, preview.PaletteEntry }.Concat(Notices).Concat(SourceImage == null ? [] : new[] { SourceImage }).Distinct())
        {
            if (!assets.ContainsKey(entry))
                throw new InvalidDataException($"Missing tile library resource '{entry}'.");
            copy.Resources.Add(new() { Entry = entry, File = ProjectStorage.LocalAssetFile(path, entry) });
        }
        byte[] manifest = copy.Bytes(); // Validate all generated entry names before creating any files.
        using var batch = new ProjectWriteBatch();
        long size = 0;
        foreach (var resource in copy.Resources)
            ProjectStorage.StageLocalAsset(batch, path, resource, assets[resource.Entry], ref size);
        batch.Stage(path, File.Exists(path), stream => stream.Write(manifest));
        batch.Commit();
    }
    public Dictionary<string, byte[]> ReadResources(string definitionPath)
    {
        Validate();
        var resources = ProjectStorage.ReadAssets(new LevelProject { Assets = Resources }, definitionPath);
        if (resources.Count != 0)
            Validate(new TilemapPreview(resources, Tilemap).Count);
        return resources;
    }
}
public sealed class TileCategory
{
    public string Name { get; set; } = "Terrain";
    public int[] Tiles { get; set; } = [];
}
