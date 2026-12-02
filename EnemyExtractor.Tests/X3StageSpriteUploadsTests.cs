using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class X3StageSpriteUploadsTests
{
    private static RomImage Fixture(byte[] rows, int game = 2)
    {
        var data = new byte[0x100000];
        static int Offset(int address) => ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
        new byte[] { 0, 2 }.CopyTo(data, Offset(0x88D7C9 + 0x98 * 2));
        rows.CopyTo(data, Offset(0x88D9C9));
        return new RomImage(data, RomImage.Profiles[game]);
    }

    [Fact]
    public void CapsuleEffectScatterKeepsSourceContiguousAndDestinationRowsSeparated()
    {
        var rows = X3StageSpriteUploads.Read(Fixture([0x10, 0x66, 0x0E, 0xE7]), 0x98);
        Assert.Equal(new[] { new X3StageSpriteUpload(0x88D9C9, 0, 256, 0x6600),
            new X3StageSpriteUpload(0x88D9CB, 256, 224, 0x6700) }, rows);
        // Eight tiles at96, then seven at112. No invented padding upload.
        Assert.Equal(new[] { 96, 112 }, rows.Select(row => (row.DestinationWord - 0x6000) / 16));
    }

    [Fact]
    public void QueueDrainAndZeroMarkersDoNotConsumeDecodedBytes()
    {
        var rows = X3StageSpriteUploads.Read(Fixture([255, 2, 0x60, 255, 2, 0x61, 0]), 0x98);
        Assert.Equal(new[] { 0, 32 }, rows.Select(row => row.SourceOffset));
        Assert.Equal(new[] { 0x6000, 0x6100 }, rows.Select(row => row.DestinationWord));
        Assert.Empty(X3StageSpriteUploads.Read(Fixture([0]), 0x98));
    }

    [Fact]
    public void ExplicitDestinationBaseMatchesTheNativeByteOffset()
    {
        var row = Assert.Single(X3StageSpriteUploads.Read(Fixture([2, 0xE0]), 0x98, 0x400));
        Assert.Equal(0x6400, row.DestinationWord);
    }

    [Fact]
    public void UnreviewedAlignmentGameIdsAndUnterminatedListsAreRejected()
    {
        Assert.Throws<InvalidDataException>(() => X3StageSpriteUploads.Read(Fixture([3, 0xE0]), 0x98));
        Assert.Throws<InvalidDataException>(() => X3StageSpriteUploads.Read(Fixture([2, 0xE0]), 0x98, 1));
        Assert.Throws<InvalidDataException>(() => X3StageSpriteUploads.Read(Fixture([2, 0xE0], 1), 0x98));
        Assert.Throws<InvalidDataException>(() => X3StageSpriteUploads.Read(Fixture([2, 0xE0]), 255));
        Assert.Throws<InvalidDataException>(() => X3StageSpriteUploads.Read(Fixture(Enumerable.Repeat((byte) 255, 256).ToArray()), 0x98));
    }
}
