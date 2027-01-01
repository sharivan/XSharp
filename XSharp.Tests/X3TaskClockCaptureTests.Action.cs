using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record PrepareInput(byte Level, byte Timer, byte LevelAfter, byte TimerAfter, bool StartingDash = false);
    private sealed record WalkInput(bool Left, byte Kind, short Velocity, byte FacingAfter);
    private sealed record DashInput(bool Startup, byte Budget, byte Logic, bool Blocked, bool Ceiling,
        int? FirstFree, byte After, int? SparkFirstFree = null);
    private sealed record ActionInput(int Other, byte BeforeAC, byte AfterAC,
        PrepareInput? Prepare = null, WalkInput? Walk = null, DashInput? Dash = null);

    private static int ActionWork(ActionInput? input, int before, int? nested = null)
    {
        if (input == null) return nested ?? before;
        Assert.InRange(input.Other, 0, before);
        int total = (nested ?? input.Other) + X3PlayerActionClock.Cleanup(input.BeforeAC, out byte after);
        Assert.Equal(input.AfterAC, after);
        if (input.Prepare is { } p)
        {
            total += X3PlayerActionClock.Prepare(p.Level, p.Timer, out byte level, out byte timer, p.StartingDash);
            Assert.Equal((p.LevelAfter, p.TimerAfter), (level, timer));
        }
        if (input.Walk is { } w)
        {
            total += X3PlayerActionClock.Walking(w.Left, w.Kind, w.Velocity, out byte facing);
            Assert.Equal(w.FacingAfter, facing);
        }
        if (input.Dash is { } d)
        {
            Assert.Null(input.Walk);
            total += X3PlayerActionClock.Dash(d.Startup, d.Budget, d.Logic, d.Blocked, d.Ceiling,
                d.FirstFree, out byte afterBudget);
            Assert.Equal(d.After, afterBudget);
            if (d.SparkFirstFree is int spark)
                total += X3MovementSparkClock.GroundRequest(spark, d.FirstFree);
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
    [InlineData(8, 198, 8, 199, 3242)]
    [InlineData(8, 199, 10, 200, 3456)]
    [InlineData(8, 255, 8, 0, 3242)]
    public void ChargeUsesTheIncrementedByte(byte level, byte timer, byte nextLevel, byte nextTimer, int cost)
    {
        Assert.Equal(cost, X3PlayerActionClock.Prepare(level, timer, out byte actualLevel, out byte actualTimer));
        Assert.Equal((nextLevel, nextTimer), (actualLevel, actualTimer));
    }

    [Theory]
    [InlineData(0, false, 3192)]
    [InlineData(200, false, 3192)]
    [InlineData(201, false, 3192)]
    [InlineData(255, false, 3192)]
    [InlineData(201, true, 4770)]
    public void HeldCrossChargeRewritesTheCounter(byte timer, bool startingDash, int cost)
    {
        Assert.Equal(cost, X3PlayerActionClock.Prepare(10, timer, out byte level, out byte counter, startingDash));
        Assert.Equal((10, 201), ((int)level, (int)counter));
    }

    [Theory]
    [InlineData(0, 6832)]
    [InlineData(10, 8572)]
    [InlineData(12, 8920)]
    [InlineData(39, 13618)]
    [InlineData(40, 13270)]
    public void DashStartupExcludesTheTwoPairsOfTerrainReads(int firstFree, int body)
    {
        var prep = new PrepareInput(6, 91, 6, 92, true);
        var dash = new DashInput(true, 0, 0, false, false, firstFree, (byte)(firstFree < 40 ? 1 : 0));
        int total = body + 4820 + 172;
        Assert.Equal(total, ActionWork(new(0, 0, 0, prep, Dash: dash), total));
    }

    [Fact]
    public void DashSkipsTheShortPoolWhenTheGateDoesNotOpen()
    {
        Assert.Equal(1430, X3PlayerActionClock.Dash(false, 1, 1, true, true, null, out _));
        Assert.Equal(1492, X3PlayerActionClock.Dash(false, 1, 0, false, true, null, out _));
        Assert.Equal(1554, X3PlayerActionClock.Dash(false, 6, 1, false, false, null, out _));
        Assert.Equal(1618, X3PlayerActionClock.Dash(false, 2, 1, false, false, null, out byte budget));
        Assert.Equal(2, budget);
        Assert.Throws<ArgumentException>(() => X3PlayerActionClock.Dash(true, 1, 0, false, false, 1, out _));
        Assert.Throws<ArgumentException>(() => X3PlayerActionClock.Dash(false, 1, 1, false, false, 1, out _));
        Assert.Throws<ArgumentException>(() => X3PlayerActionClock.Dash(false, 1, 0, false, false, null, out _));
        Assert.Throws<ArgumentException>(() => X3PlayerActionClock.Dash(false, 1, 0, false, false, 41, out _));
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
