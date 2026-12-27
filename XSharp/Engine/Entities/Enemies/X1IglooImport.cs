using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

internal static class X1IglooImport
{
    internal static bool Restore(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!slots.Pool.UsesNativeSlots || slots.StartAddress != 0xE68 || slots.SlotSize != 64 ||
            slots.Capacity != 15 || ram.Length < slots.StartAddress + slots.SlotSize * slots.Capacity)
            return false;

        // $00:DD61 installs only the pixel words. The generator never
        // moves and keeps the fractions of the previous slot owner.
        static FixedSingle Position(ReadOnlySpan<byte> bytes) =>
            FixedSingle.FromSubpixels(bytes[0] | BinaryPrimitives.ReadUInt16LittleEndian(bytes[1..]) << 8);
        var placements = engine.Entities.OfType<Igloo>().Where(actor => actor.UseX1CameraEventSlot).ToList();
        if (placements.Count == 0 || placements.Any(actor => actor.Alive || actor.Spawning ||
            actor.MarkedToRemove || actor.CameraEventSlotAddress != 0 || slots.Pool.TryGetOwnedSlot(actor.Index, out _)))
            return false;

        // Reject ambiguous, reused or unsupported records before claiming
        // the first slot. Other enemy families have their own importers.
        var pending = new List<(Igloo Body, ushort Address, Vector Origin, X1IglooSpawnerControl State)>();
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            var record = ram.Slice(address, slots.SlotSize);
            if (record[0] == 0 || record[10] != 0x57)
                continue;
            if (!slots.Pool.IsVacant(i) || !X1IglooSpawnerControl.TryReadHidden(record, out var state))
                return false;
            var origin = new Vector(Position(record[4..]), Position(record[7..]));
            var home = origin.RoundToFloor();
            var matches = placements.Where(actor => actor.ProximitySpawnOrigin.RoundToFloor() == home).ToArray();
            if (matches.Length != 1)
                return false;
            pending.Add((matches[0], address, origin, state));
            placements.Remove(matches[0]);
        }

        foreach (var (body, address, origin, state) in pending)
        {
            if (!slots.TryRestoreUntilDeath(body, address, ram.Slice(address, slots.SlotSize)))
                throw new InvalidDataException("The imported igloo slot already has an owner.");
            body.Origin = origin;
            spawn(body);
            body.RestoreHiddenSpawner(state);
        }
        return pending.Count != 0;
    }
}
