using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2NormalPlayerContactTests
{
    private static X2NormalGameplayClock Start(X2PlayerDispatchState player, ushort held) =>
        new(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1], held, 0, 70, player, 5376, 280, 2688, 140);

    [Fact]
    public void LandingKeepsTheFractionAndVelocityUntilTheNextWalkDispatch()
    {
        static byte Floor(ushort x, ushort y) => y >= 448 ? (byte) 0x3B : (byte) 0;
        var falling = new X2PlayerDispatchState(new(1415264, 110559, 885, -1024, 885, -1408, 64),
            new(2, 3, 0, 0, 26, 2, 0, 0, 1), new(4, 0x82, 0x9B, 0xA530), 27,
            8, 2, 0xA153, 0x62, 0, 0, 16);
        var clock = Start(falling, 0x100);
        clock.BeginDisplay(0x100);
        var before = clock.DispatchPlayer(0, Floor);
        Assert.Equal(111647, before.Player.Motion.YRaw);
        clock.ResolvePlayer(8, 0, Floor);
        Assert.Equal(110367, clock.Player.Motion.YRaw);
        Assert.Equal(-1088, clock.Player.Motion.VelocityY);
        Assert.Equal(8, clock.Player.Mode);
        Assert.Equal(4, clock.Player.Contacts2B);
        Assert.Equal(0x3B, clock.Player.Slope2E);

        var walk = X2PlayerDispatchWorkPlanner.MeasureNormal(clock.Player, new(0x100, 0, 72, 0), Floor);
        Assert.Equal(21736, walk.IntrinsicMasterCycles);
        Assert.Equal(1416525, walk.Player.Motion.XRaw);
        Assert.Equal(0, walk.Player.Motion.VelocityY);
        Assert.Equal(4, walk.Player.Mode);
        Assert.Equal(3, walk.Player.Timers.StepTime);
        Assert.Equal(0, walk.Player.DashBoost55);
        Assert.Equal(new X2PlayerAnimationState(1, 0, 3, 0xA4F7), walk.Player.Animation);
        Assert.Equal(768, walk.Transfers.Sum(t => (int) t.ByteCount));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(clock.Player, default, Floor));
    }

    [Fact]
    public void TheRisingPlayerKeepsMovingIntoTheWallWithoutAHorizontalVelocityReset()
    {
        static byte Wall(ushort x, ushort y) => x >= 5568 ? (byte) 0x3B : (byte) 0;
        var jump = new X2PlayerDispatchState(new(1423605, 110367, 0, 1363, 885, -1408, 64),
            new(2, 13, 0, 0, 24, 2, 3, 0, 1), new(2, 0x83, 0xB8, 0xA61D), 56,
            6, 0, 0xA153, 0x62, 0, 0, 16);
        var clock = Start(jump, 0x8180);
        clock.BeginDisplay(0x8100);
        Assert.Equal(1424490, clock.DispatchPlayer(0, Wall).Player.Motion.XRaw);
        clock.ResolvePlayer(8, 0, Wall);
        Assert.Equal(1423722, clock.Player.Motion.XRaw);
        Assert.Equal(885, clock.Player.Motion.VelocityX);
        Assert.Equal(1, clock.Player.Contacts2B);
        Assert.Equal(0x3B, clock.Player.SideTile2D);
        Assert.Equal(0, clock.Player.Slope2E);
        var rise = X2PlayerDispatchWorkPlanner.MeasureNormal(clock.Player, new(0x8100, 0, 72, 0), Wall);
        Assert.Equal(1423722 + 885, rise.Player.Motion.XRaw);
        var release = X2PlayerDispatchWorkPlanner.MeasureNormal(clock.Player, new(0x100, 0, 72, 0), Wall);
        Assert.Equal(0x12, release.Player.Mode);
        Assert.Equal(-64, release.Player.Motion.VelocityY);
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(clock.Player with { SideTile2D = 0x36 },
                new(0x100, 0, 72, 0), Wall));
    }
}
