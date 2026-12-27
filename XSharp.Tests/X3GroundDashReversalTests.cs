using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX3GroundDash(bool left, Keys held = Keys.DASH, int age = 18)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var profile = PlayerPhysicsProfile.MegaManX3 with { AllowHeldDashGroundJumps = false };
        var player = StandingPlayer(profile, held);
        player.Dash(left ? Direction.LEFT : Direction.RIGHT, age);
        player.ConfirmFloorContact();
        player.Velocity = (left ? -profile.DashSpeed : profile.DashSpeed, 0);
        return player;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void X3GroundDashReversalDefersFacingAndMotionUntilWalking(bool left, bool keepButton)
    {
        // X3 US Frost Shield 359..361 releases the dash button. The mirrored
        // turn at 528..530 holds it during both requests. Neither step moves.
        var opposite = left ? Keys.RIGHT : Keys.LEFT;
        // The pickup gate already sampled Left before the first free visit.
        // The held-button turn instead has a fresh steering edge.
        var player = PrepareX3GroundDash(left, keepButton ? Keys.DASH : opposite, left ? 14 : 18);
        var origin = player.Origin;
        var incoming = player.Velocity;
        var facing = player.Direction;
        var reverse = opposite | (keepButton ? Keys.DASH : Keys.NONE);
        var outgoing = player.HorizontalDashPresentation;
        Assert.Equal((byte)56, outgoing?.Image);
        Assert.Equal((byte)2, outgoing?.Ticks);

        // $04:8A99 -> $8A9E requests $20/00 with the original VX and +$5C.
        player.Tick(reverse);
        Assert.Equal(reverse, player.Keys);
        Assert.Equal(keepButton, player.PressingDash);
        Assert.True(player.PostDashing);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(incoming, player.Velocity);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        Assert.Equal(facing, player.Direction);
        Assert.Equal(outgoing, player.HorizontalDashPresentation);

        // $04:8B36 resets +$5C. $8B72 requests $04/00 before $8438 turns.
        player.Tick(reverse);
        Assert.True(player.WalkingOnly);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(incoming, player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        Assert.Equal(facing, player.Direction);
        Assert.Equal((byte)54, player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);

        player.Tick(opposite);
        var walk = new Vector(left ? player.Physics.WalkingSpeed : -player.Physics.WalkingSpeed, 0);
        Assert.True(player.WalkingOnly);
        Assert.Equal(left ? Direction.RIGHT : Direction.LEFT, player.Direction);
        Assert.Equal(origin + walk, player.Origin);
        Assert.Equal(walk, player.Velocity);
        Assert.Null(player.HorizontalDashPresentation);
        Assert.Equal(0, player.WalkingPresentationIndex);
        Assert.Equal((byte)1, player.WalkingPresentationTicks);

        player.Tick(opposite);
        Assert.Equal(origin + walk + walk, player.Origin);
        Assert.Equal(walk, player.Velocity);
        Assert.Equal(1, player.WalkingPresentationIndex);
        Assert.Equal((byte)2, player.WalkingPresentationTicks);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X3GroundDashReversalDoesNotCancelAnAcceptedJump(bool left, bool keepButton)
    {
        // $04:8A6F checks Jump before $8A99 tests the dash source.
        var player = PrepareX3GroundDash(left);
        var origin = player.Origin;
        var facing = player.Direction;
        var outgoing = player.HorizontalDashPresentation;
        Keys input = (left ? Keys.RIGHT : Keys.LEFT) | Keys.JUMP | (keepButton ? Keys.DASH : Keys.NONE);
        player.Tick(input);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(facing, player.Direction);
        Assert.Equal(outgoing, player.HorizontalDashPresentation);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);
        player.Tick(input);
        Assert.Equal(left ? Direction.RIGHT : Direction.LEFT, player.Direction);
        Assert.Equal(ArmorAirDashTests.Velocity(left ? 885 : -885, 1299), player.Velocity);
    }

    [Theory]
    [InlineData(Keys.DASH)]
    [InlineData(Keys.DASH | Keys.LEFT)]
    public void X3GroundDashReversalKeepsMovingWithForwardAndButtonHeld(Keys previous)
    {
        // Only current +$37 participates, even if the delayed input would turn.
        var player = PrepareX3GroundDash(false, previous);
        var origin = player.Origin;
        var velocity = player.Velocity;
        player.Tick(Keys.RIGHT | Keys.DASH);
        Assert.True(player.Dashing);
        Assert.Equal(origin + velocity, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal((byte)1, player.HorizontalDashPresentation?.Ticks);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void X3GroundDashStopResetsAirSpeedOnTheFirstRecoveryVisit(bool wall, bool expires)
    {
        // Neutral release, side contact and duration expiry all enter $20/00.
        // Only expiry has already integrated the final dash displacement.
        var player = PrepareX3GroundDash(false, age: expires ? PlayerPhysicsProfile.MegaManX3.DashDuration - 1 : 18);
        if (wall)
            player.ResolvedWallContact = Direction.RIGHT;
        var velocity = player.Velocity;
        var expected = expires ? player.Origin + velocity : player.Origin;
        player.Tick(wall || expires ? Keys.DASH : Keys.NONE);
        Assert.True(player.PostDashing);
        Assert.Equal(expected, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);

        player.Tick(Keys.NONE);
        Assert.True(player.PostDashing);
        Assert.Equal(expected, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
    }

    [Fact]
    public void X3GroundCommandDashTestsForwardInsteadOfTheButtonReversalRule()
    {
        // $04:B55A distinguishes command and button sources using +$7E.
        var player = CommandPlayer("x3", null);
        PutCommandPlayerOnFloor(player);
        player.Tick(Keys.RIGHT);
        player.ConfirmFloorContact();
        player.Tick(Keys.NONE);
        player.ConfirmFloorContact();
        player.Tick(Keys.RIGHT);
        Assert.True(player.Dashing);
        Assert.True(player.CommandDashSnapshot.Active);
        var origin = player.Origin;
        var velocity = player.Velocity;

        player.ConfirmFloorContact();
        player.Tick(Keys.LEFT | Keys.RIGHT);
        Assert.True(player.Dashing);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(origin + velocity, player.Origin);

        player.ConfirmFloorContact();
        player.Tick(Keys.DASH | Keys.LEFT);
        Assert.True(player.PostDashing);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(origin + velocity, player.Origin);
        Assert.Equal(velocity, player.Velocity);
    }
}
