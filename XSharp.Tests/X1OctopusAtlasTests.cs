using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1OctopusAtlasTests
{
    [Theory]
    [InlineData(0xAFD4A2, 37, 93, "277607A7461DD72EF0DCB22C3AF09A1B0DA7836ADECB42961A7A85CD26292460")]
    [InlineData(0xAFD704, 3, 16, "38701AD7E30CA6761EFBF3CB33DB0710DFC4243078725DA263B7604151EA3C9C")]
    public void EveryScriptMatchesTheOriginalPosesFlagsAndDurations(int table, int count, int frames, string digest)
    {
        using var stream = new MemoryStream();
        for (int selector = 0; selector < count; selector++)
        {
            var animation = new NativeSpriteAnimation();
            animation.Set(table, selector, OctopusAtlas.Read);
            for (int age = 0; age < 512; age++)
            {
                animation.Advance(0xAF0000, OctopusAtlas.Read);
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
        Assert.Equal(rom.Read(0x86B805, 24), rom.Read(0x86B093, 24));
        Assert.Equal(rom.Read(0x85C4E0, 128), OctopusArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0x85C560, 32), OctopusVortexArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0xAFD4A2, 0xD704 - 0xD4A2), OctopusArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0xAFD704, 0x64 + 68), OctopusVortexArt.Scripts.ToArray());
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1OctopusArtExporter.Export(rom, directory.FullName);
            foreach (string name in new[] { "Octopus.png", "OctopusVortex.png" })
            {
                using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, name));
                using var embedded = typeof(Octopus).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets." + name);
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
