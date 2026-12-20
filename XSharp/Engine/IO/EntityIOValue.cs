using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

public enum EntityIOValueKind
{
    Void, Null, Data, EntityHandle
}

/// <summary>Serializable event payload. Entity identities are deliberately not serialized as CLR object graphs.</summary>
public sealed record EntityIOValue(EntityIOValueKind Kind, string Json = null, string Handle = null)
{
    public static EntityIOValue Void { get; } = new(EntityIOValueKind.Void);
    public static EntityIOValue Null { get; } = new(EntityIOValueKind.Null);
    public static EntityIOValue FromJson(string json)
    {
        return json == null ? Void : json == "null" ? Null : new(EntityIOValueKind.Data, json);
    }

    public static EntityIOValue FromText(string value)
    {
        return value == null ? Null : new(EntityIOValueKind.Data, JsonSerializer.Serialize(value));
    }

    internal static EntityIOValue FromObject(object value, Func<Entity, string> token)
    {
        if (value == null)
            return Null;
        if (value is EntityIOValue payload)
            return payload;
        if (value is Entity entity)
        {
            string handle = token(entity);
            return handle == null ? Null : new(EntityIOValueKind.EntityHandle, Handle: handle);
        }
        if (!EntitySchema.Supported(value.GetType()))
            throw new InvalidDataException("Unsupported entity output value type: " + value.GetType().Name);
        static object Position(Vector vector) => new
        {
            x = (double) vector.X,
            y = (double) vector.Y
        };
        if (value is FixedSingle single)
            value = (double) single;
        else if (value is FixedDouble fixedDouble)
            value = (double) fixedDouble;
        else if (value is Vector vector)
            value = Position(vector);
        else if (value is XSharp.Math.Geometry.Vector2 vector2)
            value = new
            {
                x = vector2.X,
                y = vector2.Y
            };
        else if (value is Box box)
            value = new
            {
                origin = Position(box.Origin),
                mins = Position(box.Mins),
                maxs = Position(box.Maxs)
            };
        return new(EntityIOValueKind.Data, JsonSerializer.Serialize(value));
    }

    internal void Validate()
    {
        if (!Enum.IsDefined(Kind) || (Json?.Length ?? 0) > 16384 ||
            (Kind == EntityIOValueKind.Data ? Json == null : Json != null) ||
            (Kind == EntityIOValueKind.EntityHandle ? !Guid.TryParseExact(Handle, "N", out _) : Handle != null))
            throw new InvalidDataException("Invalid or oversized entity I/O value.");
        if (Json != null)
        {
            using var document = JsonDocument.Parse(Json);
        }
    }
}
