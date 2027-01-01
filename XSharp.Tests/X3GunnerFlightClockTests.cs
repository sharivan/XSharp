using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3GunnerFlightClockTests
{
    [Theory]
    [InlineData(0, 10, 0, 1644)]
    [InlineData(0, -10, 0, 1806)]
    [InlineData(-1, 10, 0, 1774)]
    [InlineData(-2, 10, 0, 2234)]
    [InlineData(2, -10, 0, 2444)]
    [InlineData(2, 10, 0, 2314)]
    [InlineData(10, 10, 0, 2942)]
    [InlineData(10, 0, 1, 2408)]
    [InlineData(10, 0, -1, 2276)]
    [InlineData(10, 2, -1, 2516)]
    [InlineData(10, -2, 1, 2646)]
    public void TheSteeringBranchIncludesBothSignsAndTheLastAngleIteration(int dx, int dy, short vy, int clocks)
    {
        var shot = new X3GunnerFlightClock(11, true, 880, vy, vy != 0);
        int work = shot.Measure(100, 100, (ushort)(100 + dx), (ushort)(100 - dy), null);
        Assert.Equal(1450 - 220 + clocks, work);
    }

    [Fact]
    public void TheFifthVisitSearchesInAscendingOrderBeforeTheLateEffectPass()
    {
        var shot = new X3GunnerFlightClock(5, true, 880, 0, false);
        Assert.Equal(1450, (shot with { Age = 4 }).Measure(10, 20, 30, 40, null));
        Assert.Equal(4734, shot.Measure(10, 20, 30, 40, 3));
        Assert.Equal(4734 - 22, (shot with { Right = false, Vx = -880 }).Measure(30, 20, 10, 40, 3));
        Assert.Equal(4734 + 36 * 174, shot.Measure(10, 20, 30, 40, 39));
        Assert.Throws<NotSupportedException>(() => shot.Measure(10, 20, 30, 40, 40));
        Assert.Throws<NotSupportedException>(() => shot.Measure(10, 20, 30, 40, null));
        Assert.Throws<NotSupportedException>(() => (shot with { Age = 4 }).Measure(10, 20, 30, 40, 0));
        Assert.Throws<NotSupportedException>(() => (shot with { Age = 48 }).Measure(10, 20, 30, 40, null));
    }
}
