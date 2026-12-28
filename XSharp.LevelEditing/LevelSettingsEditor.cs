using System.Globalization;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

public readonly record struct CameraRegion(double X, double Y, double Width, double Height);

/// <summary>Transactional level settings commands shared by visual hosts. Unknown imported fields survive edits.</summary>
public static class LevelSettingsEditor
{
    public static double Number(JsonNode? node, double fallback = 0)
    {
        return node == null ? fallback : double.Parse(node.ToString(), CultureInfo.InvariantCulture);
    }

    public static CameraRegion Bounds(JsonNode? box)
    {
        double x = Number(box?["origin"]?["x"]), y = Number(box?["origin"]?["y"]);
        double left = Number(box?["mins"]?["x"]), top = Number(box?["mins"]?["y"]);
        return new(x + left, y + top, Number(box?["maxs"]?["x"]) - left, Number(box?["maxs"]?["y"]) - top);
    }
    public static JsonObject Box(CameraRegion region)
    {
        if (!double.IsFinite(region.X) || !double.IsFinite(region.Y) || !double.IsFinite(region.Width) || !double.IsFinite(region.Height)
            || region.Width <= 0 || region.Height <= 0 || System.Math.Abs(region.X) > 65536 || System.Math.Abs(region.Y) > 65536
            || System.Math.Abs(region.X + region.Width) > 65536 || System.Math.Abs(region.Y + region.Height) > 65536)
            throw new InvalidDataException("Camera limits need positive dimensions and coordinates within engine bounds.");
        return new()
        {
            ["origin"] = ProjectTemplate.Position(region.X, region.Y),
            ["mins"] = ProjectTemplate.Position(0, 0),
            ["maxs"] = ProjectTemplate.Position(region.Width, region.Height)
        };
    }
    /// <summary>Only name, metadata, checkpoints and entities are committed. Other draft fields provide detached context.</summary>
    public static void Edit(MapDocument document, string command, Action<LevelProject> change)
    {
        static LevelProject Settings(LevelProject project) => new()
        {
            Name = project.Name,
            Width = project.Width,
            Height = project.Height,
            Metadata = (JsonObject) project.Metadata.DeepClone(),
            Checkpoints = (JsonArray) project.Checkpoints.DeepClone(),
            Entities = LevelProject.Clone(project.Entities)
        };
        var source = document.Project;
        var draft = Settings(source);
        draft.EntityClasses = LevelProject.Clone(source.EntityClasses);
        draft.Assets = LevelProject.Clone(source.Assets);
        draft.Layers = source.Layers.ConvertAll(l => l.DetachedCopy());
        draft.Terrains = LevelProject.Clone(source.Terrains);
        draft.Compositions = LevelProject.Clone(source.Compositions);
        change(draft);
        Validate(draft);
        draft.Validate(); // Unrelated runtime diagnostics must not veto a repair.
        if (!JsonNode.DeepEquals(source.Metadata["music"], draft.Metadata["music"]) && draft.Metadata["music"] is { } music)
            XSharp.Engine.IO.LevelPackage.ValidateMusicDefinition(System.Text.Json.JsonSerializer.SerializeToElement(music));
        if (source.Name == draft.Name && JsonNode.DeepEquals(source.Metadata, draft.Metadata) && JsonNode.DeepEquals(source.Checkpoints, draft.Checkpoints)
            && System.Text.Json.JsonSerializer.Serialize(source.Entities) == System.Text.Json.JsonSerializer.Serialize(draft.Entities))
            return;

        // Keep the mutable callback draft and the potentially large tile grids out of history.
        var before = Settings(source);
        var after = Settings(draft);
        void Apply(LevelProject value)
        {
            source.Name = value.Name;
            source.Metadata = (JsonObject) value.Metadata.DeepClone();
            source.Checkpoints = (JsonArray) value.Checkpoints.DeepClone();
            source.Entities = LevelProject.Clone(value.Entities);
        }
        document.Edit(command, () => Apply(before), () => Apply(after));
    }
    public static void Validate(LevelProject project)
    {
        static void CheckLayer(JsonNode? node, string key)
        {
            if (node is not JsonObject obj || !obj.TryGetPropertyValue(key, out var field)) return;
            if (field is not JsonValue value || !value.TryGetValue<string>(out var name))
                throw new InvalidDataException($"Expected a sprite layer name for '{key}'.");
            SpriteLayers.Parse(name);
        }

        CheckLayer(project.Metadata, "playerLayer");
        CheckLayer(project.Metadata, "actorLayer");
        for (int i = 0; i < project.Checkpoints.Count; i++)
        {
            var checkpoint = project.Checkpoints[i]!;
            CheckLayer(checkpoint, "playerLayer");
            if (Number(checkpoint["id"], -1) != i)
                throw new InvalidDataException("Checkpoint IDs must be ordered consecutively from zero.");
            _ = Box(Bounds(checkpoint["boundingBox"]));
        }
    }
    public static int AddCheckpoint(MapDocument document, int? duplicate = null)
    {
        int id = document.Project.Checkpoints.Count;
        Edit(document, duplicate.HasValue ? "Duplicate checkpoint" : "Add checkpoint", p =>
        {
            JsonObject checkpoint = duplicate.HasValue ? (JsonObject) p.Checkpoints[duplicate.Value]!.DeepClone() : new()
            {
                ["spawn"] = p.Metadata["spawn"]?.DeepClone() ?? ProjectTemplate.Position(64, 112),
                ["camera"] = p.Metadata["camera"]?.DeepClone() ?? ProjectTemplate.Position(0, 0),
                ["boundingBox"] = Box(new(0, 0, p.Width * 16, p.Height * 16))
            };
            if (!duplicate.HasValue && p.Metadata["tiled"] is JsonObject)
                checkpoint["scroll"] = TiledMapImporter.WorldAlignedScroll;
            checkpoint["id"] = id;
            p.Checkpoints.Add(checkpoint);
        });
        return id;
    }
    public static void RemoveCheckpoint(MapDocument document, int id)
    {
        Edit(document, "Remove checkpoint", p =>
        {
            foreach (var entity in p.Entities)
            {
                string? key = entity.ClassName switch
                {
                    "trigger_checkpoint" => "id",
                    "trigger_checkpoint_once" or "trigger_checkpoint_splitter" =>
                        entity.Properties.Select(pair => pair.Key).FirstOrDefault(k => k.Equals("Checkpoint", StringComparison.OrdinalIgnoreCase)),
                    _ => null
                };
                if (key == null || !ushort.TryParse(entity.Properties[key]?.ToString(), out var target))
                    continue; // Named references are independent of the checkpoint list.
                if (target == id)
                    throw new InvalidDataException("A checkpoint trigger still uses this checkpoint. Reassign or remove that trigger first.");
                if (target > id)
                    entity.Properties[key] = target - 1;
            }
            p.Checkpoints.RemoveAt(id);
            for (int i = id; i < p.Checkpoints.Count; i++)
                p.Checkpoints[i]!["id"] = i;
        });
    }

