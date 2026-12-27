using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe GroundedNeonPlayer(OriginalGame game, bool enabled)
    {
        var player = PrepareCommandNeonRelease(game);
        Execute(ConsoleForTest(), (game == OriginalGame.X2 ? "sv_x2_neon_jump" : "sv_x3_neon_jump_horizontal")
            + (enabled ? " 1" : " 0"));
        player.SetStandState();
        player.Origin = (128, 95 - (player.CollisionBox.Bottom - player.Origin.Y));
        player.Velocity = Vector.NULL_VECTOR;
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        return player;
    }

    private static void CheckGroundDashArmLaunch(Probe player, Keys tap, bool launch, bool command)
    {
        var origin = player.Origin;
        var vx = player.Velocity.X;
        var input = tap | Keys.JUMP;
        player.Tick(input);
        Assert.Equal(input, player.PhysicalKeys);
        Assert.Equal(command, player.CommandDashSnapshot.Started);
        Assert.True(player.WasPressingShot && !player.PressingShot && player.PressedJump);
        Assert.True(player.NativeArmFiringState is { Active: true, Second: false, Air: true, PendingSelector: > 0 });
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(launch ? -1363 : 0)), player.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);
        Assert.Equal(2, (int)player.NativeBusterChargeState.FirstStored);
        Assert.Equal(2, (int)player.NativeBusterChargeState.SecondStored);

        player.Tick(input);
        var step = new Vector(FixedSingle.FromSubpixels(tap.HasLeft() ? -376 : 376),
            FixedSingle.FromSubpixels(launch ? -1299 : 64));
        Assert.Equal(step, player.Velocity);
        Assert.Equal(origin + step, player.Origin);
        Assert.Equal(0, (int)player.NativeArmFiringState.PendingSelector);
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.RIGHT, true, false)]
    [InlineData(OriginalGame.X3, Keys.LEFT, true, false)]
    [InlineData(OriginalGame.X2, Keys.LEFT, false, true)]
    [InlineData(OriginalGame.X3, Keys.RIGHT, false, true)]
    [InlineData(OriginalGame.X2, Keys.RIGHT, false, false)]
    [InlineData(OriginalGame.X3, Keys.LEFT, false, false)]
    public void CommandNeonReleaseWinsOverTheSecondTapsGroundJump(
        OriginalGame game, Keys tap, bool supported, bool enabled)
    {
        var player = GroundedNeonPlayer(game, enabled);
        player.Tick(tap | Keys.SHOT);
        player.Tick(Keys.SHOT);
        Assert.Equal(new CommandDashControl.State(tap, 11), player.CommandDashSnapshot.Parser);
        if (!supported)
        {
            // As at the Gator platform edge, the outgoing walk action is
            // still $04 even though the last sweep has cleared support.
            player.Origin = (128, 320);
            player.ClearFloorContact();
            player.Walk(tap.HasLeft() ? Direction.LEFT : Direction.RIGHT);
        }
        Assert.Equal(supported, player.Landed);
        CheckGroundDashArmLaunch(player, tap, supported || enabled, command: true);
    }

    [Theory]
    [InlineData(OriginalGame.X2, PlayerState.PRE_DASH)]
    [InlineData(OriginalGame.X2, PlayerState.DASH)]
    [InlineData(OriginalGame.X2, PlayerState.POST_DASH)]
    [InlineData(OriginalGame.X3, PlayerState.PRE_DASH)]
    [InlineData(OriginalGame.X3, PlayerState.DASH)]
    [InlineData(OriginalGame.X3, PlayerState.POST_DASH)]
    public void GroundedNeonReleaseUsesTheArmJumpEvenWithUnsupportedNeonsDisabled(OriginalGame game, PlayerState pose)
    {
        var player = GroundedNeonPlayer(game, false);
        player.Dash(Direction.RIGHT, pose == PlayerState.PRE_DASH ? 1 : 6);
        player.SetFiringPose(pose, Direction.RIGHT, 0);
        player.Velocity = (FixedSingle.FromSubpixels(885), 0);
        player.PushKeys(Keys.RIGHT | Keys.SHOT);
        Assert.True(player.Landed);
        CheckGroundDashArmLaunch(player, Keys.RIGHT, launch: true, command: false);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void ButtonNeonReleaseUsesTheSameGroundJumpOrder(OriginalGame game)
    {
        var player = GroundedNeonPlayer(game, false);
        CheckGroundDashArmLaunch(player, Keys.RIGHT | Keys.DASH, launch: true, command: false);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void CommandNeonReleaseCannotReplaceAnOrdinaryDashJumpWhileChargeIsFrozen(OriginalGame game)
    {
        var player = GroundedNeonPlayer(game, true);
        player.Tick(Keys.RIGHT | Keys.SHOT);
        player.Tick(Keys.SHOT);
        var origin = player.Origin;
        player.shootingCharged = true;
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.True(player.CommandDashSnapshot.Started && player.NormalJumping);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(10, (int)player.NativeBusterChargeState.Phase);
        Assert.Equal(FixedSingle.FromSubpixels(885), player.AirSpeed);
        Assert.Equal(origin, player.Origin);
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.Equal(ArmorAirDashTests.Velocity(885, 1299), player.Velocity);
        Assert.Equal(origin + player.Velocity, player.Origin);
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.RIGHT, false)]
    [InlineData(OriginalGame.X2, Keys.RIGHT, true)]
    [InlineData(OriginalGame.X3, Keys.LEFT, false)]
    [InlineData(OriginalGame.X3, Keys.LEFT, true)]
    [InlineData(OriginalGame.X3, Keys.UP, false)]
    [InlineData(OriginalGame.X3, Keys.UP, true)]
    public void CommandNeonReleaseAtTheEndOfNeutralRecoveryUsesOnlyTheLiveDash(
        OriginalGame game, Keys tap, bool expired)
    {
        var player = PrepareCommandNeonRelease(game);
        player.Tick(tap | Keys.SHOT);
        player.Tick(Keys.SHOT);
        player.Tick(tap | Keys.SHOT);
        Assert.True(player.AirDashing);
        player.Tick(Keys.SHOT);
        Assert.True(player.RecoveringAirDash);
        for (int i = 0; i < (expired ? 8 : 7); i++)
            player.Tick(Keys.SHOT);
        Assert.Equal(!expired, player.RecoveringAirDash);
        var before = player.Origin;

        // With no steering, $56/$6A is still the incoming action on the
        // eighth recovery visit. On the ninth it has already become $08.
        player.Tick(Keys.JUMP);
        var arm = player.NativeArmFiringState;
        Assert.True(arm.Active && arm.Air && !arm.Second);
        Assert.Equal(!expired && tap == Keys.UP, arm.UpwardDash);
        Assert.Equal(!expired, arm.PendingSelector != 0);
        if (expired)
        {
            Assert.True(player.Velocity.Y > 0);
            return;
        }
        Assert.Equal(before, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);
        player.Tick(Keys.JUMP);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1299), player.Velocity);
        Assert.Equal(before + player.Velocity, player.Origin);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void CommandDashAtThePlatformEdgeStillPreparesAnUnchargedJump(OriginalGame game)
    {
        var player = GroundedNeonPlayer(game, true);
        player.RestoreNativeBusterCharge(default);
        player.PushKeys(Keys.NONE);
        player.Tick(Keys.RIGHT);
        player.Tick(Keys.NONE);
        player.Origin = (128, 320);
        player.ClearFloorContact();
        player.Walk(Direction.RIGHT);
        Assert.False(player.Landed);
        var before = player.Origin;
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.True(player.CommandDashSnapshot.Started && player.NormalJumping);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);
        Assert.Equal(before, player.Origin);
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.Equal(ArmorAirDashTests.Velocity(885, 1299), player.Velocity);
        Assert.Equal(before + player.Velocity, player.Origin);
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.RIGHT, 12)]
    [InlineData(OriginalGame.X2, Keys.RIGHT, 13)]
    [InlineData(OriginalGame.X3, Keys.LEFT, 12)]
    [InlineData(OriginalGame.X3, Keys.LEFT, 13)]
    [InlineData(OriginalGame.X3, Keys.UP, 12)]
    [InlineData(OriginalGame.X3, Keys.UP, 13)]
    public void CommandNeonReleaseUsesTheSameLastTapAsTheNativeParser(OriginalGame game, Keys tap, int gap)
    {
        var player = PrepareCommandNeonRelease(game);
        player.Tick(tap | Keys.SHOT);
        for (int age = 1; age < gap; age++)
            player.Tick(Keys.SHOT);

        // The twelfth update can still replace the dash with the release.
        // A later tap only arms a new command. Its shot is already airborne.
        var before = player.Origin;
        player.Tick(tap | Keys.JUMP);
        bool accepted = gap == 12;
        Assert.Equal(tap | Keys.JUMP, player.PhysicalKeys);
        Assert.Equal(accepted, player.CommandDashSnapshot.Started);
        Assert.Equal(new CommandDashControl.State(tap, (byte)(accepted ? 1 : 12)), player.CommandDashSnapshot.Parser);
        var arm = player.NativeArmFiringState;
        Assert.True(arm.Active && arm.Air && !arm.Second);
        Assert.Equal(accepted, arm.PendingSelector != 0);
        Assert.Equal(accepted && tap == Keys.UP, arm.UpwardDash);
        if (accepted)
        {
            Assert.Equal(before, player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        }
        else
            Assert.True(player.Velocity.Y > 0);
    }

    [Fact]
    public void CommandNeonReleaseOnRecoveryFloorContactKeepsTheUpwardActionAndRefreshesBoots()
    {
        var player = PrepareCommandNeonRelease(OriginalGame.X3);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3, Enhanced: true));
        Execute(ConsoleForTest(), "sv_x3_neon_jump_up 0");
        player.Tick(Keys.UP | Keys.SHOT);
        player.Tick(Keys.SHOT);
        player.SetAirSpeed(ArmorAirDashControl.Speed);
        player.Tick(Keys.UP | Keys.SHOT);
        Assert.True(player.AirDashing);
        Assert.True(player.ArmorAirDashState is { BudgetInitialized: true, ExtraReady: false });
        player.Tick(Keys.SHOT);
        player.Tick(Keys.SHOT);
        Assert.True(player.RecoveringAirDash && player.Velocity.Y > 0);
        player.Origin = (128, 95 - (player.CollisionBox.Bottom - player.Origin.Y));
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        var before = player.Origin;
        player.Tick(Keys.JUMP);
        Assert.True(player.NativeArmFiringState is { Active: true, Air: true, UpwardDash: true, PendingSelector: > 0 });
        Assert.True(player.ArmorAirDashState.ExtraReady);
        Assert.Equal(before, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);
    }
}
