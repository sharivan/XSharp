using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

public static partial class ProjectStorage
{
    public static JsonObject ReadJsonAsset(byte[] data)
    {
        ReadOnlySpan<byte> json = data;
        if (json.StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }))
            json = json[3..];
        return JsonNode.Parse(json)?.AsObject() ?? throw new InvalidDataException("Empty JSON asset.");
    }
    public static LevelProject Load(string path)
    {
        using var file = File.OpenRead(path);
        if (file.Length > MaxFileBytes)
            throw new InvalidDataException("Level project is too large.");
        var project = JsonSerializer.Deserialize<LevelProject>(file, LevelProject.JsonOptions) ?? throw new InvalidDataException("Empty level project.");
        project.Validate();
        file.Position = 0;
        project.SourceManifest = (file.Name, SHA256.HashData(file));
        return project;
    }
    public static void Save(LevelProject project, string path)
    {
        project.Validate();
        path = Path.GetFullPath(path);
        var previous = project.SourceManifest is { } source && Paths.Equals(path, source.Path) ? source.Version : null;
        using var batch = new ProjectWriteBatch();
        var version = batch.Stage(path, File.Exists(path), stream => WriteProject(stream, project), previous);
        batch.Commit();
        project.SourceManifest = (path, version);
    }
    public static string AssetPath(string projectFile, ProjectAsset asset)
    {
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(projectFile))!, asset.File));
    }

    public static Dictionary<string, byte[]> ReadAssets(LevelProject project, string projectFile, Action<ProjectDiagnostic>? report = null)
    {
        var result = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        long size = 0;
        foreach (var asset in project.Assets)
        {
            try
            {
                using var stream = File.OpenRead(AssetPath(projectFile, asset));
                long length = stream.Length;
                CheckAssetSize(length, ref size);
                var data = new byte[(int)length];
                stream.ReadExactly(data);
                result.Add(asset.Entry, data);
            }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error))
            { report(new(DiagnosticSeverity.Error, asset.Entry, error.Message)); }
        }
        return result;
    }
    internal static void AtomicWrite(string path, Action<Stream> write)
    {
        path = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = File.Create(temporary))
                write(stream);
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    // Only synthesize IDs for records without authoring metadata. Separate
    // namespaces keep coincident entities, blocks and scenes independent.
    private static Guid ImportedId(LevelProject project, string kind, string key)
    {
        var scope = project.Metadata["id"] ?? project.Metadata["name"];
        string name = $"XSharp/{project.Metadata["game"]}/{project.Metadata["stageId"]}/{scope}/{kind}/{key}";
        return new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(name)).AsSpan(0, 16));
    }

    /// <summary>Extracts authored sources into a dedicated directory; never edits the imported package.</summary>
    public static LevelProject Import(string packagePath, string projectPath)
    {
        using var stream = File.OpenRead(packagePath);
        return Import(stream, projectPath);
    }
    /// <summary>Imports an in-memory extraction without a temporary runtime file; leaves the input open.</summary>
    public static LevelProject Import(Stream stream, string projectPath)
    {
        var package = LevelPackage.Read(stream);
        package.ValidateForRuntime();
        var project = new LevelProject { Name = Path.GetFileNameWithoutExtension(projectPath), Metadata = JsonNode.Parse(package.Entries["level.json"].GetRawText())!.AsObject() };
        var assets = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, true);
        foreach (var entry in archive.Entries.Where(e => e.Name.Length != 0))
        {
            if (!LevelProject.IsEntryName(entry.FullName))
                throw new InvalidDataException("Invalid package entry.");
            if (entry.FullName is "level.json" or "layouts/layouts.json" or "blocks/blocks.json" or "scenes/scenes.json" or "entities/entities.json" or "checkpoints/checkpoints.json")
                continue;
            // LevelPackage.Read has already checked the archive size limits. Keep each
            // source bounded by that declared size and defer all writes until validation.
            var data = new byte[checked((int)entry.Length)];
            using var input = entry.Open();
            input.ReadExactly(data);
            if (input.ReadByte() != -1 || !assets.TryAdd(entry.FullName, data))
                throw new InvalidDataException($"Invalid or duplicate package entry '{entry.FullName}'.");
        }
        var blocks = package.Entries["blocks/blocks.json"].EnumerateArray().ToArray();
        var scenes = package.Entries["scenes/scenes.json"].EnumerateArray().ToArray();
        var layouts = package.Entries["layouts/layouts.json"].EnumerateArray().ToArray();
        project.Width = layouts.Max(l => l.GetProperty("width").GetInt32()) * 16;
        project.Height = layouts.Max(l => l.GetProperty("height").GetInt32()) * 16;
        foreach (var layout in layouts)
        {
            int lw = layout.GetProperty("width").GetInt32() * 16, lh = layout.GetProperty("height").GetInt32() * 16;
            var layer = new TileLayer { Name = layout.GetProperty("name").GetString()!, Width = lw, Height = lh, Cells = Enumerable.Repeat(-1, lw * lh).ToArray() };
            string? tilemap = null;
            for (int sy = 0; sy < layout.GetProperty("height").GetInt32(); sy++)
                for (int sx = 0; sx < layout.GetProperty("width").GetInt32(); sx++)
                {
                    int scene = layout.GetProperty("scenes")[sy][sx].GetInt32();
                    if (scene < 0)
                        continue;
                    for (int by = 0; by < 8; by++)
                        for (int bx = 0; bx < 8; bx++)
                        {
                            int block = scenes[scene].GetProperty("blocks")[by][bx].GetInt32();
                            if (block < 0)
                                continue;
                            string current = blocks[block].GetProperty("tilemap").GetString()!;
                            if (tilemap != null && tilemap != current)
                                throw new InvalidDataException("Import currently requires one tilemap per layout.");
                            tilemap = current;
                            for (int my = 0; my < 2; my++)
                                for (int mx = 0; mx < 2; mx++)
                                    layer.Cells[(sy * 16 + by * 2 + my) * lw + sx * 16 + bx * 2 + mx] = blocks[block].GetProperty("maps")[my][mx].GetInt32();
                        }
                }
            if (layout.TryGetProperty("parentLayout", out var parent)) layer.ParentLayout = parent.GetString()!;
            if (layout.TryGetProperty("aboveActors", out var above)) layer.AboveActors = above.GetBoolean();
            if (layout.TryGetProperty("visible", out var visible)) layer.Visible = visible.GetBoolean();
            if (layout.TryGetProperty("editorLocked", out var locked))
                layer.Locked = locked.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? locked.GetBoolean() : throw new InvalidDataException($"Invalid editor lock for layer '{layer.Name}'.");
            if (layout.TryGetProperty("downLayerVisible", out var down)) layer.DownLayerVisible = down.GetBoolean();
            if (layout.TryGetProperty("upLayerVisible", out var up)) layer.UpLayerVisible = up.GetBoolean();
            if (layout.TryGetProperty("opacity", out var alpha)) layer.Opacity = alpha.GetSingle();
            layer.Tilemap = tilemap ?? package.Resources("tilemaps").First().GetProperty("name").GetString()!;
            project.Layers.Add(layer);
        }
        if (package.Entries.TryGetValue("entities/entities.json", out var entities))
            foreach (var entity in entities.EnumerateArray())
            {
                var props = JsonNode.Parse(entity.GetProperty("Properties").GetRawText())!.AsObject();
                EntityClassKeyValues.NormalizeOrigin(props);
                var position = props["origin"] ?? props["boundingBox"]?["origin"] ?? props["boudingBox"]?["origin"];
                double N(string key) => position?[key] is { } n ? double.Parse(n.ToString(), System.Globalization.CultureInfo.InvariantCulture) : 0;
                project.Entities.Add(new()
                {
                    Id = entity.TryGetProperty("EditorId", out var editorId) && Guid.TryParse(editorId.GetString(), out var id) ? id
                        : ImportedId(project, "entity", FormattableString.Invariant($"{project.Entities.Count}/{entity.GetProperty("ClassName").GetString()}")),
                    ClassName = entity.TryGetProperty("EditorClassName", out var editorClass) ? editorClass.GetString()! : entity.GetProperty("ClassName").GetString()!,
                    Properties = entity.TryGetProperty("EditorProperties", out var editorProps) ? JsonNode.Parse(editorProps.GetRawText())!.AsObject() : props,
                    RuntimeProperties = entity.TryGetProperty("EditorRuntimeProperties", out var adapterProps) ? JsonNode.Parse(adapterProps.GetRawText())!.AsObject() : new(),
                    X = N("x"),
                    Y = N("y"),
                    Outputs = entity.TryGetProperty("Outputs", out var outputs) ? JsonSerializer.Deserialize<List<EntityOutput>>(outputs.GetRawText(), LevelProject.JsonOptions) ?? [] : []
                });
            }
        if (package.Entries.TryGetValue("authoring/entities/classes.json", out var classDefinitions))
            project.EntityClasses = JsonSerializer.Deserialize<List<EntityClassDefinition>>(classDefinitions.GetRawText(), LevelProject.JsonOptions) ?? [];
        if (package.Entries.TryGetValue("checkpoints/checkpoints.json", out var checkpoints))
            project.Checkpoints = JsonNode.Parse(checkpoints.GetRawText())!.AsArray();
        if (package.Entries.TryGetValue("authoring/compositions.json", out var library))
            project.Compositions = JsonSerializer.Deserialize<List<TileComposition>>(library.GetRawText(), LevelProject.JsonOptions) ?? [];
        else
        {
            foreach (var block in blocks)
                project.Compositions.Add(new()
                {
                    Id = ImportedId(project, "block", block.GetProperty("id").GetRawText()),
                    Name = "Block " + block.GetProperty("id").GetInt32(),
                    Tilemap = block.GetProperty("tilemap").GetString()!,
                    Cells = block.GetProperty("maps").EnumerateArray().SelectMany(row => row.EnumerateArray().Select(v => v.GetInt32())).ToArray()
                });
            foreach (var scene in scenes)
            {
                var ids = scene.GetProperty("blocks").EnumerateArray().SelectMany(row => row.EnumerateArray().Select(v => v.GetInt32())).ToArray();
                var mapsUsed = ids.Where(id => id >= 0).Select(id => blocks[id].GetProperty("tilemap").GetString()!).Distinct().ToArray();
                if (mapsUsed.Length > 1) continue;
                int[] cells = Enumerable.Repeat(-1, 256).ToArray();
                for (int by = 0; by < 8; by++) for (int bx = 0; bx < 8; bx++)
                    if (ids[by * 8 + bx] is var id && id >= 0)
                        for (int y = 0; y < 2; y++) for (int x = 0; x < 2; x++) cells[(by * 2 + y) * 16 + bx * 2 + x] = blocks[id].GetProperty("maps")[y][x].GetInt32();
                project.Compositions.Add(new()
                {
                    Id = ImportedId(project, "scene", scene.GetProperty("id").GetRawText()),
                    Name = "Scene " + scene.GetProperty("id").GetInt32(),
                    Tilemap = mapsUsed.FirstOrDefault() ?? project.Layers[0].Tilemap,
                    Size = 16,
                    Cells = cells
                });
            }
        }
        CreateEditableProject(project, projectPath, assets);
        return project;
    }

    internal static void CreateEditableProject(LevelProject project, string path, Dictionary<string, byte[]> assets)
    {
        foreach (var (entry, bytes) in MissingTileDefinitions(project, assets))
            assets.Add(entry, bytes);
        CreateProject(project, path, assets, allowEmptyAssetDirectory: true);
    }

    /// <summary>Editable exports include explicit, separately referenced tile categories.</summary>
    public static void EnsureTileDefinitions(LevelProject project, string projectPath)
    {
        projectPath = Path.GetFullPath(projectPath);
        var assets = ReadAssets(project, projectPath);
        var additions = new List<ProjectAsset>();
        using var batch = new ProjectWriteBatch();
        foreach (var (entry, bytes) in MissingTileDefinitions(project, assets))
        {
            var asset = new ProjectAsset { Entry = entry, File = LocalAssetFile(projectPath, entry) };
            batch.Stage(LocalTarget(projectPath, asset), false, stream => stream.Write(bytes));
            additions.Add(asset);
        }
        batch.Commit();
        project.Assets.AddRange(additions);
    }

    private static IEnumerable<(string Entry, byte[] Bytes)> MissingTileDefinitions(LevelProject project, IReadOnlyDictionary<string, byte[]> assets)
    {
        var existing = assets.Where(a => a.Key.EndsWith(TileDefinitions.Extension, StringComparison.OrdinalIgnoreCase)).Select(a => TileDefinitions.Read(a.Value)).ToArray();
        foreach (string tilemap in project.Layers.Select(l => l.Tilemap).Distinct())
        {
            if (existing.Any(d => d.Tilemap == tilemap))
                continue;
            var definitions = TileDefinitions.FromTilemap(assets, tilemap);
            string entry = "authoring/tiles/" + ImportedId(project, "tiles", tilemap).ToString("N") + TileDefinitions.Extension;
            if (assets.ContainsKey(entry))
                throw new InvalidDataException($"Conflicting tile definition path for {tilemap}.");
            yield return (entry, definitions.Bytes());
        }
    }
}
