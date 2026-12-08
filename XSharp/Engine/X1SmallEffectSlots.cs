using System;
using System.Linq;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

/// <summary>Reviewed users of the X1 small-effect pool. Slot identity controls
/// allocation order and alternating debris visibility, not the general entity ID.</summary>
internal interface IX1SmallPoolEffect
{
    int NativeSlot { get; }
}

public abstract partial class BaseEngine
{
    /// <summary>Find the first free effect index before drawing RNG. The caller
    /// must publish NativeSlot and queue Spawn before requesting another slot.</summary>
    internal int? FindFreeX1SmallEffectSlot(int capacity)
    {
        if (capacity < 1 || capacity > Consts.MAX_ENTITIES)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        if (Entities.Count >= Consts.MAX_ENTITIES) return null;
        var occupied = Entities.Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)
            .OfType<IX1SmallPoolEffect>().Select(e => e.NativeSlot).ToHashSet();
        for (int slot = 0; slot < capacity; slot++)
            if (!occupied.Contains(slot)) return slot;
        return null;
    }
}
