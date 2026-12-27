using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class ShotgunIceSourceTests
{
    [Fact]
    public void RejectsUnreviewedRomBeforeWriting()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Assert.Throws<InvalidDataException>(() => PlayerWeaponExtractor.Export(
            new RomImage(new byte[0x8000], RomImage.Profiles[2]), PlayerWeaponExtractor.ShotgunIceId, path));
        Assert.False(Directory.Exists(path));
    }

    private sealed class X1RomFactAttribute : FactAttribute
    {
        public X1RomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the supported local X1 USA ROM.";
        }
    }

    [X1RomFact]
    public void StingExportRecreatesSplitScriptsCloakPalettesAndProfile()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var root = Directory.CreateTempSubdirectory("chameleon-sting-");
        try
        {
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.ChameleonStingId, root.FullName);
            string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
            // The runtime resolves OBJ records against the existing Weapons.png crops.
            Assert.False(File.Exists(Path.Combine(root.FullName, "ChameleonStingX1.png")));
            foreach (var file in new[] { "ChameleonStingX1.json", "chameleon-sting.json", "X1ChameleonStingData.g.cs" })
                Assert.Equal(File.ReadAllLines(Path.Combine(fixtures, file)), File.ReadAllLines(Path.Combine(root.FullName, file)));
        }
        finally { root.Delete(true); }
    }

    [X1RomFact]
    public void ShieldExportRecreatesBothAnimationScriptsProfileAndProceduralArt()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var root = Directory.CreateTempSubdirectory("rolling-shield-");
        try
        {
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.RollingShieldId, root.FullName);
            string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
            const string png = "RollingShieldX1.png";
            Assert.Equal(File.ReadAllBytes(Path.Combine(fixtures, png)), File.ReadAllBytes(Path.Combine(root.FullName, png)));
            foreach (var file in new[] { "RollingShieldX1.json", "rolling-shield.json", "X1RollingShieldData.g.cs" })
                Assert.Equal(File.ReadAllLines(Path.Combine(fixtures, file)), File.ReadAllLines(Path.Combine(root.FullName, file)));
        }
        finally { root.Delete(true); }
    }

    [X1RomFact]
    public void CutterExportRecreatesAllBladeAndTrailImagesAndTheController()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var root = Directory.CreateTempSubdirectory("cutter-");
        try
        {
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.BoomerangCutterId, root.FullName);
            string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
            const string png = "BoomerangCutterX1.png";
            Assert.Equal(File.ReadAllBytes(Path.Combine(fixtures, png)), File.ReadAllBytes(Path.Combine(root.FullName, png)));
            foreach (var file in new[] { "BoomerangCutterX1.json", "X1BoomerangCutterData.g.cs" })
                Assert.Equal(File.ReadAllLines(Path.Combine(fixtures, file)), File.ReadAllLines(Path.Combine(root.FullName, file)));
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(root.FullName, "BoomerangCutterX1.json")));
            Assert.Equal(25, doc.RootElement.GetProperty("Frames").GetArrayLength());
            var palettes = doc.RootElement.GetProperty("Source").GetProperty("Palettes");
            Assert.Equal(rom.Read(0x85CCA0, 32), Convert.FromHexString(palettes[0].GetProperty("Hex").GetString()!));
            Assert.Equal(rom.Read(0x85B7A0, 32), Convert.FromHexString(palettes[1].GetProperty("Hex").GetString()!));
        }
        finally { root.Delete(true); }
    }

    [X1RomFact]
    public void ExportMatchesActorDirectoryAndRegeneratesControllerInputs()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var root = Directory.CreateTempSubdirectory("shotgun-ice-");
        try
        {
            string a = Path.Combine(root.FullName, "a"), b = Path.Combine(root.FullName, "b");
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.ShotgunIceId, a);
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.ShotgunIceId, b);
            Assert.Equal(11, Directory.GetFiles(a).Length);
            Assert.Empty(Directory.GetFiles(a, "*.png"));
            const string atlas = "ShotgunIceX1";
            var fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
            Assert.Equal(File.ReadAllLines(Path.Combine(fixtures, atlas + ".json")),
                File.ReadAllLines(Path.Combine(a, atlas + ".json")));
            using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, atlas + ".json")));
            var sheet = metadata.RootElement;
            var frames = sheet.GetProperty("Frames");
            Assert.Equal(20, frames.GetArrayLength());
            Assert.All(frames.EnumerateArray(), frame => Assert.Empty(frame.GetProperty("MissingTiles").EnumerateArray()));
            var art = sheet.GetProperty("Source");
            Assert.Equal("Sprites.X.Weapons.png", art.GetProperty("OrdinaryArt").GetString());
            Assert.Equal("Weapons/X1/ShotgunIceX1.png", art.GetProperty("ChargedArt").GetString());
            Assert.Equal(8, art.GetProperty("ChargedStart").GetInt32());
            Assert.Equal(2, art.GetProperty("OrdinaryTileBase").GetInt32());
            Assert.Equal(8, art.GetProperty("ChargedTileBase").GetInt32());
            Assert.Equal(new[] { (367, 957), (385, 961), (395, 961), (405, 961), (415, 961), (535, 939),
                    (425, 961), (535, 959), (0, 18) },
                frames.EnumerateArray().Take(9).Select(f => (f.GetProperty("Left").GetInt32(), f.GetProperty("Top").GetInt32())));
            Assert.Equal(new[] { 0x6200, 0x6300, 0x6220, 0x6320, 0x6280, 0x6380, 0x6280, 0x6380 },
                art.GetProperty("Transfers").EnumerateArray().Select(t => t.GetProperty("Target").GetInt32()));
            Assert.Equal(new[] { 0xAEFA00, 0xAEFA40, 0xAEFA80, 0xAEFB40, 0xAEFC00, 0xAEFD00, 0xAEFE00, 0xAEFF00 },
                art.GetProperty("Transfers").EnumerateArray().Select(t => t.GetProperty("Source").GetInt32()));
            var streams = art.GetProperty("Streams");
            Assert.Equal(0x869A65, streams[0].GetInt32());
            Assert.Equal(0x85B061, streams[12].GetInt32());
            Assert.Equal(0x85B06B, streams[13].GetInt32());
            Assert.Equal(0x85B061, streams[17].GetInt32());
            var palettes = art.GetProperty("Palettes");
            Assert.Equal(rom.Read(0x85CC80, 32), Convert.FromHexString(palettes[0].GetProperty("Hex").GetString()!));
            Assert.Equal(rom.Read(0x85BEA0, 32), Convert.FromHexString(palettes[1].GetProperty("Hex").GetString()!));
            const string dataFile = "X1ShotgunIceData.g.cs";
            Assert.Equal(File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", dataFile)),
                File.ReadAllLines(Path.Combine(a, dataFile)));
            foreach (var path in Directory.GetFiles(a))
                Assert.Equal(File.ReadAllBytes(path), File.ReadAllBytes(Path.Combine(b, Path.GetFileName(path))));
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "source.json")));
            var source = json.RootElement;
            foreach (var span in source.GetProperty("Sources").EnumerateArray())
                Assert.Equal(rom.Read(span.GetProperty("Address").GetInt32(), span.GetProperty("Length").GetInt32()),
                    Convert.FromHexString(span.GetProperty("Hex").GetString()!));
            Assert.Equal(new[] { 14, 23 }, source.GetProperty("Actors").EnumerateArray().Select(v => v.GetProperty("Id").GetInt32()));
            Assert.Equal(new[] { 68, 149 }, source.GetProperty("Actors").EnumerateArray().Select(v => v.GetProperty("Sheet").GetInt32()));
            Assert.Equal(16, source.GetProperty("Selection").GetInt32());
        }
        finally { root.Delete(true); }
    }
}
