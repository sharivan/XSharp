using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe X2ActiveGroundDash(bool left, Keys held = Keys.DASH, int age = 13)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        var profile = PlayerPhysicsProfile.MegaManX2 with { AllowHeldDashGroundJumps = false };
        var player = StandingPlayer(profile, held);
        player.Dash(left ? Direction.LEFT : Direction.RIGHT, age);
        player.ConfirmFloorContact();
        player.Velocity = (left ? -profile.DashSpeed : profile.DashSpeed, 0);
        return player;
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void X2GroundDashReversalKeepsThePlayerAndCameraStillUntilWalking(bool left, bool keepButton)
    {
        // Gator Capsule 2270..2274, translated by (1088, 608) whole pixels.
        // The previous dash step left one tick on the sustained cell.
        var player = X2ActiveGroundDash(left);
        var start = new Vector(FixedSingle.FromPixelsAndSubPixels(143, 0xB0),
            FixedSingle.FromPixelsAndSubPixels(303, 0x65));
        player.Origin = start;
        var incoming = player.Velocity;
        var facing = player.Direction;
        var opposite = left ? Keys.RIGHT : Keys.LEFT;
        var turn = opposite | (keepButton ? Keys.DASH : Keys.NONE);
        var camera = engine.Camera;
        engine.NoCameraConstraints = camera.NoConstraints = false;
        engine.CameraConstraintsBox = (0, 0, 768, 768);
        engine.CameraFocusScreenBounds = (128, 96, 0, 32);
        camera.Size = (256, 224);
        camera.SetOrigin(143, 322, false);
        camera.FocusOn = player;
        var scroll = new Vector(15, 194);
        var pose = player.HorizontalDashPresentation;
        Assert.True(pose is { Image: 56, Ticks: 1 });

        // $08:9CE7 checks the button's opposite bit before movement.
        player.Tick(turn);
        camera.PostThink();
        Assert.Equal(turn, player.Keys);
        Assert.Equal(keepButton, player.PressingDash);
        Assert.True(player.PostDashing);
        Assert.Equal(start, player.Origin);
        Assert.Equal(incoming, player.Velocity);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        Assert.Equal(facing, player.Direction);
        Assert.Equal(pose, player.HorizontalDashPresentation);
        Assert.Equal(scroll, camera.EventScroll);
        Assert.Equal(scroll, camera.PreviousScroll);

        // $08:9D8B resets +$5C. $9DCA requests $04/00 without a turn.
        player.Tick(opposite);
        camera.PostThink();
        Assert.True(player.WalkingOnly);
        Assert.Equal(start, player.Origin);
        Assert.Equal(incoming, player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        Assert.Equal(facing, player.Direction);
        Assert.True(player.HorizontalDashPresentation is { Image: 54, Ticks: 2 });
        Assert.Equal(scroll, camera.EventScroll);
        Assert.Equal(scroll, camera.PreviousScroll);

        // $08:9803 samples direction when walking actually executes.
        var walk = ArmorAirDashTests.Velocity(left ? 376 : -376, 0);
        for (int step = 1; step <= 2; step++)
        {
            player.Tick(opposite);
            camera.PostThink();
            start += walk;
            Assert.Equal(start, player.Origin);
            Assert.Equal(walk, player.Velocity);
            Assert.Equal(left ? Direction.RIGHT : Direction.LEFT, player.Direction);
            Assert.Null(player.HorizontalDashPresentation);
            Assert.Equal(scroll, camera.PreviousScroll);
            scroll = new Vector(start.X.Floor() - 128, 194);
            Assert.Equal(scroll, camera.EventScroll);
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2GroundDashReversalAllowsJumpBeforeContinuation(bool left, bool keepButton)
    {
        var player = X2ActiveGroundDash(left);
        var origin = player.Origin;
        var direction = player.Direction;
        var pose = player.HorizontalDashPresentation;
        var input = Keys.JUMP | (left ? Keys.RIGHT : Keys.LEFT) | (keepButton ? Keys.DASH : Keys.NONE);
        player.Tick(input);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(direction, player.Direction);
        Assert.Equal(pose, player.HorizontalDashPresentation);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);

        player.Tick(input);
        var step = ArmorAirDashTests.Velocity(left ? 885 : -885, 1299);
        Assert.Equal(origin + step, player.Origin);
        Assert.Equal(step, player.Velocity);
    }

    [Theory]
    [InlineData(Keys.DASH | Keys.LEFT, Keys.DASH | Keys.RIGHT, true)]
    [InlineData(Keys.DASH, Keys.DASH | Keys.RIGHT | Keys.LEFT, false)]
    [InlineData(Keys.DASH | Keys.RIGHT, Keys.DASH, true)]
    public void X2GroundDashReversalReadsCurrentDirectionOnly(Keys prior, Keys input, bool continues)
    {
        var player = X2ActiveGroundDash(false, prior);
        var position = player.Origin;
        var velocity = player.Velocity;
        player.Tick(input);
        Assert.Equal(continues, player.Dashing);
        Assert.Equal(!continues, player.PostDashing);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(continues ? position + velocity : position, player.Origin);
        Assert.Equal(velocity, player.Velocity);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void X2GroundDashStopResetsMagnitudeWhenRecoveryExecutes(bool wall, bool expires)
    {
        var age = expires ? PlayerPhysicsProfile.MegaManX2.DashDuration - 1 : 13;
        var player = X2ActiveGroundDash(false, age: age);
        if (wall)
            player.ResolvedWallContact = Direction.RIGHT;
        var velocity = player.Velocity;
        var stop = expires ? player.Origin + velocity : player.Origin;
        player.Tick(wall || expires ? Keys.DASH : Keys.NONE);
        Assert.True(player.PostDashing);
        Assert.Equal(stop, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);

        player.Tick(Keys.NONE);
        Assert.True(player.PostDashing);
        Assert.Equal(stop, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
    }

    [Fact]
    public void X2GroundCommandDashKeepsForwardPriorityEvenWithOppositeInput()
    {
        // $08:C2F9 checks forward alone for commands. The button cannot
        // take over a command after the player releases that direction.
        var player = CommandPlayer("x2", null);
        PutCommandPlayerOnFloor(player);
        foreach (var keys in new[] { Keys.RIGHT, Keys.NONE, Keys.RIGHT })
        {
            player.ConfirmFloorContact();
            player.Tick(keys);
        }
        Assert.True(player.CommandDashSnapshot.Active);
        var start = player.Origin;
        var velocity = player.Velocity;
        player.ConfirmFloorContact();
        player.Tick(Keys.LEFT | Keys.RIGHT);
        Assert.True(player.Dashing);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(start + velocity, player.Origin);
        player.ConfirmFloorContact();
        player.Tick(Keys.LEFT | Keys.DASH);
        Assert.True(player.PostDashing);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(start + velocity, player.Origin);
        Assert.Equal(velocity, player.Velocity);
    }
}
