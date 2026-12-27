using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareCommandNeonRelease(OriginalGame game)
    {
        var profile = game == OriginalGame.X2 ? "x2" : "x3";
        var player = PrepareEquippedX3Arms(profile);
        player.CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        engine.EquipArmor(ArmorParts.Arms, new(game));
        engine.EquipArmor(ArmorParts.Legs, new(game));
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 320);
        player.Direction = Direction.RIGHT;
        player.Velocity = (0, FixedSingle.FromSubpixels(192));
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        player.RestoreNativeBusterCharge(new(game == OriginalGame.X2 ? (byte)200 : (byte)201, 10, 1, 1, 4, 2, 2));
        player.PushKeys(Keys.SHOT);
        return player;
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.RIGHT, 0, true)]
    [InlineData(OriginalGame.X2, Keys.LEFT, 0, false)]
    [InlineData(OriginalGame.X2, Keys.LEFT, 1, true)]
    [InlineData(OriginalGame.X2, Keys.RIGHT, 17, true)]
    [InlineData(OriginalGame.X3, Keys.LEFT, 0, true)]
    [InlineData(OriginalGame.X3, Keys.RIGHT, 1, true)]
    [InlineData(OriginalGame.X3, Keys.LEFT, 17, false)]
    [InlineData(OriginalGame.X3, Keys.RIGHT, 17, true)]
    [InlineData(OriginalGame.X3, Keys.UP, 0, true)]
    [InlineData(OriginalGame.X3, Keys.UP, 32, true)]
    [InlineData(OriginalGame.X3, Keys.UP, 33, false)]
    public void CommandNeonReleaseUsesVelocityBeforeDashEntryOrRecovery(OriginalGame game, Keys tap, int age, bool enabled)
    {
        var player = PrepareCommandNeonRelease(game);
        var option = game == OriginalGame.X2 ? "sv_x2_neon_jump" :
            tap == Keys.UP ? "sv_x3_neon_jump_up" : "sv_x3_neon_jump_horizontal";
        Execute(ConsoleForTest(), option + (enabled ? " 1" : " 0"));
        player.Tick(tap | Keys.SHOT);
        player.Tick(Keys.SHOT);
        for (int i = 0; i < age; i++)
            player.Tick(tap | Keys.SHOT);
        if (age > 0)
            Assert.Equal(age == (tap == Keys.UP ? 33 : 17) ? ArmorAirDashPhase.Recovery : ArmorAirDashPhase.Dash,
                player.ArmorAirDashState.Phase);

        // The charge action replaces the incoming movement state. Neither the
        // first dash's +/-0375 nor the recovery's zero should overwrite VX.
        Vector before = player.Origin;
        var vx = player.Velocity.X;
        player.Tick(tap | Keys.JUMP);
        Assert.Equal(tap | Keys.JUMP, player.Keys);
        Assert.True(player.PressedJump);
        Assert.True(player.NativeArmFiringState is { Active: true, Air: true, Second: false, PendingSelector: > 0 });
        Assert.Equal(tap == Keys.UP, player.NativeArmFiringState.UpwardDash);
        Assert.False(player.AirDashing || player.RecoveringAirDash);
        Assert.Equal(before, player.Origin);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(enabled ? -1363 : 0)), player.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);

        player.Tick(tap | Keys.JUMP);
        int horizontal = tap == Keys.UP ? 0 : tap == Keys.RIGHT ? 376 : -376;
        var motion = new Vector(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(enabled ? -1299 : 64));
        Assert.Equal(motion, player.Velocity);
        Assert.Equal(before + motion, player.Origin);
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.LEFT)]
    [InlineData(OriginalGame.X3, Keys.LEFT)]
    [InlineData(OriginalGame.X3, Keys.UP)]
    public void CommandNeonReleaseNearAWallReservesTheKickAndStillAcceptsTheAirDash(OriginalGame game, Keys tap)
    {
        var player = PrepareCommandNeonRelease(game);
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((240, y), CollisionData.SOLID);
        player.Origin = (230, 250);
        player.Direction = Direction.LEFT;
        player.Tick(tap | Keys.SHOT);
        player.Tick(Keys.SHOT);
        Assert.True(player.Falling && player.CanWallJump);
        Assert.False(player.BlockedLeft);
        Assert.Equal(Direction.RIGHT, player.GetWallJumpDir());

        player.Tick(tap | Keys.SHOT);
        Assert.Equal(10, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.True(player.CommandDashSnapshot.Started);
        Assert.True(player.AirDashing);
        Assert.Equal(tap == Keys.UP, player.ArmorAirDashState.Upward);
        Assert.Equal(tap | Keys.SHOT, player.Keys);
        var origin = player.Origin;
        player.Tick(tap | Keys.JUMP);
        Assert.True(player.NativeArmFiringState is { Active: true, Second: false, Air: true, PendingSelector: > 0 });
        Assert.Equal(origin, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.LEFT)]
    [InlineData(OriginalGame.X3, Keys.LEFT)]
    [InlineData(OriginalGame.X3, Keys.UP)]
    public void CommandNeonReleaseRequiresJumpOnTheReleaseUpdate(OriginalGame game, Keys tap)
    {
        var player = PrepareCommandNeonRelease(game);
        player.Tick(tap | Keys.SHOT);
        player.Tick(Keys.SHOT);
        player.Tick(tap | Keys.SHOT | Keys.JUMP);
        Assert.True(player.AirDashing);
        player.Tick(tap | Keys.JUMP);
        Assert.False(player.PressedJump);
        Assert.True(player.NativeArmFiringState is { Active: true, Air: true });
        Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
        player.Tick(tap);
        player.Tick(tap | Keys.JUMP);
        Assert.True(player.PressedJump);
        Assert.True(player.Velocity.Y > 0);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void RejectedCommandDashNearAWallStillCountsDownTheSecondTap(OriginalGame game)
    {
        var player = PrepareCommandNeonRelease(game);
        engine.EquipArmor(ArmorParts.Legs, null);
        player.RestoreNativeBusterCharge(default);
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((240, y), CollisionData.SOLID);
        player.Origin = (230, 250);
        player.Direction = Direction.LEFT;
        player.Tick(Keys.LEFT);
        player.Tick(Keys.NONE);
        Assert.True(player.Falling && player.CanWallJump);
        Assert.Equal(11, (int)player.CommandDashSnapshot.Parser.Remaining);
        player.Tick(Keys.LEFT);
        Assert.False(player.AirDashing);
        Assert.False(player.CommandDashSnapshot.Started);
        Assert.Equal(10, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.Equal(10, (int)player.CommandDashSnapshot.Parser.Remaining);
    }
}
