using System;
using System.IO;

namespace XSharp.Engine.Parity;

internal readonly record struct Cx4SpriteRecord(byte Group, byte Frame, byte Flags, ushort Y);

/// <summary>
/// Page zero uses the same program, component format and $7F50 wait
/// setting in X2 and X3 USA. Count only the work, without storing output.
/// </summary>
internal readonly record struct Cx4SpriteWork(int DeviceCycles, int Examined, int Accepted, int Unused)
{
    /// <summary>
    /// Supply a headerless LoROM, camera word $1E60, reserved OAM count $E4
    /// and the ordered $6220 records, including the player when visible.
    /// The ordinary header has a low-table displacement of four times $E4.
    /// </summary>
    public static Cx4SpriteWork Measure(ReadOnlySpan<byte> image, ushort cameraY, int reserved,
        ReadOnlySpan<Cx4SpriteRecord> records)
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
            var data = ComponentData(image, record.Group, record.Frame);
            int count = data[0];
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

    // When the object list cannot exhaust OAM, individual coordinates
    // affect command time only through the number of accepted components.
    // Each mirror axis adds one clock for every examined component.
    // Supplying fewer guaranteed acceptances gives a lower bound because
    // even the shortest store costs more than a clip and an unused slot.
    internal static int MinimumCycles(int reserved, int records, int examined, int accepted, int mirrors)
    {
        if (reserved is < 0 or >= 128 || records is < 1 or > 64 || examined < records ||
            examined >= 128 - reserved || accepted < 0 || accepted > examined ||
            mirrors < 0 || mirrors > 2 * examined)
            throw new NotSupportedException("Expected a nonempty command with space left in OAM.");

        int used = reserved + accepted;
        int setup = 32 + records * (59 + 11) - 2;
        int components = (54 + 11) * examined - 2 * records + mirrors;
        int stores = 2 * (examined - accepted) + (37 + 3 + 4 + 5) * accepted +
            9 * (used / 4 - reserved / 4);
        int close = 4 + (used % 4 == 0 ? 2 : 7) + 8 + 11 * (128 - used);
        return setup + components + stores + close;
    }

    // $20..57 selects the same component stream for timing and OAM output.
    internal static ReadOnlySpan<byte> ComponentData(ReadOnlySpan<byte> image, byte group, byte frame)
    {
        int directory = Pointer(image, 0x0D8000 + 3 * group);
        int address = Pointer(image, directory + 3 * (frame & 127));
        int count = Source(image, address, 1)[0];
        if (count == 0)
            throw new InvalidDataException("A zero count would underflow the command-zero loop.");
        return Source(image, address, 1 + 4 * count);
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
