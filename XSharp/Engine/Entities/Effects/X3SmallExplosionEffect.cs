using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 small effect 02, sheet 08, selector 05. The caller owns the cue.</summary>
internal sealed class X3SmallExplosionEffect : BossDefeatExplosion
{
    internal static bool TryRead(ReadOnlySpan<byte> row, out int age)
    {
        age = -1;
        if (row.Length != 32 || row[0] != 1 || row[10] != 2 || row[11] != 5 || row[22] != 8)
            return false;
        // Before $01:F31C runs, the timer and pointer can still belong to a previous owner.
        if (row[1] == 0) return true;
        if (row[1] != 1 || row[15] != 0) return false;
        ReadOnlySpan<byte> durations = [1, 2, 3, 3, 3, 3, 3, 2, 2];
        ReadOnlySpan<byte> images = [5, 6, 5, 7, 8, 9, 10, 11, 13];
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - 0x8598;
        int step = offset / 3;
        if (offset < 0 || offset % 3 != 0 || step >= durations.Length ||
            (row[23] & 127) != images[step] || row[19] == 0 || row[19] > durations[step])
            return false;
        age = -row[19];
        for (int i = 0; i <= step; i++) age += durations[i];
        return true;
    }
}
