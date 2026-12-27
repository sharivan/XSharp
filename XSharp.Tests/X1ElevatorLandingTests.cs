using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1ElevatorPreservesConfirmedSupportThroughLandingIdleAndPreWalk()
    {
        var (player, lift) = PrepareKuwangerElevator();
        player.Origin = (1408, 4448);
        TickKuwangerElevator(lift);
        for (int i = 0; i < 60; i++)
            TickKuwangerElevator(lift);

        // Start with the support acquired after the fall at Y=4415+58/256.
        // Both the landing and idle controller see +$5E:04 on every visit.
        lift.Origin = (1408, FixedSingle.FromSubpixels(1138560));
        player.Origin = new Vector(FixedSingle.FromSubpixels(381106), FixedSingle.FromSubpixels(1130298));
        player.Fall();
        player.ClearFloorContact();
        player.Velocity = (0, FixedSingle.FromSubpixels(896));
        void Tick(Keys keys)
        {
            player.Tick(keys, true);
            TickKuwangerElevator(lift);
            Assert.True(player.Landed);
        }

        for (int i = 0; i < 14; i++)
        {
            Tick(Keys.NONE);
            Assert.Equal(i < 3 ? PlayerState.LAND : PlayerState.STAND, player.State);
        }
        for (int i = 0; i < 4; i++)
        {
            Tick(Keys.RIGHT);
            Assert.True(player.PreWalking);
            Assert.Equal(FixedSingle.FromSubpixels(381106 + i * 256), player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(1126458 - i * 256), player.Origin.Y);
            Assert.Equal((FixedSingle)(i == 0 ? 0 : 1), player.ControllerVelocity.X);
        }

        Tick(Keys.NONE);
        Assert.True(player.Standing);
        Assert.Equal(0, player.WalkingResumeUpdates);
        Assert.Equal(FixedSingle.FromSubpixels(381874), player.Origin.X);
    }
}
