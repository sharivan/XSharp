using System.Text.Json;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string X3PlayerPalettesId = "x3-player-palettes";

    public static void ExportX3PlayerPalettes(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x3" || rom.Sha1 != RomImage.Profiles[2].Sha1)
            throw new InvalidDataException("Weapon palettes require the supported X3 USA ROM.");

        // $04:B6D6 uses even byte offsets in the $06:8180 directory.
        // Buster and Hyper Charge have a separate Hyper Chip override.
        string[] ids = ["acid_burst", "parasitic_bomb", "triad_thunder", "spinning_blade",
            "ray_splasher", "gravity_well", "frost_shield", "tornado_fang"];
        var palettes = new Palette[ids.Length];
        for (int i = 0; i < ids.Length; i++)
        {
            int selection = (i + 1) * 2;
            var program = X3CapsulePaletteExporter.Read(rom, 0x100 + selection);
            if (program.Writes.Count != 1 || program.Writes[0] is not { Destination: 0x90, Colors.Length: 16 } row)
                throw new InvalidDataException("Unexpected X3 player palette program.");
            var colors = row.Colors.SelectMany(c => new byte[] { (byte)c, (byte)(c >> 8) }).ToArray();
            palettes[i] = new(ids[i], program.Resource, program.DescriptorAddress, row.SourceAddress,
                row.Destination, Convert.ToHexString(colors));
        }
        var packet = new
        {
            Schema = 1, Game = "X3", RomSha1 = rom.Sha1,
            Source = new
            {
                SelectorAddress = 0x04B6D6, SelectorHex = Convert.ToHexString(rom.Read(0x04B6D6, 0x4D)),
                Palettes = palettes
            }
        };
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "PlayerPalettesX3.json"),
            JsonSerializer.Serialize(packet, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
}
