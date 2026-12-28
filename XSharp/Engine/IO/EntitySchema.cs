using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

public sealed record EntityClassSchema(string ClassName, Type Type, IReadOnlyList<PropertyInfo> Properties,
    IReadOnlyList<(string Name, MethodInfo Method)> Inputs, IReadOnlyList<(string Name, EventInfo Event)> Outputs);
public sealed record EntityDataReference(string Target, Type Type);

/// <summary>Shared engine/editor schema. Only declared inputs/outputs and safe, writable data properties are exposed.</summary>
public static class EntitySchema
{
    public static IEnumerable<string> BuiltinClassNames => LevelEntityLoader.FactoryClassNames.Concat(new[]
    { "ambient_generic", "logic_script", "point_console", "original_object", "boss_door", "trigger_change_dynamic_property", "trigger_checkpoint", "trigger_camera_lock" });
    private static readonly HashSet<string> RuntimeState = new(StringComparer.OrdinalIgnoreCase)
    { "Index", "Alive", "Dead", "Spawning", "MarkedToRemove", "CurrentStateID", "FrameCounter" };
    public static IReadOnlyList<EntityClassSchema> Classes(IEnumerable<Assembly> assemblies = null)
    {
        var result = new List<EntityClassSchema>();
        foreach (var assembly in assemblies ?? AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly != typeof(Entity).Assembly && !assembly.GetReferencedAssemblies().Any(a => a.Name == typeof(Entity).Assembly.GetName().Name))
                continue;
            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
            foreach (var type in types.Where(t => !t.IsAbstract && typeof(Entity).IsAssignableFrom(t) && t.GetConstructor(Type.EmptyTypes) != null))
                if (type.GetCustomAttribute<EntityAttribute>(false) is { } attribute)
                    result.Add(Describe(attribute.ClassName ?? type.Name, type));
        }
        return result.OrderBy(c => c.ClassName, StringComparer.Ordinal).ToArray();
    }
    // Only the member lists depend on the CLR type. Map aliases are caller-specific,
    // and a collectible plugin must be free to unload along with its schema.
    private static readonly ConditionalWeakTable<Type, EntityClassSchema> schemas = new();

    public static EntityClassSchema Describe(string name, Type type)
    {
        var schema = schemas.GetValue(type, BuildSchema);
        return schema.ClassName == name ? schema : schema with { ClassName = name };
    }

    private static EntityClassSchema BuildSchema(Type type)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
        var properties = type.GetProperties(flags)
            .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true && p.SetMethod?.IsPublic == true
                && p.GetCustomAttribute<NotStartupableAttribute>() == null && !RuntimeState.Contains(p.Name) && Supported(p.PropertyType))
            .DistinctBy(p => p.Name).OrderBy(p => p.Name, StringComparer.Ordinal).ToList();
        var inputs = new List<(string, MethodInfo)>();
        foreach (var method in type.GetMethods(flags))
            if (method.GetCustomAttribute<InputAttribute>(true) is { } input)
                inputs.Add((input.Name ?? method.Name, method));
        var outputs = new List<(string, EventInfo)>();
        foreach (var evt in type.GetEvents(flags))
            if (evt.GetCustomAttribute<OutputAttribute>(true) is { } output)
                outputs.Add((output.Name ?? evt.Name, evt));
        return new(type.Name, type, properties.AsReadOnly(), inputs.AsReadOnly(), outputs.AsReadOnly());
    }

    public static bool Supported(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type == typeof(ushort[]) || type.IsEnum || type == typeof(string) || type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte) || type == typeof(short) || type == typeof(ushort)
            || type == typeof(int) || type == typeof(uint) || type == typeof(long) || type == typeof(ulong) || type == typeof(float) || type == typeof(double)
            || type == typeof(FixedSingle) || type == typeof(FixedDouble) || type == typeof(Vector) || type == typeof(Box)
            || type == typeof(XSharp.Math.Geometry.Vector2) || typeof(Entity).IsAssignableFrom(type);
    }
    public static object ConvertValue(JsonElement value, Type type)
    {
        Type nullable = Nullable.GetUnderlyingType(type);
        if (value.ValueKind == JsonValueKind.Null && (nullable != null || type == typeof(string) || type == typeof(ushort[]) || typeof(Entity).IsAssignableFrom(type)))
            return null;
        type = nullable ?? type;
        if (!Supported(type))
            throw new InvalidDataException("Unsupported entity data type: " + type.Name);
        if (type == typeof(ushort[]))
        {
            if (value.ValueKind != JsonValueKind.Array || value.GetArrayLength() > 4096)
                throw new InvalidDataException("Expected a bounded array of unsigned 16-bit values.");
            return value.EnumerateArray().Select(element => (ushort)ConvertValue(element, typeof(ushort))).ToArray();
        }
        string text = value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();
        if (type == typeof(string))
            return text;
        if (typeof(Entity).IsAssignableFrom(type))
            return string.IsNullOrWhiteSpace(text) ? null : new EntityDataReference(Guid.TryParse(text, out var id) ? "@" + id.ToString("N") : text, type);
        if (type == typeof(XSharp.Math.Geometry.Vector2))
        {
            var vector = JsonLevelLoader.Position(value);
            return new XSharp.Math.Geometry.Vector2((float) vector.X, (float) vector.Y);
        }
        if (type == typeof(Vector))
            return JsonLevelLoader.Position(value);
        if (type == typeof(Box))
            return JsonLevelLoader.Bounds(value);
        if (type == typeof(bool))
            return text switch
            {
                "1" => true,
                "0" => false,
                _ => bool.Parse(text)
            };
        if (type.IsEnum)
        {
            object parsed = Enum.Parse(type, text, true);
            if (!type.IsDefined(typeof(FlagsAttribute), false) && !Enum.IsDefined(type, parsed))
                throw new InvalidDataException("Invalid enum value.");
            return parsed;
        }
        if (type == typeof(FixedSingle) || type == typeof(FixedDouble) || type == typeof(float) || type == typeof(double))
        {
            double number = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
            if (!double.IsFinite(number) || (type == typeof(FixedSingle) || type == typeof(FixedDouble)) && System.Math.Abs(number) > 1000000)
                throw new InvalidDataException("Entity number is not finite or exceeds fixed-point limits.");
            if (type == typeof(FixedSingle))
                return (FixedSingle) number;
            if (type == typeof(FixedDouble))
                return (FixedDouble) number;
            if (type == typeof(float))
            {
                float single = (float) number;
                if (!float.IsFinite(single))
                    throw new InvalidDataException("Entity number overflows single precision.");
                return single;
            }
            return number;
        }
        return Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
    }
    public static Dictionary<string, object> ReadProperties(EntityClassSchema schema, JsonElement properties, bool rejectUnknown = true)
    {
        var values = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (var entry in properties.EnumerateObject())
        {
            var property = schema.Properties.FirstOrDefault(p => p.GetCustomAttribute<PropertyAttribute>()?.Matches(p.Name, entry.Name)
                ?? p.Name.Equals(entry.Name, StringComparison.OrdinalIgnoreCase));
            if (property == null)
            {
                if (rejectUnknown)
                    throw new InvalidDataException($"Unknown or noneditable property '{entry.Name}' on '{schema.ClassName}'.");
                continue;
            }
            try
            {
                var value = ConvertValue(entry.Value, property.PropertyType);
                if (property.Name == nameof(Sprite.Layer) && typeof(Sprite).IsAssignableFrom(schema.Type)
                    && !typeof(Entities.HUD.HUD).IsAssignableFrom(schema.Type)
                    && (value is not int plane || plane < 0 || plane >= Consts.NUM_SPRITE_LAYERS))
                    throw new InvalidDataException($"Invalid sprite layer on '{schema.ClassName}'. Expected 0 or 1.");
                values[property.Name] = value;
            }
            catch (Exception e) when (e is FormatException or OverflowException or ArgumentException or InvalidOperationException)
            {
                throw new InvalidDataException($"Invalid '{entry.Name}' on '{schema.ClassName}': {e.Message}", e);
            }
        }
        return values;
    }
}
