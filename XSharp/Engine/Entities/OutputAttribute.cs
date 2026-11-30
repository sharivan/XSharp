using System;

namespace XSharp.Engine.Entities;

[AttributeUsage(AttributeTargets.Event)]
public class OutputAttribute(string name = null) : Attribute
{
    public string Name
    {
        get;
    } = name;
}