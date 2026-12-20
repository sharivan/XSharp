using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ArmadilloAtlasTests
{
    [Theory]
    [InlineData(0xAFCCB8, 23, 33, "CE9044A37FB9A316F27D3B7D03FA452DFB9EC2C24CEEE3041C86B940C21D560D")]
    [InlineData(0xAFCE13, 7, 17, "C2E53995305AA56FF693D738FF98697B24CC3C92EF5E3D1A3DBCE66A48F920F7")]
    public void EveryScriptMatchesTheOriginalPosesFlagsAndDurations(int table, int count, int frames, string digest)
    {
        using var stream = new MemoryStream();
        for (int selector = 0; selector < count; selector++)
        {
            var animation = new NativeSpriteAnimation();
            animation.Set(table, selector, ArmadilloAtlas.Read);
            for (int age = 0; age < 512; age++)
            {
                animation.Advance(0xAF0000, ArmadilloAtlas.Read);
                Assert.InRange((int)animation.Frame, 0, frames - 1);
                stream.WriteByte(animation.Frame);
                stream.WriteByte(animation.Flags);
                stream.WriteByte(animation.Remaining);
            }
        }
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    [Fact]
    public void CounterReleaseUsesTheLastRecordAfterTheLongHold()
    {
        var animation = new NativeSpriteAnimation();
        animation.Set(ArmadilloAtlas.Scripts, 14, ArmadilloAtlas.Read);
        for (int i = 1; i <= 108; i++)
        {
            animation.Advance(0xAF0000, ArmadilloAtlas.Read);
            Assert.Equal(i == 108, (animation.Flags & 128) != 0);
            if (i >= 88) Assert.Equal(25, animation.Frame);
        }
    }

    [Fact]
    public void TheTwoRoomsShareTheBodyButHaveDifferentBallPalettes()
    {
        Assert.Equal(33, ArmadilloArt.Frames.Length);
        Assert.Equal(17, ArmadilloBallArt.Frames.Length);
        Assert.Equal("71460006EE0A0F36F58D987C0836588CCC5DA917B61F5F3CBA972EC44B33D01E",
            Convert.ToHexString(SHA256.HashData(ArmadilloArt.Palettes)));
        Assert.True(ArmadilloBallArt.Palettes.SequenceEqual(ArmadilloArt.Palettes[..32]));
        Assert.False(ArmadilloBallArt.Palettes.SequenceEqual(ArmadilloBallArt.Rematch));
    }

    [SourceFact]
    public void BothSheetsAndTheContactResponsesMatchTheReviewedImage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B58C, 6), rom.Read(0x86B033, 6));
        Assert.Equal(rom.Read(0x85C2A0, 128), ArmadilloArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0x85C320, 32), ArmadilloBallArt.Rematch.ToArray());
        Assert.Equal(rom.Read(0xAFCCB8, 0xCE13 - 0xCCB8), ArmadilloArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0xAFCE13, 0xCE65 - 0xCE13), ArmadilloBallArt.Scripts.ToArray());
        Assert.Equal(rom.Read(0x86F0A9, 30), Armadillo.ExposedDamage.ToArray());
        for (int column = 0; column < 30; column++)
        {
            int protectedValue = rom.Number(0x86EFB9 + column);
            Assert.Equal(protectedValue != 128, Armadillo.Classify(column) == ArmoredArmadilloWeapon.Piercing);
            if (protectedValue != 128) Assert.Equal(column == 28 ? 16 : 127, protectedValue);
        }
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1ArmadilloArtExporter.Export(rom, directory.FullName);
            foreach (string name in new[] { "Armadillo.png", "ArmadilloBall.png" })
            {
                using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, name));
                using var embedded = typeof(Armadillo).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets." + name);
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
