using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3MarkerVisit(int CpuMasterCycles, byte Palette, ushort UploadFlags, byte Link);

/// <summary>Catfish type-two events at $39:BF8D and $03:C473.
/// The caller prices the nested camera window and the pool wrapper.</summary>
internal readonly record struct X3MarkerClock(ushort Page, ushort PlayerX, ushort PlayerY, byte Stage)
{
    // The repeated axis test and return, excluding the nested lifetime
    // window. Setup samples the axis twice, without triggering a change.
    internal static int AxisCycles(bool background, bool first, bool negative) =>
        (background ? 710 : 770) + (first ? (background ? 324 : 384) + (negative ? 40 : 0) : 0);

    internal static int PaletteCycles(bool negative, int records) =>
        (negative ? 576 : 402) + 968 + 4284 * records;

    internal static int ReleaseCycles(bool linked) => linked ? 510 : 362;

    public X3MarkerVisit Advance(Span<byte> slot, bool inside, byte link, byte palette,
        ushort uploadFlags, ReadOnlySpan<byte> bank06)
    {
        if (Page is < 0x1D18 or >= 0x1E18 || (Page & 15) != 8 || slot.Length != 16 || bank06.Length != 0x8000)
            throw new ArgumentException("Expected a type-two slot and a complete bank $06.");
        byte id = slot[10], parameter = slot[11];
        if (Stage != 5 || id is not (4 or 0x15 or 0x17) || id == 4 && parameter != 0x10 ||
            slot[0] == 0 || slot[1] is not (0 or 2) || slot[2] is not (0 or 2) || slot[1] == 0 && slot[2] != 0)
            throw new NotSupportedException("Unreviewed X3 marker or phase.");

        // Both callers test N after a wrapping CMP. Equality belongs
        // to the forward side. Initialization samples the axis twice.
        int axis = bank06[id == 4 ? 0x5FBE + parameter : 0x6098 + id - 0x15];
        if (axis is not (5 or 8))
            throw new NotSupportedException("Unknown marker axis.");
        int player = axis == 5 ? PlayerX : PlayerY;
        int origin = BinaryPrimitives.ReadUInt16LittleEndian(slot[axis..]);
        bool negative = ((player - origin) & 0x8000) != 0;
        byte side = (byte)(negative ? 2 : 0);
        int clocks = AxisCycles(id == 4, slot[1] == 0, negative);
        if (slot[1] != 0 && side != slot[2])
        {
            if (id != 0x17)
                throw new NotSupportedException("A background or tile change needs its own transfer service.");
            palette = (byte)(negative ? parameter >> 4 : parameter & 15);
            clocks += PaletteCycles(negative, PaletteRecords(bank06, palette));
            uploadFlags = unchecked((ushort)(uploadFlags + 1));
            if (!negative) slot[3] = 0; // STZ $02 uses a word. STX uses a byte.
        }
        slot[1] = 2;
        slot[2] = side;

        if (!inside)
        {
            // $02:D917 can also clear the placement byte. $0C itself survives.
            bool linked = BinaryPrimitives.ReadUInt16LittleEndian(slot[12..]) != 0;
            clocks += ReleaseCycles(linked);
            if (linked) link = 0;
            slot[..4].Clear();
            slot[14..].Clear();
        }
        return new(clocks, palette, uploadFlags, link);
    }

    private int PaletteRecords(ReadOnlySpan<byte> bank06, byte selector)
    {
        // $00:B67A, $00:B6B1. Both offsets are relative to $06:A172.
        // Each record copies sixteen words. The terminator has no destination.
        var table = bank06[0x2172..];
        int first = BinaryPrimitives.ReadUInt16LittleEndian(table[(2 * Stage)..]);
        int end = BinaryPrimitives.ReadUInt16LittleEndian(table[(2 * (Stage + 1))..]);
        int index = first + 2 * selector;
        if (index + 2 > end || end > table.Length)
            throw new NotSupportedException("Unknown Catfish palette list.");
        int list = BinaryPrimitives.ReadUInt16LittleEndian(table[index..]);
        for (int i = list; i + 2 <= table.Length; i += 3)
            if (BinaryPrimitives.ReadUInt16LittleEndian(table[i..]) == 0xFFFF)
                return (i - list) / 3;
        throw new NotSupportedException("Unterminated Catfish palette list.");
    }
}
