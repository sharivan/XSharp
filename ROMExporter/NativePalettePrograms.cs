using System.Buffers.Binary;
using XSharp.Engine.Levels;

namespace XSharp.Exporter;

/// <summary>Small actor33's palette bytecode, read without any engine or emulator dependency.</summary>
public static class NativePalettePrograms
{
    public static PaletteAnimationData Read(byte[] rom, int game, int program)
    {
        if (game is < 0 or > 2 || program is < 0 or > 127) throw new ArgumentOutOfRangeException();
        int header = rom.Length % 32768 == 512 ? 512 : 0;
        int Offset(int address) => header + ((address >> 16 & 127) * 32768) + (address & 32767);
        byte Byte(int address) => rom[Offset(address)];
        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(Offset(address), 2));
        int bank = game == 0 ? 0x850000 : 0x050000;
        int directory = bank | (game == 0 ? 0x8022 : 0x8000);
        int cursor = bank | Word(directory + program * 2);
        if ((cursor & 0x8000) == 0) throw new InvalidDataException("Invalid native palette program pointer.");
        int first = Byte(cursor++);
        int count = game == 0 ? 16 : Byte(cursor++);
        if (game != 0 && (first & 1) != 0) throw new InvalidDataException("Unaligned native palette destination.");
        first = game == 0 ? first : first / 2;
        if (count == 0 || first + count > 256) throw new InvalidDataException("Invalid native palette range.");
        var frames = new List<PaletteAnimationFrame>();
        var seen = new Dictionary<int, int>();
        while (!seen.ContainsKey(cursor))
        {
            if (frames.Count >= 2048) throw new InvalidDataException("Unbounded native palette program.");
            if (Byte(cursor) == 0)
            {
                cursor++;
                cursor += unchecked((short)Word(cursor));
                if (!seen.ContainsKey(cursor)) throw new InvalidDataException("Palette loop does not target an earlier frame.");
                break;
            }
            seen.Add(cursor, frames.Count);
            int colors = (game == 2 ? 0x0C0000 : bank) | Word(cursor + 1);
            var frame = new PaletteAnimationFrame { Duration = Byte(cursor), Colors = new ushort[count] };
            for (int i = 0; i < count; i++) frame.Colors[i] = Word(colors + i * 2);
            frames.Add(frame); cursor += 3;
        }
        var data = new PaletteAnimationData { FirstColor = first, LoopFrame = seen[cursor], Frames = frames.ToArray() };
        data.Validate(); return data;
    }

    // X1 $82:FF5C advances the palette selector by two per checkpoint.
    // $82:8011 resolves each entry in bank $86 and reads its colors in $85.
    public static PaletteAnimationData ReadFortressProgress(byte[] rom)
    {
        int header = rom.Length % 32768 == 512 ? 512 : 0;
        int Offset(int bank, int address, int length)
        {
            int offset = header + (bank & 0x7F) * 32768 + (address & 32767);
            if (address < 0x8000 || address + length > 0x10000 || offset > rom.Length - length)
                throw new InvalidDataException("Fortress palette crosses the source bank.");
            return offset;
        }
        var frames = new PaletteAnimationFrame[9];
        for (int i = 0; i < frames.Length; i++)
        {
            int pointer = Offset(0x86, 0x8133 + 0xA6 + i * 2, 2);
            int address = BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(pointer));
            var entry = rom.AsSpan(Offset(0x86, address, 5), 5);
            if (entry[0] != 16 || entry[3] != 0x50 || entry[4] != 0)
                throw new InvalidDataException("Invalid fortress palette transfer.");
            int source = Offset(0x85, BinaryPrimitives.ReadUInt16LittleEndian(entry[1..]), 32);
            var colors = new ushort[16];
            for (int j = 0; j < colors.Length; j++)
                colors[j] = BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(source + j * 2));
            frames[i] = new PaletteAnimationFrame { Duration = 1, Colors = colors };
        }
        var data = new PaletteAnimationData { FirstColor = 0x50, LoopFrame = -1, Frames = frames };
        data.Validate();
        return data;
    }

    // X2 type 2 selector $12, $04:DDB0. The directory uses byte offsets
    // into $05:B100 and a negative word terminates the sequence.
    public static PaletteAnimationData ReadGatorSunset(byte[] rom)
    {
        int header = rom.Length % 32768 == 512 ? 512 : 0;
        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(
            rom.AsSpan(header + (address >> 16) * 32768 + (address & 32767), 2));
        var frames = new List<PaletteAnimationFrame>();
        for (int offset = 0; offset <= 254; offset += 2)
        {
            int source = Word(0x06F1A0 + offset);
            if (source >= 0x8000)
            {
                var data = new PaletteAnimationData { FirstColor = 0xA0 / 2, LoopFrame = -1, Frames = frames.ToArray() };
                data.Validate();
                return data;
            }
            if (source > 0x4EC0) throw new InvalidDataException("Gator palette crosses the source bank.");
            var colors = new ushort[32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Word(0x05B100 + source + i * 2);
            // The handler tests zero before decrementing, so the next write takes one extra update.
            frames.Add(new PaletteAnimationFrame { Duration = 0x04B0 + 1, Colors = colors });
        }
        throw new InvalidDataException("Unterminated Gator palette sequence.");
    }

    public static (int Left, int Right, int Top, int Bottom) Bounds(byte[] rom, int game, int program)
    {
        int header = rom.Length % 32768 == 512 ? 512 : 0;
        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(header + ((address >> 16 & 127) * 32768) + (address & 32767), 2));
        if (game == 0) return (Word(0x86E324 + program * 2), Word(0x86E360 + program * 2), 0, 65536);
        int at = (game == 1 ? 0x06EE5B : 0x06DBE1) + program * 8;
        return (Word(at), Word(at + 2), Word(at + 4), Word(at + 6));
    }
}
