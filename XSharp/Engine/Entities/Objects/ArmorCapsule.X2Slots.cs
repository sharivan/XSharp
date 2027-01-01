using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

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
        !((OwnsX2Slot || OwnsX3Slot) && name == nameof(Origin)) && base.RestorePropertyOnSpawn(name);

    [XSharp.Serialization.NamedSnapshotOnly] private Vector? x2CameraMarker;
    internal Vector X2CameraMarker => Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X2 &&
        Game == OriginalGame.X2 && x2CameraMarker is { } marker ? marker : ProximitySpawnOrigin;

    internal void BindX2CameraMarker(int stage, Vector marker)
    {
        if (Game != OriginalGame.X2 || stage is not (1 or 6 or 7 or 8)) return;
        var body = X2CapsuleWorldData.Get(stage);
        if (Part == body.Part && Origin == new Vector(body.X, body.Y))
            x2CameraMarker = marker;
    }

    // The level's marker may be in a different column from the body.
    // $29:9300 selects the stage's body words on the first dispatch.
    private void ApplyX2BodyPosition()
    {
        if (OwnsX2Slot && x2CameraMarker.HasValue)
            Origin = ProximitySpawnOrigin + (Origin - Origin.RoundToFloor());
    }

    private IX2CapsuleSlotSource X2CapsuleBank
    {
        get
        {
            foreach (var entity in Engine.Entities)
                if (entity is IX2CapsuleSlotSource source && (entity.Alive || entity.Spawning) &&
                    !entity.MarkedToRemove && !Engine.IsInterfaceEntity(entity))
                    return source;
            return null;
        }
    }

    internal IX2CapsuleSlotSource X2OverlayBank => OwnsX2Slot ? X2CapsuleBank : null;

    internal bool TryRestoreX2CameraSlot(ushort address, ReadOnlySpan<byte> record)
    {
        if (!Engine.UseOriginalObjectSlots || X2CapsuleBank is not { } source) return true;
        if (CameraEventSlotAddress != 0 && CameraEventSlotAddress != address) return false;
        if (!source.TryRestoreCapsuleUntilDeath(this, address, record)) return false;
        if (CameraEventSlotAddress == 0)
        {
            CameraEventSlotAddress = address;
            DeathEvent += ClearX2CameraSlot;
        }
        return true;
    }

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
            Origin = slot.ApplyFractions(X2CameraMarker);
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
