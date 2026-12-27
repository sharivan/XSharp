using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $00:DC50..DCE8, including any $DCE9 searches whose columns are
/// absent from the stage placement stream. An absent source column has
/// identical adjacent pointers at $7E:F800. A populated source column may
/// have filtered or already active entries, so this planner rejects it.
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

        Span<byte> present = stackalloc byte[256];
        ReadColumns(bank29, stage, present);
        if (horizontal)
        {
            clocks += (right ? 110 : 94) - 6 + 212;
            clocks += Column(x + (right ? 256 : 0), present);
        }
        if (previousY == y)
            return clocks + 236;

        // $DCAA..DCE5. Ten columns start at camera X minus 32. The last
        // BNE falls through. The vertical leading edge differs by direction.
        clocks += unchecked((short) (y - previousY)) < 0 ? 300 : 284;
        clocks += 166 + 10 * 224 - 6 + 134;
        for (int i = 0; i < 10; i++)
            clocks += Column(x - 32 + i * 32, present);
        return clocks;
    }

    private static int Column(int x, ReadOnlySpan<byte> present)
    {
        // $DCF7 tests the high three bits before indexing the pointer pair.
        int column = unchecked((ushort) x) >> 5;
        if (column >= 256)
            return 322;
        if (present[column] != 0)
            throw new NotSupportedException("A populated X2 event column needs live placement and allocation state.");
        return 826; // $DD1C falls through to JMP $DDB3.
    }

    private static void ReadColumns(ReadOnlySpan<byte> bank, int stage, Span<byte> present)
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
        present.Clear();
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
            present[column] = 1;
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
