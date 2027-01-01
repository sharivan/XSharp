using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>X3 USA $04:B94A. The caller owns the JSL or JML.</summary>
internal readonly record struct X3AnimationTick(ushort Page, byte Timer, ushort Pointer, byte Flags, byte Pose)
{
    // A changed script image proves that the old timer expired.
    // A direct rebind is handled by the caller. A loop and either
    // of the page-crossing penalties can only add clocks.
    internal static int MinimumCycles(ushort page, bool expired)
    {
        int penalty = (page & 255) == 0 ? 0 : 6;
        return expired ? 740 + 11 * penalty : 226 + penalty;
    }

    // $04:B95F. A loop reads the relative word after the current cell.
    internal static int LoopCycles(ushort page) => 96 + ((page & 255) == 0 ? 0 : 12);

    // The byte-indexed reads at $B9A2 and $B9A7 can cross independently.
    internal static int PageCrossing(int next) => (next & 255) switch { 255 => 12, 254 => 6, _ => 0 };

    public X3AnimationTick Advance(ReadOnlySpan<byte> bank3F, out int clocks)
    {
        clocks = MinimumCycles(Page, false);
        byte timer = unchecked((byte)(Timer - 1));
        if (timer != 0) return this with { Timer = timer };

        int next = Pointer + 3;
        if (Pointer < 0x8000 || next > 0xFFFF || bank3F.Length != 0x8000)
            throw new NotSupportedException("Expected an X3 script in bank $3F.");
        clocks = MinimumCycles(Page, true);
        // $B95F tests the old flags. The relative word follows the
        // current three-byte record and uses its own address as base.
        if ((Flags & 0x80) != 0)
        {
            if (next == 0xFFFF) throw new NotSupportedException("The relative word crosses a bank.");
            next += BinaryPrimitives.ReadInt16LittleEndian(bank3F[(next - 0x8000)..]);
            clocks += LoopCycles(Page);
        }
        if (next is < 0x8000 or > 0xFFFD)
            throw new NotSupportedException("The next X3 frame leaves the script bank.");
        clocks += PageCrossing(next);
        var entry = bank3F[(next - 0x8000)..];
        return new(Page, entry[0], (ushort)next, entry[1], (byte)(entry[2] | 0x80));
    }
}

/// <summary>
/// X3 USA $04:BC95 / $04:BCA2. Count records and update the cursor
/// and transfer budget. The source displacement and VRAM destination
/// change packet contents but do not alter this producer's CPU work.
/// </summary>
internal readonly record struct X3PoseTransfer(ushort Page, bool Alternate, byte Pose, ushort Table,
    byte Cursor, byte Units)
{
    public X3PoseTransfer Advance(ReadOnlySpan<byte> bank05, out int clocks)
    {
        int penalty = (Page & 255) == 0 ? 0 : 6;
        clocks = 226 + penalty + (Alternate ? 38 : 0);
        if ((Pose & 0x80) == 0) return this;

        byte pose = (byte)(Pose & 127);
        int index = Table + pose * 2;
        if (Table < 0x8000 || index >= 0xFFFF || bank05.Length != 0x8000)
            throw new NotSupportedException("Expected an X3 pose directory in bank $05.");
        int record = Table + BinaryPrimitives.ReadUInt16LittleEndian(bank05[(index - 0x8000)..]);
        if (record > 0xFFFF) throw new NotSupportedException("The X3 transfer list leaves bank $05.");
        record -= 0x8000;
        clocks += 682 + 5 * penalty;
        if (bank05[record] == 0) return this with { Pose = pose };

        // $BCE2..BD4E. Only the first length can signal an empty list.
        // Bit 15 in the destination marks the final six-byte record.
        int units = Units, cursor = Cursor;
        while (record <= bank05.Length - 6)
        {
            units += bank05[record] >> 1;
            cursor += 8;
            clocks += 1094 + penalty;
            if ((bank05[record + 5] & 0x80) != 0)
            {
                clocks -= 18;
                return this with { Pose = pose, Cursor = unchecked((byte)cursor), Units = unchecked((byte)units) };
            }
            record += 6;
        }
        throw new NotSupportedException("Unterminated X3 pose transfer list.");
    }
}
