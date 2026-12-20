using System;
using XSharp.Engine.IO;
using XSharp.Engine.Entities.Logical;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private EntityOutputSystem levelOutputSystem;
    private EntityOutputSystem activeEntityOutputSystem;
    internal EntityOutputSystem LevelOutputs => levelOutputSystem ??= new(this);
    public EntityOutputSystem EntityOutputs => activeEntityOutputSystem ?? LevelOutputs;
    public MapLoadReason CurrentMapLoadReason => LevelOutputs.LoadReason;

    internal void BeginMapIO(string identity)
    {
        LevelOutputs.LoadReason = Console.MapIdentity != null && !StringComparer.Ordinal.Equals(Console.MapIdentity, identity)
            ? MapLoadReason.Transition : MapLoadReason.NewGame;
        Console.BeginMap(identity);
    }

    internal void NotifyUserStateLoaded()
    {
        LevelOutputs.LoadReason = MapLoadReason.LoadGame;
        foreach (var entity in Entities)
            if (entity is LogicalAuto { Alive: true, MarkedToRemove: false } auto)
                auto.Activate(MapLoadReason.LoadGame);
    }

    internal void WithEntityOutputs(EntityOutputSystem outputs, Action action)
    {
        var previous = activeEntityOutputSystem;
        activeEntityOutputSystem = outputs;
        try { action(); }
        finally { activeEntityOutputSystem = previous; }
    }
}
