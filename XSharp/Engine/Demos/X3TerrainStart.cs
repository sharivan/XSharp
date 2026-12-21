using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Demos;

/// <summary>Decode the inactive damage receiver at 07:BA73, including the
/// update between lethal contact and the write to the level flags.</summary>
internal readonly record struct X3TerrainStart(ushort Address, int PatchUpdates, int SlotUpdates)
{
    public static X3TerrainStart Read(ReadOnlySpan<byte> ram, int x, int y, bool latched)
    {
        for (ushort address = 0x0D18; address < 0x10D8; address += 64)
        {
            var actor = ram.Slice(address, 64);
            if (actor[0] == 0 || actor[1] != 4 || actor[2] > 1 ||
                actor[10] is not (0x12 or 0x13 or 0x1A) ||
                BinaryPrimitives.ReadUInt16LittleEndian(actor[5..]) != x ||
                BinaryPrimitives.ReadUInt16LittleEndian(actor[8..]) != y ||
                BinaryPrimitives.ReadUInt16LittleEndian(actor[0x34..]) != 0xBE51 + 16 * actor[11])
                continue;

            // 04:CF5C clears HP on the lethal hit. 07:BA49 switches state
            // before 07:BA7B can set the flag and initialize the timer.
            bool destroyed = (actor[0x27] & 0x7F) == 0;
            if (!latched && actor[2] == 0 && destroyed)
                return new(address, 5, 5);
            if (!latched || actor[2] != 1) continue;

            int timer = actor[0x36];
            if (destroyed)
            {
                if (timer is >= 1 and <= 4)
                    return new(address, timer, timer);
                continue;
            }

            // Re-entry through 07:B9D8 reloads HP, applies the map immediately
            // and uses the old byte for DEC at 07:BA9B, including wraparound.
            return new(address, 0, timer == 0 ? 256 : timer);
        }
        return default;
    }
}
