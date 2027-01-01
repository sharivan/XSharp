using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PlayerTapClockTests
{
    [Theory]
    [InlineData(1, 1, 3264)]
    [InlineData(8, 8, 3254)]
    [InlineData(9, 1, 3264)]
    public void FirstTapSelectsOneDirection(byte edge, byte mask, int cost)
    {
        var player = new X3PlayerTapClock(0, 0, 0, 7, 0, 0);
        var next = player.Advance(false, edge, false, null, out var effect, out int clocks);
        Assert.Equal(cost, clocks);
        Assert.Null(effect);
        Assert.Equal(new X3PlayerTapClock(12, mask, 2, 0, 0, 0), next);
    }

    [Theory]
    [InlineData(12, 11, 2, 3180)]
    [InlineData(1, 0, 0, 3204)]
    [InlineData(0, 255, 2, 3180)]
    public void TapWindowDecrementsBeforeTheZeroTest(byte timer, byte after, byte phase, int cost)
    {
        var player = new X3PlayerTapClock(timer, 2, 2, 0, 0, 0);
        var next = player.Advance(false, 0, false, null, out _, out int clocks);
        Assert.Equal(cost, clocks);
        Assert.Equal(player with { Window = after, Phase = phase }, next);
    }

    [Theory]
    [InlineData(6, 97)]
    [InlineData(8, 149)]
    public void HealthLockRetainsHeldCharge(byte level, byte timer)
    {
        var player = new X3PlayerTapClock(0, 1, 0, timer, level, 0);
        var next = player.Advance(true, 0, true, null, out var effect, out int clocks);
        Assert.Equal(player, next);
        Assert.Null(effect);
        Assert.Equal(2870, clocks);
    }

    [Fact]
    public void CarriedShieldExitsBeforeTheChargeLockAndStillChecksDirection()
    {
        var player = new X3PlayerTapClock(0, 1, 0, 173, 0, 0);
        var next = player.Advance(true, 2, true, null, out _, out int clocks, carried: true);
        Assert.Equal(player with { Window = 12, Mask = 2, Phase = 2 }, next);
        Assert.Equal(2436 + 164, clocks);
    }

    [Fact]
    public void AControlLockSkipsChargeButKeepsTheDirectionCheck()
    {
        var player = new X3PlayerTapClock(0, 1, 0, 7, 2, 1);
        Assert.Equal(player, player.Advance(false, 0, true, null, out _, out int steady));
        Assert.Equal(2870, steady);
        var next = player.Advance(true, 2, true, null, out _, out int clocks);
        Assert.Equal(3034, clocks);
        Assert.Equal(player with { Window = 12, Mask = 2, Phase = 2 }, next);
    }

    [Theory]
    [InlineData(0, 7, true, 64, 2, 0, 3262)]
    [InlineData(0, 7, true, 0, 2, 0, 3216)]
    [InlineData(2, 18, true, 0, 2, 19, 3242)]
    [InlineData(2, 255, true, 0, 2, 0, 3242)]
    [InlineData(2, 7, false, 0, 0, 7, 3094)]
    public void FirstHoldAndEarlyReleaseUseDifferentResetPaths(byte level, byte timer, bool held,
        byte edge, byte nextLevel, byte nextTimer, int cost)
    {
        var player = new X3PlayerTapClock(0, 1, 0, timer, level, 1);
        var next = player.Advance(held, edge, false, null, out var effect, out int clocks);
        Assert.Null(effect);
        Assert.Equal(cost, clocks);
        Assert.Equal(player with
        {
            Level = nextLevel, Timer = nextTimer, Flags = (byte)(level == 2 && held ? 33 : 1)
        }, next);
    }

    [Theory]
    [InlineData(0, 4538)]
    [InlineData(1, 4712)]
    [InlineData(11, 6452)]
    [InlineData(12, 6468)]
    [InlineData(null, 3530)]
    public void ThresholdCanWrapTheQueueOrFindAFullPool(int? first, int cost)
    {
        var player = new X3PlayerTapClock(0, 1, 0, 19, 2, 0);
        var next = player.Advance(true, 0, false, new(30, 8, first == null, first), out var effect, out int clocks);
        Assert.Equal(cost, clocks);
        Assert.Equal(player with { Timer = 20, Level = 4, Flags = 32 }, next);
        X3ChargeEffect expected = first switch
        {
            null => new(30, 8, null, null, null, 0x0404, 0),
            12 => new(0, 9, 2, null, null, 0x0404, 0),
            _ => new(0, 9, 2, 255, 1, 0x0404, 0)
        };
        Assert.Equal(expected, effect);
    }

    [Fact]
    public void RejectASecondTapAndInconsistentRequests()
    {
        var player = new X3PlayerTapClock(12, 1, 2, 19, 2, 0);
        void Reject(byte edge, X3ChargeStart? start) =>
            Assert.Throws<NotSupportedException>(() => player.Advance(true, edge, false, start, out _, out _));
        Reject(1, new(0, 0, false, 0));
        Reject(0, null);
        Reject(0, new(1, 0, false, 0));
        Reject(0, new(0, 0, false, 13));
        Reject(0, new(0, 0, true, 1));
        Assert.Throws<NotSupportedException>(() => player.Advance(false, 0, false, new(0, 0, false, 0), out _, out _));
    }
}
