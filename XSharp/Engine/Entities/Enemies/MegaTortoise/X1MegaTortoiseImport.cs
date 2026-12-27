using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Gameplay.X1;

namespace XSharp.Engine.Entities.Enemies.MegaTortoise;

internal static class X1MegaTortoiseImport
{
    internal static bool Restore(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (engine.CurrentGame != OriginalGame.X1 || slots.StartAddress != 0xE68 || slots.SlotSize != 64 ||
            slots.Capacity != 15 || !slots.Pool.UsesNativeSlots || ram.Length < 0x1228)
            return false;

        var placements = engine.Entities.OfType<MegaTortoise>().Where(actor => actor.UseX1CameraEventSlot).ToList();
        if (placements.Count == 0 || placements.Any(actor => actor.Alive || actor.Spawning || actor.MarkedToRemove))
            return false;

        // Only suppress the bootstrap scan after validating all occupied
        // $5B records. The stationary actor keeps its exact placement pixels.
        var pending = new List<(MegaTortoise Body, ushort Address, X1MegaTortoiseControl State)>();
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            var row = ram.Slice(address, 64);
            if (row[0] == 0 || row[10] != 0x5B) continue;
            if (!slots.Pool.IsVacant(i) || !X1MegaTortoiseControl.TryReadActive(row, out var state) ||
                !MatchesEvent(engine, row, state))
                return false;
            var home = state.Origin.RoundToFloor();
            byte subtype = row[11];
            var matches = placements.Where(actor => actor.ProximitySpawnOrigin == home &&
                actor.MatchesX1Placement(subtype)).ToArray();
            if (matches.Length != 1) return false;
            pending.Add((matches[0], address, state));
            placements.Remove(matches[0]);
        }

        foreach (var (body, address, state) in pending)
        {
            var row = ram.Slice(address, 64);
            if (!slots.TryRestoreUntilDeath(body, address, row))
                throw new InvalidDataException("The imported Mega Tortoise slot already has an owner.");
            body.Origin = state.Origin;
            spawn(body);
            body.RestoreX1Body(state, row);
        }
        return pending.Count != 0;
    }

    private static bool MatchesEvent(BaseEngine engine, ReadOnlySpan<byte> row, X1MegaTortoiseControl state)
    {
        if (engine.CurrentLevelPackage is not { } package) return true;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[12..]) - 0xFA02;
        if (!package.NativeControllersEnabled || package.Game != OriginalGame.X1 || package.Stage != engine.CurrentStage ||
            offset < 0 || offset % 5 != 0 || !package.Entries.TryGetValue("events/native.json", out var events) ||
            events.ValueKind != JsonValueKind.Array || offset / 5 >= events.GetArrayLength())
            return false;

        var source = events[offset / 5];
        return source.ValueKind == JsonValueKind.Object && Number("index") == offset / 5 && Number("type") == 3 &&
            Number("id") == 0x5B && Number("subtype") == row[11] && Number("match") == 0 &&
            Number("x") == state.Origin.X.Floor() && Number("y") == state.Origin.Y.Floor();

        int Number(string key) => source.TryGetProperty(key, out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int result) ? result : -1;
    }
}
