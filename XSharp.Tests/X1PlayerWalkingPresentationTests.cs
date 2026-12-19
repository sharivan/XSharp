using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 1, 0)]
    [InlineData(false, 2, 1)]
    [InlineData(false, 3, 1)]
    [InlineData(false, 4, 3)]
    [InlineData(true, 1, 0)]
    [InlineData(true, 2, 0)]
    [InlineData(true, 3, 1)]
    [InlineData(true, 6, 3)]
    public void X1WalkingPresentationUsesTheScriptEntryInsteadOfTheAtlasClock(
        bool shot, int ticks, int expectedIndex)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        for (int i = 0; i < ticks; ++i)
            player.Tick(Keys.RIGHT | (shot && i == 0 ? Keys.SHOT : Keys.NONE), animate: true);

        Assert.True(player.WalkingOnly);
        Assert.Equal(expectedIndex, player.X1WalkingPresentationIndex);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1WalkingPresentationFollowsBothCyclesAndRetainsTheCountdownWhenShooting(bool left)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (left ? 143 : 49, 303);
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        var direction = left ? Keys.LEFT : Keys.RIGHT;
        int[] offsets = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
        int[] walking = [2, 2, 3, 3, 3, 2, 2, 3, 3, 3];
        int[] firing = [3, 3, 3, 2, 3, 3, 3, 3, 2, 3];
        int pose = 0, remaining = walking[0];
        bool fired = false;
        for (int tick = 1; tick <= 56; tick++)
        {
            // $81:940C and $81:954F retain +$13 across script changes.
            player.Tick(direction | (tick == 3 ? Keys.SHOT : Keys.NONE), animate: true);
            fired |= player.Shooting;
            if (--remaining == 0)
            {
                pose = (pose + 1) % offsets.Length;
                remaining = (player.Shooting ? firing : walking)[pose];
            }
            Assert.Equal(offsets[pose], player.X1WalkingPresentationIndex);
            Assert.Equal((byte)remaining, player.X1WalkingPresentationTicks);
        }
        Assert.True(fired);
        Assert.False(player.Shooting);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    public void X1WalkingPresentationPausesTheShotTimerOnlyOnTheLastStrictPreparationTick(
        bool strictBuster, bool resume, bool shootingAtEnd)
    {
        // Cars before Vile f222..239. Inject the observer through the fixture's
        // registered factory while keeping the selected buster's charge code.
        var requests = ObserveWeaponRequestsWithoutAllocatingEntities();
        var profile = strictBuster ? BusterProfile.X1Strict : BusterProfile.X1;
        engine.PlayerBuster = profile with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.SHOT, true);
        player.Tick(Keys.NONE, true);
        player.Tick(Keys.NONE, true);
        player.WalkingResumeUpdates = resume ? 10 : 0;
        for (int tick = 4; tick <= 17; ++tick)
        {
            player.Tick(Keys.RIGHT, true);
            if (tick == 4)
                Assert.Equal(!resume, player.PreWalking);
            if (tick <= 16)
                Assert.True(player.Shooting);
        }
        Assert.True(player.WalkingOnly);
        Assert.Equal(shootingAtEnd, player.Shooting);
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Single(requests);
    }

    [Fact]
    public void X1WalkingPresentationKeepsTheFiringDurationWhenTheFirstStepExpiresTheShot()
    {
        // Falling floor area f493→494. The firing row initializes +$13
        // before +$50 underflows and selects the regular walking image.
        ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.SHOT, true);
        for (int tick = 2; tick <= 16; ++tick)
            player.Tick(Keys.NONE, true);
        Assert.True(player.Shooting);
        player.Walk(Direction.RIGHT);
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Equal(0, player.X1WalkingPresentationIndex);
        Assert.Equal((byte)2, player.X1WalkingPresentationTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.Equal((byte)1, player.X1WalkingPresentationTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.Equal(1, player.X1WalkingPresentationIndex);
    }

    [Fact]
    public void X1WalkingPresentationLeavesOtherControllersAndUninitializedStepsAlone()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        Assert.Null(player.X1WalkingPresentationIndex);
        player.Walk(Direction.RIGHT);
        Assert.Null(player.X1WalkingPresentationIndex);
        player.Tick(Keys.RIGHT, animate: true);
        Assert.Equal(0, player.X1WalkingPresentationIndex);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        Assert.Null(player.X1WalkingPresentationIndex);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.RIGHT | Keys.JUMP, animate: true);
        Assert.True(player.Jumping);
        Assert.Null(player.X1WalkingPresentationIndex);
    }
}
