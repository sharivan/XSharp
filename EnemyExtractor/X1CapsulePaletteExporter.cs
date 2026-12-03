using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>X1 USA82:8011 palette programs. Each descriptor may write several
/// CGRAM banks; source colors live in bank85, independently of X3's bank0C.</summary>
public static class X1CapsulePaletteExporter
{
    public static NativePaletteResource Read(RomImage rom, int resource)
    {
        if (rom.Profile.Game != "x1" || resource is < 0 or > 0x1FE || (resource & 1) != 0)
            throw new InvalidDataException("Invalid X1 palette resource request.");
        int descriptor = 0x860000 | rom.Number(rom.Profile.Palettes + resource, 2);
        var writes = new List<NativePaletteWrite>();
        for (int index = 0; index < 64; index++)
        {
            int row = descriptor + index * 4, count = rom.Number(row);
            if (count == 0) return new(resource, 0, descriptor, writes);
            int source = 0x850000 | rom.Number(row + 1, 2), destination = rom.Number(row + 3);
            if (destination + count > 256 || (source & 65535) + count * 2 > 65536)
                throw new InvalidDataException("X1 palette write exceeds a native bank.");
            var raw = rom.Read(source, count * 2);
            var colors = Enumerable.Range(0, count).Select(i => (ushort)(raw[i * 2] | raw[i * 2 + 1] << 8)).ToArray();
            writes.Add(new(row, source, destination, colors));
        }
        throw new InvalidDataException("Unterminated X1 palette resource.");
    }

    /// <summary>Prepare before replacing any art file, so an invalid palette
    /// descriptor cannot leave a partially regenerated capsule package.</summary>
    internal static string Prepare(RomImage rom)
    {
        int[] resources = [0x38, 0xA0, 0x100, 0x160, 0x162, 0x164, 0x166];
        var programs = resources.Select(id => Read(rom, id)).ToArray();
        byte[] loader = rom.Read(0x828011, 0x5D), restore = rom.Read(0x87CD7C, 0x1A);
        return JsonSerializer.Serialize(new
        {
            Schema = 1, Game = "X1", RomSha1 = rom.Sha1, Programs = programs,
            LoaderAddress = 0x828011, LoaderBytes = Convert.ToHexString(loader),
            LoaderSha256 = Convert.ToHexString(SHA256.HashData(loader)),
            RestoreAddress = 0x87CD7C, RestoreBytes = Convert.ToHexString(restore),
            RestoreSha256 = Convert.ToHexString(SHA256.HashData(restore)),
            Scope = "Native capsule OBJ0 scene and OBJ4 beam / OBJ1 player writes. End-beam restores the current weapon palette separately. No original-game rendered comparison is implied."
        }, new JsonSerializerOptions { WriteIndented = true }) + "\n";
    }
}
