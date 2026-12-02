using System;
using XSharp.Engine.IO;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private EntityOutputSystem levelOutputSystem;
    private EntityOutputSystem activeEntityOutputSystem;
    public EntityOutputSystem EntityOutputs => activeEntityOutputSystem ?? (levelOutputSystem ??= new(this));
    internal void WithEntityOutputs(EntityOutputSystem outputs, Action action)
    {
        var previous = activeEntityOutputSystem;
        activeEntityOutputSystem = outputs;
        try { action(); }
        finally { activeEntityOutputSystem = previous; }
}
}
