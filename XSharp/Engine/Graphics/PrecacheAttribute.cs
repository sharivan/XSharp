using System;

namespace XSharp.Engine.Graphics;

[AttributeUsage(AttributeTargets.Method)]
public class PrecacheAttribute : Attribute
{
    /// <summary>Run again when the type is needed in a new level, including checkpoint reloads.
    /// Use for declarations that depend on level-scoped resources such as dialogues.</summary>
    public bool PerLevel { get; set; }
}