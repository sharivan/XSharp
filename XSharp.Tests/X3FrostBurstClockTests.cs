using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3FrostBurstClockTests
{
    [Theory]
    [InlineData(0, 10372, 10042)]
    [InlineData(2, 11764, 11434)]
    [InlineData(36, 35428, 35098)]
    [InlineData(37, 35164, 34864)]
    [InlineData(38, 34726, 34456)]
    [InlineData(39, 34114, 33874)]
    [InlineData(40, 33328, 33118)]
    public void TheFirstImpactMakesFourSearchesEvenIfThePoolFills(int used, int ordinary, int aligned)
    {
        ulong before = (1UL << used) - 1;
        int remaining = System.Math.Min(4, 40 - used);
        ulong after = (1UL << (used + remaining)) - 1;
        var clock = new X3FrostBurstClock(0x10D8, before, 0);
        Assert.Equal((after, (byte)remaining), clock.Advance(false, out int work));
        Assert.Equal(ordinary, work);
        Assert.Equal((after, (byte)remaining), (clock with { Page = 0x1100 }).Advance(false, out work));
        Assert.Equal(aligned, work);
    }

    [Fact]
    public void EachSearchStartsAtTheFirstRecordAndTheCounterWraps()
    {
        const ulong mask = 0x5555555555;
        var clock = new X3FrostBurstClock(0x1118, mask, 255);
        Assert.Equal((mask | 0xAA, (byte)3), clock.Advance(false, out int work));
        Assert.Equal(12112, work);
        Assert.Equal((mask | 0xAA, (byte)3), clock.Advance(true, out work));
        Assert.Equal(12152, work);
    }

    [Theory]
    [InlineData(0, 8476, 8320)]
    [InlineData(2, 9868, 9712)]
    [InlineData(39, 32218, 32152)]
    [InlineData(40, 31432, 31396)]
    public void MissingGunStartsAtTheReturnFromTheProjectileScan(int used, int work, int aligned)
    {
        var clock = new X3FrostBurstClock(0x10D8, (1UL << used) - 1, 0);
        int add = System.Math.Min(40 - used, 4);
        var result = ((1UL << (used + add)) - 1, (byte)add);
        Assert.Equal(result, clock.MissingGun(out int clocks));
        Assert.Equal(work, clocks);
        Assert.Equal(result, (clock with { Page = 0x1200 }).MissingGun(out clocks));
        Assert.Equal(aligned, clocks);
    }

    [Fact]
    public void ARecordInTheNextPoolIsNotAnEffect()
    {
        var clock = new X3FrostBurstClock(0x10D8, 1UL << 40, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(false, out _));
    }
}
