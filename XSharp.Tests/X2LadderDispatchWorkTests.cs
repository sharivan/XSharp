using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2LadderDispatchWorkTests
{
    private static X2PlayerDispatchState Falling => new(new(1418259, 90865, 0, -64, 885, -1408, 64),
        new(0, 0, 0, 0, 24, 2, 7, 64, 2), new(3, 0, 25, 0xA52A), 25, 8, 2,
        0xA153, 0x62, 0, 0x12, 16, Wall: new(6, 2, -512, 9), Ladder: new(0xF8));

    [Theory]
    [InlineData(0, false, false, false)]
    [InlineData(1, true, false, false)]
    [InlineData(2, false, false, false)]
    [InlineData(8, false, true, false)]
    [InlineData(0x0A, false, true, true)]
    [InlineData(0x6B, true, true, true)]
    [InlineData(0xF5, true, false, false)]
    public void RestoredEquipmentPreservesTheLadderOffsetAndSkip(byte mask, bool helmet, bool dash, bool fast)
    {
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        memory[0x1FD0] = mask;
        memory[X2SceneMemory.PlayerAddress + 0x86] = 0xF8;
        memory[X2SceneMemory.PlayerAddress + 0x64] = 1;
        var clock = X2NormalGameplayClock.FromInitialState(new(), new(), new(), memory, [64, 128, 32, 8, 4, 1]);
        Assert.Equal(helmet, clock.Player.HelmetEquipped);
        Assert.Equal(dash, clock.Player.AirDashEquipped);
        Assert.Equal(new X2PlayerLadderState(0xF8, 1, fast), clock.Player.Ladder);
    }

    // The first visit starts immediately after the deferred ceiling fall.
    internal static ushort LadderPad(int visit) => visit switch
    {
        <= 2 => 0x8A80, <= 23 => 0x8280, <= 28 => 0x8A00, <= 31 => 0x8800,
        <= 34 => 0x0800, <= 45 => 0, <= 66 => 0x0400, <= 69 => 0,
        70 => 0x80, 71 => 0x280, <= 77 => 0x8280, _ => 0x200
    };

    [Fact]
    public void TheMarkerHandsOffToAnIdleClimbAndJumpReleasesBeforeMoving()
    {
        // Intrinsic instruction sums. The late call has its own budget.
        int[] clocks = [
            16756, 17086, 11208, 11062, 11062, 11062, 11062, 11636, 10760, 23014,
            16590, 16590, 16614, 16510, 16510, 16510, 16510, 16510, 16510, 16510,
            16510, 16510, 16534, 20304, 20304, 20304, 20304, 20304, 20304, 20304,
            23916, 20304, 20304, 23916, 16570, 16570, 16570, 16570, 16570, 16570,
            16570, 16570, 16570, 16570, 16570, 17588, 17588, 22260, 17588, 17588,
            17588, 17588, 17588, 17588, 17588, 21200, 17588, 17588, 21200, 17588,
            17588, 22368, 17588, 17588, 17588, 17588, 16570, 16570, 16570, 17192,
            16772, 14118, 20150
        ];
        var player = Falling;
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        ushort held = 0x8080;
        int y = 90993;
        for (int visit = 1; visit <= clocks.Length; visit++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                held, 0, (byte) (126 + visit), player, 5376, 255, 2688, 127);
            held = LadderPad(visit);
            clock.BeginDisplay(held);
            var work = clock.DispatchPlayer(0, tile);
            Assert.Equal(clocks[visit - 1], work.IntrinsicMasterCycles);
            int bytes = visit switch
            {
                2 or 31 or 34 or 56 or 59 => 832, 10 or 48 or 62 => 1184, 73 => 1056, _ => 0
            };
            Assert.Equal(bytes, work.Transfers.Sum(t => (int) t.ByteCount));
            bool active = visit is >= 10 and < 72;
            var late = clock.ResolvePlayer(8, work.Player.Ladder.Skip64, tile);
            Assert.Equal(active, late.Contacts2B == null);
            if (active) Assert.Equal(306, late.IntrinsicMasterCycles);
            player = clock.Player;
            int vy = visit switch { < 10 => -128, >= 24 and <= 34 => 376, >= 46 and <= 66 => -376, 73 => -64, _ => 0 };
            if (visit >= 10) y -= vy;
            Assert.Equal(vy, player.Motion.VelocityY);
            Assert.Equal(y, player.Motion.YRaw);
            Assert.Equal(visit switch { 1 => 1417374, 73 => 1419046, _ => 1419422 }, player.Motion.XRaw);
            Assert.Equal(visit < 9 ? 0x24 : visit < 72 ? 0x2A : 8, player.Mode);
            Assert.Equal(visit switch { 1 or 9 or 72 => 0, 73 => 2, _ => 1 }, player.Substate);
            Assert.Equal(visit < 10 ? 885 : 376, player.Motion.AirSpeed);
            Assert.Equal(visit is >= 10 and <= 72 ? 0 : 64, player.Motion.GravityY);
            Assert.Equal(0x2A, player.Timers.StepTime);
            Assert.Equal(0, player.Ladder.Offset86);
            if (visit is >= 10 and <= 23)
                Assert.Equal(new X2PlayerAnimationState(8, 0, 71, 0xA482), player.Animation);
            if (visit is >= 67 and <= 72)
                Assert.Equal(new X2PlayerAnimationState(4, 0, 71, 0xA482), player.Animation);
        }
    }

    [Theory]
    [InlineData(0, 16756, 5544)]
    [InlineData(8, 19404, 5544)]
    [InlineData(-8, 22062, 5528)]
    public void EntryUsesTheFirstSuccessfulPostMovementProbeAndPreservesTheFraction(int offset, int clocks, int center)
    {
        byte ReadTile(ushort x, ushort y) => x == 5536 + offset && y == 355 ? (byte) 0x12 : (byte) 0;
        var entry = X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, new(0x8A80, 0xA00, 0, 0), ReadTile);
        Assert.Equal(clocks, entry.IntrinsicMasterCycles);
        Assert.Equal(unchecked((byte) offset), entry.Player.Ladder.Offset86);
        Assert.Equal(0x24, entry.Player.Mode);
        Assert.Equal(Falling.Animation, entry.Player.Animation);
        var mount = X2PlayerDispatchWorkPlanner.MeasureNormal(entry.Player, new(0x8A80, 0, 1, 0), ReadTile);
        Assert.Equal(17086 + (offset < 0 ? 18 : 0), mount.IntrinsicMasterCycles);
        Assert.Equal((center << 8) + 158, mount.Player.Motion.XRaw);
        Assert.Equal(new X2PlayerAnimationState(6, 0, 67, 0xA464), mount.Player.Animation);
    }

    [Fact]
    public void AProbeMissContinuesFallingAndABlockedHeadLeavesTheClimbingPoseStill()
    {
        var input = new X2PlayerDispatchInput(0x8A80, 0xA00, 0, 0);
        var fall = X2PlayerDispatchWorkPlanner.MeasureNormal(Falling, input, (x, y) => 0);
        Assert.Equal(22258, fall.IntrinsicMasterCycles);
        Assert.Equal(8, fall.Player.Mode);
        Assert.Equal(0xF8, fall.Player.Ladder.Offset86);
        Assert.Equal(2, fall.Player.Animation.Remaining);

        var climbing = Falling with
        {
            Mode = 0x2A, Substate = 1, Ladder = new(0, 1), Flags11 = 0x22,
            Motion = new(1419422, 90993, 0, 0, 376, -1408, 0), Timers = new(0, 0, 0, 0, 24, 2, 0x2A, 64),
            Animation = new(8, 0, 71, 0xA482), CachedFrame = 71, Wall = default
        };
        input = new(0x800, 0x800, 0, 0);
        var blocked = X2PlayerDispatchWorkPlanner.MeasureNormal(climbing, input,
            (x, y) => y < 355 ? (byte) 0x3B : (byte) 0x12);
        Assert.Equal(climbing, blocked.Player);
        var fast = X2PlayerDispatchWorkPlanner.MeasureNormal(climbing with { Ladder = new(0, 1, true) },
            input, (x, y) => 0x12);
        Assert.Equal(752, fast.Player.Motion.VelocityY);
        Assert.Equal(90241, fast.Player.Motion.YRaw);
        Assert.Equal(20304 + 54, fast.IntrinsicMasterCycles);
        var clear = X2PlayerDispatchWorkPlanner.MeasureNormal(climbing, default, (x, y) => 0);
        Assert.Equal(8, clear.Player.Mode);
        Assert.Equal(0, clear.Player.Ladder.Skip64);
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(climbing, input, (x, y) => 0x13));
    }

    [Fact]
    public void LeftLandingAndContinuousWalkingLeaveTheRetainedWallSideUntouched()
    {
        var player = new X2PlayerDispatchState(new(1411150, 110433, -376, -1408, 376, -1408, 64),
            new(2, 18, 0, 0, 24, 2, 0x2A, 0x40, 2), new(2, 0x82, 0x9B, 0xA530),
            27, 8, 2, 0xA153, 0x22, 4, 0x3B, 16, Wall: new(6, 2, -512));
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        int[] clocks = [21772, 16696, 13084, 16696, 13084, 13084];
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                0x200, 0, (byte) (221 + i), player, 5376, 280, 2688, 140);
            clock.BeginDisplay(0x200);
            var work = clock.DispatchPlayer(0, tile);
            Assert.Equal(clocks[i], work.IntrinsicMasterCycles);
            clock.ResolvePlayer(0, 0, tile);
            player = clock.Player;
            Assert.Equal(4, player.Mode);
            Assert.Equal(2, player.Substate);
            Assert.Equal(3, player.Timers.StepTime);
            Assert.Equal(0x40, player.Timers.WalkGrace);
            Assert.Equal(1411150 - 376 * (i + 1), player.Motion.XRaw);
            Assert.Equal(110433, player.Motion.YRaw);
            Assert.Equal(0, player.Motion.VelocityY);
            Assert.Equal(0, player.DashBoost55);
        }
    }
}
