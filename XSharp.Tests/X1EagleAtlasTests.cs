using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1EagleAtlasTests
{
    [Theory]
    [InlineData(0xAFDB1B, 12, 28, "FF6C0E129C566A3C50E1CE179B3872BA1A6AF555460764CD79EA822048AD64BA")]
    [InlineData(0xAFDBCA, 3, 34, "101C58A5463794B3E9A4CF5429909F3544A37899DDCE0E274A850C57A2E33ABD")]
    public void EveryScriptMatchesTheOriginalPosesFlagsAndDurations(int table, int count, int frames, string digest)
    {
        using var stream = new MemoryStream();
        for (int selector = 0; selector < count; selector++)
        {
            var animation = new NativeSpriteAnimation();
            animation.Set(table, selector, EagleAtlas.Read);
            for (int age = 0; age < 512; age++)
            {
                animation.Advance(0xAF0000, EagleAtlas.Read);
                Assert.InRange((int)animation.Frame, 0, frames - 1);
                stream.WriteByte(animation.Frame);
                stream.WriteByte(animation.Flags);
                stream.WriteByte(animation.Remaining);
            }
        }
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    [SourceFact]
    public void PackagedSheetsAndMetadataMatchTheTwoRooms()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B903, 13), rom.Read(0x86AFD4, 13));
        Assert.Equal(rom.Read(0x85C7A0, 32), EagleArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0xAFDB1B, 0xDBCA - 0xDB1B), EagleArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0xAFDBCA, 0xDC46 - 0xDBCA), EagleDiveArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0x86F031, 30), Eagle.Damage.ToArray());
        Assert.Equal(0, rom.Number(0x86F4B2));
        Assert.Equal(0x44, rom.Number(0x85B32E, 2));
        Assert.Equal(0x4A, rom.Number(0x85B32E + 64, 2));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1EagleArtExporter.Export(rom, directory.FullName);
            foreach (string name in new[] { "Eagle", "EagleDive" })
            {
                using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, name + ".png"));
                using var embedded = typeof(Eagle).Assembly.GetManifestResourceStream($"XSharp.Bosses.X1.Assets.{name}.png");
                Assert.NotNull(embedded);
                Assert.Equal(CommonEnemyArtTests.ReadPng(embedded).Pixels, CommonEnemyArtTests.ReadPng(rebuilt).Pixels);
            }
        }
        finally { directory.Delete(true); }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the reviewed X1 image.";
        }
    }
}
