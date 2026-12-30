using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DashJumpWorkTests
{
    private static X2PlayerDispatchState Dashing => new(
        new(1394024, 110455, 885, 0, 885, -1408, 0),
        new(2, 7, 0, 0, 26, 2, 0, 0, 1),
        new(2, 0x83, 0xB8, 0xA61D), 56, 0x14, 1, 0xB045, 0x62, 4, 0x3B, 16);

    private static byte Dry(ushort x, ushort y) => 0;

    [Fact]
    public void JumpChecksCeilingThenChangesSupportDuringTheLateCall()
    {
        var probes = new List<(ushort X, ushort Y)>();
        byte Read(ushort x, ushort y)
        {
            probes.Add((x, y));
            return 0;
        }
        var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
            0x180, 0, 45, Dashing, 5317, 280, 2658, 140);
        clock.BeginDisplay(0x8180);
        var launch = clock.DispatchPlayer(0, Read);
        Assert.Equal(20110, launch.IntrinsicMasterCycles);
        Assert.Equal(new (ushort, ushort)[] { (5445, 439), (5445, 411), (5451, 411), (5439, 411) }, probes);
        Assert.Equal(Dashing.Animation, launch.Player.Animation);
        Assert.Equal(Dashing.Motion with { VelocityX = 0, VelocityY = 1363, GravityY = 64 }, launch.Player.Motion);
        Assert.Empty(launch.Transfers);
        Assert.Equal(6, launch.Player.Mode);
        Assert.Equal(0, launch.Player.Substate);
        Assert.Equal(0xA153, launch.Player.Descriptor20);
        Assert.Equal(4, launch.Player.Contacts2B);
        Assert.Equal(0x3B, launch.Player.Slope2E);

        clock = X2NormalGameplayClockTests.Restore(clock);
        clock.ResolvePlayer(8, 0, Dry);
        var player = clock.Player;
        Assert.Equal(0, player.Contacts2B);
        Assert.Equal(0, player.Slope2E);

        // $9832 initializes movement, sound and animation. A held jump
        // subtracts gravity before moving. A release runs $BA25 and
        // $98AB in the same visit, including the first downward pixel step.
        int[] clocks = [19030, 13440, 13440, 17052, 13440, 13464, 13576, 18112, 17114];
        int[] sizes = [1024, 0, 0, 1024, 0, 0, 0, 1056, 0];
        for (int i = 0; i < clocks.Length; i++)
        {
            var step = X2PlayerDispatchWorkPlanner.MeasureNormal(player,
                new((ushort) (i == 8 ? 0x180 : 0x8180), 0, (byte) (47 + i), 0), Dry);
            Assert.Equal(clocks[i], step.IntrinsicMasterCycles);
            Assert.Equal(sizes[i], step.Transfers.Sum(t => (int) t.ByteCount));
            Assert.Equal(player.Motion.XRaw + 885, step.Player.Motion.XRaw);
            int expected = i == 8 ? -64 : 1299 - i * 64;
            Assert.Equal(expected, step.Player.Motion.VelocityY);
            Assert.Equal(player.Motion.YRaw - expected, step.Player.Motion.YRaw);
            player = step.Player;
        }
        Assert.Equal(8, player.Mode);
        Assert.Equal(2, player.Substate);
        Assert.Equal(new X2PlayerAnimationState(3, 0, 0x99, 0xA52A), player.Animation);
        Assert.Equal(101919, player.Motion.YRaw);
    }

    [Fact]
    public void DustIsAllocatedBeforeTheJumpEvenWhenFacingLeft()
    {
        var left = Dashing with { Motion = Dashing.Motion with { VelocityX = -885 }, Flags11 = 0x22 };
        var first = X2PlayerDispatchWorkPlanner.MeasureNormal(left, new(0x8280, 0x8000, 4, 3), Dry);
        Assert.Equal(2, first.DustSlot);
        Assert.Null(first.SparkSlot);
        Assert.Equal(7UL, first.SmallSlots);
        Assert.Equal(26, first.Player.Timers.DashTime);
        Assert.Equal(3, first.Player.Timers.DustCount);
        var next = X2PlayerDispatchWorkPlanner.MeasureNormal(first.Player with { Contacts2B = 0, Slope2E = 0 },
            new(0x8280, 0, 5, 7), Dry);
        Assert.Equal(left.Motion.XRaw - 885, next.Player.Motion.XRaw);
        // $D71C faces left at zero velocity. Both $BEB3 calls and
        // the sign extension in $D9B0 also take the leftward path.
        Assert.Equal(19030 + 10 - 2 * 22 + 8, next.IntrinsicMasterCycles);
    }

    [Fact]
    public void ABlockedHeadOrUnreviewedJumpCannotInheritTheClearPath()
    {
        var pad = new X2PlayerDispatchInput(0x8180, 0x8000, 46, 0);
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(Dashing, pad, (x, y) => x == 5439 ? (byte) 0x33 : (byte) 0));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(Dashing with { DashBoost55 = 0 }, pad, Dry));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(X2PlayerDispatchWorkPlannerTests.WalkStart, pad, Dry));

        var jump = X2PlayerDispatchWorkPlanner.MeasureNormal(Dashing, pad, Dry).Player;
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(jump, new(0x8180, 0, 47, 0), Dry));
    }

    [Theory]
    [InlineData(0, -64, 25)]
    [InlineData(4, 1299, 27)]
    [InlineData(12, 1299, 27)]
    public void ReleaseAfterLateClearanceConsumesOnlyTheFallCarry(byte flags, int speed, int frame)
    {
        var launch = X2PlayerDispatchWorkPlanner.MeasureNormal(Dashing, new(0x8180, 0x8000, 46, 0), Dry).Player;
        var player = launch with { Contacts2B = 0, Slope2E = 0, FallFlags87 = flags };
        // $9878 -> $BA25 -> $98AB. Bit 2 selects $98BA instead of $BE74.
        for (byte t = 47; t <= 48; t++)
        {
            var next = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0x180, 0, t, 0), Dry).Player;
            Assert.Equal(8, next.Mode);
            Assert.Equal(2, next.Substate);
            Assert.Equal(flags & ~4, next.FallFlags87);
            Assert.Equal(frame, next.Animation.FrameFlags & 0x7F);
            Assert.Equal(885, next.Motion.VelocityX);
            Assert.Equal(speed, next.Motion.VelocityY);
            Assert.Equal(player.Motion.XRaw + 885, next.Motion.XRaw);
            Assert.Equal(player.Motion.YRaw - speed, next.Motion.YRaw);
            speed -= 64;
            player = next;
        }
    }
}
