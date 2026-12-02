using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>A palette resource is a list of writes, not just its first sixteen
/// colors. Destinations are CGRAM color indices; source bank0C is fixed by
/// X3's01805B loader.01804A additionally offsets every destination.</summary>
public sealed record NativePaletteWrite(int DescriptorAddress, int SourceAddress, int Destination, ushort[] Colors);
public sealed record NativePaletteResource(int Resource, int DestinationOffset, int DescriptorAddress,
    IReadOnlyList<NativePaletteWrite> Writes);

public static class X3CapsulePaletteExporter
{
    public static NativePaletteResource Read(RomImage rom, int resource, int destinationOffset = 0)
    {
        if (rom.Profile.Game != "x3" || resource is < 0 or > 0x1FE || (resource & 1) != 0 ||
            destinationOffset is < 0 or > 127)
            throw new InvalidDataException("Invalid X3 palette resource request.");
        int descriptor = 0x860000 | rom.Number(rom.Profile.Palettes + resource, 2);
        var writes = new List<NativePaletteWrite>();
        // Bound malformed input instead of following an unterminated list.
        for (int index = 0; index < 64; index++)
        {
            int row = descriptor + index * 4, count = rom.Number(row);
            if (count == 0) return new(resource, destinationOffset, descriptor, writes);
            int source = 0x0C0000 | rom.Number(row + 1, 2);
            int destination = rom.Number(row + 3) + destinationOffset;
            if (destination + count > 256)
                throw new InvalidDataException("X3 palette write exceeds CGRAM.");
            var raw = rom.Read(source, count * 2);
            var colors = Enumerable.Range(0, count).Select(i => (ushort)(raw[i * 2] | raw[i * 2 + 1] << 8)).ToArray();
            writes.Add(new(row, source, destination, colors));
        }
        throw new InvalidDataException("Unterminated X3 palette resource.");
    }

    public static void Export(RomImage rom, string output)
    {
        int[] resources = [0xA0, 0xD4, 0xD6, 0xD8, 0xDA, 0xDC, 0xE4, 0x100, 0x162, 0x164, 0x166, 0x168, 0x1B8];
        var programs = resources.Select(id => Read(rom, id)).Prepend(Read(rom, 0x40, 0x30)).ToArray();
        byte[] loader = rom.Read(0x01804A, 0x6E);
        byte[] playerSelector = rom.Read(0x04B6D6, 0x4D);
        var packet = new
        {
            Schema = 1, Game = "X3", RomSha1 = rom.Sha1, Programs = programs,
            LoaderAddress = 0x01804A, LoaderBytes = Convert.ToHexString(loader),
            LoaderSha256 = Convert.ToHexString(SHA256.HashData(loader)),
            PlayerSelectorAddress = 0x04B6D6, PlayerSelectorBytes = Convert.ToHexString(playerSelector),
            PlayerSelectorSha256 = Convert.ToHexString(SHA256.HashData(playerSelector)),
            Scope = "Ordinary/Hyper Chip capsule and golden player palette writes. OAM bank selection and player pose/composition are separate source contracts."
        };
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "ArmorCapsulePalettesX3.json"),
            JsonSerializer.Serialize(packet, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
}
