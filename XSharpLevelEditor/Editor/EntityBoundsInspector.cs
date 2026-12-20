using System.ComponentModel;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.LevelEditing;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Editor;

internal sealed record EditableEntityBounds(string Key, bool WorldSpace, CameraRegion Region)
{
    internal static EditableEntityBounds? Read(ProjectEntity entity, EntityClassSchema? schema)
    {
        var properties = schema?.Properties.Where(p => p.PropertyType == typeof(Box)).ToArray() ?? [];
        if (properties.Length == 0) return null;
        foreach (string name in new[] { "boundingBox", "boudingBox", "Bounds", "Hitbox", "BoundingBox" })
        {
            var authored = entity.Properties.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
            var property = properties.FirstOrDefault(p => (p.GetCustomAttribute<PropertyAttribute>()?.Name ?? p.Name).Equals(name, StringComparison.OrdinalIgnoreCase));
            if (property == null && !(entity.ClassName.StartsWith("trigger_") && name is "boundingBox" or "boudingBox")) continue;
            JsonNode? node = authored.Value;
            if (node == null && !EntityDefaultValues.TryGet(schema, property, out node)) continue;
            if (node is not JsonObject) continue;
            var region = LevelSettingsEditor.Bounds(node);
            if (region.Width <= 0 || region.Height <= 0) continue;
            // Entity.Hitbox's public setter accepts world coordinates. Bounds (e.g. func_breakable) is local.
            bool world = !name.Equals("Bounds", StringComparison.OrdinalIgnoreCase);
            // An unsaved constructor default is centered at the origin of the prototype.
            if (!world || authored.Value == null) region = region with { X = region.X + entity.X, Y = region.Y + entity.Y };
            return new(authored.Key ?? name, world, region);
        }
        return null;
    }
    internal void Write(MapDocument document, Guid id, CameraRegion region)
    {
        document.UpdateEntity(id, entity => {
            if (!WorldSpace) region = region with { X = region.X - entity.X, Y = region.Y - entity.Y };
            if (Key is "boundingBox" or "boudingBox")
            {
                // The package compiler anchors these boxes at the entity position.
                entity.X = region.X;
                entity.Y = region.Y;
            }
            entity.Properties[Key] = LevelSettingsEditor.Box(region);
        }, "Resize entity hitbox");
    }
}

[TypeConverter(typeof(ExpandableObjectConverter))]
internal sealed class EntityBoundsInspector(MapDocument document, Guid id, EntityClassSchema? schema) : CustomTypeDescriptor
{
    private readonly MapDocument document = document;
    private readonly Guid id = id;
    private EditableEntityBounds Bounds => EditableEntityBounds.Read(document.Project.Entities.Single(e => e.Id == id), schema)!;
    public override string ToString() => "World bounds; drag the handles with Select";
    public override object GetPropertyOwner(PropertyDescriptor? pd) => this;
    public override PropertyDescriptorCollection GetProperties() => GetProperties([]);
    public override PropertyDescriptorCollection GetProperties(Attribute[]? attributes) => new(new[] { "X", "Y", "Width", "Height" }.Select(n => (PropertyDescriptor)new Field(this, n)).ToArray());
    private sealed class Field(EntityBoundsInspector owner, string name) : PropertyDescriptor(name, [new RefreshPropertiesAttribute(RefreshProperties.All)])
    {
        public override Type ComponentType => typeof(EntityBoundsInspector);
        public override Type PropertyType => typeof(double);
        public override bool IsReadOnly => false;
        public override bool CanResetValue(object component) => false;
        public override bool ShouldSerializeValue(object component) => false;
        public override void ResetValue(object component) { }
        public override object GetValue(object? component) => Name switch { "X" => owner.Bounds.Region.X, "Y" => owner.Bounds.Region.Y, "Width" => owner.Bounds.Region.Width, _ => owner.Bounds.Region.Height };
        public override void SetValue(object? component, object? value)
        {
            double number = Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture); var bounds = owner.Bounds; var r = bounds.Region;
            r = Name switch { "X" => r with { X = number }, "Y" => r with { Y = number }, "Width" => r with { Width = number }, _ => r with { Height = number } };
            bounds.Write(owner.document, owner.id, r); OnValueChanged(component, EventArgs.Empty);
        }
    }
}
