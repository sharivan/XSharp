using System;
using System.Linq;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

/// <summary>Reviewed users of the X1 small-effect pool. Slot identity controls
/// allocation order and alternating debris visibility, not the general entity ID.</summary>
public interface IX1SmallPoolEffect
{
    int NativeSlot { get; }
}

public abstract partial class BaseEngine
{
    private SnesObjectPoolController X1SmallEffects =>
        SnesObjectPoolController.GetOrCreate(this, 0x1928, 32, 31);

    // Only apply retained fractions when the source writes integer words.
    // Owners that merely occupy a slot still participate in the same scan.
    public void RetainX1SmallEffectPosition(Entity effect, int index)
    {
        if (UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
            X1SmallEffects.ReserveAtUntilDeath(effect, index);
    }

    /// <summary>Find the first free effect index before drawing RNG. The caller
    /// must publish NativeSlot and queue Spawn before requesting another slot.</summary>
    public int? FindFreeX1SmallEffectSlot(int capacity)
    {
        if (capacity < 1 || capacity > Consts.MAX_ENTITIES)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        if (Entities.Count >= Consts.MAX_ENTITIES) return null;
        var occupied = Entities.Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)
            .OfType<IX1SmallPoolEffect>().Select(e => e.NativeSlot).ToHashSet();
        var pool = UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1
            ? Entities.OfType<SnesObjectPoolController>().FirstOrDefault(c => c.StartAddress == 0x1928)?.Pool
            : null;
        for (int slot = 0; slot < capacity; slot++)
            if (!occupied.Contains(slot) && (pool == null || slot >= 31 || pool.IsVacant(slot))) return slot;
        return null;
    }
}
