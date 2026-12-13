using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class FrostShieldSourceTests
{
    [X3RomFact]
    public void FrostShieldIsTheSeventhWeaponAfterGravityWellAndUsesItsOwnSpriteAndControllers()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        string root = Path.Combine(Path.GetTempPath(), "frost-correct-source-" + Guid.NewGuid().ToString("N"));
        try
        {
            string a = Path.Combine(root, "a"), b = Path.Combine(root, "b");
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.FrostShieldId, a);
            PlayerWeaponExtractor.Export(rom, PlayerWeaponExtractor.FrostShieldId, b);
            foreach (string path in Directory.GetFiles(a))
                Assert.Equal(File.ReadAllBytes(path), File.ReadAllBytes(Path.Combine(b, Path.GetFileName(path))));
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "source.json")));
            var source = json.RootElement;
            Assert.Equal(0x0E, source.GetProperty("Selection").GetInt32());
            Assert.Equal(0x0D, source.GetProperty("OrdinaryActor").GetInt32());
            Assert.Equal(0x16, source.GetProperty("ChargedActor").GetInt32());
            Assert.Equal(0x10, source.GetProperty("SpriteAssembly").GetInt32());
            Assert.Equal(8, Directory.GetFiles(a).Length);
            const string dataFile = "X3FrostShieldData.g.cs";
            Assert.Equal(File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", dataFile)),
                File.ReadAllLines(Path.Combine(a, dataFile)));
            // Native init instructions independently identify sprite10, not Gravity Well sprite0F.
            Assert.Equal(new byte[] { 0xA9, 0x10, 0x85, 0x16 }, rom.Read(0x01A6DF, 4));
            Assert.Equal(new byte[] { 0xA9, 0x10, 0x85, 0x16 }, rom.Read(0x01BAFC, 4));
            Assert.Equal(new byte[] { 0xA9, 0x0F, 0x85, 0x16 }, rom.Read(0x01A440, 4));
            foreach (var span in source.GetProperty("Sources").EnumerateArray())
                Assert.Equal(rom.Read(span.GetProperty("Address").GetInt32(), span.GetProperty("Length").GetInt32()),
                    Convert.FromHexString(span.GetProperty("Hex").GetString()!));
            using var frames = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "frames.json")));
            Assert.Equal(63, frames.RootElement.GetArrayLength());
            using var animation = JsonDocument.Parse(File.ReadAllText(Path.Combine(a, "animations.json")));
            Assert.Equal(0x3F8B07, animation.RootElement.GetProperty("Table").GetInt32());
            Assert.Equal(20, animation.RootElement.GetProperty("Entries").GetArrayLength());
            var metadata = NativeAnimationExtractor.Extract(rom, 0x10, 20);
            foreach (var segment in metadata.Segments)
                Assert.Equal(rom.Read(segment.Address, segment.Bytes.Length), segment.Bytes);
            Assert.Contains(source.GetProperty("Sources").EnumerateArray(), s => s.GetProperty("Address").GetInt32() == 0x01A672);
            Assert.DoesNotContain(source.GetProperty("Sources").EnumerateArray(), s => s.GetProperty("Address").GetInt32() == 0x01A3CD);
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
