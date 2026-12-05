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
internal sealed class EntityInspector(MapDocument document, Guid id, EntityClassSchema? schema) : CustomTypeDescriptor
{
    private readonly MapDocument document = document;
    private readonly Guid id = id;
    private ProjectEntity Entity => document.Project.Entities.Single(e => e.Id == id);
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
            string key = property.GetCustomAttribute<PropertyAttribute>()?.Name ?? property.Name;
            if (definition?.KeyValues.Any(k => k.Name.Equals(key, StringComparison.OrdinalIgnoreCase)) == true)
                continue;
            if (!key.Equals("origin", StringComparison.OrdinalIgnoreCase) && !key.Equals("targetname", StringComparison.OrdinalIgnoreCase)
                && !(Entity.ClassName == "ambient_generic" && property.Name == "SoundName"))
                existing.Add(key);
        }
        foreach (string key in existing.OrderBy(k => k))
        {
            var property = schema?.Properties.FirstOrDefault(p => (p.GetCustomAttribute<PropertyAttribute>()?.Name ?? p.Name).Equals(key, StringComparison.OrdinalIgnoreCase));
            Type? type = property?.PropertyType;
            bool present = Entity.Properties.Any(p => p.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            Type? choice = type == null ? null : Nullable.GetUnderlyingType(type) ?? type;
            fields.Add(new Field(this, key, present ? "Configured properties" : "Engine defaults (unset)", choice != null && (choice.IsEnum || choice == typeof(bool)) ? choice : typeof(string), property: property));
        }
        return new(fields.ToArray());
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
        public override bool CanResetValue(object component)
        {
            return true;
        }

        public override bool ShouldSerializeValue(object component)
        {
            return false;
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
            owner.document.UpdateEntity(owner.id, e => e.Properties.Remove(key.Name));
        }
    }
    private sealed class Field(EntityInspector owner, string name, string category, Type? type, bool readOnly = false, PropertyInfo? property = null)
        : PropertyDescriptor(name, [new CategoryAttribute(category), new DescriptionAttribute(property == null ? name : property.PropertyType.Name + "; Reset removes the override and restores the engine default.")])
    {
        private readonly string name = name;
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
            return !readOnly && name is not "X" and not "Y";
        }

        public override bool ShouldSerializeValue(object component)
        {
            return false;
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
            var node = entity.Properties.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase)).Value;
            if (node == null)
                return type == typeof(string) ? "" : null;
            if (type == typeof(bool))
                return node.ToString() switch { "1" => true, "0" => false, var booleanText => bool.Parse(booleanText) };
            if (type?.IsEnum == true)
                return Enum.Parse(type, node.ToString(), true);
            return node is JsonValue value && value.TryGetValue<string>(out var text) ? text : node.ToJsonString();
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
                owner.document.UpdateEntity(owner.id, e => { if (name == "X") e.X = n; else e.Y = n; });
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
            if (scalar == typeof(bool))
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
            owner.document.UpdateEntity(owner.id, e => { string key = e.Properties.Select(p => p.Key).FirstOrDefault(k => k.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? name; e.Properties[key] = node?.DeepClone(); });
        }
        public override void ResetValue(object component)
        {
            owner.document.UpdateEntity(owner.id, e => { foreach (string key in e.Properties.Select(p => p.Key).Where(k => k.Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray()) e.Properties.Remove(key); });
        }
    }
}
