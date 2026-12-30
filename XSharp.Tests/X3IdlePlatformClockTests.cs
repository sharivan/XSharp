using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3IdlePlatformClockTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(128)]
    public void DisabledPlayerSkipsThePair(byte health)
    {
        Assert.Equal(1034, new X3IdlePlatformClock(0x0D18, health).Work(null));
        Assert.Equal(1004, new X3IdlePlatformClock(0x0E00, health).Work(null));
        Assert.Throws<ArgumentException>(() => new X3IdlePlatformClock(0x0D18, health).Work(default(X3PairResult)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(127)]
    [InlineData(129)]
    [InlineData(255)]
    public void AFailedPairIsStillAVisit(byte health)
    {
        var platform = new X3IdlePlatformClock(0x0D18, health);
        Assert.Equal(1130, platform.Work(default(X3PairResult)));
        Assert.Equal(1130, platform.Work(new X3PairResult(false, -1, 0)));
        Assert.Equal(1100, (platform with { Page = 0x0E00 }).Work(new X3PairResult(false, 0, 30)));
        Assert.Throws<ArgumentNullException>(() => platform.Work(null));
        Assert.Throws<ArgumentException>(() => platform.Work(new X3PairResult(true, null, -1)));
        Assert.Throws<ArgumentException>(() => platform.Work(new X3PairResult(true, -1, 0)));
    }

    [Theory]
    [InlineData(-1, -30, 1954, 1924)]
    [InlineData(-7, -8, 1954, 1924)]
    [InlineData(-8, -8, 1972, 1942)]
    [InlineData(1, 8, 1898, 1868)]
    [InlineData(7, -30, 1898, 1868)]
    [InlineData(8, -30, 1916, 1886)]
    [InlineData(-39, -1, 2766, 2706)]
    [InlineData(1, -3, 2766, 2706)]
    [InlineData(-39, -4, 2784, 2724)]
    [InlineData(-39, -7, 2784, 2724)]
    [InlineData(-39, 1, 1964, 1928)]
    [InlineData(-39, 3, 1964, 1928)]
    [InlineData(-39, 4, 1982, 1946)]
    [InlineData(-39, 7, 1982, 1946)]
    public void ContactCostUsesTheSignedOverlaps(short x, short y, int normal, int aligned)
    {
        var pair = new X3PairResult(true, x, y);
        Assert.Equal(normal, new X3IdlePlatformClock(0x0D18, 1).Work(pair));
        Assert.Equal(aligned, new X3IdlePlatformClock(0x0E00, 1).Work(pair));
    }
}
