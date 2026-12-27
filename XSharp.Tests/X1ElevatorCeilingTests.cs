using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1ElevatorCorrectsTheCarriedHeadOncePerCellEvenDuringProtection()
    {
        var (player, lift) = PrepareKuwangerElevator();
        player.Origin = (1408, 4448);
        TickKuwangerElevator(lift);
        for (int i = 0; i < 60; i++)
            TickKuwangerElevator(lift);

        // Stage 7 block $12B, map $76 below map $73. The player keeps
        // the fractional Y from recoil along the entire two-cell push.
        engine.World.ForegroundLayout.AddMap((1472, 3184), CollisionData.LETHAL_SPIKE);
        engine.World.ForegroundLayout.AddMap((1472, 3168), CollisionData.SOLID);
        engine.Camera.SetOrigin((1408, 3219), false);
        lift.Origin = (1408, FixedSingle.FromSubpixels(3251 * 256 + 128));
        var x = FixedSingle.FromSubpixels(1480 * 256 + 230);
        player.Origin = (x, FixedSingle.FromSubpixels(3219 * 256 + 250));
        player.MakeInvincible(60);
        for (int i = 0; i < 17; i++)
        {
            TickKuwangerElevator(lift);
            Assert.Equal(FixedSingle.FromSubpixels((3249 - 2 * i) * 256 + 128), lift.Origin.Y);
            int expected = i < 8 ? 3218 : i < 16 ? 3202 : 3185;
            Assert.Equal(new Vector(x, FixedSingle.FromSubpixels(expected * 256 + 250)), player.Origin);
            Assert.Equal((FixedSingle)16, player.Health);
            Assert.False(player.Dying);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 16)]
    public void X1ElevatorCeilingReadsTheRecoilGuardBeforeTheCurrentController(int age, int health)
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.MegaManXStrict, Direction.UP, CollisionData.LETHAL_SPIKE);
        player.Origin = (200, 176);
        player.StartRecoil();
        for (int i = 0; i < age; i++)
            player.Tick(Keys.NONE);
        Assert.Equal(age, player.TakingDamageFrameCounter);
        Assert.False(player.Invincible);

        player.Origin = (136, 129);
        player.ResolveX1CarriedCeiling();
        Assert.Equal((FixedSingle)130, player.Origin.Y);
        Assert.Equal((FixedSingle)health, player.Health);
    }

    [Theory]
    [InlineData(120, 129, 16)]
    [InlineData(121, 130, 8)]
    [InlineData(136, 130, 8)]
    [InlineData(150, 130, 8)]
    [InlineData(151, 129, 16)]
    public void X1ElevatorHeadUsesTheCenterAndInclusiveSideSamples(int x, int y, int health)
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.MegaManXStrict, Direction.UP);
        // $86:A552 reaches X +/-7. A one-pixel overlap with $3E requests
        // eight HP even with no upward velocity of the player's own.
        player.Origin = (x, FixedSingle.FromSubpixels(129 * 256 + 37));
        player.Velocity = Vector.NULL_VECTOR;
        player.ResolveX1CarriedCeiling();
        Assert.Equal(FixedSingle.FromSubpixels(y * 256 + 37), player.Origin.Y);
        Assert.Equal((FixedSingle)health, player.Health);
        Assert.Equal(health < 16, player.TakingDamage);
    }
}
