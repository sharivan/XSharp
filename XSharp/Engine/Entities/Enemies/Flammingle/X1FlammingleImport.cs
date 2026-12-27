using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Gameplay.X1;

namespace XSharp.Engine.Entities.Enemies.Flammingle;

internal static class X1FlammingleImport
{
    internal static bool Restore(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!slots.Pool.UsesNativeSlots || slots.StartAddress != 0xE68 || slots.SlotSize != 64)
            return false;

        // Each body keeps its event's integer X/Y. A matched placement must
        // still be dormant, and each incoming record needs its own open slot.
        // Check the whole group before assigning any owners or changing HP.
        var placements = engine.Entities.OfType<Flammingle>().Where(actor => actor.UseX1CameraEventSlot).ToList();
        if (placements.Count == 0 || placements.Any(actor => actor.Alive || actor.Spawning || actor.MarkedToRemove))
            return false;
        var pending = new List<(Flammingle Body, ushort Address, X1FlammingleControl State)>();
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            var record = ram.Slice(address, slots.SlotSize);
            if (record[0] == 0 || record[10] != 4)
                continue;
            if (!slots.Pool.IsVacant(i) || !X1FlammingleControl.TryReadIdle(record, out var state))
                return false;
            var home = state.Origin.RoundToFloor();
            var matches = placements.Where(actor => actor.ProximitySpawnOrigin.RoundToFloor() == home).ToArray();
            if (matches.Length != 1)
                return false;
            pending.Add((matches[0], address, state));
            placements.Remove(matches[0]);
        }

        foreach (var (body, address, state) in pending)
        {
            var record = ram.Slice(address, slots.SlotSize);
            if (!slots.TryRestoreUntilDeath(body, address, record))
                throw new InvalidDataException("The imported Flammingle slot already has an owner.");
            body.Origin = state.Origin;
            spawn(body);
            body.RestoreIdleBody(state, record[0x27] & 127);
        }
        return pending.Count != 0;
    }
}
