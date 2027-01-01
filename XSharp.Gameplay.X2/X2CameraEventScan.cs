using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $00:DC50..DCE8 including empty columns, height misses and
/// placements already occupied by live actors. Supply their current
/// $7E:FA02 table addresses. Supply an optional free-slot mask
/// for camera locks, object and palette splitters and supported enemies.
/// Placed extra lives require the live $1518 bank including stale bytes.
/// </summary>
public static class X2CameraEventScan
{
    public static int Measure(ushort previousX, ushort previousY, ushort x, ushort y,
        ReadOnlySpan<byte> bank29 = default, int stage = 0, ReadOnlySpan<ushort> linkedPlacements = default,
        X2TriggerPlacementBuffer? placements = null, ReadOnlySpan<byte> itemSlots = default) =>
        Measure(previousX, previousY, x, y, out _, bank29, stage, linkedPlacements, placements, itemSlots: itemSlots);

    // One horizontal visit and ten vertical visits at most. Preserve the
    // decision path during the single pass that may allocate live actors.
    internal struct ColumnTiming
    {
        public int Misses;
        public int Hits;
        public bool TrailingMiss;
        public int FirstAllocation;
        public int AllocationCount;
    }

    // A populated column can execute record and allocation code even when
    // no actor is spawned. The interrupt clock needs to distinguish that
    // case from the short directory path before it charges any CPU work.
    internal static int Measure(ushort previousX, ushort previousY, ushort x, ushort y,
        out bool visitedRecords, ReadOnlySpan<byte> bank29, int stage, ReadOnlySpan<ushort> linkedPlacements,
        X2TriggerPlacementBuffer? placements, Span<ColumnTiming> columns = default,
        ReadOnlySpan<byte> itemSlots = default)
    {
        columns.Clear();
        if (!itemSlots.IsEmpty && itemSlots.Length != 0x300)
            throw new ArgumentException("Expected the complete X2 item bank.", nameof(itemSlots));
        visitedRecords = false;
        bool right = unchecked((short) (previousX - x)) < 0;
        bool horizontal = previousX >> 5 != x >> 5;
        int clocks = right ? 410 : 404; // $DC50..DC6E or $DC84 with BEQ taken.
        if (!horizontal && previousY == y)
            return clocks + 236;

        Span<ushort> offsets = stackalloc ushort[256];
        Span<ushort> links = stackalloc ushort[256];
        if (bank29.IsEmpty && placements?.Columns is { } stream)
        {
            if (stream.Stage != stage)
                throw new NotSupportedException("The camera placement stream belongs to another X2 stage.");
            bank29 = stream.Groups;
            ReadGroups(bank29, 0, bank29.Length, true, offsets, links);
        }
        else ReadColumns(bank29, stage, offsets, links);
        if (horizontal)
        {
            clocks += (right ? 110 : 94) - 6 + 212;
            clocks += Column(x + (right ? 256 : 0), y - 32, 288, offsets, links, bank29,
                linkedPlacements, placements, itemSlots, ref visitedRecords, out var visit);
            if (!columns.IsEmpty)
                columns[0] = visit;
        }
        if (previousY == y)
            return clocks + 236;

        // $DCAA..DCE5. Ten columns start at camera X minus 32. The last
        // BNE falls through. The vertical leading edge differs by direction.
        bool up = unchecked((short) (y - previousY)) < 0;
        clocks += up ? 300 : 284;
        clocks += 166 + 10 * 224 - 6 + 134;
        for (int i = 0; i < 10; i++)
        {
            clocks += Column(x - 32 + i * 32, up ? y - 32 : y + 240, 32, offsets, links, bank29,
                linkedPlacements, placements, itemSlots, ref visitedRecords, out var visit);
            if (!columns.IsEmpty)
                columns[i + 1] = visit;
        }
        return clocks;
    }

