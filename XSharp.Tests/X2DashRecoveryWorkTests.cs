using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DashRecoveryWorkTests
{
    private static X2PlayerDispatchState Left => new(
        new(1381459, 110433, -885, 0, 885, -1408, 0), new(2, 2, 0, 0, 1, 6, 3, 0x40, 2),
        new(1, 0x83, 0xB8, 0xA61D), 56, 0x14, 1, 0xB045, 0x22, 4, 0x3B, 16, Wall: new(6, 2, -512));

    [Fact]
    public void ReleasingBeforeDisplacementSelectsTheNextRoutineBeforeTheWalkTurns()
    {
        int[] clocks = [11568, 16978, 18484, 16908, 13160];
        int[] bytes = [0, 1184, 768, 896, 0];
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var player = Left;
        ushort held = 0x80;
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                held, 0, (byte) (2 + i), player, 5268, 280, 2634, 140);
            held = (ushort) (i == 0 ? 0 : 0x100);
            clock.BeginDisplay(held);
            var work = clock.DispatchPlayer(0, tile);
            Assert.Equal(clocks[i], work.IntrinsicMasterCycles);
            Assert.Equal(bytes[i], work.Transfers.Sum(t => (int) t.ByteCount));
            clock.ResolvePlayer(0, 0, tile);
            player = clock.Player;
            Assert.Equal(i == 0 ? 0x20 : 4, player.Mode);
            Assert.Equal(i < 2 ? 0 : 2, player.Substate);
            Assert.Equal(i == 0 ? 0xB045 : 0xA153, player.Descriptor20);
            Assert.Equal(i == 0 ? 885 : 376, player.Motion.AirSpeed);
            Assert.Equal(i < 2 ? -885 : 376, player.Motion.VelocityX);
            Assert.Equal(i < 2 ? 0x22 : 0x62, player.Flags11);
            Assert.Equal(i < 2 ? 1381459 : 1381459 + 376 * (i - 1), player.Motion.XRaw);
            Assert.Equal(1, player.Timers.DashTime);
            Assert.Equal(i == 0 ? 3 : 7, player.Timers.StepTime);
            Assert.Equal(0x40, player.Timers.WalkGrace);
        }
    }

    [Fact]
    public void TimerExpiryOccursAfterOneLastDisplacementAndWaitingDoesNotTurn()
    {
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var expired = X2PlayerDispatchWorkPlanner.MeasureNormal(Left with { Timers = Left.Timers with { DashTime = 0 } },
            new(0x80, 0, 3, 0), tile);
        Assert.Equal(12170, expired.IntrinsicMasterCycles);
        Assert.Equal(0x20, expired.Player.Mode);
        Assert.Equal(255, expired.Player.Timers.DashTime);
        Assert.Equal(1380574, expired.Player.Motion.XRaw);
        Assert.Equal(Left.Animation, expired.Player.Animation);

        var release = X2PlayerDispatchWorkPlanner.MeasureNormal(Left, default, tile).Player;
        var wait = X2PlayerDispatchWorkPlanner.MeasureNormal(release, default, tile);
        Assert.Equal(17102, wait.IntrinsicMasterCycles);
        Assert.Equal(0x20, wait.Player.Mode);
        Assert.Equal(1, wait.Player.Substate);
        Assert.Equal(7, wait.Player.Timers.StepTime);
        Assert.Equal(0x22, wait.Player.Flags11);
        Assert.Equal(1381459, wait.Player.Motion.XRaw);
        Assert.Equal(new X2PlayerAnimationState(1, 0, 54, 0xA622), wait.Player.Animation);
        var exit = X2PlayerDispatchWorkPlanner.MeasureNormal(
            wait.Player with { Timers = wait.Player.Timers with { StepTime = 1 } }, default, tile);
        Assert.Equal(0, exit.Player.Mode);
        Assert.Equal(0, exit.Player.Substate);
        Assert.Equal(0, exit.Player.Timers.WalkGrace);
        Assert.Equal(0, exit.Player.DashBoost55);
    }
}
