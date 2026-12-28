using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

/// <summary>The property grid uses symbolic planes. Entity data retains the
/// numeric Layer property, including zero for an explicit low-priority plane.</summary>
public static class SpriteLayerEditor
{
    private const string Key = nameof(Sprite.Layer);

    public static bool Supports(ProjectEntity entity, EntityClassDefinition? definition, EntityClassSchema? schema)
    {
        if (definition?.KeyValues.Any(k => k.Name.Equals(Key, StringComparison.OrdinalIgnoreCase)) == true)
            return false;
        if ((definition?.RuntimeClass ?? entity.ClassName) is "original_object" or "prop_sprite") return true;
        return schema != null && typeof(Sprite).IsAssignableFrom(schema.Type)
            && !typeof(HUD).IsAssignableFrom(schema.Type) && !typeof(Player).IsAssignableFrom(schema.Type);
    }

    public static bool PreviewAboveHighTiles(LevelProject project, ProjectEntity entity)
    {
        var definition = project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName);
        var layer = EntityClassKeyValues.EffectiveProperty(entity, definition, Key);
        if (layer != null) return layer.ToString() == "1";
        return string.Equals(project.Metadata["actorLayer"]?.ToString(), nameof(SpriteLayerMode.AboveHighTiles),
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsLayer(string name) => name.Equals(Key, StringComparison.OrdinalIgnoreCase);

    public static SpriteLayerMode Read(ProjectEntity entity)
    {
        var node = entity.Properties.FirstOrDefault(pair => IsLayer(pair.Key)).Value;
        return node?.ToString() switch
        {
            null => SpriteLayerMode.Automatic,
            "0" => SpriteLayerMode.BehindHighTiles,
            "1" => SpriteLayerMode.AboveHighTiles,
            _ => throw new InvalidDataException("Sprite Layer must be 0 or 1.")
        };
    }

    public static void Set(MapDocument document, Guid id, SpriteLayerMode mode)
    {
        document.UpdateEntity(id, entity =>
        {
            foreach (string key in entity.Properties.Select(p => p.Key).Where(IsLayer).ToArray())
                entity.Properties.Remove(key);
            if (mode != SpriteLayerMode.Automatic)
                entity.Properties[Key] = mode switch
                {
                    SpriteLayerMode.BehindHighTiles => 0,
                    SpriteLayerMode.AboveHighTiles => 1,
                    _ => throw new ArgumentOutOfRangeException(nameof(mode))
                };
        }, "Change sprite layer");
    }

    internal static void MergeLayer(System.Text.Json.Nodes.JsonObject output, ProjectEntity entity, EntityClassDefinition? definition)
    {
        var keys = output.Select(pair => pair.Key).Where(IsLayer).ToArray();
        if (keys.Length < 2) return;
        var value = EntityClassKeyValues.EffectiveProperty(entity, definition, Key);
        foreach (string key in keys) output.Remove(key);
        output[Key] = value?.DeepClone();
    }
}
