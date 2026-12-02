namespace XSharp.Tools.Enemies;

public sealed record ExtractedAnimationSegment(int Address, byte[] Bytes);
public sealed record ExtractedAnimationMetadata(string RomSha1, int AssemblyId, int Table, int[] Entries,
    ExtractedAnimationSegment[] Segments);

/// <summary>Extracts reviewed animation selectors and their reached native three-byte scripts.
/// This extracts metadata only; it does not generate or translate AI code.</summary>
public static class NativeAnimationExtractor
{
    public static ExtractedAnimationMetadata Extract(RomImage rom, int assemblyId, int selectorCount)
    {
        if (assemblyId is < 0 or > 255 || selectorCount is < 1 or > 128)
            throw new ArgumentOutOfRangeException(nameof(selectorCount));
        int directory = rom.Profile.Game switch
        {
            "x1" => 0xAFA000,
            "x2" => 0x2FA000,
            "x3" => 0x3F8000,
            _ => throw new InvalidDataException("Unsupported animation directory.")
        };
        int table = rom.Number(directory + assemblyId * 3, 3), bank = table & 0xFF0000;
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
            int pointer = bank | ((table + rom.Number(table + selector * 2, 2)) & 65535);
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
