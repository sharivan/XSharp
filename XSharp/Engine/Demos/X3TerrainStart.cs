using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Demos;

/// <summary>Decode a grouped damage receiver before initialization, during
/// contact handling or while waiting for the foreground replacement.</summary>
internal readonly record struct X3TerrainStart(ushort Address, int PatchUpdates, int SlotUpdates,
    int Health = 0, bool Pending = false)
{
    public static X3TerrainStart Read(ReadOnlySpan<byte> ram, int x, int y, bool latched,
        byte enemyType = 0, int row = -1)
    {
        for (ushort address = 0x0D18; address < 0x10D8; address += 64)
        {
            var actor = ram.Slice(address, 64);
            if (actor[0] == 0 || actor[10] is not (0x12 or 0x13 or 0x1A) ||
                row >= 0 && (actor[10] != enemyType || actor[11] != row))
                continue;
            if (row >= 0 && actor[1] == 0)
            {
                int retained = actor[0x36];
                return new(address, latched ? 1 : 0, latched ? 1 + (retained == 0 ? 256 : retained) : 0, Pending: true);
            }
            if (actor[1] is not (2 or 4) || actor[2] > 1 ||
                BinaryPrimitives.ReadUInt16LittleEndian(actor[5..]) != x ||
                BinaryPrimitives.ReadUInt16LittleEndian(actor[8..]) != y ||
                BinaryPrimitives.ReadUInt16LittleEndian(actor[0x34..]) != 0xBE51 + 16 * actor[11])
                continue;

            // 02:E17B and 07:B9D8 leave intact receivers in state 02/00.
            if (actor[1] == 2)
            {
                int health = actor[0x27] & 0x7F;
                if (!latched && actor[2] == 0 && health > 0)
                    return new(address, 0, 0, health);
                continue;
            }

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

/// <summary>Type 2 event 0C. Match the placed entrance, then recover the
/// reverse row cursor that 03:C7D9 decrements even on allocation failure.</summary>
internal readonly record struct X3TerrainGroupStart(ushort Address, byte EnemyType, int FirstRow, int Admitted, bool Retiring)
{
    public static X3TerrainGroupStart Read(ReadOnlySpan<byte> ram, int x, int y, int count)
    {
        // 06:E02B, 06:E033, 06:E03B. The row number is needed for actors
        // allocated by 03:C837 before 07:B9D8 has written +05/+08/+34.
        ReadOnlySpan<byte> types = [0x13, 0x12, 0x12, 0x1A, 0x13, 0x1A, 0x13, 0x1A];
        ReadOnlySpan<byte> counts = [8, 8, 1, 2, 1, 1, 1, 2];
        ReadOnlySpan<byte> rows = [0, 8, 16, 17, 19, 20, 21, 22];
        for (ushort address = 0x1D18; address < 0x1E18; address += 16)
        {
            var control = ram.Slice(address, 16);
            int group = control[11];
            if (control[0] == 0 || control[10] != 12 || group >= counts.Length || counts[group] != count ||
                BinaryPrimitives.ReadUInt16LittleEndian(control[5..]) != x ||
                BinaryPrimitives.ReadUInt16LittleEndian(control[8..]) != y)
                continue;

            int admitted = control[1] switch
            {
                0 when control[2] == 0 => 0,
                0 when control[2] == 2 && control[14] > 0 && control[14] < count => count - control[14],
                2 or 4 => count,
                _ => -1
            };
            if (admitted >= 0)
                return new(address, types[group], rows[group], admitted, control[1] == 4);
        }
        return default;
    }
}
