using System;
using XSharp.Engine.Entities;

namespace XSharp.Engine.IO;

/// <summary>The searching/receiving entity, the activation cause, and the caller of the current event.</summary>
public readonly record struct EntityIOContext(Entity Self, Entity Activator, Entity Caller, Guid OutputId = default)
{
    public EntityIOContext WithSelf(Entity self)
    {
        return this with
        {
            Self = self
        };
    }

    public EntityIOContext ForOutput(Entity source)
    {
        return new(source, Activator, source, OutputId);
    }
}

/// <summary>Marks the entity argument of a CLR output delegate that supplies the activation cause.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class OutputActivatorAttribute : Attribute
{
}

/// <summary>Marks the data argument of a CLR output delegate, including entity-valued data.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class OutputValueAttribute : Attribute
{
}

/// <summary>Marks a CLR output delegate's sender. The bound owner is always the caller.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class OutputCallerAttribute : Attribute
{
}
