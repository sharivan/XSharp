using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DashBusterWorkTests
{
    private static X2PlayerDispatchState Rising => new(new((100 << 8) + 120, (90 << 8) + 18,
        885, 900, 885, -1408, 64), default, new(3, 0x82, 25, 0xA51D), 25, 6, 2,
        0xA153, 0x62, 0, 0, DashBoost55: 16);

    private static byte Dry(ushort x, ushort y) => 0;

    private static X2PlayerDispatchWork Fire(X2PlayerDispatchState player) =>
        X2PlayerDispatchWorkPlanner.MeasureNormal(player,
            new(0xC180, 0x4000, 0, 0, CanStartDashShot: true), Dry);

    [Fact]
    public void SwappingAndAdvancingTheGunScriptPreservesThePreviousCountdown()
    {
        var normal = X2PlayerDispatchWorkPlanner.MeasureNormal(Rising, new(0x8180, 0, 0, 0), Dry);
        var shot = Fire(Rising);
        Assert.Equal(normal.Player.Motion, shot.Player.Motion);
        Assert.Equal((byte?) 6, shot.FiredPose);
        Assert.Equal(new X2JumpShotState(15, 0, 2, 1), shot.Player.Shot);
        Assert.Equal(new X2PlayerAnimationState(2, 0x82, 34, 0xA5CE), shot.Player.Animation);
        Assert.Equal(new[] { 512, 512, 32 }, shot.Transfers.Select(t => (int) t.ByteCount));
        // $B6E7 and $B930 plus the three-part graphics submission.
        Assert.Equal(5062 + 4098, shot.IntrinsicMasterCycles - normal.IntrinsicMasterCycles);

        var again = X2PlayerDispatchWorkPlanner.MeasureNormal(shot.Player, new(0xC180, 0, 1, 0), Dry);
        var quiet = X2PlayerDispatchWorkPlanner.MeasureNormal(normal.Player, new(0x8180, 0, 1, 0), Dry);
        Assert.Null(again.FiredPose);
        Assert.Equal(new X2JumpShotState(14, 1, 2, 1), again.Player.Shot);
        Assert.Empty(again.Transfers);
        // $BECC exits early with +35 set. $BC26 and $B930 both run.
        Assert.Equal(-282, again.IntrinsicMasterCycles - quiet.IntrinsicMasterCycles);
    }

    [Fact]
    public void MuzzleUsesPostMotionIntegersAndTheVacantSlotKeepsItsFractions()
    {
        var shot = Fire(Rising);
        var task = new X2DashBusterTask(128, 7);
        var first = task.Visit(shot, 0, 0);
        Assert.Equal(3996, first.HandlerMasterCycles);
        Assert.Equal(new X2Cx4SpriteRecord(8, 12, 0x40, 78), first.Sprite);
        Assert.Equal((128 << 8) + 128, task.XRaw);
        Assert.Equal((78 << 8) + 7, task.YRaw);
        Assert.Equal(0x64, task.Flags11);
        Assert.Equal(6, task.State.Id);
        Assert.Equal(0xA97A, task.State.AnimationScript);
        Assert.Equal(2, task.State.AnimationRemaining);

        var held = X2PlayerDispatchWorkPlanner.MeasureNormal(shot.Player, new(0xC180, 0, 1, 0), Dry);
        Assert.Equal(2740, task.Visit(held, 0, 0).HandlerMasterCycles);
        Assert.Equal((134 << 8) + 128, task.XRaw);
        Assert.Equal(1, task.State.AnimationRemaining);
        var step = task.Visit(held, 0, 0);
        Assert.Equal(2740 + 574, step.HandlerMasterCycles);
        Assert.Equal(new X2Cx4SpriteRecord(8, 4, 0x40, 78), step.Sprite);
        Assert.Equal(0xA97D, task.State.AnimationScript);
        _ = task.Visit(held, 0, 0);
        Assert.Equal(2740 + 574 + 108, task.Visit(held, 0, 0).HandlerMasterCycles);
        Assert.Equal(0xA97A, task.State.AnimationScript);
    }

    [Fact]
    public void AnEarlierPhaseSelectsTheUpperMuzzleBeforeAdvancingToTheNextPose()
    {
        var shot = Fire(Rising with { Animation = new(1, 0, 23, 0xA517), CachedFrame = 23 });
        Assert.Equal((byte?) 2, shot.FiredPose);
        Assert.Equal(new X2PlayerAnimationState(4, 1, 33, 0xA5CB), shot.Player.Animation);
        var task = new X2DashBusterTask(0, 0);
        _ = task.Visit(shot, 0, 0);
        Assert.Equal(80 << 8, task.YRaw);
        Assert.Equal(2, task.State.PoseIndex);
    }

    [Fact]
    public void APressNeedsAFreeSlotAndDashBoostAndCannotRestartAnActiveShot()
    {
        Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(Rising,
            new(0xC180, 0x4000, 0, 0), Dry));
        Assert.Throws<NotSupportedException>(() => Fire(Rising with { DashBoost55 = 0 }));
        Assert.Throws<NotSupportedException>(() => Fire(Fire(Rising).Player));
        Assert.Throws<NotSupportedException>(() => Fire(Rising with { Timers = Rising.Timers with { Sequence = 6 } }));
        Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(Fire(Rising).Player,
            new(0x8180, 0, 0, 0), Dry));
    }
}
