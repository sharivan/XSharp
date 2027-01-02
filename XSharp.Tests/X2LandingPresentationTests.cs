using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, 376)]
    [InlineData(true, false, 885)]
    [InlineData(false, true, 885)]
    public void X2GroundDashUsesTheActionBeforeFloorDispatch(bool wait, bool allowHeld, int speed)
    {
        var profile = PlayerPhysicsProfile.MegaManX2 with { AllowHeldDashGroundJumps = allowHeld };
        var player = StandingPlayer(profile, Keys.NONE);
        player.Fall();
        player.Velocity = (0, profile.MaximumFallSpeed);
        if (wait) player.Tick(Keys.NONE);
        var origin = player.Origin;
        const Keys input = Keys.RIGHT | Keys.JUMP | Keys.DASH;
        player.Tick(input);
        Assert.True(player.NormalJumping);
        Assert.Equal(origin.X, player.Origin.X);
        player.Tick(input);
        Assert.Equal(XSharp.Math.Fixed.FixedSingle.FromSubpixels(speed), player.Velocity.X);
        Assert.Equal(origin.X + player.Velocity.X, player.Origin.X);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2LandingHoldsTheLastImageUntilTheIdleControllerStarts(bool animate)
    {
        // X2 +$4E counts 3, 2, 1, 0. The fourth update has selected idle
        // but still carries the last landing image and its full countdown.
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        var origin = player.Origin;
        var velocity = player.Velocity;
        Assert.True(player.X2LandingPresentation is { Image: 28, Ticks: 2, Index: 0 });
        player.Tick(Keys.NONE, animate);
        Assert.True(player.X2LandingPresentation is { Image: 28, Ticks: 1, Index: 0 });
        player.Tick(Keys.NONE, animate);
        Assert.True(player.X2LandingPresentation is { Image: 29, Ticks: 3, Index: 2 });
        Assert.True(player.Landing);
        player.Tick(Keys.NONE, animate);
        Assert.True(player.Standing);
        Assert.True(player.X2LandingPresentation is { Image: 29, Ticks: 3, Index: 2 });
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);

        player.Tick(Keys.NONE, true);
        Assert.Null(player.X2LandingPresentation);
        Assert.True(player.Standing);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, true);
        Assert.Equal(2, player.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X2LandingFiringPoseSurvivesItsFinalRequest()
    {
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.SHOT);
        Assert.True(player.X2LandingPresentation is { Image: 37, Ticks: 1, Sequence: "ShootLanding" });
        player.Tick(Keys.NONE);
        Assert.True(player.X2LandingPresentation is { Image: 38, Ticks: 3 });
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        Assert.True(player.X2LandingPresentation is { Image: 38, Ticks: 3 });
        Assert.Single(shots);
        player.Tick(Keys.NONE);
        Assert.Null(player.X2LandingPresentation);
    }

    [Theory]
    [InlineData("x2", 6)]
    [InlineData("x3", 4)]
    public void X2LandingProjectionLeavesDifferentDurationsAndGamesAlone(string profile, int duration)
    {
        var player = BeginLanding(PlayerPhysicsProfile.FromName(profile) with { LandingDuration = duration });
        for (int i = 1; i < duration; i++)
        {
            Assert.Null(player.X2LandingPresentation);
            player.Tick(Keys.NONE, true);
        }
        Assert.True(player.Standing);
        Assert.Null(player.X2LandingPresentation);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }
}
