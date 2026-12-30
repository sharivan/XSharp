using System;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorMotionClockTests
{
    [Theory]
    [InlineData(0, 8, -6, -2, -6, 2, 1200, 108)]
    [InlineData(1, 8, 10, -2, 10, 2, 1154, 108)]
    [InlineData(2, 8, -6, 8, -6, -8, 1122, 108)]
    [InlineData(3, 8, 10, 8, 10, -8, 1076, 108)]
    [InlineData(4, 8, 2, -2, 2, 2, 1002, 90)]
    [InlineData(5, 8, 2, 8, 2, -8, 924, 90)]
    [InlineData(6, 8, 2, 3, 2, -3, 728, 72)]
    [InlineData(7, 128, 130, -2, 130, 2, 1302, 108)]
    [InlineData(7, 255, 3, -2, 3, 2, 1302, 108)]
    [InlineData(8, 8, 2, 3, 2, 0, 374, 36)]
    [InlineData(9, 8, 2, 3, 0, -3, 388, 36)]
    public void AccelerationPrecedesIntegrationAndVerticalSpeedPointsUp(byte kind, byte ax, short vx, short vy,
        int dx, int dy, int expected, int penalty)
    {
        var before = new X3ActorMotion(0xFFFFF0, 16, 2, 3);
        foreach (ushort page in new ushort[] { 0x1118, 0x1100 })
        {
            var visit = new X3ActorMotionClock(page, (X3MotionKind)kind, ax, 5);
            var after = visit.Advance(before, out int clocks);
            Assert.Equal(new X3ActorMotion((before.X + dx) & 0xFFFFFF, before.Y + dy, vx, vy), after);
            Assert.Equal(page == 0x1100 ? expected - penalty : expected, clocks);
        }
    }

    [Theory]
    [InlineData(0, -32768, -32768, 1, 1, 32767, 32767, 1152)]
    [InlineData(3, 32767, 32767, 1, 1, -32768, -32768, 1124)]
    [InlineData(7, -32768, 32767, 127, 128, 32641, -32641, 1302)]
    [InlineData(7, 32767, 32767, 128, 255, -32641, -32768, 1328)]
    [InlineData(6, -1, -1, 12, 3, -1, -1, 776)]
    [InlineData(8, -1, -1, 0, 0, -1, -1, 380)]
    [InlineData(9, -1, -1, 0, 0, -1, -1, 394)]
    public void ClockTestsTheSignsAfterTheSpeedWordWraps(byte kind, short vx, short vy, byte ax, byte ay,
        short newVx, short newVy, int expected)
    {
        var visit = new X3ActorMotionClock(0x1118, (X3MotionKind)kind, ax, ay);
        var after = visit.Advance(new(0, 0xFFFFFF, vx, vy), out int clocks);
        int x = kind == 9 ? 0 : newVx & 0xFFFFFF;
        int y = kind == 8 ? 0xFFFFFF : (0xFFFFFF - newVy) & 0xFFFFFF;
        Assert.Equal(new X3ActorMotion(x, y, newVx, newVy), after);
        Assert.Equal(expected, clocks);
    }

    [Fact]
    public void UnknownMotionDoesNotFallBackToIntegration()
    {
        var visit = new X3ActorMotionClock(0x1118, (X3MotionKind)10, 0, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => visit.Advance(default, out _));
    }
}
