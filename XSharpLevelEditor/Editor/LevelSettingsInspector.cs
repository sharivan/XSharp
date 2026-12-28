using System.ComponentModel;
using System.Globalization;
using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed record SettingsSelection(string Kind, int Checkpoint = -1, Guid? Trigger = null);

/// <summary>Expandable, typed settings over live document paths, never detached JSON text.</summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
internal sealed class LevelSettingsInspector(MapDocument document, SettingsSelection selection, string[]? path = null, CameraPreview? cameraPreview = null) : CustomTypeDescriptor
{
    private readonly CameraPreview cameraPreview = cameraPreview ?? new();
    private readonly MapDocument document = document;
    private readonly SettingsSelection selection = selection;
    private readonly string[] path = path ?? [];
    private JsonObject Root(LevelProject project)
    {
        return selection.Kind switch
        {
            "checkpoint" => project.Checkpoints[selection.Checkpoint]!.AsObject(),
            "trigger" => project.Entities.Single(e => e.Id == selection.Trigger).Properties,
            _ => project.Metadata
        };
    }

    private JsonNode? Node => path.Aggregate((JsonNode?) Root(document.Project), (node, key) => node is JsonArray array ? array[int.Parse(key)] : node?[key]);
    private JsonObject Object(LevelProject project)
    {
        JsonNode node = Root(project);
        foreach (string key in path)
        {
            if (node is JsonArray array)
                node = array[int.Parse(key)]!;
            else
            {
                node[key] ??= key is "spawn" or "camera" or "background" or "forceBackground" or "origin" or "mins" or "maxs" ? ProjectTemplate.Position(0, 0) : new JsonObject();
                node = node[key]!;
            }
        }
        return node.AsObject();
    }
    public override string ToString()
    {
        return Node == null ? "Not configured (expand to edit)" : "Expand to edit";
    }

    public override object GetPropertyOwner(PropertyDescriptor? pd)
    {
        return this;
    }

    public override PropertyDescriptorCollection GetProperties()
    {
        return GetProperties([]);
    }

