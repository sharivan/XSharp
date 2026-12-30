using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2VolcanoControllerImporter
{
    internal bool CanAdmitLavaChild()
    {
        PrepareEarlyPools();
        return HasFreeEnemySlot;
    }

    internal static bool AdmitCameraMarker(BaseEngine engine, Entity marker)
    {
        if (marker is X2LavaRise lava)
        {
            IX2CameraActorSlotSource slots = X2EnemyFactories.EnsureDispatcher(engine);
            if (!slots.TryReserveCameraActorUntilDeath(lava, out var record)) return false;
            lava.Reserve(record);
            return true;
        }
        if (marker is CentipedeAlarmActor alarm)
        {
            IX2CameraActorSlotSource slots = X2EnemyFactories.EnsureDispatcher(engine);
            if (!slots.TryReserveCameraActorUntilDeath(alarm, out var record)) return false;
            alarm.Reserve(record);
            return true;
        }
        if (marker is not (X2VolcanoTransfer or X2RightodLightning))
            return AdmitRabbitMarker(engine, marker);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.PrepareEarlyPools();
        if (!dispatcher.enemySlots.TryAllocate(marker.Index, out var slot))
            return false;
        if (marker is X2VolcanoTransfer transfer)
            transfer.Reserve(slot);
        else
            ((X2RightodLightning)marker).Reserve(slot);
        marker.DeathEvent += dispatcher.ReleaseCameraEnemy;
        return true;
    }

    void IX2VolcanoControllerImporter.RestoreVolcanoControllers(ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentStage != 4 || ram.Length != 8192 ||
            ram[0x1FAD] != 4 || ram[0x9D9] != 2)
            return;
        RestoreWaitingBeetron(ram, spawn);
        RestoreVolcanoTransfers(ram, spawn);
    }

    private void RestoreVolcanoTransfers(ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        var placements = Engine.Entities.OfType<X2VolcanoTransfer>().ToArray();
        if (placements.Length == 0 || placements.Any(actor => actor.Alive || actor.Spawning || actor.MarkedToRemove))
            return;
        PrepareEarlyPools();
        var saved = new List<(X2VolcanoTransfer Actor, ushort Address)>();
        bool active = false;
        for (ushort address = 0x0D18; address < 0x10D8; address += 64)
        {
            var record = ram.Slice(address, 64);
            if (record[0] == 0 || record[10] != 2 || record[11] != 4)
                continue;
            if (record[0] != 1 || !enemySlots.IsVacant((address - 0x0D18) / 64))
                return;
            int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
            X2VolcanoTransfer? found = null;
            foreach (var actor in placements)
                if (actor.Origin.X == x && actor.Origin.Y == y)
                {
                    if (found != null) return;
                    found = actor;
                }
            if (found == null || saved.Any(row => row.Actor == found)) return;
            if (record[1] != 0)
            {
                // $01:ACF1 sets the transfer directory, group, resource and destination.
                // A pending duplicate has yet to write any of these fields.
                int page = record[23] & 127;
                if (active || record[1] is not (2 or 4) || page > 2 ||
                    record[15] != (page == 2 ? 0x80 : 0) || record[16] != 0xFF ||
                    record[19] is 0 or > 8 || record[22] != 0xB2 || record[24] != 0 ||
                    ((record[23] & 128) != 0 && (page != 0 || record[19] != 8)) ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[20..]) != 0xD6B8 + 3 * page ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[49..]) != 0x85A1)
                    return;
                active = true;
            }
            saved.Add((found, address));
        }
        foreach (var (actor, address) in saved)
        {
            var record = ram.Slice(address, 64);
            if (!enemySlots.TryRestoreOwner(actor.Index, address, record))
                throw new InvalidOperationException("Volcano transfer reservation changed during import.");
            actor.Reserve(new SnesObjectSlot(address, record[4], record[7]));
            actor.DeathEvent += ReleaseCameraEnemy;
            if (record[1] == 0)
            {
                actor.Spawn();
                continue;
            }
            spawn(actor);
            actor.Restore(record[1] == 4 ? X2VolcanoTransfer.TransferPhase.Releasing :
                X2VolcanoTransfer.TransferPhase.Cycling, record[23] & 127, record[19], (record[23] & 128) != 0);
        }
    }
}
