using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>PropertyGrid descriptors edit the document instead of detached UI state.</summary>
internal sealed class EntityInspector(MapDocument document, Guid id, EntityClassSchema? schema, CameraPreview? cameraPreview = null) : CustomTypeDescriptor
{
    private readonly MapDocument document = document;
    private readonly Guid id = id;
    private bool TryDefault(string name, PropertyInfo? property, out JsonNode? value)
    {
        var definition = document.Project.EntityClasses.FirstOrDefault(c => c.Name == Entity.ClassName);
        var authored = definition?.Defaults.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (authored.HasValue && authored.Value.Key != null) { value = authored.Value.Value?.DeepClone(); return true; }
        if (name == "targetname") { value = JsonValue.Create(""); return true; }
        return EntityDefaultValues.TryGet(schema, property, out value);
    }
    private ProjectEntity Entity => document.Project.Entities.Single(e => e.Id == id);
    private string PropertyKey(PropertyInfo property)
    {
        if (Entity.ClassName == "trigger_change_dynamic_property" && property.Name == "Property")
            return "prop";
        var metadata = property.GetCustomAttribute<PropertyAttribute>();
        if (metadata?.Alias is string alias &&
            Entity.Properties.Any(p => p.Key.Equals(alias, StringComparison.OrdinalIgnoreCase)))
            return alias;
        return metadata?.Name ?? property.Name;
    }
    public override string GetClassName()
    {
        return Entity.ClassName;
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
        var fields = new List<PropertyDescriptor>
        {
            new Field(this, "ClassName", "Identity", null, true), new Field(this, "Id", "Identity", null, true),
            new Field(this, "X", "Position", typeof(double)), new Field(this, "Y", "Position", typeof(double)),
            new Field(this, "targetname", "Identity", typeof(string))
        };
        var existing = Entity.Properties.Select(p => p.Key).Where(k => !k.Equals("origin", StringComparison.OrdinalIgnoreCase) && !k.Equals("targetname", StringComparison.OrdinalIgnoreCase)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (Entity.ClassName == "trigger_camera_lock")
        {
            fields.Add(new NestedField("Camera limits", typeof(CameraLimitsInspector), () => new CameraLimitsInspector(document, id, cameraPreview ?? new())));
            fields.Add(new NestedField("Extensions", typeof(LevelSettingsInspector), () => new LevelSettingsInspector(document, new("trigger", Trigger: id), ["extensions"], cameraPreview)));
            existing.Remove("extensions");
        }
        if (EditableEntityBounds.Read(Entity, schema) != null)
            fields.Add(new NestedField("Editable hitbox", typeof(EntityBoundsInspector), () => new EntityBoundsInspector(document, id, schema)));
        var definition = document.Project.EntityClasses.FirstOrDefault(c => c.Name == Entity.ClassName);
        foreach (var key in definition?.KeyValues ?? [])
        {
            fields.Add(new KeyValueField(this, definition!, key));
            existing.Remove(key.Name);
        }
        if (Entity.ClassName == "ambient_generic")
            existing.UnionWith(["file", "name"]);
        foreach (var property in schema?.Properties ?? [])
        {
            if (property.Name is "Subtype" or "Subid" or "NativeEventPlacement")
                continue;
            if (property.Name is "Direction" or "DefaultDirection" && definition?.KeyValues.Any(k => k.Name == "facing") == true)
                continue;
            if (property.Name == "UpsideDown" && definition?.KeyValues.Any(k => k.Name == "upside_down") == true)
                continue;
            string key = PropertyKey(property);
            if (definition?.KeyValues.Any(k => k.Name.Equals(key, StringComparison.OrdinalIgnoreCase)) == true)
                continue;
            if (!key.Equals("origin", StringComparison.OrdinalIgnoreCase) && !key.Equals("targetname", StringComparison.OrdinalIgnoreCase)
                && !(Entity.ClassName == "ambient_generic" && property.Name == "SoundName"))
                existing.Add(key);
        }
        if ((definition?.RuntimeClass ?? Entity.ClassName) == "prop_sprite")
        {
            existing.Remove(SpriteAnimationField.AssetKey);
            existing.Remove(SpriteAnimationField.TagKey);
            var asset = new SpriteAnimationField(document, id, tag: false);
            if (asset.GetValue(this) is string { Length: > 0 })
            {
                existing.Remove(nameof(Sprite.CurrentAnimationName));
                existing.Remove(nameof(Sprite.CurrentAnimationIndex));
                existing.Remove(nameof(Sprite.InitialAnimationName));
                existing.Remove(nameof(Sprite.PaletteName));
            }
            fields.Add(asset);
            fields.Add(new SpriteAnimationField(document, id, tag: true));
        }
        if (SpriteLayerEditor.Supports(Entity, definition, schema))
        {
            existing.Remove(nameof(Sprite.Layer));
            fields.Add(new LayerField(this));
        }
        foreach (string key in existing.OrderBy(k => k))
        {
            var property = schema?.Properties.FirstOrDefault(p => PropertyKey(p).Equals(key, StringComparison.OrdinalIgnoreCase));
            Type? type = property?.PropertyType;
            bool present = Entity.Properties.Any(p => p.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            Type? choice = type == null ? null : Nullable.GetUnderlyingType(type) ?? type;
            fields.Add(new Field(this, key, "Properties", choice != null && (choice.IsEnum || choice == typeof(bool)) && (present || TryDefault(key, property, out _)) ? choice : typeof(string), property: property));
        }
        return new(fields.ToArray());
    }
    private sealed class LayerField(EntityInspector owner) : PropertyDescriptor(nameof(Sprite.Layer),
        [new CategoryAttribute("Rendering"), new DisplayNameAttribute("Sprite layer"),
         new DescriptionAttribute("Plane relative to high-priority tiles. Automatic inherits the class, map and sprite behavior."), RefreshPropertiesAttribute.All])
    {
        public override Type ComponentType => typeof(EntityInspector);
        public override Type PropertyType => typeof(SpriteLayerMode);
        public override bool IsReadOnly => false;
        public override object GetValue(object? component) => SpriteLayerEditor.Read(owner.Entity);
        public override bool CanResetValue(object component) => SpriteLayerEditor.Read(owner.Entity) != SpriteLayerMode.Automatic;
        public override bool ShouldSerializeValue(object component) => CanResetValue(component);
        public override void ResetValue(object component) => SetValue(component, SpriteLayerMode.Automatic);
        public override void SetValue(object? component, object? value)
        {
            if (value is not SpriteLayerMode mode) return;
            SpriteLayerEditor.Set(owner.document, owner.id, mode);
            OnValueChanged(component, EventArgs.Empty);
        }
    }

    private sealed class NestedField(string name, Type type, Func<object> get) : PropertyDescriptor(name, [new CategoryAttribute("Geometry"), new TypeConverterAttribute(typeof(ExpandableObjectConverter))])
    {
        public override Type ComponentType => typeof(EntityInspector);
        public override Type PropertyType => type;
        public override bool IsReadOnly => true;
        public override object GetValue(object? component) => get();
        public override bool CanResetValue(object component) => false;
        public override bool ShouldSerializeValue(object component) => false;
        public override void ResetValue(object component) { }
        public override void SetValue(object? component, object? value) { }
    }
    private sealed class ChoiceConverter(EntityKeyValueDefinition key) : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context)
        {
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context)
        {
            return true;
        }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context)
        {
            return new(key.Choices.Keys.ToArray());
        }
    }
    private sealed class KeyValueField(EntityInspector owner, EntityClassDefinition definition, EntityKeyValueDefinition key)
        : PropertyDescriptor(key.Name, [new CategoryAttribute("Behavior"), new DescriptionAttribute(key.Description)])
    {
        public override Type ComponentType => typeof(EntityInspector);
        public override Type PropertyType => key.Type == "bool" ? typeof(bool) : key.Type == "choice" ? typeof(string) : typeof(int);
        public override TypeConverter Converter => key.Type == "choice" ? new ChoiceConverter(key) : base.Converter;
        public override bool IsReadOnly => false;
        public override bool CanResetValue(object component) => ShouldSerializeValue(component) || owner.Entity.Properties.ContainsKey(key.Name);

        public override bool ShouldSerializeValue(object component)
        {
            var baseline = new ProjectEntity { ClassName = owner.Entity.ClassName };
            return !Equals(GetValue(component), EntityClassKeyValues.Value(baseline, definition, key));
        }

        public override object GetValue(object? component)
        {
            return EntityClassKeyValues.Value(owner.Entity, definition, key);
        }

        public override void SetValue(object? component, object? value)
        {
            var candidate = LevelProject.Clone(owner.Entity);
            candidate.Properties[key.Name] = System.Text.Json.JsonSerializer.SerializeToNode(value, PropertyType);
            _ = EntityClassKeyValues.RuntimeProperties(candidate, definition);
            owner.document.UpdateEntity(owner.id, e => e.Properties[key.Name] = candidate.Properties[key.Name]!.DeepClone());
        }
        public override void ResetValue(object component)
        {
            owner.document.UpdateEntity(owner.id, e => {
                e.Properties.Remove(key.Name);
                if (e.RuntimeProperties.ContainsKey("subid")) e.RuntimeProperties["subid"] = ((int)LevelSettingsEditor.Number(e.RuntimeProperties["subid"]) & ~key.Mask) | ((int)LevelSettingsEditor.Number(definition.Defaults["subid"]) & key.Mask);
            });
        }
    }
    private sealed class CheckpointChoices(MapDocument document, bool required) : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => required;
        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context) =>
            new(Enumerable.Range(0, document.Project.Checkpoints.Count)
                .Select(i => i.ToString(CultureInfo.InvariantCulture)).ToArray());
    }

    private sealed class Field(EntityInspector owner, string name, string category, Type? type, bool readOnly = false, PropertyInfo? property = null)
        : PropertyDescriptor(name, [new CategoryAttribute(category), new DescriptionAttribute(property == null ? name : property.PropertyType.Name + ". Reset removes the override and restores the engine default.")])
    {
        private readonly string name = name;
        private readonly KeyValuePair<string, JsonNode?> required = EditorCatalog.RequiredDefault(owner.Entity.ClassName, name);
        // Required adapter values have a placement preset (e.g. palette).
        // Bold text still compares with the engine property default (object tile).
        private JsonNode? PlacementValue => owner.document.Project.EntityClasses
            .FirstOrDefault(c => c.Name == owner.Entity.ClassName)?.Defaults
            .FirstOrDefault(p => p.Key.Equals(required.Key, StringComparison.OrdinalIgnoreCase)).Value ?? required.Value;
        private bool IsPointId => name == "id" && owner.Entity.ClassName == "trigger_checkpoint";
        public override string DisplayName => IsPointId ? "Checkpoint" : base.DisplayName;
        public override string Description => required.Key == null ? base.Description
            : $"Required map property. Reset restores the placement value ({PlacementValue}). Bold text shows differences from the engine default.";
        public override TypeConverter Converter => IsPointId || property?.PropertyType == typeof(Checkpoint)
            ? new CheckpointChoices(owner.document, IsPointId)
            : base.Converter;
        public override Type ComponentType => typeof(EntityInspector);
        public override object? GetEditor(Type editorBaseType)
        {
            if (!readOnly && editorBaseType == typeof(System.Drawing.Design.UITypeEditor) && type?.IsEnum == true && type.IsDefined(typeof(FlagsAttribute), false))
                return new FlagsEnumEditor(type);
            return !readOnly && editorBaseType == typeof(System.Drawing.Design.UITypeEditor)
            && EntityAudioAssets.IsAudioProperty(owner.Entity.ClassName, name, property) ? new EntityAudioAssetEditor(owner.document) : base.GetEditor(editorBaseType);
        }

        public override Type PropertyType => type ?? typeof(string);
        public override bool IsReadOnly => readOnly;
        public override bool CanResetValue(object component)
        {
            if (readOnly || IsPointId || name is "X" or "Y") return false;
            if (required.Key != null)
                return !owner.Entity.Properties.TryGetPropertyValue(required.Key, out var current)
                    || !JsonNode.DeepEquals(current, PlacementValue)
                    || owner.Entity.Properties.Any(p => p.Key != required.Key && p.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
            return owner.Entity.Properties.Any(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public override bool ShouldSerializeValue(object component)
        {
            if (readOnly || name is "X" or "Y") return false;
            var configured = owner.Entity.Properties.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (configured.Key == null) return false;
            if (!owner.TryDefault(name, property, out var baseline)) return true;
            return !Equals(Display(configured.Value), Display(baseline));
        }
        private object? Display(JsonNode? node)
        {
            if (node == null) return type == typeof(string) ? "" : null;
            if (type == typeof(bool)) return node.ToString() switch { "1" => true, "0" => false, var text => bool.Parse(text) };
            if (type == typeof(XSharp.Engine.Entities.Triggers.DynamicProperty))
            {
                string token = node.ToString().Trim().Replace("_", "");
                string? match = Enum.GetNames(type).FirstOrDefault(n => n.Replace("_", "").Equals(token, StringComparison.OrdinalIgnoreCase));
                return match == null ? node.ToString() : Enum.Parse(type, match);
            }
            if (type?.IsEnum == true) return Enum.Parse(type, node.ToString(), true);
            return node is JsonValue value && value.TryGetValue<string>(out var textValue) ? textValue : node.ToJsonString();
        }

        public override object? GetValue(object? component)
        {
            var entity = owner.Entity;
            if (name == "ClassName")
                return entity.ClassName;
            if (name == "Id")
                return entity.Id.ToString();
            if (name == "X")
                return entity.X;
            if (name == "Y")
                return entity.Y;
            var configured = entity.Properties.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (configured.Key != null) return Display(configured.Value);
            return owner.TryDefault(name, property, out var value) ? Display(value) : "<runtime default>";
        }
        public override void SetValue(object? component, object? value)
        {
            if (readOnly)
                return;
            if (name is "X" or "Y")
            {
                double n = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                if (!double.IsFinite(n) || System.Math.Abs(n) > 65536)
                    throw new ArgumentOutOfRangeException(name);
                owner.document.UpdateEntity(owner.id, e => e.MoveTo(name == "X" ? n : e.X, name == "Y" ? n : e.Y));
                return;
            }
            string text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            JsonNode? node;
            if (EntityAudioAssets.IsAudioProperty(owner.Entity.ClassName, name, property))
            {
                EntityAudioAssets.Apply(owner.document, owner.id, name, text);
                return;
            }
            Type? target = property?.PropertyType;
            Type? scalar = target == null ? null : Nullable.GetUnderlyingType(target) ?? target;
            if (IsPointId)
            {
                if (!ushort.TryParse(text, out ushort point) || point >= owner.document.Project.Checkpoints.Count)
                    throw new ArgumentOutOfRangeException(name);
                node = JsonValue.Create((int)point);
            }
            else if (scalar == typeof(bool))
                node = JsonValue.Create(Convert.ToBoolean(value, CultureInfo.InvariantCulture));
            else if (scalar?.IsEnum == true || target == typeof(string) || typeof(Entity).IsAssignableFrom(target ?? typeof(object)) || name == "targetname")
                node = JsonValue.Create(text);
            else
            {
                try
                {
                    node = JsonNode.Parse(text);
                }
                catch (JsonException) { node = JsonValue.Create(text); }
            }
            if (target != null)
            {
                using var json = JsonDocument.Parse(node?.ToJsonString() ?? "null");
                EntitySchema.ConvertValue(json.RootElement, target);
            }
            WriteValue(node, remove: false);
        }
        public override void ResetValue(object component)
        {
            if (!CanResetValue(component)) return;
            WriteValue(required.Key == null ? null : PlacementValue, remove: required.Key == null);
        }
        private void WriteValue(JsonNode? value, bool remove)
        {
            owner.document.UpdateEntity(owner.id, e =>
            {
                var keys = e.Properties.Select(p => p.Key).Where(k => k.Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray();
                string destination = required.Key ?? keys.FirstOrDefault() ?? name;
                foreach (string key in keys)
                    if (remove || key != destination)
                        e.Properties.Remove(key);
                if (!remove)
                    e.Properties[destination] = value?.DeepClone();
            });
        }
    }
}
