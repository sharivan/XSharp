using XSharp.Engine.Menus;
using Xunit;

namespace XSharp.Tests;

public sealed class PauseMenuPageCompositorTests
{
    [Theory]
    [InlineData(-2, 3, 4, 11, 12)]
    [InlineData(2, 13, 14, 1, 2)]
    [InlineData(0, 1, 2, 3, 4)]
    [InlineData(-4, 11, 12, 13, 14)]
    [InlineData(4, 11, 12, 13, 14)]
    public void AdjacentCanvasesSlideInsideTheirPaneAndPreserveSurroundingPixels(int offset, int a, int b, int c, int d)
    {
        uint[] screen = Enumerable.Repeat(99u, 18).ToArray();
        PauseMenuPageCompositor.Compose(screen, 6, 1, 1, 4, 1, [1, 2, 3, 4], [11, 12, 13, 14], offset);
        Assert.Equal(new uint[] { 99, (uint) a, (uint) b, (uint) c, (uint) d, 99 }, screen[6..12]);
        Assert.All(screen[..6].Concat(screen[12..]), value => Assert.Equal(99u, value));
    }
    [Fact]
    public void InvalidGeometryCannotWriteOutsideThePage()
    {
        Assert.Throws<ArgumentException>(() => PauseMenuPageCompositor.Compose(new uint[4], 2, 1, 0, 2, 1, [1, 2], [3, 4], 0));
        Assert.Throws<ArgumentException>(() => PauseMenuPageCompositor.Compose(new uint[4], 2, 0, 0, 2, 1, [1, 2], [3, 4], int.MinValue));
    }
}
