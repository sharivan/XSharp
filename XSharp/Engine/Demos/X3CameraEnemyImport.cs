using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // BizHawkStart admits X3 USA only with the supported core, Waterbox header
    // and timing layout. Ordinary camera scans still own unrecognized actors.
    internal void RestoreX3CameraEnemies(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X3 || ram.Length != 8192)
            return;

        var placements = Entities.OfType<Enemy>().Where(e => e is IX3CameraEnemyImport &&
            e.SpawnOnNear && e.UseX3CameraEventSlot && !IsInterfaceEntity(e) &&
            preparedEntityAssets.Contains(e.GetType())).ToArray();
        if (placements.Length == 0) return;

        // Match both ways before claiming any slots. Two placements at one
        // address or two bodies for one placement have no unambiguous owner.
        var candidates = new List<(Enemy Actor, ushort Address, IX3CameraEnemyState State)>();
        for (ushort address = 0x0D18; address < 0x10D8; address += 64)
        {
            var record = ram.Slice(address, 64);
            if (record[0] != 1) continue;
            foreach (var actor in placements)
            {
                var adapter = (IX3CameraEnemyImport)actor;
                if (adapter.ReadActiveBody(record, actor.ProximitySpawnOrigin) is { } state)
                    candidates.Add((actor, address, state));
            }
        }
        foreach (var (actor, address, state) in candidates)
        {
            if (actor.Alive || actor.Spawning || actor.MarkedToRemove || actor.CameraEventSlotAddress != 0 ||
                candidates.Count(c => c.Actor == actor || c.Address == address) != 1)
                continue;
            if (!CameraEventSpawner.X3EnemySlots.TryRestoreUntilDeath(actor, address, ram.Slice(address, 64)))
                continue;
            actor.Origin = actor.ProximitySpawnOrigin;
            SpawnImportedActor(actor);
            state.Resume();
            actor.LastOrigin = actor.Origin;
        }
    }
}
