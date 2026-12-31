using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record PrepareInput(byte Level, byte Timer, byte LevelAfter, byte TimerAfter);
    private sealed record WalkInput(bool Left, byte Kind, short Velocity, byte FacingAfter);
    private sealed record ActionInput(int Other, byte BeforeAC, byte AfterAC,
        PrepareInput? Prepare = null, WalkInput? Walk = null);

    private static int ActionWork(ActionInput? input, int before, int? nested = null)
    {
        if (input == null) return nested ?? before;
        Assert.InRange(input.Other, 0, before);
        int total = (nested ?? input.Other) + X3PlayerActionClock.Cleanup(input.BeforeAC, out byte after);
        Assert.Equal(input.AfterAC, after);
        if (input.Prepare is { } p)
        {
            total += X3PlayerActionClock.Prepare(p.Level, p.Timer, out byte level, out byte timer);
            Assert.Equal((p.LevelAfter, p.TimerAfter), (level, timer));
        }
        if (input.Walk is { } w)
        {
            total += X3PlayerActionClock.Walking(w.Left, w.Kind, w.Velocity, out byte facing);
            Assert.Equal(w.FacingAfter, facing);
        }
        Assert.Equal(before, total);
        return total;
    }

    [Fact]
    public void WalkPreparationAndBodyCanBeChargedIndependentlyOfDisplayAndMovement()
    {
        var prepare = new PrepareInput(4, 69, 4, 70);
        var walk = new WalkInput(false, 0x3B, 0x178, 0x40);
        Assert.Equal(5510, ActionWork(new(0, 0x20, 0, prepare, walk), 5510));
        Assert.Equal(5510, ActionWork(new(2096, 0x20, 0, prepare), 5510));
        Assert.Equal(5510, ActionWork(new(3242, 0x20, 0, Walk: walk), 5510));
        Assert.Equal(5510, ActionWork(new(5338, 0xFF, 0xD6), 5510));
        Assert.Equal(5510, ActionWork(null, 5510));
        Assert.Throws<NotSupportedException>(() => X3PlayerActionClock.Prepare(2, 0, out _, out _));
    }

    [Theory]
    [InlineData(0, 69, 0, 0, 3100)]
    [InlineData(4, 79, 6, 80, 3358)]
    [InlineData(4, 255, 4, 0, 3242)]
    [InlineData(6, 138, 6, 139, 3242)]
    [InlineData(6, 139, 8, 140, 3620)]
    public void ChargeUsesTheIncrementedByte(byte level, byte timer, byte nextLevel, byte nextTimer, int cost)
    {
        Assert.Equal(cost, X3PlayerActionClock.Prepare(level, timer, out byte actualLevel, out byte actualTimer));
        Assert.Equal((nextLevel, nextTimer), (actualLevel, actualTimer));
    }

    [Theory]
    [InlineData(false, 0, 376, 1898)]
    [InlineData(false, 3, 376, 2018)]
    [InlineData(false, 9, 376, 2122)]
    [InlineData(false, 13, 0, 2112)]
    [InlineData(false, 59, -136, 2106)]
    [InlineData(true, 59, 376, 2074)]
    [InlineData(true, 131, -136, 1904)]
    public void WalkReadsPreviousSpeedBeforeChangingFacing(bool left, byte kind, short velocity, int work)
    {
        Assert.Equal(work, X3PlayerActionClock.Walking(left, kind, velocity, out byte facing));
        Assert.Equal(left ? 0 : 0x40, facing);
    }
}
