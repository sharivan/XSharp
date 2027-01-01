using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>$04:B967 on an ordinary non-aligned X3 direct page.</summary>
internal static class X3AnimationStart
{
    internal const int BaseCycles = 1178;

    public static X3AnimationTick Install(ushort page, byte group, byte selector,
        ReadOnlySpan<byte> bank3F, ref int clocks)
    {
        // $3F:8000 stores long addresses. Each selector in a group
        // contains a word relative to the start of that group's table.
        int header = 3 * group;
        if ((page & 255) == 0 || bank3F.Length != 0x8000 || bank3F[header + 2] != 0x3F)
            throw new NotSupportedException("Expected an X3 script in bank $3F and a non-aligned page.");
        int table = BinaryPrimitives.ReadUInt16LittleEndian(bank3F[header..]);
        int index = table - 0x8000 + 2 * selector;
        if (table < 0x8000 || index > bank3F.Length - 2)
            throw new NotSupportedException("Animation selector leaves the script bank.");
        int next = table + BinaryPrimitives.ReadUInt16LittleEndian(bank3F[index..]);
        if (next > 0xFFFD)
            throw new NotSupportedException("Animation record leaves the script bank.");
        // $B9A2 and $B9A7 have separate page penalties.
        clocks += BaseCycles + ((next & 255) switch { 255 => 12, 254 => 6, _ => 0 });
        var entry = bank3F[(next - 0x8000)..];
        return new(page, entry[0], (ushort)next, entry[1], (byte)(entry[2] | 0x80));
    }
}
