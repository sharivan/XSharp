using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

public class ForegroundBlendTests
{
    // X3/04, linux-x3-foreground, image 2104. Convert the two BGR555
    // samples independently of the renderer, including the transparent OBJ.
    [Theory]
    [InlineData(0x0905, 0x40C4, 0x24E4)]
    [InlineData(0x1DAC, 0x40C4, 0x2D28)]
    [InlineData(0x1947, 0x7E00, 0x49A3)]
    [InlineData(0x1D8B, null, 0x1D8B)]
    public void ForegroundBlendMatchesTheCapturedTileAndActorDots(int background, int? actor, int expected)
    {
        static int Expand(int value) => (value & 31) * 8 + ((value & 31) >> 2);
        static int Pixel(int color) => unchecked((int)0xFF000000) |
            Expand(color) << 16 | Expand(color >> 5) << 8 | Expand(color >> 10);

        int[] pixels = [Pixel(background)];
        ForegroundBlend.Composite(pixels, [actor is int color ? Pixel(color) : 0]);
        Assert.Equal(Pixel(expected), pixels[0]);
    }

    [Fact]
    public void ForegroundBlendPreservesTransparentAreasAndAveragesBeforeClamping()
    {
        int red = unchecked((int)0xFFFF0000);
        int blue = unchecked((int)0xFF0000FF);
        int[] tiles = [red, 0, 0, red, -1];
        ForegroundBlend.Composite(tiles, [0, blue, 0, blue, -1]);
        Assert.Equal(new[] { red, blue, 0, unchecked((int)0xFF7B007B), -1 }, tiles);
        for (int a = 0; a < 32; a++)
        for (int b = 0; b < 32; b++)
        {
            tiles[0] = unchecked((int)0xFF000000) | a << 11;
            ForegroundBlend.Composite(tiles.AsSpan(0, 1), [unchecked((int)0xFF000000) | b << 11]);
            int expected = (a + b) / 2;
            Assert.Equal(unchecked((int)0xFF000000) | (expected * 8 + expected / 4) << 8, tiles[0]);
        }
    }
}
