using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>X2 USA01:8011 reads four-byte palette descriptors from bank86,
/// with colors in bank05. Retain every write, including separate beam/player banks.</summary>
public static class X2CapsulePaletteExporter
{
    public static NativePaletteResource Read(RomImage rom, int resource)
    {
        if (rom.Profile.Game != "x2" || resource is < 0 or > 0x1FE || (resource & 1) != 0)
            throw new InvalidDataException("Invalid X2 palette resource request.");
        int descriptor = 0x860000 | rom.Number(rom.Profile.Palettes + resource, 2);
        var writes = new List<NativePaletteWrite>();
        for (int index = 0; index < 64; index++)
        {
            int row = descriptor + index * 4, count = rom.Number(row);
            if (count == 0) return new(resource, 0, descriptor, writes);
            int source = 0x050000 | rom.Number(row + 1, 2), destination = rom.Number(row + 3);
            if (destination + count > 256 || (source & 65535) + count * 2 > 65536)
                throw new InvalidDataException("X2 palette write exceeds a native bank.");
            var raw = rom.Read(source, count * 2);
            var colors = Enumerable.Range(0, count).Select(i => (ushort)(raw[i * 2] | raw[i * 2 + 1] << 8)).ToArray();
            writes.Add(new(row, source, destination, colors));
        }
        throw new InvalidDataException("Unterminated X2 palette resource.");
    }

    internal static string Prepare(RomImage rom)
    {
        int[] resources = [0xE4, 0x100, 0x162, 0x164, 0x166, 0x168];
        var programs = resources.Select(id => Read(rom, id)).ToArray();
        byte[] loader = rom.Read(0x018011, 0x5D), restore = rom.Read(0x2995F2, 0x1A);
        return JsonSerializer.Serialize(new
        {
            Schema = 1, Game = "X2", RomSha1 = rom.Sha1, Programs = programs,
            LoaderAddress = 0x018011, LoaderBytes = Convert.ToHexString(loader),
            LoaderSha256 = Convert.ToHexString(SHA256.HashData(loader)),
            AcquisitionExitAddress = 0x2995F2, AcquisitionExitBytes = Convert.ToHexString(restore),
            AcquisitionExitSha256 = Convert.ToHexString(SHA256.HashData(restore)),
            Scope = "X2 capsule OBJ0 scene, OBJ4 beam and OBJ1 player writes. Current weapon palette restoration, source scheduling and rendered parity are separate."
        }, new JsonSerializerOptions { WriteIndented = true }) + "\n";
    }
}
