using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class CapsuleWaitArtTests
{
    [Theory]
    [InlineData(5)] [InlineData(6)]
    public void BlinkRetainsStandingUploadsAndTracksOnlyLoadedTiles(int stride)
    {
        var bytes = new byte[0x100000];
        int Offset(int a) => ((a & 0x7F0000) >> 1) | (a & 0x7FFF);
        void Write(int a, params byte[] data) => data.CopyTo(bytes, Offset(a));
        const int table = 0x85A800;
        Write(table, 8, 0, 8, 0, 7, 0); //Image2 points at the preceding zero sentinel.
        if (stride == 5) Write(table + 8, 2, 0, 0x80, 0x8C, 0xE0);
        else Write(table + 8, 2, 0, 0x80, 0x8C, 0, 0xE0);
        for (int row = 0; row < 8; row++) Write(0x8C8000 + row * 2, 255, 0);
        var rom = new RomImage(bytes, RomImage.Profiles[0]);
        var standing = CapsuleWaitArtExporter.ReadPose(rom, table, 0, stride);
        var blink = CapsuleWaitArtExporter.ReadPose(rom, table, 2, stride);
        Assert.Null(standing.InheritedImage); Assert.Equal(0, blink.InheritedImage);
        Assert.Equal(standing.Uploads, blink.Uploads);
        Assert.All(blink.Tiles[0], p => Assert.Equal((byte)1, p));
        Assert.True(blink.Available[0]); Assert.False(blink.Available[1]);
        Assert.Single(blink.Uploads); Assert.Equal(32, blink.Uploads[0].ByteCount);
        Assert.Throws<InvalidDataException>(() => CapsuleWaitArtExporter.ReadPose(rom, table, 99, stride));
        Write(table + 8, 0);
        Assert.Throws<InvalidDataException>(() => CapsuleWaitArtExporter.ReadPose(new RomImage(bytes, RomImage.Profiles[0]), table, 0, stride));
    }
}
