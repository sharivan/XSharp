using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

/// <summary>Deterministic source-to-runtime compilation, reusable without an editor window or engine devices.</summary>
public static class ProjectCompiler
{
    internal static byte[] Bytes(JsonNode node)
    {
        return Encoding.UTF8.GetBytes(node.ToJsonString(LevelProject.JsonOptions));
    }

    public static void Build(LevelProject project, string projectFile, string outputFile)
    {
        project.Validate();
        if (Path.GetFullPath(projectFile).Equals(Path.GetFullPath(outputFile), StringComparison.OrdinalIgnoreCase)
            || project.Assets.Any(a => ProjectStorage.AssetPath(projectFile, a).Equals(Path.GetFullPath(outputFile), StringComparison.OrdinalIgnoreCase)))
            throw new IOException("A runtime build cannot overwrite its project or source assets.");
        var entries = Compile(project, ProjectStorage.ReadAssets(project, projectFile));
        ProjectStorage.AtomicWrite(outputFile, stream => WriteArchive(entries, stream));
    }
    public static Dictionary<string, byte[]> Compile(LevelProject project, IReadOnlyDictionary<string, byte[]> assets, bool validateForRuntime = true)
    {
        project.Validate();
        if (validateForRuntime)
        {
            foreach (var asset in project.Assets)
                if (!assets.ContainsKey(asset.Entry))
                    throw new InvalidDataException($"Missing source asset '{asset.Entry}'. Repair the reference before building.");
            if (SpriteAnimationLibrary.Inspect(project, assets).FirstOrDefault() is { } issue)
                throw new InvalidDataException($"{issue.Source}: {issue.Message}");
        }
        foreach (var file in assets.Where(a => a.Key.EndsWith(TileDefinitions.Extension, StringComparison.OrdinalIgnoreCase)))
        {
            var definitions = TileDefinitions.Read(file.Value);
            definitions.Validate(new TilemapPreview(assets, definitions.Tilemap).Count);
            if (definitions.Notices.Any(n => !assets.ContainsKey(n)) || definitions.SourceImage != null && !assets.ContainsKey(definitions.SourceImage))
                throw new InvalidDataException("Tile definitions reference a missing notice or source image.");
        }
        foreach (var group in project.Compositions.GroupBy(c => c.Tilemap))
        {
            int count = new TilemapPreview(assets, group.Key).Count;
            if (group.Any(c => c.Cells.Any(id => id >= count))) throw new InvalidDataException("Composition references an unknown map in " + group.Key);
        }
        var entries = assets.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        var blocks = new JsonArray();
        var scenes = new JsonArray();
        var layouts = new JsonArray();
        var blockIds = new Dictionary<string, int>(StringComparer.Ordinal);
        var sceneIds = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var layer in project.Layers)
        {
            int width = layer.Width == 0 ? project.Width : layer.Width, height = layer.Height == 0 ? project.Height : layer.Height;
            int sw = (width + 15) / 16, sh = (height + 15) / 16;
            var sceneRows = new JsonArray();
            for (int sy = 0; sy < sh; sy++)
            {
                var sceneRow = new JsonArray();
                sceneRows.Add(sceneRow);
                for (int sx = 0; sx < sw; sx++)
                {
                    var sceneBlocks = new JsonArray();
                    for (int by = 0; by < 8; by++)
                    {
                        var blockRow = new JsonArray();
                        sceneBlocks.Add(blockRow);
                        for (int bx = 0; bx < 8; bx++)
                        {
                            int Tile(int mx, int my)
                            {
                                int x = sx * 16 + bx * 2 + mx, y = sy * 16 + by * 2 + my;
                                return x < width && y < height ? layer.Cells[y * width + x] : -1;
                            }
                            int[] values = [Tile(0, 0), Tile(1, 0), Tile(0, 1), Tile(1, 1)];
                            if (values.All(v => v < 0))
                            {
                                blockRow.Add(-1);
                                continue;
                            }
                            string key = layer.Tilemap + ":" + string.Join(',', values);
                            if (!blockIds.TryGetValue(key, out int id))
                            {
                                id = blocks.Count;
                                blockIds.Add(key, id);
                                blocks.Add(new JsonObject { ["id"] = id, ["tilemap"] = layer.Tilemap, ["maps"] = new JsonArray(new JsonArray(values[0], values[1]), new JsonArray(values[2], values[3])) });
                            }
                            blockRow.Add(id);
                        }
                    }
                    string sceneKey = sceneBlocks.ToJsonString();
                    if (!sceneIds.TryGetValue(sceneKey, out int sceneId))
                    {
                        sceneId = scenes.Count;
                        sceneIds.Add(sceneKey, sceneId);
                        scenes.Add(new JsonObject { ["id"] = sceneId, ["blocks"] = sceneBlocks });
                    }
                    sceneRow.Add(sceneId);
                }
            }
            var layout = new JsonObject
            {
                ["name"] = layer.Name, ["width"] = sw, ["height"] = sh, ["scenes"] = sceneRows,
                ["parentLayout"] = layer.ParentLayout, ["aboveActors"] = layer.AboveActors,
                ["visible"] = layer.Visible, ["downLayerVisible"] = layer.DownLayerVisible,
                ["upLayerVisible"] = layer.UpLayerVisible, ["opacity"] = layer.Opacity
            };
            if (layer.Locked) layout["editorLocked"] = true;
            layouts.Add(layout);
        }
        var metadata = project.Metadata.DeepClone().AsObject();
        metadata["version"] = 1;
        metadata["name"] = project.Name;
        metadata["authoring"] = "XSharp.LevelEditor";
        var entities = new JsonArray();
        foreach (var entity in project.Entities)
        {
            var definition = project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName);
            var properties = EntityClassKeyValues.RuntimeProperties(entity, definition);
            if (properties["boundingBox"] is JsonObject bounds || properties["boudingBox"] is JsonObject)
                ((JsonObject) (properties["boundingBox"] ?? properties["boudingBox"])!)["origin"] = ProjectTemplate.Position(entity.X, entity.Y);
            else if (properties.ContainsKey("origin") || entity.X != 0 || entity.Y != 0 || entity.ClassName is not ("logic_script" or "point_console" or "ambient_generic"))
                properties["origin"] = ProjectTemplate.Position(entity.X, entity.Y);
            entities.Add(new JsonObject
            {
                ["ClassName"] = definition?.RuntimeClass ?? entity.ClassName,
                ["EditorClassName"] = entity.ClassName,
                ["EditorProperties"] = entity.Properties.DeepClone(),
                ["EditorRuntimeProperties"] = entity.RuntimeProperties.DeepClone(),
                ["Properties"] = properties,
                ["EditorId"] = entity.Id.ToString(),
                ["Outputs"] = JsonSerializer.SerializeToNode(entity.Outputs, LevelProject.JsonOptions)
            });
        }
        if (project.EntityClasses.Count != 0)
            entries["authoring/entities/classes.json"] = JsonSerializer.SerializeToUtf8Bytes(project.EntityClasses, LevelProject.JsonOptions);
        else
            entries.Remove("authoring/entities/classes.json");
        entries["authoring/compositions.json"] = JsonSerializer.SerializeToUtf8Bytes(project.Compositions, LevelProject.JsonOptions);
        entries["level.json"] = Bytes(metadata);
        entries["blocks/blocks.json"] = Bytes(blocks);
        entries["scenes/scenes.json"] = Bytes(scenes);
        entries["layouts/layouts.json"] = Bytes(layouts);
        entries["entities/entities.json"] = Bytes(entities);
        if (project.Checkpoints.Count != 0)
            entries["checkpoints/checkpoints.json"] = Bytes(project.Checkpoints);
        else
            entries.Remove("checkpoints/checkpoints.json");
        using var check = new MemoryStream();
        WriteArchive(entries, check);
        check.Position = 0;
        if (validateForRuntime) LevelPackage.Read(check).ValidateForRuntime();
        return entries;
    }
    public static void WriteArchive(IReadOnlyDictionary<string, byte[]> entries, Stream stream)
    {
        using var zip = new ZipArchive(stream, ZipArchiveMode.Create, true);
        foreach (var entry in entries.OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            if (!LevelProject.IsEntryName(entry.Key))
                throw new InvalidDataException("Invalid runtime asset entry.");
            var member = zip.CreateEntry(entry.Key, CompressionLevel.Optimal);
            member.LastWriteTime = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
            using var output = member.Open();
            output.Write(entry.Value);
        }
    }
}
