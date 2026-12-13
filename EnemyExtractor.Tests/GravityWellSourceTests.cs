using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class GravityWellSourceTests
{
    [Fact]
    public void ExplicitDispatchCountExcludesInstructionsBetweenTableAndFirstTarget()
    {
        var raw = new byte[0x8000];
        raw[0] = 0x7C; raw[1] = 0x10; raw[2] = 0x80;
        for (int i = 0; i < 3; i++)
        {
            raw[0x10 + 2*i] = (byte)(0x30 + i);
            raw[0x11 + 2*i] = 0x80;
            raw[0x30 + i] = 0x60;
        }
        // Executable bytes after the three pointers must not enlarge the table.
        raw[0x16] = 0xAD; raw[0x17] = 0xDA; raw[0x18] = 0x09;
        var rom = new RomImage(raw, RomImage.Profiles[0]);
        var code = Cpu65816.Recover(rom, 0x808000, dispatchCounts: new Dictionary<int,int> { [0x808010] = 3 });
        var table = Assert.Single(code.JumpTables);
        Assert.Equal("explicit-reviewed-count", table.Extent);
        Assert.Equal(new[] { 0x808030, 0x808031, 0x808032 }, table.Targets);
        Assert.Equal(4, code.Instructions.Count);
    }

    [Fact]
    public void UnsupportedRevisionDoesNotCreateOutput()
    {
        string path = Path.Combine(Path.GetTempPath(), "gravity-reject-" + Guid.NewGuid().ToString("N"));
        var rom = new RomImage(new byte[0x8000], RomImage.Profiles[0]);
        Assert.Throws<InvalidDataException>(() => PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.GravityWellId, path));
        Assert.False(Directory.Exists(path));
    }

    [X3RomFact]
    public void ExportRetainsExactSourceBytesAndReviewedThreeEntryChargedDispatch()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        string root = Path.Combine(Path.GetTempPath(), "gravity-source-" + Guid.NewGuid().ToString("N"));
        try
        {
            string a = Path.Combine(root, "a"), b = Path.Combine(root, "b");
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.GravityWellId, a);
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.GravityWellId, b);
            Assert.Equal(8, Directory.GetFiles(a).Length);
            const string dataFile = "X3GravityWellData.g.cs";
            Assert.Equal(File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", dataFile)),
                File.ReadAllLines(Path.Combine(a, dataFile)));
            using var animations = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "animations.json")));
            Assert.Equal(9, animations.RootElement.GetProperty("Entries").GetArrayLength());
            Assert.Equal(0x3F8A38, animations.RootElement.GetProperty("Table").GetInt32());
            foreach (string path in Directory.GetFiles(a))
                Assert.Equal(File.ReadAllBytes(path), File.ReadAllBytes(Path.Combine(b, Path.GetFileName(path))));
            using var frames = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "frames.json")));
            Assert.Equal(JsonValueKind.Array, frames.RootElement.ValueKind);
            Assert.Equal(31, frames.RootElement.GetArrayLength());
            Assert.All(frames.RootElement.EnumerateArray(), f => Assert.True(f.GetProperty("Parts").GetArrayLength() > 0));
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "source.json")));
            var source = json.RootElement;
            Assert.Equal(0x0C, source.GetProperty("OrdinaryActor").GetInt32());
            Assert.Equal(0x15, source.GetProperty("ChargedActor").GetInt32());
            foreach (var span in source.GetProperty("Sources").EnumerateArray())
                Assert.Equal(rom.Read(span.GetProperty("Address").GetInt32(), span.GetProperty("Length").GetInt32()),
                    Convert.FromHexString(span.GetProperty("Hex").GetString()!));
            var dispatch = source.GetProperty("DispatchTables")[3];
            Assert.Equal(0x01B971, dispatch.GetProperty("Address").GetInt32());
            Assert.Equal(new[] { 0x01B983, 0x01B9A5, 0x01B9C0 },
                dispatch.GetProperty("Targets").EnumerateArray().Select(v => v.GetInt32()));
            using var recovered = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "charged-recovery.json")));
            Assert.Contains(recovered.RootElement.GetProperty("JumpTables").EnumerateArray(),
                t => t.GetProperty("Address").GetInt32() == 0x01B971 &&
                     t.GetProperty("Targets").GetArrayLength() == 3 &&
                     t.GetProperty("Extent").GetString() == "explicit-reviewed-count");
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private sealed class X3RomFactAttribute : FactAttribute
    {
        public X3RomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supported local X3 USA ROM.";
        }
    }
}