    private static int Column(int x, int y, int height, ReadOnlySpan<ushort> offsets, ReadOnlySpan<ushort> links,
        ReadOnlySpan<byte> bank, ReadOnlySpan<ushort> linkedPlacements, X2TriggerPlacementBuffer? placements,
        ReadOnlySpan<byte> itemSlots, ref bool visitedRecords, out ColumnTiming visit)
    {
        visit = default;
        visit.FirstAllocation = placements?.AllocationCount ?? 0;
        // $DCF7 tests the high three bits before indexing the pointer pair.
        int column = unchecked((ushort) x) >> 5;
        if (column >= 256)
            return 322;
        int clocks = 826; // Includes the end comparison at $DD1A..DD1E.
        int pos = offsets[column];
        if (pos == 0)
            return clocks;

        // $DB8B..DC4F builds five bytes per placement at $7E:FA02.
        // The first height match switches from $DD21 to the shorter
        // contiguous scan at $DDA4. Either loop can end the column.
        visitedRecords = true;
        int address = links[column];
        bool matched = false;
        int position;
        do
        {
            int row = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 1)..]);
            bool inside = unchecked((ushort) (row - y)) < height;
            if (!matched && !inside)
            {
                visit.Misses++;
                clocks += 326;
            }
            else
            {
                if (!inside)
                {
                    visit.TrailingMiss = true;
                    return clocks + 328; // $DDAE exits after the matched run.
                }
                clocks += matched ? 346 : 54 + 154 - 72;
                matched = true;
                // The vertical strip can revisit a horizontal claim before
                // the new actor has ever run. Always use the latest headers.
                var slots = placements != null && !placements.ItemSlots.IsEmpty ? placements.ItemSlots : itemSlots;
                if (linkedPlacements.Contains((ushort) address) || placements?.Owns((ushort) address) == true ||
                    HasPlacedItem(slots, (ushort) address, bank[pos..]))
                {
                    clocks += 94; // $DD34..DD39 skips the occupied placement.
                }
                else if (placements != null)
                {
                    clocks += placements.Allocate(bank, pos, (ushort) address, visit.Hits, slots);
                    visit.AllocationCount++;
                }
                else
                    throw new NotSupportedException("An X2 event in the search band needs live allocation state.");
                visit.Hits++;
            }
            address += 5;
            position = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]);
            pos += 7;
        }
        while ((position & 0x8000) == 0);
        return clocks + (matched ? 156 : 0); // $DD98..DDA2 exits at the end.
    }

    // $DD60 sets the marker and $DD92 binds the live slot to that row.
    // Use the actual row and link, never the moving item's coordinates.
    // Collected permanent items without a live owner still need an explicit
    // retained link from the host. Stale bytes do not prove occupancy.
    private static bool HasPlacedItem(ReadOnlySpan<byte> slots, ushort address, ReadOnlySpan<byte> row)
    {
        if ((row[0] & 15) != 0 || (row[4] & 0x80) == 0)
            return false;
        bool found = false;
        for (; !slots.IsEmpty; slots = slots[0x30..])
        {
            if (slots[0] == 0 || BinaryPrimitives.ReadUInt16LittleEndian(slots[12..]) != address)
                continue;
            if (found || slots[10] != row[3] || slots[11] != row[4])
                throw new NotSupportedException("Ambiguous or mismatched X2 item placement owner.");
            found = true;
        }
        return found;
    }

    private static void ReadColumns(ReadOnlySpan<byte> bank, int stage, Span<ushort> offsets, Span<ushort> links)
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
        ReadGroups(bank, pos, end, stage != 15, offsets, links);
    }

    private static void ReadGroups(ReadOnlySpan<byte> bank, int pos, int end, bool requireExactEnd,
        Span<ushort> offsets, Span<ushort> links)
    {
        offsets.Clear();
        int previous = 255, address = 0xFA02;
        while (pos < end)
        {
            int column = bank[pos++];
            if (column == previous)
            {
                if (requireExactEnd && pos != end)
                    throw new InvalidDataException("Unexpected bytes after the X2 placement terminator.");
                return;
            }
            if (previous != 255 && column < previous)
                throw new InvalidDataException("Unordered X2 placement stream.");
            offsets[column] = (ushort) pos;
            links[column] = (ushort) address;
            previous = column;
            int position;
            do
            {
                if (end - pos < 7)
                    throw new InvalidDataException("Truncated X2 placement record.");
                position = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]);
                if ((position & 0x1FFF) >> 5 != column)
                    throw new InvalidDataException("X2 placement outside its declared column.");
                if (address > 0xFFFB)
                    throw new InvalidDataException("The X2 placement table exceeds bank 7E.");
                address += 5;
                pos += 7;
            }
            while ((position & 0x8000) == 0);
        }
        throw new InvalidDataException("Missing X2 placement terminator.");
    }
}
