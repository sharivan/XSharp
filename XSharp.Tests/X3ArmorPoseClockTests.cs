using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static byte? ReadX3ArmorTicks(Probe player, int image)
    {
        Assert.True(player.TryGetNativeArmorPose(out var pose, out var ticks));
        Assert.Equal(image, pose.Image);
        return player.NativeArmFiringState is { Active: true } arm ? arm.Remaining : ticks;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(7)]
    public void X3ArmorPoseClockFollowsUpwardAnimationAndHoldsTheRecoveryExit(int freeTicks)
    {
        PrepareX2Boots("x3");
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (128, 400);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        const Keys dash = Keys.UP | Keys.DASH;
        // $3F:D248..D25A. The final two-tick cell repeats until the
        // $04:8C5F underflow requests recovery without another script tick.
        byte[] entry = [2, 1, 3, 2, 1, 3, 2, 1, 8, 7, 6, 5, 4, 3, 2, 1, 2, 1, 2, 1];
        for (int tick = 0; tick < 32; tick++)
        {
            player.Tick(dash);
            var state = player.ArmorAirDashState;
            byte remaining = tick < entry.Length ? entry[tick] : (byte)(2 - tick % 2);
            Assert.Equal(remaining, state.AnimationRemaining);
            Assert.Equal(remaining, ReadX3ArmorTicks(player, 22 + state.AnimationEntry));
            Assert.Equal(state, player.ArmorAirDashState);
        }
        player.Tick(dash);
        Assert.True(player.RecoveringAirDash);
        Assert.Equal((byte)1, ReadX3ArmorTicks(player, 28));

        // Neons 439..441 and 595. $04:8BF0 leaves the incoming cell
        // unchanged even on the first or final recovery visit.
        byte[] images = [27, 27, 27, 26, 26, 26, 40, 40];
        byte[] countdown = [3, 2, 1, 3, 2, 1, 3, 2];
        for (int i = 1; i <= freeTicks; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(countdown[i], ReadX3ArmorTicks(player, images[i]));
        }
        player.Tick(freeTicks == 7 ? Keys.NONE : Keys.LEFT);
        Assert.False(player.RecoveringAirDash);
        Assert.Equal(countdown[freeTicks], ReadX3ArmorTicks(player, images[freeTicks]));
        player.Tick(Keys.NONE);
        Assert.False(player.TryGetNativeArmorPose(out _));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3ArmorPoseClockKeepsTheInterruptedArmCellOnWallRequests(bool kick)
    {
        // Climb 456 and Heart 264. The queued shot belongs to the next action.
        var player = PrepareX3InterruptedArm(kick, 2, nearWall: kick);
        var before = player.NativeArmFiringState;
        int outgoing = kick ? 95 : 92;
        Assert.Equal(before.Remaining, ReadX3ArmorTicks(player, outgoing));
        var keys = kick ? Keys.LEFT | Keys.SHOT | Keys.JUMP | Keys.DASH : Keys.LEFT;
        player.Tick(keys);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(before.Remaining, ReadX3ArmorTicks(player, outgoing));
        player.Tick(keys);
        Assert.False(player.TryGetNativeArmorPose(out _));
    }

    [Theory]
    [InlineData(false, 85)]
    [InlineData(true, 90)]
    public void X3ArmorPoseClockRetainsTheGroundArmMarkerUntilIdle(bool second, int image)
    {
        // Equipped arm trace. The first marker survives step 167 and
        // the stored shot survives step 198 before the idle row starts.
        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        var control = new X3ArmFiringControl();
        control.Begin(second, false);
        var terminal = control.Snapshot;
        for (int i = 0; i < 40 && control.Active; i++)
        {
            terminal = control.Snapshot;
            control.Step(false, false, true);
        }
        Assert.False(control.Active);
        player.RestoreNativeArmFiring(terminal);
        Assert.Equal(terminal.Remaining, ReadX3ArmorTicks(player, image));

        var origin = player.Origin;
        player.Tick(Keys.NONE, animate: true);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.True(player.Standing);
        Assert.Equal(terminal.Remaining, ReadX3ArmorTicks(player, image));

        player.Tick(Keys.NONE, animate: true);
        Assert.False(player.TryGetNativeArmorPose(out _));
        Assert.Equal(origin, player.Origin);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false, 94)]
    [InlineData(true, 98)]
    public void X3ArmorPoseClockRetainsTheTerminalArmMarkerUntilFall(bool second, int image)
    {
        // Neons 402 and 551. The $FF marker is still selected on $08/00.
        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 320);
        var control = new X3ArmFiringControl();
        control.Begin(second, true);
        for (int i = 0; i < 40 && control.Active && control.Snapshot.Remaining != 255; i++)
            control.Step(false, false, false);
        Assert.Equal(255, control.Snapshot.Remaining);
        player.RestoreNativeArmFiring(control.Snapshot);
        player.RestoreNativeArmFallRemainder(true);
        Assert.Equal((byte)255, ReadX3ArmorTicks(player, image));
        player.Tick(Keys.NONE);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal((byte)255, ReadX3ArmorTicks(player, image));
        player.Tick(Keys.NONE);
        Assert.False(player.TryGetNativeArmorPose(out _));
        Assert.True(player.AirPresentation is { Image: 27, Ticks: 3 });
    }
}
