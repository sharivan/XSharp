using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

/// <summary>One index per map. Tiled IDs and forward references span all nested object groups.</summary>
internal sealed class TiledObjects(LevelProject project, List<string> warnings,
    IReadOnlyDictionary<uint, JsonElement>? objectTiles = null, TiledGraphics? graphics = null)
{
    private sealed record Item(int Id, string ClassName, string Name, double X, double Y, double Width, double Height,
        double OffsetX, double OffsetY, Dictionary<string, JsonObject> Properties)
    {
        public JsonNode? Value(string name) => Properties.GetValueOrDefault(name)?["value"];
        public bool Rectangle => Width > 0 && Height > 0;
        public JsonObject Box() => LevelSettingsEditor.Box(new(X, Y, Width, Height));
        public string Label => Id > 0 ? $"Tiled object {Id}" : $"Tiled object '{Name}'";
    }

    private sealed record Placement(Item Item, ProjectEntity Entity, string RuntimeClass);
    private readonly List<Item> items = [];
    private readonly HashSet<int> ids = [];
    private readonly Dictionary<int, Placement> placements = [];
    private readonly Dictionary<int, int> checkpoints = [];
    private readonly Dictionary<int, int> parents = [];
    private int sourceBytes, warningCount, outputCount;

    private void Warn(string message)
    {
        if (++warningCount <= 100)
            warnings.Add(message);
        else if (warningCount == 101)
            warnings.Add("Further Tiled object warnings omitted. Inspect tiledObjectLayers in project metadata.");
    }

    private void CountSource(string raw)
    {
        if ((sourceBytes += Encoding.UTF8.GetByteCount(raw)) > 4 * 1024 * 1024)
            throw new InvalidDataException("Tiled object layers including inherited tile data exceed the 4 MiB import limit.");
    }

    private JsonObject? TileDefaults(JsonObject obj)
    {
        if (!obj.TryGetPropertyValue("gid", out var rawGid)) return null;
        if (rawGid is not JsonValue value || !value.TryGetValue<uint>(out uint gid))
            throw new InvalidDataException("Expected an unsigned tile object GID.");
        gid &= TiledGraphics.GidMask;
        // A valid tile may have no custom defaults. Check the placed ID against
        // the decoded tileset, including gaps and flipped object references.
        graphics?.ValidateGid(gid);
        if (objectTiles == null || !objectTiles.TryGetValue(gid, out var tile)) return null;

        // Charge every expansion to prevent a large default from multiplying
        // across many entities. Archive the unmodified definition only once.
        string raw = tile.GetRawText();
        CountSource(raw);
        var archive = (project.Metadata["tiledObjectTiles"] ??= new JsonObject()).AsObject();
        string key = gid.ToString(CultureInfo.InvariantCulture);
        return (archive[key] ??= JsonNode.Parse(raw, documentOptions: new() { MaxDepth = 48 }))!.AsObject();
    }

    private static string ClassName(JsonObject source, Dictionary<string, JsonObject> properties)
    {
        string name = Text(properties.GetValueOrDefault("xsharp.classname")?["value"] ??
            properties.GetValueOrDefault("classname")?["value"]).Trim();
        if (name.Length == 0) name = Text(source["class"]).Trim();
        if (name.Length == 0) name = Text(source["type"]).Trim();
        return name;
    }

    internal void Import(JsonElement layer, double offsetX, double offsetY, bool visible)
    {
        // Keep the complete source once, including unsupported shapes, property types and layer membership.
        // It is plain data. No template, file property or script is opened by the object importer.
        string raw = layer.GetRawText();
        CountSource(raw);
        if (JsonNode.Parse(raw, documentOptions: new() { MaxDepth = 48 }) is not JsonObject source ||
            source["objects"] is not JsonArray objects || !double.IsFinite(offsetX) || !double.IsFinite(offsetY))
            throw new InvalidDataException("Invalid Tiled object group or pixel offset.");
        if (objects.Count > 16384 - ids.Count)
            throw new InvalidDataException("Tiled map exceeds the 16384 source object limit, including inactive objects.");
        var layers = (project.Metadata["tiledObjectLayers"] ??= new JsonArray()).AsArray();
        layers.Add(new JsonObject { ["offsetX"] = offsetX, ["offsetY"] = offsetY, ["visible"] = visible, ["layer"] = source });
        foreach (var node in objects)
        {
            if (node is not JsonObject obj)
                throw new InvalidDataException("A Tiled object must be a JSON object.");
            int id = obj["id"] == null ? -ids.Count - 1 : Integer(obj["id"]);
            if (id <= 0 && obj.ContainsKey("id") || !ids.Add(id))
                throw new InvalidDataException($"Invalid or duplicate Tiled object ID {id}.");
            if (!visible || !Flag(obj["visible"], true) || Number(obj["opacity"], 1) == 0)
            {
                Warn($"Hidden Tiled object {id} retained in metadata only.");
                continue;
            }
            if (obj["template"] != null || obj["text"] != null || obj["polygon"] != null || obj["polyline"] != null ||
                Flag(obj["ellipse"]) || Flag(obj["capsule"]) || Number(obj["rotation"]) % 360 != 0)
            {
                Warn($"Tiled object {id} has a template, text, rotation or unsupported shape. Retained in metadata only.");
                continue;
            }

            var properties = new Dictionary<string, JsonObject>(StringComparer.OrdinalIgnoreCase);
            if (obj["properties"] is JsonArray fields)
            {
                foreach (var field in fields)
                    if (field is not JsonObject property || string.IsNullOrWhiteSpace(Text(property["name"])) ||
                        !property.ContainsKey("value") || !properties.TryAdd(Text(property["name"]), property))
                        throw new InvalidDataException($"Invalid or duplicate property on Tiled object {id}.");
            }
            else if (obj["properties"] != null)
                throw new InvalidDataException($"Tiled object {id} requires a property array.");

            string name = Text(obj["name"]);
            string className = ClassName(obj, properties);
            if (TileDefaults(obj) is { } tile)
            {
                if (tile["properties"] is JsonArray defaults)
                    foreach (var inherited in defaults)
                    {
                        var field = inherited!.AsObject(); // Already validated by the tileset reader.
                        string key = Text(field["name"]);
                        if (key.ToLowerInvariant() is "solid" or "collision") continue;
                        properties.TryAdd(key, field);
                    }
                if (className.Length == 0) className = ClassName(tile, properties);
            }
            double x = Position(Number(obj["x"]) + offsetX), y = Position(Number(obj["y"]) + offsetY);
            double width = Number(obj["width"]), height = Number(obj["height"]);
            if (width is < 0 or > 65536 || height is < 0 or > 65536)
                throw new InvalidDataException($"Invalid dimensions on Tiled object {id}.");
            if (obj["gid"] != null || Flag(obj["point"]) || width == 0 || height == 0)
            {
                if (obj["gid"] != null || width != 0 || height != 0)
                    Warn($"Tiled object {id} uses its anchor as a point. Tile graphics or line dimensions remain in metadata.");
                width = height = 0;
            }
            items.Add(new(id, className, name, x, y, width, height, offsetX, offsetY, properties));
        }
    }

    internal void Finish()
    {
        if (items.Count == 0) return;
        var schemas = EntitySchema.Classes().ToDictionary(c => c.ClassName, StringComparer.Ordinal);
        var builtins = EntitySchema.BuiltinClassNames.ToHashSet(StringComparer.Ordinal);
        bool Known(string name) => schemas.ContainsKey(name) || builtins.Contains(name);
        var aliases = project.EntityClasses.ToDictionary(c => c.Name, c => c.RuntimeClass, StringComparer.Ordinal);
        foreach (var item in items)
        {
            string runtime = Text(item.Value("runtimeClass")).Trim();
            if (runtime.Length == 0 || runtime == item.ClassName) continue;
            if (!Known(runtime) || Known(item.ClassName) || item.ClassName.Length == 0 ||
                !item.ClassName.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.') ||
                aliases.TryGetValue(item.ClassName, out string? existing) && existing != runtime)
                throw new InvalidDataException($"{item.Label} has an invalid or conflicting runtimeClass '{runtime}'.");
            if (aliases.TryAdd(item.ClassName, runtime))
                project.EntityClasses.Add(new() { Name = item.ClassName, RuntimeClass = runtime });
        }

        var markers = new List<Item>();
        foreach (var item in items)
        {
            if (item.ClassName.ToLowerInvariant() is "spawn" or "player_spawn" or "info_player_start" or "checkpoint")
            {
                markers.Add(item);
                continue;
            }
            string runtime = aliases.GetValueOrDefault(item.ClassName, item.ClassName);
            if (!Known(runtime) || runtime == "trigger_camera_lock" && !item.Rectangle)
            {
                Warn($"{item.Label} has no supported placement for class '{item.ClassName}'. Retained in metadata only.");
                continue;
            }
            if (project.Entities.Count >= 1788)
                throw new InvalidDataException("Tiled map exceeds the 1788 entity limit.");
            var entity = new ProjectEntity
            {
                Id = Identity(item.Id, 0), ClassName = item.ClassName, X = item.X, Y = item.Y
            };
            string target = Text(item.Value("targetname"), item.Name);
            if (!string.IsNullOrWhiteSpace(target)) entity.Properties["targetname"] = target;
            if (item.Rectangle)
            {
                if (runtime == "trigger_camera_lock")
                {
                    entity.Properties["boundingBox"] = item.Box();
                    entity.Properties["extensions"] = new JsonArray();
                }
                else if (runtime == "trigger" || runtime.StartsWith("trigger_", StringComparison.Ordinal))
                {
                    // Apply world-space Hitbox after Origin so its setter computes the correct local extents.
                    // A splitter at the leading edge cannot observe both sides while touching the rectangle.
                    if (schemas.TryGetValue(runtime, out var schema) && schema.Type.IsAssignableTo(typeof(SplitterTrigger)))
                    {
                        entity.X += item.Width / 2;
                        entity.Y += item.Height / 2;
                    }
                    entity.Properties["origin"] = ProjectTemplate.Position(entity.X, entity.Y);
                    entity.Properties["Hitbox"] = item.Box();
                }
                else
                    Warn($"{item.Label} uses its upper-left point. Non-trigger rectangle dimensions remain in metadata.");
            }
            placements.Add(item.Id, new(item, entity, runtime));
            project.Entities.Add(entity);
        }
        AddCheckpoints(markers);
        foreach (var placement in placements.Values)
            ApplyProperties(placement, schemas.GetValueOrDefault(placement.RuntimeClass), builtins.Contains(placement.RuntimeClass));
    }

    private void AddCheckpoints(List<Item> markers)
    {
        // Reserve explicit numbers before numbering unlabelled checkpoints, even across different layers.
        var numbered = new SortedDictionary<int, Item>();
        var pending = new List<Item>();
        foreach (var marker in markers)
        {
            bool spawn = !marker.ClassName.Equals("checkpoint", StringComparison.OrdinalIgnoreCase);
            var number = marker.Value("checkpointId") ?? marker.Value("id");
            if (!spawn && number == null)
            {
                pending.Add(marker);
                continue;
            }
            int id = spawn ? 0 : Integer(number);
            if (id is < 0 or >= 256 || !numbered.TryAdd(id, marker))
                throw new InvalidDataException($"{marker.Label} has an invalid or duplicate checkpoint number {id}.");
        }
        int next = 1;
        foreach (var marker in pending)
        {
            while (numbered.ContainsKey(next)) next++;
            if (next >= 256) throw new InvalidDataException("Tiled map exceeds the 256 checkpoint limit.");
            numbered.Add(next, marker);
        }
        foreach (var (id, marker) in numbered)
        {
            if (id != 0 && id != project.Checkpoints.Count)
                throw new InvalidDataException("Tiled checkpoint numbers must be consecutive from zero.");
            double Coordinate(string key, double offset, double fallback) =>
                marker.Value(key) is { } value ? Position(Number(value) + offset) : fallback;
            var spawn = ProjectTemplate.Position(Coordinate("spawnX", marker.OffsetX, marker.X), Coordinate("spawnY", marker.OffsetY, marker.Y));
            var camera = ProjectTemplate.Position(
                Coordinate("cameraX", marker.OffsetX, LevelSettingsEditor.Number(project.Metadata["camera"]?["x"])),
                Coordinate("cameraY", marker.OffsetY, LevelSettingsEditor.Number(project.Metadata["camera"]?["y"])));
            var box = marker.Rectangle ? marker.Box() : LevelSettingsEditor.Box(new(0, 0, project.Width * 16, project.Height * 16));
            if (id == 0)
            {
                project.Metadata["spawn"] = spawn.DeepClone();
                project.Metadata["camera"] = camera.DeepClone();
            }
            var checkpoint = new JsonObject { ["id"] = id, ["spawn"] = spawn, ["camera"] = camera, ["boundingBox"] = box };
            if (id == 0 && project.Checkpoints.Count != 0) project.Checkpoints[0] = checkpoint;
            else project.Checkpoints.Add(checkpoint);
            checkpoints.Add(marker.Id, id);
            foreach (string key in marker.Properties.Keys)
                if (key.ToLowerInvariant() is not ("classname" or "xsharp.classname" or "id" or "checkpointid" or "spawnx" or "spawny" or "camerax" or "cameray"))
                    Warn($"{marker.Label} marker property '{key}' retained in metadata only.");
        }
    }

    private void ApplyProperties(Placement placement, EntityClassSchema? schema, bool builtin)
    {
        var (item, entity, runtime) = placement;
        foreach (var (name, property) in item.Properties)
        {
            string key = name.ToLowerInvariant();
            if (key is "classname" or "xsharp.classname" or "runtimeclass" or "targetname") continue;
            JsonNode? value = property["value"];
            string type = Text(property["type"]);
            if (type == "file" || key is "origin" or "hitbox" or "boundingbox" or "boudingbox" or "extensions")
            {
                Warn($"{item.Label} property '{name}' retained in metadata only.");
                continue;
            }
            bool eventName = schema?.Outputs.Any(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) == true;
            if (key is "output" or "outputs" || eventName)
            {
                ReadOutputs(placement, eventName ? name : null, value);
                continue;
            }
            if (type == "object")
            {
                int target = Integer(value);
                if (target == 0) continue; // Tiled's unassigned object reference.
                bool checkpoint = runtime == "trigger_checkpoint" && key == "id" ||
                    runtime is "trigger_checkpoint_once" or "trigger_checkpoint_splitter" && key == "checkpoint";
                if (checkpoint && target > 0 && checkpoints.TryGetValue(target, out int point))
                    value = JsonValue.Create(point);
                else if (!checkpoint && target > 0 && placements.TryGetValue(target, out var destination) &&
                    (key is not ("parent" or "parentname") || TryParent(item.Id, target)))
                    value = JsonValue.Create(destination.Entity.Id.ToString());
                else
                {
                    Warn($"{item.Label} property '{name}' has an unresolved or invalid object reference {target}.");
                    continue;
                }
            }
            if (runtime == "trigger_camera_lock" && key is "minimumx" or "minimumy" or "maximumx" or "maximumy")
                value = JsonValue.Create(Position(Number(value) + (key.EndsWith('x') ? item.OffsetX : item.OffsetY)));

            // The generic loader rejects unknown properties. Keep designer-only fields in the archived
            // layer, without leaking them into the compiled runtime property bag.
            if (!builtin && schema != null)
            {
                var candidate = JsonSerializer.SerializeToElement(new Dictionary<string, JsonNode?> { [name] = value });
                if (EntitySchema.ReadProperties(schema, candidate, rejectUnknown: false).Count == 0)
                {
                    Warn($"{item.Label} property '{name}' is not editable on '{runtime}'. Retained in metadata only.");
                    continue;
                }
            }
            string authored = runtime == "trigger_checkpoint" && key == "id" ? "id" : name;
            entity.Properties[authored] = value?.DeepClone();
        }
        if (runtime == "trigger_checkpoint")
        {
            if (!int.TryParse(entity.Properties["id"]?.ToString(), CultureInfo.InvariantCulture, out int pointId) ||
                pointId < 0 || pointId >= project.Checkpoints.Count)
                throw new InvalidDataException($"{item.Label} requires a valid checkpoint id or checkpoint object reference.");
            entity.Properties["id"] = pointId;
        }
    }

    private bool TryParent(int owner, int target)
    {
        int ancestor = target;
        while (ancestor != owner)
        {
            if (!parents.TryGetValue(ancestor, out ancestor))
                return parents.TryAdd(owner, target);
        }
        return false;
    }

    private void ReadOutputs(Placement placement, string? eventName, JsonNode? value)
    {
        // Accept Tiled class properties, or JSON text when no .tiled-project custom types are available.
        if (value is JsonValue text && text.TryGetValue<string>(out string? json))
        {
            try
            {
                value = eventName != null && !json.TrimStart().StartsWith('{') && !json.TrimStart().StartsWith('[')
                    ? SourceAction(json) : JsonNode.Parse(json);
            }
            catch (JsonException)
            {
                Warn($"{placement.Item.Label} has invalid {eventName ?? "outputs"} JSON. Retained in metadata only.");
                return;
            }
        }
        if (value is JsonArray array)
        {
            foreach (var node in array) Add(node);
        }
        else Add(value);

        void Add(JsonNode? node)
        {
            if (node is not JsonObject action)
            {
                Warn($"{placement.Item.Label} has a non-object {eventName ?? "output"}. Retained in metadata only.");
                return;
            }
            string output = eventName ?? Text(action["output"]);
            string input = Text(action["input"]);
            string target = action["target"] is JsonValue id && id.TryGetValue<int>(out int objectId)
                ? objectId > 0 && placements.TryGetValue(objectId, out var targetEntity) ? targetEntity.Entity.Id.ToString() : ""
                : Text(action["target"]);
            if (string.IsNullOrWhiteSpace(output) || string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(target) ||
                EntitySelector.IsProcedural(target) && !EntitySelector.IsKnownProcedural(target))
            {
                Warn($"{placement.Item.Label} has an incomplete '{output}' output or unresolved target. Retained in metadata only.");
                return;
            }
            double delay = Number(action["delay"]);
            int? limit = action["maxFireCount"] is { } count ? Integer(count) : null;
            string parameter = Text(action["parameter"]);
            if (delay is < 0 or > 86400 || limit is 0 or < -1 || parameter.Length > 16384)
                throw new InvalidDataException($"{placement.Item.Label} has invalid '{output}' output settings.");
            if (++outputCount > 4096)
                throw new InvalidDataException("Tiled map exceeds the 4096 output limit.");
            placement.Entity.Outputs.Add(new()
            {
                Id = Identity(placement.Item.Id, placement.Entity.Outputs.Count + 1),
                Output = output, Input = input, Target = target, Delay = delay, Parameter = parameter,
                Once = Flag(action["once"]), MaxFireCount = limit, OverrideParameter = Flag(action["overrideParameter"])
            });
        }
    }

    // Match EntityOutputSystem.AddOutput action syntax without executing a runtime input.
    private static JsonObject? SourceAction(string text)
    {
        if (text.Length > 16384) return null;
        var fields = text.Contains((char) 27) ? text.Split((char) 27) : text.Replace(':', ',').Split(',');
        if (fields.Length > 5) return null;
        string Field(int index) => index < fields.Length ? fields[index] : "";
        double delay = 0;
        int limit = -1;
        if (Field(3).Length != 0 && !double.TryParse(Field(3), NumberStyles.Float, CultureInfo.InvariantCulture, out delay) ||
            Field(4).Length != 0 && !int.TryParse(Field(4), NumberStyles.Integer, CultureInfo.InvariantCulture, out limit))
            return null;
        return new()
        {
            ["target"] = Field(0), ["input"] = Field(1).Length == 0 ? "Use" : Field(1), ["parameter"] = Field(2),
            ["delay"] = delay, ["maxFireCount"] = limit == 0 ? -1 : limit
        };
    }

    private Guid Identity(int id, int output)
    {
        string key = FormattableString.Invariant($"XSharp/Tiled/{project.Name}/{id}/{output}");
        return new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(key)).AsSpan(0, 16));
    }

    private static string Text(JsonNode? value, string fallback = "") =>
        value == null ? fallback : value is JsonValue scalar && scalar.TryGetValue<string>(out var text)
            ? text : throw new InvalidDataException("Expected a string in a Tiled object.");

    private static int Integer(JsonNode? value) =>
        value is JsonValue scalar && scalar.TryGetValue<int>(out int number)
            ? number : throw new InvalidDataException("Expected an integer in a Tiled object.");

    private static double Number(JsonNode? value, double fallback = 0) =>
        value == null ? fallback : value is JsonValue scalar && scalar.TryGetValue<double>(out double number) && double.IsFinite(number)
            ? number : throw new InvalidDataException("Expected a finite number in a Tiled object.");

    private static bool Flag(JsonNode? value, bool fallback = false) =>
        value == null ? fallback : value is JsonValue scalar && scalar.TryGetValue<bool>(out bool flag)
            ? flag : throw new InvalidDataException("Expected a boolean in a Tiled object.");

    private static double Position(double value) =>
        double.IsFinite(value) && System.Math.Abs(value) <= 65536 ? value
            : throw new InvalidDataException("Tiled object position is outside the engine coordinate range.");
}
