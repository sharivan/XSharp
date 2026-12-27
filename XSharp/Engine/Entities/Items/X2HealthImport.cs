using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Items;

internal static class X2HealthImport
{
    internal static void Restore(BaseEngine engine, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!engine.UseOriginalObjectSlots || engine.CurrentGame != OriginalGame.X2)
            return;

        var objects = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
        objects.Pool.RestoreVacantRecords(ram);
        for (int index = 0; index < objects.Capacity; index++)
        {
            ushort address = (ushort)(objects.StartAddress + objects.SlotSize * index);
            var record = ram.Slice(address, objects.SlotSize);
            // $01:D534..D57A. Only resume a supported, unattached placement.
            // Moving drops, recovery holds and unrelated stage owners are excluded.
            if (record[0] != 1 || record[1] != 2 || record[2] != 4 || record[3] != 1 ||
                record[10] != 2 || record[11] is not (0x80 or 0x82) || record[0x28] != 0 ||
                (record[0x2B] & 4) == 0 || !objects.Pool.IsVacant(index))
                continue;

            var x = Position(record[4..]);
            var y = Position(record[7..]);
            bool large = record[11] == 0x80;
            // The support probe may settle below the original placement.
            // Restrict the match to a unique item in the same 16px map cell.
            var candidates = engine.Entities.OfType<Item>().Where(placement =>
                placement.X2PlacedHealth && (placement is BigHealthRecover) == large &&
                placement.ProximitySpawnOrigin.X.Floor() == x.Floor() &&
                placement.ProximitySpawnOrigin.Y.Floor() / 16 == y.Floor() / 16).Take(2).ToArray();
            if (candidates.Length != 1 || candidates[0] is not { Alive: false, Spawning: false,
                MarkedToRemove: false, Collected: false } item ||
                !objects.TryRestoreUntilDeath(item, address, record))
                continue;

            item.Origin = (x, y);
            spawn(item);
            if (!item.Alive || item.MarkedToRemove)
                continue;
            item.ResumeSupportedX2Health(objects.RetainedVelocity(item));
            item.Visible = (record[0x0E] & 0x80) != 0;

            // Both supported scripts have four two-visit cells. The sheet
            // starts on the second visit of cell zero, wrapping the other
            // visit to index seven. Distinguish the two repeated middle images.
            int offset = BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]) - (large ? 0xBB5C : 0xBB6F);
            if (record[0x16] == 0x12 && record[0x13] is 1 or 2 && offset is >= 0 and <= 9 &&
                offset % 3 == 0 && item.CurrentAnimation is { SequenceLength: 8 } pulse)
                pulse.CurrentFrame = (offset / 3 * 2 + 1 - record[0x13]) & 7;
        }
    }

    private static FixedSingle Position(ReadOnlySpan<byte> bytes) =>
        FixedSingle.FromSubpixels(bytes[0] | BinaryPrimitives.ReadUInt16LittleEndian(bytes[1..]) << 8);
}
