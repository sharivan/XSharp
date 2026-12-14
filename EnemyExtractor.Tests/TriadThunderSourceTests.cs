using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class TriadThunderSourceTests
{
    [Fact]
    public void RejectsUnreviewedRomBeforeWriting()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Assert.Throws<InvalidDataException>(() => PlayerWeaponExtractor.Export(
            new RomImage(new byte[0x8000], RomImage.Profiles[0]), PlayerWeaponExtractor.TriadThunderId, path));
        Assert.False(Directory.Exists(path));
    }

    private sealed class X3RomFactAttribute : FactAttribute
    {
        public X3RomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supported local X3 USA ROM.";
        }
    }

    [X3RomFact]
    public void ExportMatchesActorDirectoryAndRegeneratesControllerInputs()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var root = Directory.CreateTempSubdirectory("triad-");
        try
        {
            string a = Path.Combine(root.FullName, "a"), b = Path.Combine(root.FullName, "b");
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.TriadThunderId, a);
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.TriadThunderId, b);
            Assert.Equal(12, Directory.GetFiles(a).Length);
            const string dataFile = "X3TriadThunderData.g.cs";
            Assert.Equal(File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", dataFile)),
                File.ReadAllLines(Path.Combine(a, dataFile)));
            foreach (var path in Directory.GetFiles(a))
                Assert.Equal(File.ReadAllBytes(path), File.ReadAllBytes(Path.Combine(b, Path.GetFileName(path))));
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "source.json")));
            var source = json.RootElement;
            foreach (var span in source.GetProperty("Sources").EnumerateArray())
                Assert.Equal(rom.Read(span.GetProperty("Address").GetInt32(), span.GetProperty("Length").GetInt32()),
                    Convert.FromHexString(span.GetProperty("Hex").GetString()!));
            Assert.Equal(new[] { 9, 27, 18, 15 }, source.GetProperty("Actors").EnumerateArray().Select(v => v.GetProperty("Id").GetInt32()));
            Assert.Equal(new[] { 6, 4, 6, 4, 6, 2, 6, 3 }, source.GetProperty("DispatchTables").EnumerateArray()
                .Select(v => v.GetProperty("Targets").GetArrayLength()));
            foreach (var actor in source.GetProperty("Actors").EnumerateArray())
            {
                var name = actor.GetProperty("Name").GetString();
                using var recovery = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, name + "-recovery.json")));
                Assert.Contains(recovery.RootElement.GetProperty("JumpTables").EnumerateArray(),
                    t => t.GetProperty("Address").GetInt32() == actor.GetProperty("Entry").GetInt32() + 5 &&
                        t.GetProperty("Targets").GetArrayLength() == 6 &&
                        t.GetProperty("Extent").GetString() == "explicit-reviewed-count");
            }
        }
        finally { root.Delete(true); }
    }
}
