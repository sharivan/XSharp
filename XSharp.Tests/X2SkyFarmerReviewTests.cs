using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (SkyFarmer Farmer, WeatherSeed Seed) SpawnSkyFarmer(int playerX, bool dropAhead = false,
        Direction playerFacing = Direction.LEFT)
    {
        PrepareFamily(typeof(SkyFarmer), []);
        Floor();
        var player = Target();
        player.Origin = (playerX, 100);
        player.Direction = playerFacing;
        var placement = SkyFarmer.Data.PlacementParameters!(dropAhead ? (ushort) 1 : (ushort) 0, (100, 100));
        SkyFarmer farmer = engine.Entities.Create<SkyFarmer>(placement);
        Assert.Equal(dropAhead, farmer.DropAhead);
        Assert.Equal((ushort) 0, farmer.Subtype);
        farmer.Rainy = true;
        farmer.Spawn();
        farmer.NotifySpawn();
        farmer.PostSpawn();
        farmer.KillOnOffscreen = false;
        farmer.CheckTouchingEntities = false; // Isolate trajectory from player knockback.
        CompleteSpawns();
        var seed = Assert.Single(engine.Entities.OfType<WeatherSeed>());
        Assert.True(seed.Carried);
        Assert.True(seed.Rainy);
        return (farmer, seed);
    }

    private static void StepSkyFarmer(SkyFarmer farmer, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            farmer.PreThink();
            farmer.DoFrame();
            farmer.PostThink();
        }
    }

    [Theory]
    [InlineData(8, false, Direction.LEFT, true)]
    [InlineData(-8, false, Direction.RIGHT, true)]
    [InlineData(9, false, Direction.LEFT, false)]
    [InlineData(-9, false, Direction.RIGHT, false)]
    [InlineData(72, true, Direction.LEFT, true)]
    [InlineData(73, true, Direction.LEFT, false)]
    [InlineData(72, true, Direction.RIGHT, false)]
    [InlineData(-72, true, Direction.RIGHT, true)]
    [InlineData(-73, true, Direction.RIGHT, false)]
    [InlineData(-72, true, Direction.LEFT, false)]
    [InlineData(0, true, Direction.RIGHT, true)]
    public void X2SkyFarmerChecksDropBeforeHorizontalMotion(int distance, bool dropAhead,
        Direction playerFacing, bool expected)
    {
        var (farmer, seed) = SpawnSkyFarmer(100 + distance, dropAhead, playerFacing);
        Assert.False(farmer.UsesGenericController);
        Assert.Equal(4, farmer.Health.Floor());
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(100, 100), farmer.Origin);
        var velocity = new Vector(distance < 0 ? -3 : 3, 0);
        Assert.Equal(velocity, farmer.Velocity);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(100, 100) + velocity, farmer.Origin);
        Assert.Equal(farmer.Origin + (0, expected ? 17 : 16), seed.Origin);
        Assert.True(seed.Carried);
    }

    [Fact]
    public void X2SkyFarmerReleasesOnceBeforeUpdatingTheSeedAnchorThenAimsAndEscapes()
    {
        var (farmer, seed) = SpawnSkyFarmer(108);
        StepSkyFarmer(farmer, 8); // Initial aim and seven selector-1 advances.
        Assert.Equal(new Vector(103, 117), seed.Origin);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(103, 121), seed.Origin);
        Assert.Equal(2, farmer.CurrentAnimation.CurrentFrame);
        StepSkyFarmer(farmer, 3);
        Assert.Equal(new Vector(103, 125), seed.Origin);
        StepSkyFarmer(farmer, 15);
        Assert.True(seed.Carried);
        Assert.Equal(4, farmer.CurrentAnimation.CurrentFrame);
        StepSkyFarmer(farmer);
        Assert.False(seed.Carried);
        Assert.Equal(5, farmer.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(103, 125), seed.Origin);
        StepSkyFarmer(farmer, 6); // End marker, still stationary.
        Assert.Equal(new Vector(103, 100), farmer.Origin);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(2, 0), farmer.Velocity);
        Assert.Equal(1, farmer.CurrentAnimation.CurrentFrame);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(105, 100), farmer.Origin);
        StepSkyFarmer(farmer, 30);
        Assert.Equal(new Vector(105, 100), farmer.Origin);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(722), FixedSingle.FromSubpixels(-722)), farmer.Velocity);
        Assert.Equal(new Vector(105, 100), farmer.Origin);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(105, 100) + farmer.Velocity, farmer.Origin);
        Assert.Equal(new Vector(103, 125), seed.Origin);
        Assert.Single(engine.Entities.OfType<WeatherSeed>());
    }

    [Fact]
    public void X2SkyFarmerTimerExpiresBeforeTheLastPatrolStepAndAcceleratesUpWithItsSeed()
    {
        var (farmer, seed) = SpawnSkyFarmer(1008);
        StepSkyFarmer(farmer, 300);
        var before = new Vector(997, 100);
        Assert.Equal(before, farmer.Origin);
        StepSkyFarmer(farmer);
        Assert.Equal(before, farmer.Origin);
        Assert.True(seed.Carried);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(3, FixedSingle.FromSubpixels(-408)), farmer.Velocity);
        Assert.Equal(before + farmer.Velocity, farmer.Origin);
        Assert.Equal(farmer.PixelOrigin + (0, 16), seed.Origin);
    }

    [Fact]
    public void X2SkyFarmerLosesDestroyedSeedWithoutReplacingItOrBeginningADrop()
    {
        var (farmer, seed) = SpawnSkyFarmer(108);
        seed.Kill();
        StepSkyFarmer(farmer, 4);
        Assert.Equal(new Vector(109, 100), farmer.Origin);
        Assert.Single(engine.Entities.OfType<WeatherSeed>());
    }

    [Fact]
    public void X2SkyFarmerBodyDestructionReleasesTheExistingSeed()
    {
        var (farmer, seed) = SpawnSkyFarmer(108);
        PrepareEnemyExplosion();
        // Use the same no-loot fixture as the shared destruction regression.
        // The seed is an existing child, independent of random item allocation.
        farmer.SmallHealthDropOdd = farmer.SmallAmmoDropOdd = 0;
        farmer.BigHealthDropOdd = farmer.BigAmmoDropOdd = farmer.LifeUpDropOdd = 0;
        farmer.NothingDropOdd = 100;
        farmer.Break();
        Assert.True(farmer.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.Effects.ExplosionEffect>());
        Assert.False(seed.Carried);
        Assert.False(seed.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<WeatherSeed>());
    }

    [Fact]
    public void X2SkyFarmerReversesAfterMotionOnTheFirstSolidProbe()
    {
        var (farmer, seed) = SpawnSkyFarmer(160);
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        StepSkyFarmer(farmer, 4);
        Assert.Equal(new Vector(109, 100), farmer.Origin);
        Assert.Equal(new Vector(3, 0), farmer.Velocity);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(112, 100), farmer.Origin);
        Assert.Equal(new Vector(-3, 0), farmer.Velocity);
        StepSkyFarmer(farmer);
        Assert.Equal(new Vector(109, 116), seed.Origin);
    }

    [Fact]
    public void X2SkyFarmerCullingRemovesOnlyTheStillAttachedSeed()
    {
        var (farmer, seed) = SpawnSkyFarmer(108);
        farmer.Kill();
        Assert.True(seed.MarkedToRemove);
    }
}
