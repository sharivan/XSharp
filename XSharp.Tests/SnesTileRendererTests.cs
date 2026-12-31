using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesTileRendererTests
{
    [Fact]
    public void FullBrightnessReplicatesFiveBitChannelsOnceAndPreservesAlpha()
    {
        uint[] pixels = new uint[256], expected = new uint[256];
        for (int i = 0; i < 256; i++)
        {
            int r = i, g = 255 - i, b = i ^ 0x4A;
            uint alpha = (uint)i << 24;
            pixels[i] = alpha | (uint)(r << 16 | g << 8 | b);
            ushort color = (ushort)((r >> 3) | (g >> 3) << 5 | (b >> 3) << 10);
            expected[i] = alpha | (SnesTileRenderer.Color(color) & 0xFFFFFF);
        }
        SnesMasterBrightness.Apply(pixels, 15);
        Assert.Equal(expected, pixels);
        SnesMasterBrightness.Apply(pixels, 15);
        Assert.Equal(expected, pixels);
    }

    [Fact]
    public void AssemblyPreservesPriorityFlipsAndClipsAtTheIntegerPivot()
    {
        byte[] tiles = new byte[64];
        tiles[0] = 0x80;
        tiles[33] = 0xC0;
        byte[] pixels = new byte[8 * 8];
        // The transparent cells of the first object reveal the second one.
        SnesTileRenderer.DrawSpriteAssembly(pixels, 8, 0, 0, tiles, [0, 0, 0, 0, 0, 0, 0, 1], false);
        Assert.Equal(1, pixels[0]);
        Assert.Equal(2, pixels[1]);
        Array.Clear(pixels);
        SnesTileRenderer.DrawSpriteAssembly(pixels, 8, 8, 0, tiles, [0xC0, 0, 0, 0], true);
        Assert.Equal(1, pixels[56]);
        SnesTileRenderer.DrawSpriteAssembly(pixels, 8, 0, 0, tiles, [0, 255, 0, 1], false);
        Assert.Equal(2, pixels[0]);
        Assert.Equal(2, pixels.Count(value => value != 0));
        Assert.Throws<ArgumentException>(() =>
            SnesTileRenderer.DrawSpriteAssembly(pixels, 8, 0, 0, tiles, [32, 0, 0, 0], false));
    }

    [Fact]
    public void NativeDisabledRowsSubtractInFiveBitSpaceAndClampBeforeExpansion()
    {
        Assert.Equal(0xFF215294u, SnesTileRenderer.SubtractFixedColor(0xFF6394D6, 8, 8, 8));
        Assert.Equal(0xFF4A1800u, SnesTileRenderer.SubtractFixedColor(0xFFAD7B10, 12, 12, 12));
        byte[] data = [2, 24, 119, 1, 0, 1, 0];
        Assert.Equal(new byte[] { 24, 119, 24, 119, 0, 1, 0, 1 }, SnesHdmaTable.Decode(data, 2, 4));
        Assert.Equal(new byte[] { 1, 2, 2 }, SnesHdmaTable.Decode(new byte[] { 0x82, 1, 2, 0 }, 1, 3));
        Assert.Throws<ArgumentException>(() => SnesHdmaTable.Decode(new byte[] { 2, 1 }, 2));
    }

    [Fact]
    public void FourBitplanesPaletteBankAndTransparentZeroAreDecodedWithoutDevices()
    {
        byte[] vram = new byte[65536];
        uint[] palette = Enumerable.Range(0, 256).Select(i => 0xFF000000u | (uint) i).ToArray();
        vram[0xB001] = 3 << 2; // Palette bank 3.
        vram[0x2000] = 128;
        vram[0x2011] = 128; // First texel = 1 + 8 = 9.
        uint[] pixels = Enumerable.Repeat(0x12345678u, 64).ToArray();
        SnesTileRenderer.Background(pixels, 8, 8, vram, palette, new(0xB000, 0x2000));
        Assert.Equal(palette[57], pixels[0]);
        Assert.All(pixels.Skip(1), p => Assert.Equal(0x12345678u, p));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(64, 7)]
    [InlineData(128, 56)]
    [InlineData(192, 63)]
    public void BackgroundMirrorAndFlipUseTileLocalCoordinates(byte flags, int target)
    {
        byte[] vram = new byte[65536];
        uint[] palette = new uint[256];
        palette[1] = 0xFF123456;
        vram[0xB001] = flags;
        vram[0x2000] = 128;
        uint[] pixels = new uint[64];
        SnesTileRenderer.Background(pixels, 8, 8, vram, palette, new(0xB000, 0x2000));
        Assert.Equal(palette[1], pixels[target]);
        Assert.Single(pixels, p => p != 0);
    }

    [Fact]
    public void ObjectHighXSizeNameAndPaletteBitsAreIndependentOfBackgroundBanks()
    {
        byte[] vram = new byte[65536], oam = new byte[544];
        uint[] palette = new uint[256];
        for (int i = 0; i < 128; i++)
            oam[i * 4 + 1] = 224;
        oam[0] = 255;
        oam[1] = 0;
        oam[3] = 1 | 4;
        oam[512] = 3; // X=-1, large 16, second name table, palette 2.
        vram[0xA000] = 64;
        palette[161] = 0xFFFF00FF;
        uint[] pixels = new uint[256 * 224];
        SnesTileRenderer.Objects(pixels, 256, 224, vram, palette, oam, 0x8000, 0x2000);
        Assert.Equal(palette[161], pixels[0]);
        Assert.Single(pixels, p => p != 0);
    }

    [Fact]
    public void CgramExpansionMatchesSnesBitReplicationAndRejectsInvalidBuffers()
    {
        Assert.Equal(0xFFFF0000u, SnesTileRenderer.Color(31));
        Assert.Equal(0xFF00FF00u, SnesTileRenderer.Color(31 << 5));
        Assert.Equal(0xFF42AD84u, SnesTileRenderer.Color((ushort) (8 | 21 << 5 | 16 << 10)));
        Assert.Throws<ArgumentException>(() => SnesTileRenderer.Palette(new byte[511]));
        Assert.Throws<ArgumentException>(() => SnesTileRenderer.Background(new uint[8], 2, 2, new byte[65536], new uint[256], new(0, 0)));
    }
}
