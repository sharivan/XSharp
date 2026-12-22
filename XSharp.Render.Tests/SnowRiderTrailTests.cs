using System.Drawing;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class SnowRiderTrailTests
{
    [Theory]
    [InlineData(0, 228, 8, 8, 223, 196)]
    [InlineData(12, 227, 10, 11, 234, 195)]
    [InlineData(29, 226, 13, 13, 247, 194)]
    [InlineData(49, 226, 14, 14, 264, 193)]
    [InlineData(70, 226, 14, 14, 281, 193)]
    [InlineData(90, 226, 14, 14, 299, 196)]
    public void MirroredCommonSmokeMatchesBuffaloGroup17(int x, int y, int width, int height, int left, int top)
    {
        using var common = new Bitmap(Path.Combine(AppContext.BaseDirectory, "Fixtures", "CommonEffects.png"));
        using var buffalo = new Bitmap(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Buffalo.png"));
        // Image 31 contains six pixels inside a padded 14x14 frame.
        int dx = x == 90 ? 1 : 0, dy = x == 90 ? 6 : 0;
        for (int row = 0; row < height; row++)
        for (int col = 0; col < width; col++)
        {
            var actual = common.GetPixel(x + width - 1 - col, y + row);
            var expected = buffalo.GetPixel(left + col - dx, top + row - dy);
            if (expected.ToArgb() == buffalo.GetPixel(0, 0).ToArgb() || expected.A == 0)
                Assert.Equal(0, actual.A);
            else
                Assert.Equal(expected.ToArgb(), actual.ToArgb());
        }
    }
}
