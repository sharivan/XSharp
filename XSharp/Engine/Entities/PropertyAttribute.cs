using System;

namespace XSharp.Engine.Entities;

[AttributeUsage(AttributeTargets.Property)]
public class PropertyAttribute(string name = null) : Attribute
{
    public string Name
    {
        get;
    } = name;

    /// <summary>Alternate input spelling for level data and AddOutput. The editor keeps the primary name.</summary>
    public string Alias { get; set; }

    internal bool Matches(string propertyName, string key) =>
        (Name ?? propertyName).Equals(key, StringComparison.OrdinalIgnoreCase) ||
        Alias?.Equals(key, StringComparison.OrdinalIgnoreCase) == true;
}