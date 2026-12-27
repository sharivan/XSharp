using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningBrightnessTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x0E, 15)]
    [InlineData(0x0F, 15)]
    [InlineData(0x80, 2)]
    [InlineData(0x8F, 15)]
    [InlineData(0xFE, 0)]
    [InlineData(0xFF, 1)]
    public void RiseUsesTheFullComparisonCarryBeforeMasking(int initial, int expected)
    {
        var task = new X2OpeningBrightness((byte) initial);
        task.Rise();
        Assert.Equal(expected, task.Value);
        Assert.Equal(initial != 15, task.Active);
        Assert.Equal(initial == 15 ? 0 : 2, task.Delay);
    }

    [Theory]
    [InlineData(0, 1, 0x80, 1)]
    [InlineData(0x80, 1, 0x80, 1)]
    [InlineData(0x11, 1, 0x10, 2)]
    [InlineData(0x81, 1, 0, 2)]
    [InlineData(0x81, 2, 0x7F, 2)]
    [InlineData(1, 2, 0, 2)]
    public void FallTestsTheNibbleButSubtractsFromTheWholeByte(int initial, int step, int result, int delay)
    {
        var task = new X2OpeningBrightness((byte) initial);
        task.Fall(step: (byte) step);
        Assert.Equal(result, task.Value);
        Assert.Equal(delay, task.Delay);
        Assert.True(task.Active);
    }

    [Fact]
    public void SleepAtZeroAndAtForcedBlankAreSeparateVisits()
    {
        var task = new X2OpeningBrightness(15);
        task.Fall();
        for (int visit = 1; visit <= 31; visit++)
        {
            Assert.True(task.Active);
            task.Advance();
            Assert.Equal(visit >= 30 ? 0x80 : 14 - visit / 2, task.Value);
        }
        Assert.False(task.Active);
        Assert.Equal(0, task.Delay);
    }

    [Fact]
    public void AReplacementStartsImmediatelyAndKeepsItsOwnCadence()
    {
        var task = new X2OpeningBrightness();
        task.Rise(delay: 1, step: 2);
        Assert.Equal(2, task.Value);
        task.Advance();
        Assert.Equal(4, task.Value);
        task.Fall(delay: 1);
        Assert.Equal(3, task.Value);
        task.Advance();
        Assert.Equal(2, task.Value);
        task.Reset(0x80);
        task.Advance();
        Assert.Equal(0x80, task.Value);
        Assert.False(task.Active);
        Assert.Equal(0, task.Delay);
    }

    [Fact]
    public void ZeroDelayWrapsAsAByteBeforeResuming()
    {
        var task = new X2OpeningBrightness();
        task.Rise(delay: 0);
        for (int i = 0; i < 255; i++)
            task.Advance();
        Assert.True(task.Active);
        Assert.Equal(1, task.Delay);
        Assert.Equal(1, task.Value);
        task.Advance();
        Assert.Equal(2, task.Value);
        Assert.Equal(0, task.Delay);
        Assert.True(task.Active);
    }
}
