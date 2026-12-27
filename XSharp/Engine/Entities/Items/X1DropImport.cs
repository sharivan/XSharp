using System;
using System.Buffers.Binary;
using System.IO;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Items;

internal static class X1DropImport
{
    internal static void Restore(BaseEngine engine, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!engine.UseOriginalObjectSlots)
            return;

        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        X1StageSlotMarker.Restore(engine, slots, ram, spawn);
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            var record = ram.Slice(address, slots.SlotSize);
            // $81:DFE0..E010. Only a supported, expiring big ammo drop.
            // The pool also carries permanent pickups and terrain actors.
            if (record[0] != 1 || record[1] != 2 || record[2] != 4 || record[3] != 1 ||
                record[10] != 1 || (record[11] & 0x80) != 0 || record[0x28] != 0 ||
                (record[0x2B] & 4) == 0 || record[0x26] is 0 or > Consts.ITEM_DURATION_FRAMES ||
                !slots.Pool.IsVacant(i))
                continue;

            // The two identical middle images in the cycle have distinct
            // successors. Recover the script cursor and the two-tick phase.
            int cursor = BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]) - 0xA819;
            if (record[0x16] != 7 || cursor is < 0 or > 9 || cursor % 3 != 0 ||
                record[0x13] is < 1 or > 2)
                continue;

            BigAmmoRecover item = engine.Entities.Create<BigAmmoRecover>();
            if (item == null)
                return;
            item.Origin = (Position(record[4..]), Position(record[7..]));
            item.UseX1RecoveryMotion = true;
            if (!slots.TryRestoreUntilDeath(item, address, record))
                throw new InvalidDataException("The imported recovery slot already has an owner.");
            spawn(item);
            item.Velocity = (FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(record[0x1A..])),
                FixedSingle.FromSubpixels(-BinaryPrimitives.ReadInt16LittleEndian(record[0x1C..])));
            item.ResumeSupportedX1Recovery(record[0x26], record[0x27]);
            item.CurrentAnimation.CurrentFrame = cursor / 3 * 2 + 2 - record[0x13];
        }
    }

    private static FixedSingle Position(ReadOnlySpan<byte> bytes) =>
        FixedSingle.FromSubpixels(bytes[0] | BinaryPrimitives.ReadUInt16LittleEndian(bytes[1..]) << 8);
}
