using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class AxeMaxArtTests
{
    [X1RomFact]
    public void AllFourteenNativeFramesAndSixScriptsExportDeterministically()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        string root = Path.Combine(Path.GetTempPath(), "xsharp-axemax-art-" + Guid.NewGuid().ToString("N"));
        try
        {
            string first = Path.Combine(root, "a"), second = Path.Combine(root, "b");
            X1AxeMaxArtExporter.Export(rom, first); X1AxeMaxArtExporter.Export(rom, second);
            foreach (string name in new[] { "AxeMax.png", "AxeMax.art.json", "X1AxeMaxArtData.g.cs" })
                Assert.Equal(File.ReadAllBytes(Path.Combine(first, name)), File.ReadAllBytes(Path.Combine(second, name)));
            byte[] png = File.ReadAllBytes(Path.Combine(first, "AxeMax.png"));
            Assert.Equal(392, BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4)));
            Assert.Equal(88, BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4)));
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(first, "AxeMax.art.json")));
            var data = json.RootElement;
            Assert.Equal(Convert.ToHexString(SHA256.HashData(png)), data.GetProperty("pngSha256").GetString());
            Assert.Equal(14, data.GetProperty("frames").GetArrayLength());
            Assert.All(data.GetProperty("frames").EnumerateArray(), frame => Assert.Empty(frame.GetProperty("MissingTiles").EnumerateArray()));
            Assert.Equal(6, data.GetProperty("animations").GetProperty("Entries").GetArrayLength());
            Assert.Equal(0x1C, data.GetProperty("assembly").GetInt32());
            Assert.Equal(64, data.GetProperty("paletteBytes").GetString()!.Length);
            Assert.Contains("namespace XSharp.Gameplay.X1", File.ReadAllText(Path.Combine(first, "X1AxeMaxArtData.g.cs")));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [X1RomFact]
    public void RegenerationMatchesTheCheckedInRuntimeAtlasFramesAndMetadata()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        string output = Path.Combine(Path.GetTempPath(), "xsharp-axemax-runtime-art-" + Guid.NewGuid().ToString("N"));
        try
        {
            X1AxeMaxArtExporter.Export(rom, output);
            foreach (string name in new[] { "AxeMax.png", "AxeMax.art.json", "X1AxeMaxArtData.g.cs" })
            {
                string expected = Path.Combine(AppContext.BaseDirectory, "Fixtures", "AxeMax", name);
                string actual = Path.Combine(output, name);
                if (name.EndsWith(".png")) Assert.Equal(File.ReadAllBytes(expected), File.ReadAllBytes(actual));
                else Assert.Equal(File.ReadAllText(expected).Replace("\r\n", "\n"), File.ReadAllText(actual).Replace("\r\n", "\n"));
            }
        }
        finally { if (Directory.Exists(output)) Directory.Delete(output, true); }
    }

    [Fact]
    public void AnUnsupportedRevisionIsRejectedBeforeWritingArt()
    {
        string output = Path.Combine(Path.GetTempPath(), "xsharp-no-axemax-" + Guid.NewGuid().ToString("N"));
        Assert.Throws<InvalidDataException>(() => X1AxeMaxArtExporter.Export(new RomImage(new byte[0x80000], RomImage.Profiles[0]), output));
        Assert.False(Directory.Exists(output));
    }

    private sealed class X1RomFactAttribute : FactAttribute
    {
        public X1RomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the supported X1 USA ROM.";
        }
    }
}
