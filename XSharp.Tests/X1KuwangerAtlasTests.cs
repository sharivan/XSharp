using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1KuwangerAtlasTests
{
    [Fact]
    public void AllBodyHornAndTrailCropsMatchTheSourceOamAndPivots()
    {
        using var source = typeof(KuwangerAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Kuwanger.png");
        Assert.NotNull(source);
        var image = CommonEnemyArtTests.ReadPng(source);
        Assert.Equal((568, 390), (image.Width, image.Height));
        Assert.Equal(43, KuwangerArt.Frames.Length);
        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        foreach (var cut in KuwangerArt.Frames)
        {
            Assert.InRange(cut.X, 0, image.Width - cut.Width);
            Assert.InRange(cut.Y, 0, image.Height - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                writer.Write(image.Pixels, 4 * (y * image.Width + cut.X), 4 * cut.Width);
        }
        Assert.Equal("CD9819844901D263A77498067941EDE92B450FD237B759C5C7864862F2101D6B",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
        Assert.Equal("3FE3B6BD1E07C6118FA14766BBFF418E58E1055721F54194DFEC43D3FF803461",
            Convert.ToHexString(SHA256.HashData(KuwangerArt.Palettes)));
        for (int row = 0; row < 2; row++)
        {
            var palette = KuwangerAtlas.Palette(row);
            var colors = GraphicsDecoder.Palette(KuwangerArt.Palettes.Slice(32 * row, 32).ToArray());
            Assert.Equal(0, palette[0].A);
            for (int i = 1; i < 16; i++)
                Assert.Equal(colors[i], new Rgba(palette[i].R, palette[i].G, palette[i].B, palette[i].A));
        }
    }

    [Fact]
    public void EverySelectorMatchesTheFirst512ScriptUpdatesIncludingRelativeLoops()
    {
        using var actual = new MemoryStream();
        for (int selector = 0; selector < 29; selector++)
            for (int age = 0; age < 512; age++)
                actual.WriteByte((byte)KuwangerAnimation.Pose(selector, age));
        Assert.Equal("7BA45EEEE7C9196479FC24A3D0D8C11A4A700AC038D6E7B9F6109CBE63991273",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
        Assert.Equal(15, KuwangerAnimation.Pose(22, 16));
        Assert.Equal(29, KuwangerAnimation.Pose(24, 48));
    }

    [SourceFact]
    public void BothRoomsRegenerateThePackagedResourcesFromTheSameLoadRecord()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B2F4, 6), rom.Read(0x86AF23, 6));
        Assert.Equal(rom.Read(0x85C4A0, 64), KuwangerArt.Palettes.ToArray());
        Assert.Equal(rom.Read(0xAFD367, 0xD4A2 - 0xD367), KuwangerArt.Scripts.ToArray());
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            X1KuwangerArtExporter.Export(rom, directory.FullName);
            using var rebuilt = File.OpenRead(Path.Combine(directory.FullName, "Kuwanger.png"));
            using var embedded = typeof(KuwangerAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Kuwanger.png");
            Assert.NotNull(embedded);
            Assert.Equal(CommonEnemyArtTests.ReadPng(embedded).Pixels, CommonEnemyArtTests.ReadPng(rebuilt).Pixels);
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
