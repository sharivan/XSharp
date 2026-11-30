using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2ObjectGraphicsLoad(byte Resource, ushort DestinationWord, ushort PaletteOffset, byte PalettePage);

public readonly record struct X2CompressedGraphicsResource(int SourceAddress, ushort OutputSize);

/// <summary>
/// Bounded metadata reader for the X2 USA object loading task ($00:AD38).
/// Callers supply bank-shaped metadata buffers; no emulator or graphics device is needed.
/// Compressed resource pointers are in bank $06, not the loader's data bank $2A.
/// </summary>
public static class X2ObjectGraphicsMetadata
{
    private const int LoadTable = 0xB2D4;

    public static int GetStageCount(ReadOnlySpan<byte> bank2A)
    {
        ValidateBank(bank2A);
        int first = Word(bank2A, LoadTable);
        if (first is < 2 or > 512 || (first & 1) != 0)
            throw new InvalidDataException("Invalid object graphics stage table.");
        return first / 2;
    }

    public static int GetLoadSetCount(ReadOnlySpan<byte> bank2A, int stage)
    {
        int stages = GetStageCount(bank2A);
        if ((uint) stage >= stages)
            throw new ArgumentOutOfRangeException(nameof(stage));
        int begin = Word(bank2A, LoadTable + stage * 2);
        int end = 0x10000 - LoadTable;
        for (int i = 0; i < stages; i++)
        {
            int table = Word(bank2A, LoadTable + i * 2);
            if (table < stages * 2 || (table & 1) != 0)
                throw new InvalidDataException("Invalid object graphics load-set table.");
            // Stage tables are not in stage-number order (Sponge precedes Ostrich).
            if (table > begin)
                end = System.Math.Min(end, table);
            end = System.Math.Min(end, Word(bank2A, LoadTable + table));
        }
        if (end <= begin || ((end - begin) & 1) != 0)
            throw new InvalidDataException("Invalid object graphics load-set bounds.");
        return (end - begin) / 2;
    }

    public static X2ObjectGraphicsLoad[] ReadLoadSet(ReadOnlySpan<byte> bank2A, int stage, int loadSet)
    {
        int count = GetLoadSetCount(bank2A, stage);
        if ((uint) loadSet >= count)
            throw new ArgumentOutOfRangeException(nameof(loadSet));
        int table = LoadTable + Word(bank2A, LoadTable + stage * 2);
        int pointer = LoadTable + Word(bank2A, table + loadSet * 2);
        var result = new List<X2ObjectGraphicsLoad>();
        for (int i = 0; ; i++, pointer += 6)
        {
            byte resource = Byte(bank2A, pointer);
            if (resource == 255)
                return result.ToArray();
            if (i == 255)
                throw new InvalidDataException("Unterminated object graphics load set.");
            result.Add(new(resource, Word(bank2A, pointer + 1), Word(bank2A, pointer + 3), Byte(bank2A, pointer + 5)));
        }
    }

    public static X2CompressedGraphicsResource ReadResource(ReadOnlySpan<byte> bank06, byte resource)
    {
        ValidateBank(bank06);
        if (resource == 255)
            throw new ArgumentOutOfRangeException(nameof(resource));
        int pointer = 0xFA01 + resource * 5;
        int source = Word(bank06, pointer) | (Byte(bank06, pointer + 2) << 16);
        ushort size = Word(bank06, pointer + 3);
        if ((source & 0xFFFF) < 0x8000 || size == 0)
            throw new InvalidDataException("Invalid compressed object graphics resource.");
        return new(source, size);
    }

    /// <summary>Returns only the bounded transfer script, including explicit cooperative yield markers.</summary>
    public static byte[] ReadTransferScript(ReadOnlySpan<byte> bank2A, byte resource)
    {
        ValidateBank(bank2A);
        if (resource == 255)
            throw new ArgumentOutOfRangeException(nameof(resource));
        int pointer = 0xFB02 + Word(bank2A, 0xFB02 + resource * 2);
        var script = new List<byte>();
        if (Byte(bank2A, pointer) == 0)
            return [0];
        for (int i = 0; i < 256; i++)
        {
            byte units = Byte(bank2A, pointer++);
            if (units == 255)
            {
                script.Add(units);
                units = Byte(bank2A, pointer++);
            }
            if (units is 0 or 255)
                throw new InvalidDataException("Invalid object graphics transfer size.");
            byte destination = Byte(bank2A, pointer++);
            script.Add(units);
            script.Add(destination);
            if ((destination & 128) != 0)
                return script.ToArray();
        }
        throw new InvalidDataException("Unterminated object graphics transfer script.");
    }

    private static void ValidateBank(ReadOnlySpan<byte> bank)
    {
        if (bank.Length != 0x8000)
            throw new ArgumentException("Expected a $8000..FFFF ROM metadata bank.", nameof(bank));
    }

    private static byte Byte(ReadOnlySpan<byte> bank, int address)
    {
        if (address is < 0x8000 or > 0xFFFF)
            throw new InvalidDataException("Object graphics metadata leaves its ROM bank.");
        return bank[address - 0x8000];
    }

    private static ushort Word(ReadOnlySpan<byte> bank, int address)
    {
        return (ushort) (Byte(bank, address) | (Byte(bank, address + 1) << 8));
    }
}
