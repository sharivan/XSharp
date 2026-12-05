using System.ComponentModel;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Editor;

/// <summary>Configuration snapshots from constructor defaults; never calls OnCreate, precache or Spawn.</summary>
internal static class EntityDefaultValues
{
    private static readonly ConcurrentDictionary<Type, Dictionary<string, JsonNode?>> cache = new();
    internal static bool TryGet(EntityClassSchema? schema, PropertyInfo? property, out JsonNode? value)
    {
        value = null; if (schema == null || property == null) return false;
        if (property.GetCustomAttribute<DefaultValueAttribute>() is { } attribute) { value = Node(attribute.Value); return true; }
        var defaults = cache.GetOrAdd(schema.Type, type =>
        {
            var result = new Dictionary<string, JsonNode?>();
            object? prototype;
            try { prototype = Activator.CreateInstance(type); } catch { return result; }
            if (prototype == null) return result;
            foreach (var field in EntitySchema.Describe(type.Name, type).Properties)
                try { result[field.Name] = Node(field.GetValue(prototype)); }
                catch (Exception error) when (error is TargetInvocationException or NullReferenceException || XSharp.LevelEditing.ProjectDiagnostics.Recoverable(error)) { }
            return result;
        });
        if (!defaults.TryGetValue(property.Name, out value)) return false;
        value = value?.DeepClone(); return true;
    }
    private static JsonNode? Node(object? value) => value switch
    {
        null => null,
        Enum enumeration => JsonValue.Create(enumeration.ToString()),
        FixedSingle number => JsonValue.Create(number.DoubleValue),
        FixedDouble number => JsonValue.Create(number.DoubleValue),
        Vector vector => new JsonObject { ["x"] = vector.X.DoubleValue, ["y"] = vector.Y.DoubleValue },
        Box box => new JsonObject { ["origin"] = Node(box.Origin), ["mins"] = Node(box.Mins), ["maxs"] = Node(box.Maxs) },
        Entity => null,
        _ => JsonSerializer.SerializeToNode(value, value.GetType())
    };
}
