using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X1 Intro, second Bee Blader. Slots +$0F/+13 at 103..105 hold
    // flag zero for 3, 2 and 1 updates. At 106 the new shot takes pair
    // 2 before the jump switches to flag 1. Translate by (2896, 80).
    [Fact]
    public void StrictX1WalkingJumpFiresAtTheLastLowMuzzleBeforeAscent()
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (FixedSingle.FromSubpixels(17832), FixedSingle.FromSubpixels(77736));
        player.Walk(Direction.RIGHT);
        for (int tick = 0; tick < 3; tick++)
            player.Tick(Keys.RIGHT | Keys.JUMP, animate: true);
        player.Tick(Keys.RIGHT | Keys.JUMP | Keys.SHOT, animate: true);

        Assert.True(player.NormalJumping || player.GoingUp);
        Assert.Equal(FixedSingle.FromSubpixels(19336), player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(72924), player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(-1107), player.Velocity.Y);
        byte pose = Assert.Single(poses);
        Assert.Equal(2, pose);
        Assert.Equal(new Vector(100, 278), X1ArmBusterControl.GunOrigin(player.X1GunAnchor, pose, true));
    }

    // $AF:A3BE and $AF:A46F share the same flags. The first update
    // selects and ticks the base animation, leaving three low poses.
    [Theory]
    [InlineData(true, 1, 2)]
    [InlineData(true, 3, 2)]
    [InlineData(true, 4, 4)]
    [InlineData(true, 7, 4)]
    [InlineData(true, 8, 6)]
    [InlineData(false, 1, 2)]
    [InlineData(false, 4, 2)]
    [InlineData(false, 5, 4)]
    [InlineData(false, 8, 4)]
    [InlineData(false, 9, 6)]
    public void StrictX1JumpGunUsesTheLaunchClockAfterWalkingOrPreparation(
        bool walking, int elapsed, byte expected)
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        if (walking)
            player.Walk(Direction.RIGHT);
        var input = Keys.JUMP | (walking ? Keys.RIGHT : Keys.NONE);
        for (int tick = 0; tick < elapsed; tick++)
            player.Tick(input, animate: true);
        player.Tick(input | Keys.SHOT, animate: true);
        Assert.True(player.NormalJumping || player.GoingUp);
        Assert.Equal(expected, Assert.Single(poses));
    }

    [Fact]
    public void StrictX1JumpReleaseSamplesTheRisingGunBeforeFall()
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        for (int tick = 0; tick < 13; tick++)
            player.Tick(Keys.JUMP, animate: true);
        // Cars before Vile, input 151. +$3C on the new shot is still
        // pair 6 while the player has entered $08 and reset +$0F.
        player.Tick(Keys.SHOT, animate: true);
        Assert.True(player.Falling);
        Assert.Equal(6, Assert.Single(poses));
    }
}
