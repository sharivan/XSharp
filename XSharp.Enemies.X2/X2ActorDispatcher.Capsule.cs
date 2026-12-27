using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2CapsuleSlotSource
{
    bool IX2CapsuleSlotSource.TryRestoreCapsuleUntilDeath(ArmorCapsule body, ushort address, ReadOnlySpan<byte> record)
    {
        PrepareEarlyPools();
        if (!enemySlots.UsesNativeSlots || address is < 0x0D18 or >= 0x10D8 || (address - 0x0D18) % 64 != 0 ||
            record.Length != 64 || record[0] != 1 || record[10] != 0x4D)
            return false;
        if (enemySlots.TryGetOwnedSlot(body.Index, out var existing))
            return existing.Address == address;
        if (!enemySlots.TryRestoreOwner(body.Index, address, record)) return false;
        body.DeathEvent += ReleaseCameraEnemy;
        return true;
    }

    bool IX2CapsuleSlotSource.CanAdmitCapsuleOverlay(ArmorCapsule body) =>
        enemySlots is { UsesNativeSlots: true, HasFree: true } && enemySlots.TryGetOwnedSlot(body.Index, out _);

    bool IX2CapsuleSlotSource.TryReserveCapsuleOverlayUntilDeath(X2ArmorCapsuleOverlayEffect child, out SnesObjectSlot slot)
    {
        if (!((IX2CameraActorSlotSource)this).TryReserveCameraActorUntilDeath(child, out slot))
            return false;
        // $29:9754 sets direction and part. The prior coordinates survive
        // until $01:CD7C writes only the two integer words at initialization.
        child.Origin = slot.ApplyFractions(new Vector(enemySlots.ReadRetainedWord(child.Index, 5),
            enemySlots.ReadRetainedWord(child.Index, 8)));
        return true;
    }
}
