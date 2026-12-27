using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WallDispatchWorkTests
{
    private static X2PlayerDispatchState Touching => new(
        new(1423795, 103533, 885, 979, 885, -1408, 64),
        new(2, 7, 0, 0, 24, 2, 3, 0, 1),
        new(2, 1, 24, 0xA51A), 24, 6, 2, 0xA153, 0x62, 1, 0, 16, 0, 0x3B);

    private static byte Wall(ushort x, ushort y) => x >= 5568 ? (byte) 0x3B : (byte) 0;

    [Fact]
    public void ReleaseSlidesThenOneKickChangesVelocityBeforeItsFirstDisplacement()
    {
        // Intrinsic instruction sums before refresh. The wall routine
        // advances the pose before checking for a fresh jump press.
        int[] clocks = [21568, 23210, 16130, 14894, 19294, 10882, 10906, 15690, 11586,
            12376, 12376, 12376, 12376, 12376, 12376, 12376, 16258];
        int[] bytes = [1056, 1088, 0, 0, 1184, 0, 0, 1088, 0, 0, 0, 0, 0, 0, 0, 0, 1056];
        var player = Touching;
        ushort held = 0x8100;
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                held, 0, (byte) (87 + i), player, 5376, 280, 2688, 140);
            held = (ushort) (i < 3 ? 0x100 : i < 10 ? 0x8100 : 0x8000);
            clock.BeginDisplay(held);
            var input = clock.DispatchPlayer(0xDF, Wall);
            Assert.Equal(clocks[i], input.IntrinsicMasterCycles);
            Assert.Equal(bytes[i], input.Transfers.Sum(t => (int) t.ByteCount));
            if (i == 4)
                Assert.Equal(new X2WallKickFlash(5, 5575, 422, 0x64), input.WallKick);
            else
                Assert.Null(input.WallKick);
            if (i == 1)
                Assert.Equal(0, input.Player.Motion.GravityY);
            clock.ResolvePlayer(0, 0, Wall);
            player = clock.Player;
            Assert.Equal(64, player.Motion.GravityY);
            Assert.Equal(i < 3 ? 1 : 0, player.Contacts2B);
            Assert.Equal(i < 3 ? 0x12 : i < 16 ? 0x10 : 6, player.Mode);
            Assert.Equal(i switch { 0 or 3 => 0, >= 8 and < 16 => 4, _ => 2 }, player.Substate);
            Assert.Equal(0x62, player.Flags11);
            if (i < 9)
            {
                Assert.Equal(1423656, player.Motion.XRaw);
                Assert.Equal(103597, player.Motion.YRaw);
            }
            if (i == 8)
            {
                Assert.Equal(-376, player.Motion.VelocityX);
                Assert.Equal(1363, player.Motion.VelocityY);
                Assert.Equal(8, player.Timers.StepTime);
            }
        }
        Assert.Equal(1421024, player.Motion.XRaw);
        Assert.Equal(95848, player.Motion.YRaw);
        Assert.Equal(915, player.Motion.VelocityY);
        Assert.Equal(new X2PlayerAnimationState(4, 0x82, 25, 0xA51D), player.Animation);
    }

    [Fact]
    public void TheProbeHeightIsRetainedAndAllocationOccursOnlyOnTheNextVisit()
    {
        var slide = Touching with { Mode = 0x12, Substate = 2, DashBoost55 = 0,
            Motion = Touching.Motion with { XRaw = 5561 << 8, VelocityX = 256, VelocityY = 0, AirSpeed = 376 },
            Timers = Touching.Timers with { StepTime = 0x40 }, Wall = new(6, 0, -512) };
        static byte Top(ushort x, ushort y) => x >= 5568 && y < 390 ? (byte) 0x3B : (byte) 0;
        var pending = X2PlayerDispatchWorkPlanner.MeasureNormal(slide, new(0x8100, 0x8000, 7, 0), Top);
        Assert.Null(pending.WallKick);
        Assert.Equal(2, pending.Player.Wall.Probe81);
        var kick = pending.Player with { Contacts2B = 0 };
        var room = X2PlayerDispatchWorkPlanner.MeasureNormal(kick, new(0x8100, 0, 8, 7), Top);
        Assert.Equal(new X2WallKickFlash(3, 5575, 388, 0x64), room.WallKick);
        var full = X2PlayerDispatchWorkPlanner.MeasureNormal(kick, new(0x8100, 0, 8, (1UL << 40) - 1), Top);
        Assert.Null(full.WallKick);
        Assert.Equal(room.Player, full.Player);
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(slide, new(0x8100, 0x8000, 7, 0), (x, y) => 0x36));
    }

    [Fact]
    public void AWallFlashUsesTheSelectedSmallHandlerAndStopsBeforeAdvancingItsMarker()
    {
        Assert.Equal(1822, X2SmallObjectWorkPlanner.WallKickDust(default, 0, 0));
        Assert.Equal(128 + 146 + 232 + 842,
            X2SmallObjectWorkPlanner.WallKickDust(new(2, 0, 128, 0xC728), 199, 142));
        Assert.Equal(128 + 146 + 806 + 294,
            X2SmallObjectWorkPlanner.WallKickDust(new(1, 0, 128, 0xC728), 320, 142));
        Assert.Equal(128 + 280,
            X2SmallObjectWorkPlanner.WallKickDust(new(2, 128, 128, 0xC72B), 199, 142));
    }

    [Fact]
    public void TheEndOfTheKickAcceptsAReleasedDirectionAndANewAirborneTurn()
    {
        var player = new X2PlayerDispatchState(new(1421024, 95848, -376, 915, 376, -1408, 64),
            new(2, 11, 0, 0, 24, 2, 0, 64, 1), new(4, 0x82, 25, 0xA51D), 25,
            6, 2, 0xA153, 0x62, 0, 0, SideTile2D: 0x12, Wall: new(6, 0, -512));
        int[] clocks = [13258, 13254, 13548, 14198, 13516, 13516, 13714, 14218,
            13542, 13542, 13566, 14284, 17116, 13838];
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        ushort held = 0x8000;
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                held, 0, (byte) (104 + i), player, 5376, 278, 2688, 139);
            held = (ushort) (i < 2 ? 0x8000 : i < 7 ? 0x8200 : i < 12 ? 0x8000 : 0);
            clock.BeginDisplay(held);
            var input = clock.DispatchPlayer(0, tile);
            Assert.Equal(clocks[i], input.IntrinsicMasterCycles);
            Assert.Empty(input.Transfers);
            clock.ResolvePlayer((byte) (i < 12 ? 0 : 8), 0, tile);
            player = clock.Player;
            Assert.Equal(i is >= 2 and < 7 ? -376 : 0, player.Motion.VelocityX);
            Assert.Equal(i < 2 ? 0x62 : 0x22, player.Flags11);
        }
        Assert.Equal(8, player.Mode);
        Assert.Equal(1419144, player.Motion.XRaw);
        Assert.Equal(90052, player.Motion.YRaw);
        Assert.Equal(-128, player.Motion.VelocityY);
        Assert.Equal(2, player.Timers.TapDirection);
        Assert.Equal(1, player.Timers.TapTime);
    }

    private static X2PlayerDispatchState Falling => new(new(1419144, 90052, 0, -128, 376, -1408, 64),
        new(0, 0, 2, 1, 24, 2, 0, 64, 2), new(2, 0, 0x99, 0xA52A), 25, 8, 2,
        0xA153, 0x22, 0, 0x12, SideTile2D: 0x12, Wall: new(6, 0, -512));

    [Fact]
    public void ASecondKickFromTheAirKeepsTheCeilingCorrectionUntilTheFallIsInitialized()
    {
        // $BB8D and $98E8 test the same wall independently. The first
        // kick visit refreshes the dash window, even after the decrement.
        int[] clocks = [36712, 19490, 11174, 11174, 15846, 11988, 12662, 11026, 19942];
        int[] bytes = [0, 1184, 0, 0, 1088, 0, 0, 0, 1056];
        var player = Falling;
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                (ushort) (i == 0 ? 0 : 0x8080), 0, (byte) (118 + i), player, 5376, 255, 2688, 127);
            clock.BeginDisplay(0x8080);
            var input = clock.DispatchPlayer(0x8F, tile);
            Assert.Equal(clocks[i], input.IntrinsicMasterCycles);
            Assert.Equal(bytes[i], input.Transfers.Sum(t => (int) t.ByteCount));
            if (i == 1)
                Assert.Equal(new X2WallKickFlash(4, 5557, 335, 0x64), input.WallKick);
            else
                Assert.Null(input.WallKick);
            if (i == 6)
                Assert.Equal(88753, input.Player.Motion.YRaw);
            clock.ResolvePlayer(8, 0, tile);
            player = clock.Player;
            Assert.Equal(2, player.Wall.Probe81);
            Assert.Equal(i == 0 ? 10 : 17 - i, player.Wall.DashWindow56);
            Assert.Equal(i < 5 ? 0 : 16, player.DashBoost55);
            Assert.Equal(i == 0 ? 0x22 : 0x62, player.Flags11);
            Assert.Equal(i < 7 ? 0x10 : 8, player.Mode);
            Assert.Equal(i switch { 0 or 7 => 0, 5 or 6 => 4, _ => 2 }, player.Substate);
            Assert.Equal(i == 6 ? 8 : 0, player.Contacts2B);
            Assert.Equal(i < 6 ? 1419144 : 1418259, player.Motion.XRaw);
            Assert.Equal(i < 6 ? 90052 : i == 8 ? 90865 : 90801, player.Motion.YRaw);
            Assert.Equal(i switch { < 5 => -128, 5 => 1363, 8 => -64, _ => 1299 }, player.Motion.VelocityY);
            Assert.Equal(i is >= 5 and < 8 ? -885 : 0, player.Motion.VelocityX);
        }
    }

    [Fact]
    public void TheTwoWallSearchesHaveSeparateCostsAndTheHeadMustBeClear()
    {
        var press = new X2PlayerDispatchInput(0x8080, 0x8080, 0, 0);
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var boosted = X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, press, tile);
        var single = X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, new(0x8000, 0x8000, 0, 0), tile);
        Assert.Equal(728 + 8288, boosted.IntrinsicMasterCycles - single.IntrinsicMasterCycles);
        Assert.Equal(0, single.Player.Wall.DashWindow56);
        Assert.Equal(0x40, single.Player.Timers.WalkGrace);

        static byte LeftOnly(ushort x, ushort y) => x < 5536 ? (byte) 0x3B : (byte) 0;
        var left = X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, press, LeftOnly);
        Assert.Equal(0, left.Player.Timers.WalkGrace);
        Assert.Equal(0, left.Player.Wall.Probe81);
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, press, (x, y) => 0));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, press, (x, y) => y == 331 ? (byte) 0x3B : tile(x, y)));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(Falling with { AirDashEquipped = true }, press, tile));
    }
}
