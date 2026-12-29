using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

internal static class X2VerticalDoorImport
{
    internal static void Restore(BaseEngine engine, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!engine.UseOriginalObjectSlots || engine.CurrentGame != OriginalGame.X2) return;
        var placements = engine.Entities.OfType<X2VerticalDoor>().ToArray();
        if (placements.Length == 0) return;
        var objects = X2VerticalDoor.StageObjects(engine);
        for (int i = 0; i < objects.Capacity; i++)
        {
            ushort address = (ushort)(objects.StartAddress + i * objects.SlotSize);
            var record = ram.Slice(address, objects.SlotSize);
            // An active crossing owns the player and camera as well. Only
            // bind a unique allocation or a closed, initialized placement.
            if (record[0] != 1 || record[1] is not (0 or 2) || record[10] is not (7 or 0x11) ||
                !objects.Pool.IsVacant(i))
                continue;
            byte? hunter = record[10] == 0x11 ? record[11] : null;
            bool startsBossBattle = (record[11] & 0x80) != 0;
            bool keepsSlotOffscreen = record[11] == 0x87;
            var position = new Vector(BinaryPrimitives.ReadUInt16LittleEndian(record[5..]),
                BinaryPrimitives.ReadUInt16LittleEndian(record[8..]));
            var matches = placements.Where(p => p.HunterParameter == hunter && p.StartsBossBattle == startsBossBattle &&
                p.KeepsSlotOffscreen == keepsSlotOffscreen && p.ProximitySpawnOrigin == position).Take(2).ToArray();
            if (matches.Length != 1 || matches[0] is not { Alive: false, Spawning: false, MarkedToRemove: false } door ||
                !objects.TryRestoreUntilDeath(door, address, record))
                continue;
            door.Origin = position + new Vector(FixedSingle.FromSubpixels(record[4]), FixedSingle.FromSubpixels(record[7]));
            if (record[1] == 0)
                door.Spawn();
            else
            {
                spawn(door);
                door.ResumeContact();
            }
        }
    }
}
