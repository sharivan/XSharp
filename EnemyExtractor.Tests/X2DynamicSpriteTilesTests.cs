using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class X2DynamicSpriteTilesTests
{
    [Fact]
    public void DecompressedObjectUploadsRetainZeroEntriesAndRejectUnreviewedSources()
    {
        var bytes = new byte[0x100000];
        int Offset(int address) => ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
        void Write(int address, params byte[] values) => values.CopyTo(bytes, Offset(address));
        Write(0x86FA01, 0, 0x80, 0x1D, 64, 0);
        var raw = new byte[64];
        for (int y = 0; y < 8; y++)
        {
            raw[y * 2] = 255;
            raw[32 + y * 2 + 1] = 255;
        }
        var compressed = raw.Chunk(8).SelectMany(chunk => new byte[] { 0 }.Concat(chunk)).ToArray();
        Write(0x1D8000, compressed);
        Write(0x05A800, 8, 0, 14, 0, 15, 0, 21, 0);
        Write(0x05A808, 2, 0, 0, 0x7F, 0, 0xE0, 0);
        Write(0x05A80F, 2, 32, 0, 0x7F, 0, 0xE0, 0);
        var rom = new RomImage(bytes, RomImage.Profiles[1]);
        Assert.All(X2DynamicSpriteTiles.ForFrame(rom, 0, 0x05A800, 0)[0], pixel => Assert.Equal(1, pixel));
        Assert.All(X2DynamicSpriteTiles.ForFrame(rom, 0, 0x05A800, 1)[0], pixel => Assert.Equal(1, pixel));
        Assert.All(X2DynamicSpriteTiles.ForFrame(rom, 0, 0x05A800, 3)[0], pixel => Assert.Equal(2, pixel));
        Assert.Throws<InvalidDataException>(() => X2DynamicSpriteTiles.ForFrame(rom, 0, 0x05A800, 128));
        Write(0x05A80B, 0x7E);
        Assert.Throws<InvalidDataException>(() => X2DynamicSpriteTiles.ForFrame(new RomImage(bytes, RomImage.Profiles[1]), 0, 0x05A800, 0));
        Write(0x05A80B, 0x7F);
        Write(0x05A808, 1);
        Assert.Throws<InvalidDataException>(() => X2DynamicSpriteTiles.ForFrame(new RomImage(bytes, RomImage.Profiles[1]), 0, 0x05A800, 0));
    }
}
