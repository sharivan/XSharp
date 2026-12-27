using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $00:DD92 stores an event link independently of the item's later fall.
    // Two live rows claiming one marker are insufficient evidence for either.
    private static bool UniqueX2LifeLink(ReadOnlySpan<byte> ram, ushort address)
    {
        var link = ram.Slice(address + 12, 2);
        for (int other = 0x1518; other < 0x1818; other += 48)
            if (other != address && ram[other] != 0 && link.SequenceEqual(ram.Slice(other + 12, 2)))
                return false;
        return true;
    }

    private static bool TryReadX2Life(ReadOnlySpan<byte> record, int markerY, out int frame)
    {
        frame = 0;
        bool atMarker = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) == markerY;
        if (record[1] == 0)
            return atMarker && record[2] == 0 && record[3] == 0; // Other bytes can still belong to the prior owner.

        // $01:D91D sets group $11 and $01:DA96 selects the unattached descriptor.
        // Reject delayed release, attachment and unknown script or motion states.
        if (record[1] != 2 || record[2] is not (0 or 2 or 4) || record[3] > 1 || record[0x28] != 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(record[0x20..]) != 0xE34D ||
            record[0x16] != 0x11 || record[0x13] is < 1 or > 4)
            return false;

        // $01:D9C3 clears +$2F on landing. A placement never decrements
        // +$26 or +$27 and retains its wider probe after losing support.
        bool landed = record[0x2F] == 0;
        if (landed ? record[2] == 0 || record[0x26] != 0xF0 || record[0x27] != 0
                   : record[2] == 4 || record[0x26] != 0xFF)
            return false;

        int cell = BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]) switch
        {
            0xBB29 => 0,
            0xBB2C => 1,
            _ => -1
        };
        if (cell < 0 || record[0x0F] != cell * 0x80 || (record[0x17] & 127) != cell)
            return false;
        frame = 4 * cell + 4 - record[0x13];
        if (record[2] == 0 && (!atMarker || frame != 0))
            return false;
        if (record[3] == 0)
            return record[2] == 0; // Setup still exposes the previous velocity.
        short upward = BinaryPrimitives.ReadInt16LittleEndian(record[28..]);
        return BinaryPrimitives.ReadUInt16LittleEndian(record[26..]) == 0 &&
            BinaryPrimitives.ReadUInt16LittleEndian(record[30..]) == 0x37 &&
            upward is >= -0x500 and <= 0 && (record[2] != 0 || upward == 0);
    }

    private void RestoreX2PlacedLives(ReadOnlySpan<byte> ram)
    {
        if (CurrentGame != OriginalGame.X2 || !UseOriginalObjectSlots || ram.Length != 8192 ||
            ram[0x1FAD] != CurrentStage || ram[0x9D9] != 2)
            return;
        var placements = Entities.OfType<LifeUp>().Where(life => life.X2PlacedLife && !IsInterfaceEntity(life)).ToArray();
        if (placements.Length == 0) return;

        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1518, 48, 16);
        if (!slots.Pool.UsesNativeSlots) return;
        for (ushort address = 0x1518; address < 0x1818; address += 48)
        {
            var record = ram.Slice(address, 48);
            if (record[0] != 1 || record[10] != 4 || record[11] != 0x80 ||
                !TryMatchX2Placement(record, 0, out int x, out int y) ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) != x ||
                !UniqueX2LifeLink(ram, address) || !TryReadX2Life(record, y, out int frame) ||
                !slots.Pool.IsVacant((address - 0x1518) / 48))
                continue;

            var marker = new Vector(x, y);
            var matches = placements.Where(life => life.ProximitySpawnOrigin == marker).Take(2).ToArray();
            if (matches.Length != 1 || matches[0] is not { Alive: false, Spawning: false, Collected: false,
                MarkedToRemove: false, CameraEventSlotAddress: 0 } item ||
                !slots.TryRestoreUntilDeath(item, address, record))
                continue;

            item.Origin = (Coordinate(record[4..]), Coordinate(record[7..]));
            if (record[1] == 0)
                item.Spawn();
            else
                SpawnImportedActor(item);
            item.ResumeX2Life(slots.RetainedVelocity(item), record[2], record[3] != 0, record[0x2F] == 0,
                record[0x2B], record[1] != 0 && (record[14] & 0x80) != 0, frame);
        }
    }
}
