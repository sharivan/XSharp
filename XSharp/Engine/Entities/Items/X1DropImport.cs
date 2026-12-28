using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Items;

internal static class X1DropImport
{
    internal static void Restore(BaseEngine engine, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!engine.UseOriginalObjectSlots)
            return;

        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        RestorePlacements(engine, slots, ram, spawn);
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

    // Only selector 00 and closed vertical doors have enough state here.
    // An opening or moving panel also owns the player and camera.
    private static void RestorePlacements(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        foreach (var actor in engine.Entities.Where(e => e is X1StageSlotMarker or X1VerticalDoor).ToArray())
        {
            if (!actor.UseX1CameraEventSlot || actor.Alive || actor.Spawning || actor.MarkedToRemove)
                continue;

            var door = actor as X1VerticalDoor;
            int selector = door == null ? 0 : 7 | door.Parameter << 8;
            ushort link = door?.EventLink ?? ((X1StageSlotMarker)actor).EventLink;
            var home = actor.ProximitySpawnOrigin;
            ushort address = 0;
            for (int i = 0; i < slots.Capacity; i++)
            {
                ushort candidate = (ushort)(slots.StartAddress + i * slots.SlotSize);
                var record = ram.Slice(candidate, slots.SlotSize);
                uint header = BinaryPrimitives.ReadUInt32LittleEndian(record);
                if ((header != 1 && (door == null || header != 0x0201)) ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[10..]) != selector ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[12..]) != link ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) != home.X.Floor() ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != home.Y.Floor())
                    continue;
                if (address != 0)
                {
                    address = 0; // Two claims on one event cannot both be genuine.
                    break;
                }
                address = candidate;
            }
            if (address == 0)
                continue;
            var saved = ram.Slice(address, slots.SlotSize);
            if (!slots.TryRestoreUntilDeath(actor, address, saved))
                continue;
            actor.Origin = (FixedSingle.FromPixelsAndSubPixels(home.X.Floor(), saved[4]),
                FixedSingle.FromPixelsAndSubPixels(home.Y.Floor(), saved[7]));
            spawn(actor);
            if (saved[1] == 2)
                door.ResumeContact();
        }
    }

    private static FixedSingle Position(ReadOnlySpan<byte> bytes) =>
        FixedSingle.FromSubpixels(bytes[0] | BinaryPrimitives.ReadUInt16LittleEndian(bytes[1..]) << 8);
}
