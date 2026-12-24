using System;
using XSharp.Engine.IO;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Stages;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private EntityOutputSystem levelOutputSystem;
    private EntityOutputSystem activeEntityOutputSystem;
    // Menus share the entity factory. Keep their names and timers out of
    // gameplay bindings, including targets resolved when a delayed input fires.
    internal EntityOutputSystem LevelOutputs =>
        levelOutputSystem ??= new(this, null, entity => !IsInterfaceEntity(entity));
    public EntityOutputSystem EntityOutputs => activeEntityOutputSystem ?? LevelOutputs;
    public MapLoadReason CurrentMapLoadReason => LevelOutputs.LoadReason;

    // The menu or script which initiated a load may be discarded by ClearEntities.
    // Do not bind new placements, pending events or restored actors to that layout.
    private IDisposable BeginGameplayLoad()
    {
        if (activeEntityOutputSystem == null && executingLayout == null)
            return null;

        var scope = new GameplayLoadScope(this, activeEntityOutputSystem, executingLayout);
        activeEntityOutputSystem = null;
        executingLayout = null;
        return scope;
    }

    private sealed class GameplayLoadScope(BaseEngine engine, EntityOutputSystem outputs, MenuLayout layout) : IDisposable
    {
        public void Dispose()
        {
            engine.activeEntityOutputSystem = outputs;
            engine.executingLayout = layout;
        }
    }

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
