using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X1SmallExplosionEffect SpawnViewportBurst(Vector origin, bool nativeSlots = true)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 22);
        engine.UseOriginalObjectSlots = nativeSlots;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Camera.SetOrigin(3332, 384, false);
        Assert.Equal(new Vector(3204, 256), engine.WorldCameraLeftTop);
        engine.SpawnX1ImpactExplosion(origin);
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        return Assert.Single(engine.Entities.OfType<X1SmallExplosionEffect>());
    }

    [Fact]
    public void X1SmallExplosionOutsideSecondBeeViewFreesItsSlotOnTheFollowingUpdate()
    {
        // Rev 1, second Bee Blader samples 656/657. $1928 has type $02/$05,
        // timer 1 and no OAM submission, then retires before advancing the timer.
        var burst = SpawnViewportBurst((3348, 526));
        Assert.False(burst.Visible);
        Assert.False(burst.MarkedToRemove);
        Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(burst.MarkedToRemove);
        Assert.Equal(0, burst.FrameCounter);
        Assert.Equal(0, engine.FindFreeX1SmallEffectSlot(31));
    }

    [Theory]
    [InlineData(-32, -16, true)]
    [InlineData(287.75, 239.75, true)]
    [InlineData(-32.25, 0, false)]
    [InlineData(0, -16.25, false)]
    [InlineData(288, 0, false)]
    [InlineData(0, 240, false)]
    public void X1SmallExplosionChecksIntegerOriginForSubmissionAndRetirement(double x, double y, bool inside)
    {
        var burst = SpawnViewportBurst(new Vector(3204 + x, 256 + y));
        Assert.Equal(inside, burst.Visible);
        Assert.False(burst.MarkedToRemove);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(!inside, burst.MarkedToRemove);
    }

    [Fact]
    public void X1SmallExplosionUsesTheScrolledViewBeforeRetiring()
    {
        var burst = SpawnViewportBurst((3348, 496));
        Assert.False(burst.Visible);
        engine.Camera.SetOrigin(3332, 385, false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(burst.Visible);
        Assert.False(burst.MarkedToRemove);
        engine.Camera.SetOrigin(3332, 384, false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(burst.MarkedToRemove);
    }

    [Theory]
    [InlineData(OriginalGame.X1, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, true)]
    public void X1SmallExplosionOutsideTheNativeX1PoolKeepsItsNormalLifetime(OriginalGame game, bool nativeSlots)
    {
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)game);
        Set("mmx", level.Object);
        var burst = SpawnViewportBurst((3348, 526), nativeSlots);
        Assert.True(burst.Visible);
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(burst.MarkedToRemove);
    }
}
