using XSharp.Engine.Content;

namespace XSharp.Engine.Entities.Objects;

public sealed partial class ArmorCapsule
{
    // $80:D1C1 visits the enemy records in ascending order.
    private bool OwnsX2Slot => Game == OriginalGame.X2 && CameraEventSlotAddress is >= 0x0D18 and < 0x10D8;
    public override int ControllerPriority => OwnsX2Slot
        ? 100 + (CameraEventSlotAddress - 0x0D18) / 64 : base.ControllerPriority;

    // $29:9300 replaces +05 and +08. Reapplying the map origin in
    // PostSpawn would clear the previous occupant's +04 and +07 bytes.
    protected override bool RestorePropertyOnSpawn(string name) =>
        !(OwnsX2Slot && name == nameof(Origin)) && base.RestorePropertyOnSpawn(name);

    internal bool TryReserveX2CameraSlot()
    {
        if (Game != OriginalGame.X2 || Engine.CurrentGame != OriginalGame.X2 || !Engine.UseOriginalObjectSlots)
            return true;

        foreach (var entity in Engine.Entities)
        {
            if (entity is not IX2CameraActorSlotSource slots || (!entity.Alive && !entity.Spawning) ||
                entity.MarkedToRemove || Engine.IsInterfaceEntity(entity)) continue;
            if (!slots.TryReserveCameraActorUntilDeath(this, out var slot)) return false;
            CameraEventSlotAddress = slot.Address;
            Origin = slot.ApplyFractions(ProximitySpawnOrigin);
            DeathEvent += ClearX2CameraSlot;
            return true;
        }

        // The enemy module is optional. A level without it has no shared bank.
        return true;
    }

    private void ClearX2CameraSlot(Entity actor)
    {
        DeathEvent -= ClearX2CameraSlot;
        CameraEventSlotAddress = 0;
    }
}
