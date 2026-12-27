using System;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities;

public abstract partial class Entity
{
    // Both allocation and import bind the owning bank's release handler.
    // Walk that existing subscription without another serialized reference,
    // a scene-wide search, or creating a bank for an unowned item.
    private protected ContentObjectSlotPool OwnedX1PickupPool() => OwnedX1ObjectPool(0x1628, 48, 16);

    internal ContentObjectSlotPool OwnedX1ObjectPool(int start, int size, int count)
    {
        foreach (var listener in Delegate.EnumerateInvocationList(DeathEvent))
            if (listener.Target is SnesObjectPoolController bank &&
                bank.StartAddress == start && bank.SlotSize == size && bank.Capacity == count &&
                bank.BelongsToGame(OriginalGame.X1) && bank.Pool.TryGetOwnedSlot(Index, out _))
                return bank.Pool;
        return null;
    }
}
