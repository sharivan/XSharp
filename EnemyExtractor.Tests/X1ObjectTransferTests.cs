using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class X1ObjectTransferTests
{
    [Fact]
    public void UnwrittenObjSlotsAreMissingEvenWhenLaterSlotsExist()
    {
        byte[][] tiles = [new byte[64], [], new byte[64]];
        var frame = new SpriteFrame(0, 0, [new(0, 0, 1, 0, 8), new(8, 0, 2, 0, 8)]);
        var composed = SpriteExtractor.Compose(frame, tiles, new Rgba[16]);
        Assert.Equal(new[] { 1 }, composed.MissingTiles);
    }

    private static RomImage Fixture(byte[] commands)
    {
        var data = new byte[0x38000];
        data[0x371B7] = 2;
        commands.CopyTo(data, 0x371B9);
        data[0x376F7] = 128;
        return new RomImage(data, RomImage.Profiles[0]);
    }

    [Fact]
    public void QueueWaitPreservesSourceAndGapsAreNotTransparentTiles()
    {
        var rom = Fixture([4, 0x60, 0xFF, 4, 0xE1]);
        var source = Enumerable.Range(1, 4).Select(i => Enumerable.Repeat((byte)i, 64).ToArray()).ToArray();
        var tiles = X1ObjectTransfer.Arrange(rom, 0, source);
        Assert.Equal(18, tiles.Length);
        Assert.Same(source[0], tiles[0]);
        Assert.Same(source[1], tiles[1]);
        Assert.All(tiles[2..16], t => Assert.Empty(t));
        Assert.Same(source[2], tiles[16]);
        Assert.Same(source[3], tiles[17]);
        Assert.Throws<InvalidDataException>(() => X1ObjectTransfer.Arrange(rom, 0, source[..3]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X1ObjectTransfer.Read(rom, 1));
    }

    [Theory]
    [InlineData("046004E0")]
    [InlineData("04E0")]
    [InlineData("0AE0")]
    [InlineData("07E0")]
    [InlineData("0860")]
    [InlineData("08DF")]
    [InlineData("00")]
    public void RejectsOverlapsPartialResourcesAndInvalidDestinations(string commands) =>
        Assert.Throws<InvalidDataException>(() => X1ObjectTransfer.Read(Fixture(Convert.FromHexString(commands)), 0));

    [SourceFact]
    public void StaticLayoutsCoverEveryObjectPartInBothRooms()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(rom.Read(0x86B805, 24), rom.Read(0x86B093, 24));
        Assert.Equal(new X1ObjectTransfer[] { new(0x86F47D, 0, 0, 12), new(0x86F47F, 12, 16, 12) },
            X1ObjectTransfer.Read(rom, 0x6B));
        Assert.Equal(new X1ObjectTransfer(0x86F33E, 47, 48, 15), X1ObjectTransfer.Read(rom, 5)[^1]);
        foreach (var (gfx, assembly, count) in new[] { (0x6A, 0x76, 93), (0x6B, 0x77, 16), (5, 12, 13) })
        {
            int size = rom.Number(rom.Profile.Graphics + gfx * 5, 2);
            var tiles = X1ObjectTransfer.Arrange(rom, gfx, GraphicsDecoder.Tiles4Bpp(new byte[size]));
            var poses = SpriteExtractor.Frames(rom, assembly);
            Assert.Equal(count, poses.Frames.Count);
            foreach (var frame in poses.Frames)
                Assert.Empty(SpriteExtractor.Compose(frame, tiles, new Rgba[16]).MissingTiles);
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the supported X1 USA ROM.";
        }
    }
}