    public static void SetBounds(MapDocument document, int? checkpoint, Guid? trigger, CameraRegion region)
    {
        Edit(document, "Edit camera limits", p =>
        {
            var box = Box(region);
            if (checkpoint.HasValue)
                p.Checkpoints[checkpoint.Value]!["boundingBox"] = box;
            else if (trigger.HasValue)
            {
                var entity = p.Entities.Single(e => e.Id == trigger);
                entity.X = region.X;
                entity.Y = region.Y;
                string key = entity.Properties.ContainsKey("boudingBox") && !entity.Properties.ContainsKey("boundingBox") ? "boudingBox" : "boundingBox";
                entity.Properties[key] = box;
            }
        });
    }

    public static CameraRegion MinimumCameraBounds(CameraRegion region, int width, int height) => region with
    { Width = System.Math.Max(width, region.Width), Height = System.Math.Max(height, region.Height) };

    public static void SetCameraLimits(MapDocument document, Guid trigger, CameraRegion region, int width = 256, int height = 224)
    {
        Edit(document, "Edit camera lock limits", project => ApplyCameraLimits(project, trigger, region, width, height));
    }

    public static void ApplyCameraLimits(LevelProject project, Guid trigger, CameraRegion region, int width = 256, int height = 224)
    {
        var entity = project.Entities.Single(e => e.Id == trigger);
        var activation = CameraPreview.TriggerBounds(entity) ?? throw new InvalidDataException("Camera lock has no activation bounds.");
        var adjusted = MinimumCameraBounds(region, width, height);
        _ = Box(adjusted);
        // Keep handles for legacy editors. Explicit edges below are authoritative
        // when their signs cannot identify the native edge.
        double ox = activation.X + activation.Width / 2, oy = activation.Y + activation.Height / 2;
        entity.Properties["extensions"] = new JsonArray(
            ProjectTemplate.Position(adjusted.X - ox, 0),
            ProjectTemplate.Position(adjusted.X + adjusted.Width - ox, 0),
            ProjectTemplate.Position(0, adjusted.Y - oy),
            ProjectTemplate.Position(0, adjusted.Y + adjusted.Height - oy));
        entity.Properties["MinimumX"] = adjusted.X;
        entity.Properties["MaximumX"] = adjusted.X + adjusted.Width;
        entity.Properties["MinimumY"] = adjusted.Y;
        entity.Properties["MaximumY"] = adjusted.Y + adjusted.Height;
    }

    public static void SetPoint(MapDocument document, int checkpoint, string key, double x, double y)
    {
        Edit(document, "Move checkpoint " + key, p =>
        {
            p.Checkpoints[checkpoint]![key] = ProjectTemplate.Position(x, y);
        });
    }
}
