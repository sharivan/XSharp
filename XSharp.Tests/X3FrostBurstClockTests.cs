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

    [Fact]
    public void ARecordInTheNextPoolIsNotAnEffect()
    {
        var clock = new X3FrostBurstClock(0x10D8, 1UL << 40, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(false, out _));
    }
}
