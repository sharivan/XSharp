using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverSourceTests
{
    [Fact]
    public void ExistingBodyAndFlashingPalettesMatchTheCapturedNativeCgramColors()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/cannon-driver-source.json")));
        var palettes = document.RootElement.GetProperty("bodyPaletteFixture").GetProperty("palettes");
        foreach (var palette in palettes.EnumerateArray())
        {
            var expected = palette.GetProperty("colors").EnumerateArray().Select(row => row.EnumerateArray().Select(c => c.GetInt32()).ToArray()).ToArray();
            int[][] actual = palette.GetProperty("resourcePalette").GetInt32() == 4 ? CannonDriver.Data.Art.Palette
                : XSharp.Engine.Entities.Enemies.Enemy.FLASHING_PALETTE.Select(c => new[] { (int) c.R, (int) c.G, (int) c.B, (int) c.A }).ToArray();
            Assert.Equal(16, expected.Length);
            Assert.Equal(16, actual.Length);
            // Source entry0 is transparent; engine/content may store another RGB there.
            for (int i = 1; i < 16; i++)
                Assert.Equal(expected[i], actual[i]);
        }
    }
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute(string variable)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable(variable)))
                Skip = $"Set {variable} to the pinned local original ROM.";
        }
    }
    [SourceRomFact("XSHARP_TEST_ROM_X2")]
    public void SourceSpansAndEmbeddedAnimationMetadataMatchThePinnedRom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/cannon-driver-source.json")));
        Assert.Equal(document.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var span in document.RootElement.GetProperty("spans").EnumerateArray())
        {
            byte[] bytes = rom.Read(Convert.ToInt32(span.GetProperty("address").GetString(), 16), span.GetProperty("length").GetInt32());
            Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
        }
        foreach (var animations in new[] { CannonDriver.Data.Art.OriginalAnimation, CannonDriverAmbient.Data.Art.OriginalAnimation })
        {
            Assert.Equal(rom.Sha1, animations.RomSha1);
            foreach (var span in animations.Segments)
                Assert.Equal(rom.Read(span.Address, span.Bytes.Length), span.Bytes);
        }
    }
}
