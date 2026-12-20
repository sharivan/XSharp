using System;

namespace XSharp.Engine.Entities;

[AttributeUsage(AttributeTargets.Event)]
public class OutputAttribute(string name = null) : Attribute
{
    public string Name
    {
        get;
    } = name;

    /// <summary>For query replies, forward the requesting caller while the emitter retains its fire counts.</summary>
    public bool ForwardCaller { get; set; }
}