namespace XSharp.Gameplay.X2;

/// <summary>
/// Timing inputs for the normal $D42A record. Group, Frame, Flags and Y
/// come from actor offsets $16, $17, $11 and $08 respectively.
/// </summary>
public readonly record struct X2Cx4SpriteRecord(byte Group, byte Frame, byte Flags, ushort Y);

/// <summary>
/// HG51B page zero work for X2 USA. Counts instructions, taken branches,
/// skips and ROM waits along the command-zero paths. Only the component
/// count, size flag and vertical displacement affect these paths. No sprite
/// output, tile data or copy of the source image is retained.
/// </summary>
public readonly struct X2Cx4SpriteWork
{
    public int DeviceCycles { get; }
    public int Examined { get; }
    public int Accepted { get; }
    public int Unused { get; }

    private X2Cx4SpriteWork(int cycles, int examined, int accepted, int unused)
    {
        DeviceCycles = cycles;
        Examined = examined;
        Accepted = accepted;
        Unused = unused;
    }

    /// <summary>
    /// Supply a headerless LoROM, camera word $1E60, reserved OAM count $E4
    /// and the ordered $6220 records, including the player when visible.
    /// The ordinary header has a low-table displacement of four times $E4.
    /// </summary>
    public static X2Cx4SpriteWork Measure(ReadOnlySpan<byte> image, ushort cameraY, int reserved,
        ReadOnlySpan<X2Cx4SpriteRecord> records)
    {
        if (reserved is < 0 or >= 128)
            throw new ArgumentOutOfRangeException(nameof(reserved));
        if (records.Length > 64)
            throw new ArgumentOutOfRangeException(nameof(records));

        // $00..1F or the taken $0C branch to $DA. The CPU sets $7F50
        // to $44. Two words execute between a ROM issue and its WAIT
        // retirement, leaving three of the five device clocks outstanding.
        const int romWait = 1 + 4 - 2;
        int cycles = records.IsEmpty ? 13 + 2 : 32;
        int examined = 0, used = reserved;
        for (int i = 0; i < records.Length; i++)
        {
            var record = records[i];
            bool flipX = (record.Flags & 0x40) != 0;
            bool flipY = (record.Flags & 0x80) != 0;
            int origin = unchecked((short) record.Y - (short) cameraY);
            int directory = Pointer(image, 0x0D8000 + 3 * record.Group);
            int address = Pointer(image, directory + 3 * (record.Frame & 127));
            int count = Source(image, address, 1)[0];
            if (count == 0)
                throw new InvalidDataException("A zero count would underflow the command-zero loop.");
            var data = Source(image, address, 1 + 4 * count);
            cycles += 56 + romWait; // $20..57 once per active record
            for (int component = 0; component < count; component++)
            {
                examined++;
                int offset = 1 + 4 * component;
                int dy = unchecked((sbyte) data[offset + 2]);
                if (flipY)
                    dy = -dy - ((data[offset] & 0x20) != 0 ? 16 : 8);

                // $58..86. A taken SKIP consumes one additional clock.
                // The two mirror paths each cost one more than the JMP.
                cycles += 11 + 12 + 4 + 12 + 6 + 3 * romWait
                    + (flipX ? 1 : 0) + (flipY ? 1 : 0);
                if (origin + dy is < -15 or >= 224)
                    cycles += 2; // $86 taken to $BD
                else
                {
                    // $87..BC. Every fourth accepted entry closes a high-table byte.
                    used++;
                    cycles += 37 + romWait + (used % 4 == 0 ? 13 : 4) + 5;
                    if (used == 128)
                        return new(cycles + 2 + 1, examined, used - reserved, 0); // $BC to HALT
                }
                cycles += 8 + (component + 1 == count ? 1 : 3); // $BD..C5
            }
            cycles += 8 + (i + 1 == records.Length ? 1 : 3); // $C6..CE
        }

        if (!records.IsEmpty)
            cycles += 4 + (used % 4 == 0 ? 2 : 7); // $CF..D9
        int unused = 128 - used;
        // $DA..EC. The final trip skips the JMP. Include HALT itself.
        cycles += 5 + 1 + 3 + 11 * unused - 2 + 1;
        return new(cycles, examined, used - reserved, unused);
    }

    private static int Pointer(ReadOnlySpan<byte> image, int address)
    {
        var data = Source(image, address, 3);
        return data[0] | data[1] << 8 | data[2] << 16;
    }

    private static ReadOnlySpan<byte> Source(ReadOnlySpan<byte> image, int address, int count)
    {
        int low = address & 0x7FFF;
        int offset = ((address >> 16) & 0x7F) * 0x8000 + low;
        if ((address & 0x408000) != 0x8000 || low + count > 0x8000 || offset + count > image.Length)
            throw new InvalidDataException("The command-zero metadata must fit a mapped LoROM bank.");
        return image.Slice(offset, count);
    }
}
