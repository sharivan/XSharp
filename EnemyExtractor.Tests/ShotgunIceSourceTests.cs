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
    public void ExportMatchesActorDirectoryAndRegeneratesControllerInputs()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var root = Directory.CreateTempSubdirectory("triad-");
        try
        {
            string a = Path.Combine(root.FullName, "a"), b = Path.Combine(root.FullName, "b");
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.ShotgunIceId, a);
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.ShotgunIceId, b);
            Assert.Equal(10, Directory.GetFiles(a).Length);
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
