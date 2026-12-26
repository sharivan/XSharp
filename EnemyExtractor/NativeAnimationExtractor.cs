namespace XSharp.Tools.Enemies;

public sealed record ExtractedAnimationSegment(int Address, byte[] Bytes);
public sealed record ExtractedAnimationMetadata(string RomSha1, int AssemblyId, int Table, int[] Entries,
    ExtractedAnimationSegment[] Segments);

/// <summary>Extracts reviewed animation selectors and their reached native three-byte scripts.
/// This extracts metadata only; it does not generate or translate AI code.</summary>
public static class NativeAnimationExtractor
{
    private readonly record struct SelectorTable(int Address, int Count);

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<RomImage, SelectorTable[]> Directories = new();

    private static SelectorTable[] ReadDirectory(RomImage rom)
    {
        int directory = rom.Profile.Game switch
        {
            "x1" => 0xAFA000,
            "x2" => 0x2FA000,
            "x3" => 0x3F8000,
            _ => throw new InvalidDataException("Unsupported animation directory.")
        };
        // The earliest shared table ends the array of 24-bit group pointers.
        // Several assembly IDs deliberately reference the same selector table.
        int bankEnd = (directory & 0xFF0000) + 0x10000;
        int limit = bankEnd;
        var groups = new List<int>();
        for (int cursor = directory; cursor < limit; cursor += 3)
        {
            if (groups.Count == 256 || cursor + 3 > limit)
                throw new InvalidDataException("Invalid animation group directory extent.");
            int address = rom.Number(cursor, 3);
            if (address < cursor + 3 || address >= bankEnd)
                throw new InvalidDataException("Animation table is outside the directory bank.");
            groups.Add(address);
            limit = System.Math.Min(limit, address);
        }

        int[] tables = groups.Distinct().Order().Append(bankEnd).ToArray();
        var counts = new Dictionary<int, int>();
        int firstScript = bankEnd;
        for (int i = 0; i + 1 < tables.Length; i++)
        {
            int start = tables[i], next = tables[i + 1];
            // The selector is a byte doubled at word width. Contiguous tables
            // can share the same scripts (X3 $3F:D09E/$D0E8), so keep the
            // earliest script boundary until the entire run of words ends.
            int count = 0;
            while (start + count * 2 < System.Math.Min(firstScript, next))
            {
                if (count == 256)
                    throw new InvalidDataException("Animation selector exceeds the byte domain.");
                int entry = rom.RelativeWordTarget(start, count++);
                firstScript = System.Math.Min(firstScript, entry);
            }
            if (count == 0 || start + count * 2 != System.Math.Min(firstScript, next))
                throw new InvalidDataException("Invalid animation selector table extent.");
            counts.Add(start, count);
            if (firstScript < next)
                firstScript = bankEnd;
        }
        return groups.Select(address => new SelectorTable(address, counts[address])).ToArray();
    }

    private static SelectorTable GetTable(RomImage rom, int assemblyId)
    {
        var tables = Directories.GetValue(rom, ReadDirectory);
        if ((uint) assemblyId >= tables.Length)
            throw new ArgumentOutOfRangeException(nameof(assemblyId));
        return tables[assemblyId];
    }

    public static int SelectorCount(RomImage rom, int assemblyId) => GetTable(rom, assemblyId).Count;

    public static ExtractedAnimationMetadata Extract(RomImage rom, int assemblyId, int selectorCount)
    {
        var group = GetTable(rom, assemblyId);
        if (selectorCount < 1 || selectorCount > group.Count)
            throw new ArgumentOutOfRangeException(nameof(selectorCount));
        int table = group.Address, bank = table & 0xFF0000;
        var bytes = new SortedDictionary<int, byte>();
        void Retain(int address, int count)
        {
            byte[] data = rom.Read(address, count);
            for (int i = 0; i < count; i++)
                bytes[address + i] = data[i];
        }
        Retain(table, selectorCount * 2);
        var seen = new HashSet<int>();
        var entries = new int[selectorCount];
        for (int selector = 0; selector < selectorCount; selector++)
        {
            int pointer = rom.RelativeWordTarget(table, selector);
            entries[selector] = pointer;
            while (seen.Add(pointer))
            {
                if (seen.Count > 4096)
                    throw new InvalidDataException("Animation script budget exceeded; review selector extent.");
                Retain(pointer, 3);
                bool loop = (rom.Number(pointer + 1) & 128) != 0;
                pointer = bank | ((pointer + 3) & 65535);
                if (loop)
                {
                    Retain(pointer, 2);
                    pointer = bank | ((pointer + (short) rom.Number(pointer, 2)) & 65535);
                }
            }
        }
        var segments = new List<ExtractedAnimationSegment>();
        var buffer = new List<byte>();
        int start = -1;
        foreach (var (address, value) in bytes)
        {
            if (start < 0 || address != start + buffer.Count)
            {
                if (buffer.Count > 0)
                    segments.Add(new(start, buffer.ToArray()));
                start = address;
                buffer.Clear();
            }
            buffer.Add(value);
        }
        if (buffer.Count > 0)
            segments.Add(new(start, buffer.ToArray()));
        return new(rom.Sha1, assemblyId, table, entries, segments.ToArray());
    }
}
