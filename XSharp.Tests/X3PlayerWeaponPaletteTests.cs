using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static string X3PalettePacket => Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "PlayerPalettesX3.json");

    [ContactSourceFact]
    public void X3WeaponPalettePacketMatchesTheSelectorAndAllEightOriginalColorRows()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        using var json = JsonDocument.Parse(File.ReadAllBytes(X3PalettePacket));
        var source = json.RootElement.GetProperty("Source");
        Assert.Equal(rom.Read(0x04B6D6, 0x4D), Convert.FromHexString(source.GetProperty("SelectorHex").GetString()!));
        string[] ids = ["acid_burst", "parasitic_bomb", "triad_thunder", "spinning_blade",
            "ray_splasher", "gravity_well", "frost_shield", "tornado_fang"];
        var rows = source.GetProperty("Palettes").EnumerateArray().ToArray();
        Assert.Equal(ids.Length, rows.Length);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            int address = 0x0CA480 + 32 * i;
            Assert.Equal(ids[i], row.GetProperty("Role").GetString());
            Assert.Equal(0x102 + 2 * i, row.GetProperty("Resource").GetInt32());
            Assert.Equal(0x8685B4 + 5 * i, row.GetProperty("Descriptor").GetInt32());
            Assert.Equal(address, row.GetProperty("Address").GetInt32());
            Assert.Equal(0x90, row.GetProperty("CgramColorIndex").GetInt32());
            var raw = Convert.FromHexString(row.GetProperty("Hex").GetString()!);
            Assert.Equal(rom.Read(address, 32), raw);
            var palette = BaseEngine.BuildNativeWeaponPlayerPalette(raw, OriginalGame.X3);
            Assert.Equal(Color.Transparent, palette[0]);
            for (int slot = 1; slot < 16; slot++)
            {
                int native = slot switch { 1 => 13, 13 => 1, _ => slot };
                int c = rom.Number(address + 2 * native, 2);
                Assert.Equal(new Color((c & 31) * 8, (c >> 5 & 31) * 8, (c >> 10 & 31) * 8, 255), palette[slot]);
            }
        }
        string dir = Directory.CreateTempSubdirectory("xs-weapon-palette-").FullName;
        try
        {
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.X3PlayerPalettesId, dir);
            Assert.Equal(File.ReadAllText(X3PalettePacket).ReplaceLineEndings(),
                File.ReadAllText(Path.Combine(dir, "PlayerPalettesX3.json")).ReplaceLineEndings());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Theory]
    [InlineData(null, "palettes.json")]
    [InlineData("   ", "palettes.json")]
    [InlineData("player", "  ")]
    public void WeaponPalettePacketRequiresANameAndAPath(string? name, string path)
    {
        var definition = new SpecialWeaponDefinition("test", "Test", 28, 1)
            { PlayerPaletteName = name, PlayerPaletteAsset = path };
        Assert.Throws<ArgumentException>(() => definition.Validate());
    }
}
