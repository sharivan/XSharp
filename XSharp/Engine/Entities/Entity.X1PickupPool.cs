using System;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities;

public abstract partial class Entity
{
    // Both allocation and import bind the owning bank's release handler.
    // Walk that existing subscription without another serialized reference,
    // a scene-wide search, or creating a bank for an unowned item.
    private protected ContentObjectSlotPool OwnedX1PickupPool()
    {
        foreach (var listener in Delegate.EnumerateInvocationList(DeathEvent))
            if (listener.Target is SnesObjectPoolController { StartAddress: 0x1628, SlotSize: 48, Capacity: 16 } bank &&
                bank.BelongsToGame(OriginalGame.X1) && bank.Pool.TryGetOwnedSlot(Index, out _))
                return bank.Pool;
        return null;
    }
}
