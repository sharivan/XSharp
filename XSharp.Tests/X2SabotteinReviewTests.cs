using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Sabottein PlantSabottein(SabotteinWeather weather, int y = 100)
    {
        Prepare(typeof(Sabottein));
        var plant = engine.Entities.Create<Sabottein>(new
        {
            Origin = new Vector(100, y),
            Weather = weather
        }).Target;
        plant.Spawn();
        plant.CreateResources();
        plant.NotifySpawn();
        plant.PostSpawn();
        plant.KillOnOffscreen = false;
        return plant;
    }

    private static void UpdateSabottein(Sabottein plant, int count)
    {
        var root = plant.Origin;
        for (int i = 0; i < count; i++)
        {
            plant.PreThink();
            plant.DoFrame();
            plant.PostThink();
            Assert.Equal(root, plant.Origin);
            Assert.Equal(Vector.NULL_VECTOR, plant.Velocity);
        }
    }

    [Fact]
    public void X2SabotteinReviewUsesAssemblyMarkersForBothGrowthStagesAndTheTallLoop()
    {
        var plant = PlantSabottein(SabotteinWeather.FullGrowth);
        Assert.False(plant.UsesGenericController);
        Assert.Equal(21, plant.Health.Floor());
        Assert.True(plant.ReflectCrystalHunter);
        Assert.Equal(2, plant.ContactDamage.Floor());
        Assert.Equal("Original", plant.CurrentAnimationName);
        Assert.Equal(31, plant.CurrentAnimation.CurrentFrame);
        Assert.Equal(12, plant.Hitbox.Width.Floor());
        Assert.Equal(12, plant.Hitbox.Height.Floor());
        UpdateSabottein(plant, 7);
        Assert.Equal(31, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 1);
        Assert.Equal(32, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 35);
        Assert.Equal(SabotteinPhase.Emerging, plant.Phase);
        Assert.Equal(37, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Growing, plant.Phase);
        Assert.Equal(43, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 17);
        Assert.Equal(45, plant.CurrentAnimation.CurrentFrame);
        Assert.Equal(12, plant.Hitbox.Height.Floor());
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Tall, plant.Phase);
        Assert.Equal(49, plant.CurrentAnimation.CurrentFrame);
        Assert.Equal(14, plant.Hitbox.Width.Floor());
        Assert.Equal(32, plant.Hitbox.Height.Floor());
        UpdateSabottein(plant, 24);
        Assert.Equal(46, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 36);
        Assert.Equal(46, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 1);
        Assert.Equal(50, plant.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X2SabotteinReviewDormancyDisablesHitsAndEmergenceDoesNotEnableThemEarly()
    {
        var plant = PlantSabottein(SabotteinWeather.Dormancy);
        UpdateSabottein(plant, 48);
        Assert.Equal(SabotteinPhase.Dormant, plant.Phase);
        Assert.False(plant.Visible);
        Assert.True(plant.IgnoreShots);
        Assert.Equal(0, plant.ContactDamage.Floor());
        plant.Weather = SabotteinWeather.LimitedGrowth;
        UpdateSabottein(plant, 1);
        Assert.True(plant.Visible);
        Assert.Equal(31, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 43);
        Assert.True(plant.IgnoreShots);
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Short, plant.Phase);
        Assert.Equal(39, plant.CurrentAnimation.CurrentFrame);
        Assert.True(plant.AcceptShots);
        Assert.Equal(2, plant.ContactDamage.Floor());
        UpdateSabottein(plant, 13);
        plant.Weather = SabotteinWeather.Dormancy;
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Burrowing, plant.Phase);
        Assert.True(plant.IgnoreShots);
        Assert.Equal(38, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 72);
        Assert.Equal(32, plant.CurrentAnimation.CurrentFrame);
        UpdateSabottein(plant, 1);
        Assert.False(plant.Visible);
        Assert.False(plant.MarkedToRemove);
    }

    [Fact]
    public void X2SabotteinReviewTallRetractionRetainsEachHitboxUntilItsOwnMarker()
    {
        var plant = PlantSabottein(SabotteinWeather.FullGrowth);
        UpdateSabottein(plant, 85);
        plant.Weather = SabotteinWeather.Dormancy;
        Assert.Equal(SabotteinPhase.Tall, plant.Phase);
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Retracting, plant.Phase);
        UpdateSabottein(plant, 43);
        Assert.Equal(32, plant.Hitbox.Height.Floor());
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Burrowing, plant.Phase);
        Assert.Equal(12, plant.Hitbox.Height.Floor());
        UpdateSabottein(plant, 72);
        Assert.True(plant.AcceptShots);
        plant.Weather = SabotteinWeather.FullGrowth;
        UpdateSabottein(plant, 1);
        Assert.Equal(SabotteinPhase.Emerging, plant.Phase);
        Assert.True(plant.IgnoreShots);
    }

    [Fact]
    public void X2SabotteinReviewWeatherChangeDuringGrowthUsesShortCollisionOnTheReturn()
    {
        var plant = PlantSabottein(SabotteinWeather.LimitedGrowth);
        UpdateSabottein(plant, 58);
        Assert.Equal(42, plant.CurrentAnimation.CurrentFrame);
        plant.Weather = SabotteinWeather.FullGrowth;
        UpdateSabottein(plant, 1); // $0F's marker remains set for its second update.
        Assert.Equal(SabotteinPhase.Growing, plant.Phase);
        plant.Weather = SabotteinWeather.LimitedGrowth;
        UpdateSabottein(plant, 18);
        Assert.Equal(SabotteinPhase.Retracting, plant.Phase);
        Assert.Equal(12, plant.Hitbox.Height.Floor());
        UpdateSabottein(plant, 44);
        Assert.Equal(SabotteinPhase.Emerging, plant.Phase);
        Assert.True(plant.IgnoreShots);
        UpdateSabottein(plant, 44);
        Assert.Equal(SabotteinPhase.Short, plant.Phase);
    }

    [Fact]
    public void X2SabotteinReviewSnapsItsRootToTheFlatFloorOnce()
    {
        Floor();
        var plant = PlantSabottein(SabotteinWeather.FullGrowth, 185);
        Assert.Equal(new Vector(100, 173), plant.Origin);
        UpdateSabottein(plant, 64);
    }

    [Theory]
    [InlineData(SabotteinWeather.NoPlanting, CollisionData.NONE)]
    [InlineData(SabotteinWeather.FullGrowth, CollisionData.LAVA)]
    [InlineData(SabotteinWeather.FullGrowth, CollisionData.LETHAL_SPIKE)]
    public void X2SabotteinReviewRejectedPlantsExplodeOnce(SabotteinWeather weather, CollisionData terrain)
    {
        PrepareEnemyExplosion();
        Floor();
        if (terrain != CollisionData.NONE)
            engine.World.ForegroundLayout.AddMap((96, terrain == CollisionData.LAVA ? 96 : 112), terrain);
        var plant = PlantSabottein(weather);
        Assert.True(plant.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