    public override PropertyDescriptorCollection GetProperties(Attribute[]? attributes)
    {
        if (Node is JsonArray array)
            return new(Enumerable.Range(0, array.Count).Select(i => (PropertyDescriptor) new Field(this, i.ToString(), typeof(LevelSettingsInspector), "Points")).ToArray());
        var known = new Dictionary<string, Type>(StringComparer.Ordinal);
        void Add(Type type, params string[] keys)
        {
            foreach (string key in keys)
                known[key] = type;
        }
        string last = path.LastOrDefault() ?? "";
        if (path.Length == 0)
        {
            if (selection.Kind == "metadata")
            {
                Add(typeof(string), "Project name", "id");
                Add(typeof(OriginalGame), "game");
                Add(typeof(ushort), "stageId");
                Add(typeof(bool), "nativeControllers");
                Add(typeof(SpriteLayerMode), "playerLayer", "actorLayer");
                Add(typeof(LevelSettingsInspector), "spawn", "camera", "music");
            }
            else if (selection.Kind == "checkpoint")
            {
                Add(typeof(int), "id");
                Add(typeof(LevelSettingsInspector), "spawn", "camera", "boundingBox", "background", "forceBackground");
                Add(typeof(uint), "scroll");
                Add(typeof(byte), "teleportCollisionDelay");
                Add(typeof(SpriteLayerMode), "playerLayer");
            }
            if (selection.Kind == "trigger") Add(typeof(CameraLimitsInspector), "Camera limits");
            if (selection.Kind != "trigger")
                Add(typeof(int), "objectTile", "backgroundTile", "palette");
        }
        else if (last == "music")
        {
            Add(typeof(string), "name", "file");
            Add(typeof(double), "stopTime", "loopTime");
        }
        else if (last is "boundingBox" or "boudingBox")
            Add(typeof(LevelSettingsInspector), "origin", "mins", "maxs");
        else if (last is "spawn" or "camera" or "background" or "forceBackground" or "origin" or "mins" or "maxs" || path.FirstOrDefault() == "extensions")
            Add(typeof(double), "x", "y");
        if (Node is JsonObject obj)
            foreach (var entry in obj)
                if (!known.ContainsKey(entry.Key))
                    known[entry.Key] = entry.Value is JsonObject or JsonArray ? typeof(LevelSettingsInspector)
                    : entry.Value is JsonValue value && value.TryGetValue<bool>(out _) ? typeof(bool)
                    : entry.Value is JsonValue numeric && numeric.TryGetValue<double>(out _) ? typeof(double) : typeof(string);
        return new(known.Select(k => (PropertyDescriptor) new Field(this, k.Key, k.Value,
            k.Value == typeof(SpriteLayerMode) ? "Sprite layers" : path.Length != 0 ? last : k.Key is "objectTile" or "backgroundTile" or "palette" ? "Resource selectors" : "Settings")).ToArray());
    }
    internal sealed class Field(LevelSettingsInspector owner, string key, Type type, string category)
        : PropertyDescriptor(key, [new CategoryAttribute(category), new DescriptionAttribute(owner.selection.Kind == "trigger" && key is "boundingBox" or "boudingBox" ? "Trigger activation area. Camera world limits are configured separately under Camera limits." : Help(key)), new RefreshPropertiesAttribute(RefreshProperties.All)])
    {
        private readonly string key = key;
        private static string Help(string key)
        {
            return key switch
            {
                "file" => "Sound-root-relative WAV, FLAC or MP3 path. Setting a file enables level music. Reset music to remove it.",
                "stopTime" => "Playback end in seconds; -1 uses the full sound asset.",
                "loopTime" => "Loop start in seconds; -1 uses the audio engine default.",
                "boundingBox" => "Camera world limits = origin + mins/maxs. Use CameraBounds on the map to move/resize them.",
                "playerLayer" => "Player plane relative to high-priority tiles. Automatic inherits the level, then the stage and scene. Checkpoints override the level.",
                "actorLayer" => "World sprites other than the player and HUD. Automatic keeps each actor's own plane. Individual placements can override this setting.",
                "nativeControllers" => "Enable original-game stage controllers. Disable for an independent custom level.",
                "Project name" => "Name saved in the source project and runtime level.",
                _ => "Reset removes this optional override. Unedited imported fields are preserved."
            };
        }

        public override string DisplayName => key switch
        {
            "playerLayer" => "Player layer",
            "actorLayer" => "Actor layer",
            _ => base.DisplayName
        };
        public override Type ComponentType => typeof(LevelSettingsInspector);
        public override object? GetEditor(Type editorBaseType)
        {
            return key == "file" && owner.path.SequenceEqual(new[] { "music" }) && editorBaseType == typeof(System.Drawing.Design.UITypeEditor)
            ? new MusicAssetEditor(owner.document) : base.GetEditor(editorBaseType);
        }

        public override Type PropertyType => type;
        public override bool IsReadOnly => key is "version" or "sourceSha1" or "nativeRecord" || key == "id" && owner.selection.Kind == "checkpoint";
        public override bool CanResetValue(object component)
        {
            return !IsReadOnly && key is not ("Project name" or "Camera limits");
        }

        public override bool ShouldSerializeValue(object component)
        {
            return false;
        }

        public override object? GetValue(object? component)
        {
            if (key == "Camera limits") return new CameraLimitsInspector(owner.document, owner.selection.Trigger!.Value, owner.cameraPreview);
            if (key == "Project name")
                return owner.document.Project.Name;
            if (type == typeof(LevelSettingsInspector))
                return new LevelSettingsInspector(owner.document, owner.selection, [.. owner.path, key], owner.cameraPreview);
            var node = owner.Node?[key];
            if (type == typeof(string))
                return node?.ToString() ?? "";
            if (type == typeof(SpriteLayerMode))
                return node == null ? SpriteLayerMode.Automatic : SpriteLayers.Parse(node.ToString());
            if (type == typeof(OriginalGame))
                return Enum.Parse<OriginalGame>(node?.ToString() ?? "X1", true);
            if (type == typeof(bool))
                return node?.GetValue<bool>() ?? key == "nativeControllers";
            double fallback = key is "stopTime" or "loopTime" ? -1 : 0;
            return Convert.ChangeType(LevelSettingsEditor.Number(node, fallback), type, CultureInfo.InvariantCulture);
        }
        public override void SetValue(object? component, object? value)
        {
            if (IsReadOnly)
                return;
            LevelSettingsEditor.Edit(owner.document, "Edit level " + key, project =>
            {
                if (key == "Project name")
                {
                    project.Name = Convert.ToString(value) ?? "";
                    return;
                }
                var obj = owner.Object(project);
                if (value is SpriteLayerMode.Automatic)
                {
                    obj.Remove(key);
                    return;
                }
                JsonNode? node = type.IsEnum ? JsonValue.Create(value?.ToString()) : System.Text.Json.JsonSerializer.SerializeToNode(value, type);
                if (node is JsonValue numeric && numeric.TryGetValue<double>(out double n) && !double.IsFinite(n))
                    throw new InvalidDataException("A finite number is required.");
                obj[key] = node;
                if (owner.selection.Trigger is Guid cameraLock && owner.path.FirstOrDefault() == "extensions")
                {
                    var entity = project.Entities.Single(e => e.Id == cameraLock);
                    // Editing a legacy handle explicitly chooses its axis/sign.
                    foreach (var name in entity.Properties.Select(p => p.Key).Where(k =>
                        k.Equals("MinimumX", StringComparison.OrdinalIgnoreCase) ||
                        k.Equals("MaximumX", StringComparison.OrdinalIgnoreCase) ||
                        k.Equals("MinimumY", StringComparison.OrdinalIgnoreCase) ||
                        k.Equals("MaximumY", StringComparison.OrdinalIgnoreCase)).ToArray())
                        entity.Properties.Remove(name);
                    LevelSettingsEditor.ApplyCameraLimits(project, cameraLock, owner.cameraPreview.SelectedLock(project, entity), owner.cameraPreview.Width, owner.cameraPreview.Height);
                }
                if (owner.selection.Trigger is Guid id && owner.path.Length == 2 && owner.path[1] == "origin" && owner.path[0] is "boundingBox" or "boudingBox")
                {
                    var entity = project.Entities.Single(e => e.Id == id);
                    entity.X = LevelSettingsEditor.Number(obj["x"]);
                    entity.Y = LevelSettingsEditor.Number(obj["y"]);
                }
            });
            OnValueChanged(component, EventArgs.Empty);
        }
        public override void ResetValue(object component)
        {
            LevelSettingsEditor.Edit(owner.document, "Reset level " + key, project => owner.Object(project).Remove(key));
        }
    }
}
