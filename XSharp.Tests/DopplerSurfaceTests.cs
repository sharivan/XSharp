using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class DopplerSurfaceTests
{
    [Fact]
    public void LastDecrementKeepsThePreviousHeightAndThenTheBandFollowsTheEffectiveTop()
    {
        var band = new DopplerSurfaceControl();
        var solid = new DopplerSurfaceControl();
        Vector camera = (1792, 2560);
        Assert.False(band.Advance(false, 1792, 2560, 1856, camera));
        Assert.False(solid.Advance(true, 1792, 2560, 1856, camera));
        Assert.Equal((2, 1920, 3004, 248), (band.Action, band.X, band.Y, band.Timer));
        Assert.Equal((2, 1920, 2800, 0), (solid.Action, solid.X, solid.Y, solid.Timer));
        for (int i = 1; i <= 248; i++)
        {
            bool previous = band.Submitted;
            Assert.Equal(previous, band.Advance(false, 1792 + i, 2560 - i, 1856, camera));
            Assert.Equal((2, 1920 + i, 3004 - i, 248 - i), (band.Action, band.X, band.Y, band.Timer));
        }
        foreach (int x in new[] { 2303, 2304 })
        {
            band.Advance(false, 2040, 2312, x, camera);
            solid.Advance(true, 2040, 2312, x, camera);
            Assert.Equal(new Vector(2168, 2508), band.Center);
            Assert.Equal(new Vector(2168, 2552), solid.Center);
            Assert.Equal(x == 2303 ? 2 : 4, band.Action);
            Assert.Equal(band.Action, solid.Action);
            Assert.False(solid.Submitted);
        }
    }

    [Theory]
    [InlineData(-33, 0, false)]
    [InlineData(-32, -32, true)]
    [InlineData(287, 255, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, 256, false)]
    [InlineData(0, -33, false)]
    public void OnlyThePreviousSubmissionPermitsAPlayerScan(int x, int y, bool inside)
    {
        var band = new DopplerSurfaceControl();
        Assert.False(band.Advance(false, 1792, 2560, 1856, default));
        Assert.False(band.Advance(false, 1792, 2560, 1856, (1920-x, 3003-y)));
        Assert.Equal(inside, band.Submitted);
        Assert.Equal(inside, band.Advance(false, 1792, 2560, 1856, default));
        Assert.False(band.Submitted);
    }

    [Theory]
    [InlineData(0, -30, 0, 0, Direction.NONE)]
    [InlineData(0, -29, 5, -2, Direction.DOWN)]
    [InlineData(0, -28, 5, -3, Direction.DOWN)]
    [InlineData(0, -23, 5, -4, Direction.DOWN)]
    [InlineData(0, -22, -6, 0, Direction.RIGHT)]
    [InlineData(-133, 0, -1, 0, Direction.RIGHT)]
    [InlineData(133, 0, 1, 0, Direction.LEFT)]
    [InlineData(134, 0, 0, 0, Direction.LEFT)]
    [InlineData(135, 0, 0, 0, Direction.NONE)]
    [InlineData(0, 24, -6, 0, Direction.RIGHT)]
    [InlineData(0, 25, 0, 3, Direction.UP)]
    [InlineData(0, 31, 0, 1, Direction.UP)]
    [InlineData(0, 32, 0, 0, Direction.NONE)]
    public void TheSolidResolvesAtItsOldPositionAndOnlyCarriesTheRider(int x, int y, int dx, int dy, Direction side)
    {
        Vector previous = (1920, 2800);
        Vector origin = previous + (x, y) + (0.75, 0.25);
        Box standing = new(origin, (-6, -15), (6, 13));
        var step = DopplerSurfaceControl.ResolveSolid(previous, previous + (5, -2), origin, standing);
        Assert.Equal((dx, dy), ((int)step.DeltaX, (int)step.DeltaY));
        Assert.Equal(side, step.Contact.BlockingSides);
        Assert.Equal(side == Direction.DOWN, step.Rider);
        Assert.Equal(step.Rider, step.Contact.CarriesUp);
        Assert.False(step.CrushRequest);
    }
}
