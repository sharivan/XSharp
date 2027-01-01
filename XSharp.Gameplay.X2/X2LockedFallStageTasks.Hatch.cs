using System.Buffers.Binary;

using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    internal readonly record struct HatchPass(long Script, long? Maps, long? Action);

    /// <summary>
    /// The held item pass at $00:CED7. With no closing marker, stop at
    /// $01:DDC3 for the visibility update. Otherwise stop at $01:DDCF,
    /// before the second player check in ReleaseGateDoor.
    /// </summary>
    internal static HatchPass AdvanceGateHatch(SnesNtscCpuClock clock, Span<byte> ram,
        ReadOnlySpan<byte> image, int itemSlot)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (ram.Length != 0x20000)
            throw new ArgumentException("The hatch needs the scene maps and transfer queue in full WRAM.", nameof(ram));
        if ((uint) itemSlot >= 16)
            throw new ArgumentOutOfRangeException(nameof(itemSlot));
        var door = ram.Slice(0x1518 + itemSlot * 48, 48);
        if (ram[0x1F28] == 0 || ram[0x1FAD] != 0 || door[0] != 0xFF || door[1] != 8 ||
            door[10] != 6 || door[11] != 0x80 || (door[15] & 128) != 0)
            throw new NotSupportedException("Expected a held Intro hatch waiting for its final script marker.");

        void Spend(int cycles)
        {
            if (clock.AdvanceCpuWork(cycles).VBlankEdges != 0)
                throw new NotSupportedException("Interrupted X2 hatch update.");
        }

        Spend(HeldHatchSweep(ram, itemSlot));
        long script = clock.MasterCycles;
        Spend(AdvanceHatchCell(door, image));
        if ((door[15] & 128) == 0)
            return new(script, null, null);

        long maps = clock.MasterCycles;
        Spend(RestoreHatchMaps(ram, image, door));
        long action = clock.MasterCycles;
        // $08:DC9C queues the saved action even if HP is zero.
        ram[0xA7B] = (byte)(ram[0xA42] | 128);
        ram[0xA7D] |= 128;
        ram[0xA46] = 0;
        Spend(352);
        return new(script, maps, action);
    }

    private static int AdvanceHatchCell(Span<byte> door, ReadOnlySpan<byte> image)
    {
        // $08:C673. The script owns the draw flag, independently of
        // the final saved Y coordinate used for the terrain update.
        door[14] &= 127;
        if (--door[19] != 0)
            return 340;

        int cursor = Word(door, 20) + 3;
        var cell = HatchRom(image, 0x2F, cursor, 3);
        PutHatchWord(door, 20, cursor);
        door[19] = cell[0];
        door[15] = cell[1];
        door[23] = (byte)(cell[2] | 128);
        // $08:C6CB and $08:C6D0 index the same base by one and two
        // with 8-bit Y. Each crossing adds one internal cycle.
        return ((door[15] & 128) == 0 ? 914 : 920) + HatchPageClocks(cursor);
    }

    private static int HatchPageClocks(int cursor) => (cursor & 255) switch { 255 => 12, 254 => 6, _ => 0 };

    // $01:DE92 visits the six maps in row order. Closing uses a
    // different table and writes two copies of each map by column.
    private static int OpenHatchMaps(Span<byte> ram, ReadOnlySpan<byte> image, Span<byte> door)
    {
        int table = 0xE365 + 12 * (door[11] & 127);
        var maps = HatchRom(image, 6, table, 12);
        int work = 616 + 292 + 330 + 446 + 292 + 330 + 64;
        for (int cell = 0; cell < 6; cell++)
        {
            int x = (ushort)(Word(door, 5) + 16 * (cell % 3 - 1));
            int y = (ushort)(Word(door, 26) + 16 * (cell / 3));
            PutHatchWord(door, 0x27, table + 2 * cell);
            work += RestoreHatchCell(ram, image, x, y, Word(maps, cell * 2));
        }
        return work;
    }

    private static int HeldHatchSweep(ReadOnlySpan<byte> ram, int itemSlot)
    {
        // Frozen dispatch skips ordinary positive records after a separate
        // sign test. A negative record has to execute its own handler.
        int sweep = 624;
        for (int i = 0; i < itemSlot; i++)
        {
            int status = ram[0x1518 + i * 48];
            if (status >= 128)
                throw new NotSupportedException("An earlier item needs a live visit.");
            sweep += status == 0 ? 242 : 310;
        }
        return sweep;
    }

    private static ReadOnlySpan<byte> HatchRom(ReadOnlySpan<byte> image, int bank, int address, int length)
    {
        int index = (bank & 127) * 0x8000 + address - 0x8000;
        if (address < 0x8000 || address + length > 0x10000 || index + length > image.Length)
            throw new ArgumentException("Invalid hatch data in the X2 image.", nameof(image));
        return image.Slice(index, length);
    }

    private static void PutHatchWord(Span<byte> data, int offset, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(data[offset..], (ushort) value);

    private static int RestoreHatchMaps(Span<byte> ram, ReadOnlySpan<byte> image, Span<byte> door)
    {
        // $01:DDF3 uses the saved origin, not the closing sprite's +16.
        // Each column uses a different map ID for its two cells.
        int table = 0xE375 + 6 * ram[0x1FAD];
        var maps = HatchRom(image, 6, table, 6);
        int work = 600 + 370 + 408 + 3 * 116 + 64;
        for (int column = 0; column < 3; column++)
        {
            int x = (ushort)(Word(door, 5) + 16 * (column - 1));
            PutHatchWord(door, 0x27, table + 2 * column);
            for (int row = 0; row < 2; row++)
            {
                int y = (ushort)(Word(door, 26) + 16 * row);
                work += RestoreHatchCell(ram, image, x, y, Word(maps, column * 2));
            }
        }
        return work;
    }

    private static int RestoreHatchCell(Span<byte> ram, ReadOnlySpan<byte> image, int x, int y, ushort map)
    {
        // $08:CBCD updates collision even when the VRAM request is clipped.
        int page = 0xE800 + ((y >> 8 & 31) << 5) + (x >> 8 & 31);
        int column = (x & 0xF0) >> 3;
        int offset = ((y & 0xF0) << 1) + column;
        // $08:CBDE writes with a long indexed address. The page
        // offset itself uses a 16-bit index.
        int displacement = (ushort)(ram[page] * 512);
        PutHatchWord(ram, 0, x);
        PutHatchWord(ram, 2, y);
        PutHatchWord(ram, 4, x >> 8 & 31);
        PutHatchWord(ram, 6, offset);
        PutHatchWord(ram, 8, map);
        PutHatchWord(ram, 0x10, 0xE800);
        PutHatchWord(ram, 0x12, 0x7E);
        PutHatchWord(ram, 0x2800 + displacement + offset, map);

        // $00:B7CC sets the camera context before either signed test.
        PutHatchWord(ram, 0x1FDE, 0x5000);
        ram.Slice(0x1E5D, 2).CopyTo(ram[0x1FE0..]);
        ram.Slice(0x1E60, 2).CopyTo(ram[0x1FE2..]);
        ram.Slice(0x1E7A, 4).CopyTo(ram[0x1FE4..]);
        PutHatchWord(ram, 0x1FE8, 0x2800);
        ram.Slice(0x9C5, 3).CopyTo(ram[0x1FEA..]);
        PutHatchWord(ram, 0x1FED, 0xE800);
        const int terrain = 1406;
        int dx = (short)(x - Word(ram, 0x1FE0) + 16);
        int dy = (short)(y - Word(ram, 0x1FE2) + 16);
        if (dx < 0) return terrain + 1344;
        if (dx >= 288) return terrain + 1390;
        if (dy < 0) return terrain + 1536;
        if (dy >= 256) return terrain + 1582;

        // $00:B78E and $00:B6DB. One 16x16 map produces two four-byte
        // row transfers. Preserve the head and any earlier requests.
        int destination = 0x5000 + ((x & 0x100) << 2) + ((y & 0xF0) << 2) + column;
        // $00:B742 reads the newly selected map within bank $7E.
        int origin = (ushort)(0x2800 + ram[page] * 512);
        int address = (ushort)(origin + offset);
        int tiles = (ushort)(Word(ram, 0x1FEA) + Word(ram, address) * 8);
        var source = HatchRom(image, ram[0x1FEC], tiles, 8);
        PutHatchWord(ram, 0x0E, origin + column);
        PutHatchWord(ram, 0x10, destination);
        PutHatchWord(ram, 0x14, page);
        PutHatchWord(ram, 0x18, address);
        PutHatchWord(ram, 0x1C, tiles + 8);
        int head = Word(ram, 0xA6);
        if (head > 0xFF0)
            throw new NotSupportedException("Hatch transfer would leave the current WRAM bank.");
        for (int line = 0; line < 2; line++)
        {
            var request = ram.Slice(0xF000 + head + line * 8, 8);
            request[0] = 0x80;
            PutHatchWord(request, 1, destination + line * 32);
            request[3] = 4;
            source.Slice(line * 4, 4).CopyTo(request[4..]);
        }
        PutHatchWord(ram, 0xA6, head + 16);
        return terrain + 5000;
    }
}
