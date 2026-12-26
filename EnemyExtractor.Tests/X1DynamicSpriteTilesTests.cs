using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public class X1DynamicSpriteTilesTests
{
    [Fact]
    public void PoseSixAtA929ReusesAnEarlierListWithoutCarryingIntoBank86()
    {
        var bytes = new byte[0x40000];
        int Offset(int a) => ((a & 0x7F0000) >> 1) | (a & 0x7FFF);
        // The $FE8B word at $85:A935 is relative to $85:A929 and reaches $85:A7B4.
        bytes[Offset(0x85A935)] = 0x8B;
        bytes[Offset(0x85A936)] = 0xFE;
        bytes[Offset(0x86A7B4)] = 1; // malformed descriptor in the wrong bank
        var rom = new RomImage(bytes, RomImage.Profiles[0]);
        X1DynamicSpriteTiles.ForFrame(rom, 0x85A929, 6, 6);
        bytes[Offset(0x85A7B4)] = 1;
        Assert.Throws<InvalidDataException>(() => X1DynamicSpriteTiles.ForFrame(
            new RomImage(bytes, RomImage.Profiles[0]), 0x85A929, 6, 6));
    }

    [Fact]
    public void RawDmaUploadsPreserveRowsFrameOverridesAndZeroDescriptorResidency()
    {
        var bytes = new byte[0x80000];
        int Offset(int a) => ((a & 0x7F0000) >> 1) | (a & 0x7FFF);
        void Write(int a, params byte[] values) => Array.Copy(values, 0, bytes, Offset(a), values.Length);
        Write(0x85A800, 8, 0, 19, 0, 20, 0, 25, 0);
        Write(0x85A808, 2, 0, 0x80, 0x8C, 0x60, 2, 0x20, 0x80, 0x8C, 0xE1);
        Write(0x85A813, 0); // Frame 1 leaves the initial uploads resident.
        Write(0x85A814, 2, 0x40, 0x80, 0x8C, 0xE0); // Frame 2 replaces only the top tile.
        Write(0x85A819, 0); // Frame 3 must retain frame 2, not the initial upload.
        for (int row = 0; row < 8; row++)
        {
            Write(0x8C8000 + row * 2, 255, 0);
            Write(0x8C8020 + row * 2, 0, 255);
            Write(0x8C8040 + row * 2, 255, 255);
        }
        var rom = new RomImage(bytes, RomImage.Profiles[0]);
        var initial = X1DynamicSpriteTiles.ForFrame(rom, 0x85A800, 0);
        Assert.All(initial[0], b => Assert.Equal(1, b));
        Assert.All(initial[16], b => Assert.Equal(2, b));
        var retained = X1DynamicSpriteTiles.ForFrame(rom, 0x85A800, 1);
        Assert.Equal(initial[0], retained[0]);
        Assert.Equal(initial[16], retained[16]);
        var changed = X1DynamicSpriteTiles.ForFrame(rom, 0x85A800, 2);
        Assert.All(changed[0], b => Assert.Equal(3, b));
        Assert.Equal(initial[16], changed[16]);
        var retainedChange = X1DynamicSpriteTiles.ForFrame(rom, 0x85A800, 3);
        Assert.Equal(changed[0], retainedChange[0]);
        Assert.Equal(initial[16], retainedChange[16]);
        Assert.Throws<InvalidDataException>(() => X1DynamicSpriteTiles.ForFrame(rom, 0x86A800, 0));
        Assert.Throws<InvalidDataException>(() => X1DynamicSpriteTiles.ForFrame(rom, 0x85A800, 128));
        Write(0x85A808, 1); // Half tile uploads need a separate reviewed layout.
        Assert.Throws<InvalidDataException>(() => X1DynamicSpriteTiles.ForFrame(new RomImage(bytes, RomImage.Profiles[0]), 0x85A800, 0));
    }
}
