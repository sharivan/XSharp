using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SustainedWallWorkTests
{
    // Dry left wall. +4E retains the wall side even after the pose turns.
    // The held word deliberately omits any weapon input.
    private static X2PlayerDispatchState Left => new(
        new(1455868, 30830, -256, 0, 376, -1408, 64), new(2, 3, 2, 3, 31, 0, 0, 0, 2),
        new(5, 0x41, 40, 0xA5F9), 40, 0x12, 2, 0xA153, 0x62, 2, 0, SideTile2D: 0x3B,
        Wall: new(1, 0, -512));

    [Fact]
    public void LastDelayedStepDrawsOnceBeforeCorrectionThenTheOpenSideStartsAFall()
    {
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var player = Left;
        ushort seed = 11768;
        int[] clocks = [19820, 16234, 11800];
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                0x200, seed, (byte) (127 + i), player, 5576, 0, 2788, 0);
            clock.BeginDisplay(0x200);
            ushort admitted = clock.Seed;
            var work = clock.DispatchPlayer(0x7FF, tile);
            Assert.Equal(clocks[i], work.IntrinsicMasterCycles);
            if (i == 0)
            {
                Assert.Equal(35201, admitted);
                Assert.Equal(39965, clock.Seed);
                Assert.Equal(new X2WallSlideParticle(11, 5674, 132, 0x64, 39965), work.WallDust);
                Assert.Equal(0xFFFUL, work.SmallSlots);
            }
            else
            {
                Assert.Null(work.WallDust);
                Assert.Equal(admitted, clock.Seed);
            }
            seed = clock.Seed;
            clock.ResolvePlayer((byte) (i == 2 ? 8 : 0), 0, tile);
            player = clock.Player;
            Assert.Equal(0, player.Wall.SlideDelay77);
            Assert.Equal(0x62, player.Flags11);
            Assert.Equal(i == 0 ? 2 : 0, player.Contacts2B);
            Assert.Equal(i == 0 ? 1455868 : 1455612, player.Motion.XRaw);
            Assert.Equal(i == 0 ? 30830 : 31342, player.Motion.YRaw);
            Assert.Equal(i == 0 ? 0 : -512, player.Motion.VelocityY);
            Assert.Equal(i == 2 ? 8 : 0x12, player.Mode);
            Assert.Equal(i == 2 ? 0 : 2, player.Substate);
        }
    }

    [Fact]
    public void SuppressionAndPoolExhaustionNeverRequireARandomDraw()
    {
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var pulse = new X2PlayerDispatchInput(0x200, 0, 4, 0);
        var delayed = X2PlayerDispatchWorkPlanner.MeasureNormal(Left with { Wall = Left.Wall with { SlideDelay77 = 2 } },
            pulse, tile);
        var off = X2PlayerDispatchWorkPlanner.MeasureNormal(Left, pulse with { LogicCounter = 5 }, tile);
        var full = X2PlayerDispatchWorkPlanner.MeasureNormal(Left, pulse with { SmallSlots = (1UL << 40) - 1 }, tile);
        var stopped = X2PlayerDispatchWorkPlanner.MeasureNormal(Left with { Wall = Left.Wall with { SuppressDust70 = true } },
            pulse, tile);
        var below = X2PlayerDispatchWorkPlanner.MeasureNormal(Left with { Wall = Left.Wall with { WaterLine1F40 = 119 } },
            pulse, tile);
        foreach (var item in new[] { delayed, off, full, stopped, below })
            Assert.Null(item.WallDust);
        Assert.Equal(16228, delayed.IntrinsicMasterCycles);
        Assert.Equal(16292, off.IntrinsicMasterCycles);
        Assert.Equal(23668, full.IntrinsicMasterCycles);
        Assert.Equal(16182, stopped.IntrinsicMasterCycles);
        Assert.Equal(16550, below.IntrinsicMasterCycles);
        Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(Left, pulse, tile));
        var equal = X2PlayerDispatchWorkPlanner.MeasureNormal(Left with { Wall = Left.Wall with { WaterLine1F40 = 120 } },
            pulse with { Seed = 35201 }, tile);
        Assert.Equal(17938, equal.IntrinsicMasterCycles);
        Assert.Equal(new X2WallSlideParticle(0, 5674, 132, 0x64, 39965), equal.WallDust);
    }

    [Fact]
    public void ADescendingContactSelectsTheSlideOnTheNextFallDispatch()
    {
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var player = new X2PlayerDispatchState(new(1455846, 28590, -885, -1024, 885, -1408, 64),
            new(2, 12, 2, 12, 31, 0, 3, 0, 2), new(3, 0, 25, 0xA52A), 25, 8, 2, 0xA153, 0x22, 0, 0, 16);
        for (int i = 0; i < 2; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                0x200, 0, (byte) (118 + i), player, 5576, 0, 2788, 0);
            clock.BeginDisplay(0x200);
            var dispatch = clock.DispatchPlayer(0, tile);
            Assert.Equal(i == 0 ? 13752 : 14108, dispatch.IntrinsicMasterCycles);
            clock.ResolvePlayer((byte) (i == 0 ? 8 : 0), 0, tile);
            player = clock.Player;
            Assert.Equal(i == 0 ? 8 : 0x12, player.Mode);
            Assert.Equal(i == 0 ? 16 : 0, player.DashBoost55);
            Assert.Equal(i == 0 ? 1455729 : 1455868, player.Motion.XRaw);
            Assert.Equal(i == 0 ? 29678 : 30830, player.Motion.YRaw);
            Assert.Equal(2, player.Contacts2B);
            Assert.Equal(0x3B, player.SideTile2D);
        }
    }
}
