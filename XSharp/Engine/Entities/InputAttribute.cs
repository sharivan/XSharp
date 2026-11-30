using System;

namespace XSharp.Engine.Entities;

[AttributeUsage(AttributeTargets.Method)]
public class InputAttribute(string name = null) : Attribute
{
    public string Name
    {
        get;
    } = name;
}