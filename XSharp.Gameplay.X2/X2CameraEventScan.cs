using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $00:DC50..DCE8 including empty columns and populated columns
/// for which every $DCE9 height test misses. The first entry in range
/// requires live placement state and a separate allocation path.
/// </summary>
public static class X2CameraEventScan
{
    public static int Measure(ushort previousX, ushort previousY, ushort x, ushort y,
        ReadOnlySpan<byte> bank29 = default, int stage = 0)
    {
        bool right = unchecked((short) (previousX - x)) < 0;
        bool horizontal = previousX >> 5 != x >> 5;
        int clocks = right ? 410 : 404; // $DC50..DC6E or $DC84 with BEQ taken.
        if (!horizontal && previousY == y)
            return clocks + 236;

        Span<ushort> offsets = stackalloc ushort[256];
        ReadColumns(bank29, stage, offsets);
        if (horizontal)
        {
            clocks += (right ? 110 : 94) - 6 + 212;
            clocks += Column(x + (right ? 256 : 0), y - 32, 288, offsets, bank29);
        }
        if (previousY == y)
            return clocks + 236;

        // $DCAA..DCE5. Ten columns start at camera X minus 32. The last
        // BNE falls through. The vertical leading edge differs by direction.
        bool up = unchecked((short) (y - previousY)) < 0;
        clocks += up ? 300 : 284;
        clocks += 166 + 10 * 224 - 6 + 134;
        for (int i = 0; i < 10; i++)
            clocks += Column(x - 32 + i * 32, up ? y - 32 : y + 240, 32, offsets, bank29);
        return clocks;
    }

    private static int Column(int x, int y, int height, ReadOnlySpan<ushort> offsets, ReadOnlySpan<byte> bank)
    {
        // $DCF7 tests the high three bits before indexing the pointer pair.
        int column = unchecked((ushort) x) >> 5;
        if (column >= 256)
            return 322;
        int clocks = 826; // Through $DD1E and the return at $DDB3.
        int pos = offsets[column];
        if (pos == 0)
            return clocks;

        // $DB8B..DC4F builds an entry at $7E:FA02 for each placement,
        // including already active or disabled slots. $DD21 compares Y
        // before reading that status. Y is the full unsigned word.
        int position;
        do
        {
            int row = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 1)..]);
            if (unchecked((ushort) (row - y)) < height)
                throw new NotSupportedException("An X2 event in the search band needs live allocation state.");
            clocks += 326; // $DD1A..DD32 with BNE taken and BCC clear.
            position = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]);
            pos += 7;
        }
        while ((position & 0x8000) == 0);
        return clocks;
    }

    private static void ReadColumns(ReadOnlySpan<byte> bank, int stage, Span<ushort> offsets)
    {
        if (bank.IsEmpty)
            throw new NotSupportedException("An X2 camera crossing requires the stage placement stream.");
        if (bank.Length != 0x8000 || (uint) stage >= 16)
            throw new ArgumentException("Supply X2 bank 29 and a valid stage index.");

        // $29:D3D1. Each group begins with its 32-pixel column number.
        // Bit 15 ends one group. A repeated column terminates the stream.
        const int directory = 0x53D1;
        int pos = BinaryPrimitives.ReadUInt16LittleEndian(bank[(directory + 2 * stage)..]) - 0x8000;
        int end = stage == 15 ? bank.Length :
            BinaryPrimitives.ReadUInt16LittleEndian(bank[(directory + 2 * stage + 2)..]) - 0x8000;
        if (pos < directory + 32 || pos >= end)
            throw new InvalidDataException("Invalid X2 placement bounds.");
        offsets.Clear();
        int previous = 255;
        while (pos < end)
        {
            int column = bank[pos++];
            if (column == previous)
            {
                if (stage != 15 && pos != end)
                    throw new InvalidDataException("Unexpected bytes after the X2 placement terminator.");
                return;
            }
            if (previous != 255 && column < previous)
                throw new InvalidDataException("Unordered X2 placement stream.");
            offsets[column] = (ushort) pos;
            previous = column;
            int position;
            do
            {
                if (end - pos < 7)
                    throw new InvalidDataException("Truncated X2 placement record.");
                position = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]);
                if ((position & 0x1FFF) >> 5 != column)
                    throw new InvalidDataException("X2 placement outside its declared column.");
                pos += 7;
            }
            while ((position & 0x8000) == 0);
        }
        throw new InvalidDataException("Missing X2 placement terminator.");
    }
}
