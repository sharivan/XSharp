namespace XSharp.Tools.Enemies;

/// <summary>One full-tile OBJ transfer relative to the graphics record's base VRAM word.</summary>
public readonly record struct X1ObjectTransfer(int Address, int SourceTile, int DestinationTile, int Count)
{
    // $80:B171, DB=$86. This reader accepts self-contained static OBJ streams only.
    // A cached resource or a partial transfer needs its own frame context.
    public static IReadOnlyList<X1ObjectTransfer> Read(RomImage rom, int graphics)
    {
        if (rom.Profile.Game != "x1")
            throw new ArgumentException("Expected X1 object transfer descriptors.", nameof(rom));

        const int directory = 0x86F1B7;
        int directorySize = rom.Number(directory, 2);
        if (graphics < 0 || graphics >= directorySize / 2)
            throw new ArgumentOutOfRangeException(nameof(graphics));

        int address = directory + rom.Number(directory + graphics * 2, 2);
        if (address < directory + directorySize)
            throw new InvalidDataException("Object transfer list points into its directory.");

        int size = rom.Number(rom.Profile.Graphics + graphics * 5, 2);
        var transfers = new List<X1ObjectTransfer>();
        int source = 0;
        while (address < rom.Profile.Graphics - 1)
        {
            // $FF waits for a new DMA queue. It does not restart the source cursor.
            if (rom.Number(address) == 0xFF)
                address++;
            if (address >= rom.Profile.Graphics - 1)
                break;
            int units = rom.Number(address);
            int target = rom.Number(address + 1);
            int destination = ((target & 0x7F) - 0x60) * 16;
            int count = units / 2;
            if (units == 0 || (units & 1) != 0 || destination < 0 || destination + count > 256 ||
                (source + count) * 32 > size ||
                transfers.Any(t => destination < t.DestinationTile + t.Count && t.DestinationTile < destination + count))
                throw new InvalidDataException($"Invalid static OBJ transfer at ${address:X6}.");

            transfers.Add(new(address, source, destination, count));
            source += count;
            if ((target & 0x80) != 0)
            {
                if (source * 32 != size)
                    throw new InvalidDataException("Object transfer list does not cover the entire resource.");
                return transfers;
            }
            address += 2;
        }
        throw new InvalidDataException("Unterminated object transfer list.");
    }

    public static byte[][] Arrange(RomImage rom, int graphics, byte[][] source)
    {
        var transfers = Read(rom, graphics);
        if (source.Length != transfers.Sum(t => t.Count))
            throw new InvalidDataException("Unexpected decoded OBJ tile count.");

        var slots = new byte[transfers.Max(t => t.DestinationTile + t.Count)][];
        Array.Fill(slots, Array.Empty<byte>());
        foreach (var transfer in transfers)
            Array.Copy(source, transfer.SourceTile, slots, transfer.DestinationTile, transfer.Count);
        return slots;
    }
}
