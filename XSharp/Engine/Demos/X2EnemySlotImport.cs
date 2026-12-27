using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Engine;

/// <summary>Optional X2 content preserves vacant enemy and hostile projectile records at movie start.</summary>
public interface IX2EnemySlotImporter
{
    void RestoreVacantEnemySlots(ReadOnlySpan<byte> ram, Action<Enemy> retire);
}

public abstract partial class BaseEngine
{
    internal void RestoreX2EnemySlots(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X2 || ram.Length != 8192)
            return;
        IX2EnemySlotImporter importer = null;
        foreach (var actor in Entities)
        {
            if (!actor.Alive || actor.MarkedToRemove || IsInterfaceEntity(actor) ||
                actor is not IX2EnemySlotImporter source)
                continue;
            if (importer != null) return;
            importer = source;
        }
        importer?.RestoreVacantEnemySlots(ram, Retire);

        // The restored camera replaces the checkpoint before the first
        // gameplay tick. Remove displaced reservations before the new scan.
        void Retire(Enemy actor)
        {
            actor.RetireForProximity();
            if (removedEntities.Remove(actor)) RemoveEntity(actor);
        }
    }
}
