using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

public class ForegroundBlendTests
{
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
