using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 20, typeof(Rightod))]
    [InlineData(false, 21, typeof(Sabottein))]
    public void WeatherSeedWaitsForReleaseThenDropsAtTheReloadedSpeed(bool rainy, int frame, Type childType)
    {
        PrepareFamily(typeof(WeatherSeed), []);
        Floor();
        var seed = (WeatherSeed) Spawn(typeof(WeatherSeed));
        seed.Rainy = rainy;
        seed.Carried = true;
        var childCountsOnImpact = new List<int>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Command == 0x2C)
                childCountsOnImpact.Add(engine.Entities.OfType<ContentEnemy>().Count(e => e is Rightod or Sabottein));
        };

        for (int i = 0; i < 3; i++)
            TickWeatherSeed(seed);
        Assert.False(seed.UsesGenericController);
        Assert.Equal(new Vector(100, 100), seed.Origin);
        Assert.Equal(Vector.NULL_VECTOR, seed.Velocity);
        Assert.Equal("Original", seed.CurrentAnimationName);
        Assert.Equal(frame, seed.CurrentAnimation.CurrentFrame);

        seed.Carried = false;
        var step = new Vector(0, FixedSingle.FromSubpixels(1088));
        for (int i = 1; i <= 19; i++)
        {
            TickWeatherSeed(seed);
            Assert.Equal(new Vector(100, 100) + step * i, seed.Origin);
            Assert.Equal(step, seed.Velocity);
            Assert.Equal(frame, seed.CurrentAnimation.CurrentFrame);
            Assert.False(seed.MarkedToRemove);
        }

        Assert.Empty(childCountsOnImpact);
        TickWeatherSeed(seed);
        Assert.True(seed.MarkedToRemove);
        Assert.Equal(new Vector(100, 182), seed.Origin);
        Assert.Equal(0, Assert.Single(childCountsOnImpact));
        var child = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != seed);
        Assert.Equal(childType, child.GetType());
        Assert.Equal(seed.Origin, child.Origin);
    }

    [Fact]
    public void WeatherSeedCountsPendingHatchesTogetherAndStillSoundsOnTheFifthImpact()
    {
        PrepareFamily(typeof(WeatherSeed), []);
        Floor();
        int impacts = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Command == 0x2C)
                impacts++;
        };

        // Leave all hatchlings pending so adjacent seed updates compete for the same four slots.
        for (int i = 0; i < 5; i++)
        {
            var seed = (WeatherSeed) Spawn(typeof(WeatherSeed));
            seed.Origin = ((FixedSingle) 100.5, 180);
            seed.Rainy = i % 2 == 0;
            TickWeatherSeed(seed);
            Assert.True(seed.MarkedToRemove);
            Assert.Equal(new Vector((FixedSingle) 100.5, (FixedSingle) 182.25), seed.Origin);
            Assert.Equal(i + 1, impacts);
            Assert.Equal(System.Math.Min(i + 1, 4), engine.Entities.OfType<ContentEnemy>().Count(e => e is Rightod or Sabottein));
        }
        Assert.Collection(engine.Entities.OfType<Rightod>(), CheckPending, CheckPending);
        Assert.Collection(engine.Entities.OfType<Sabottein>(), CheckPending, CheckPending);

        static void CheckPending(ContentEnemy child)
        {
            Assert.True(child.Spawning);
            Assert.Equal(new Vector(100, 182), child.Origin);
        }
    }

    [Theory]
    [InlineData(110, CollisionData.SOLID, false)]
    [InlineData(111, CollisionData.SOLID, true)]
    [InlineData(111, CollisionData.SLOPE_0_8, false)]
    [InlineData(112, CollisionData.SLOPE_0_8, true)]
    public void WeatherSeedOnlyUsesTheCenterProbeForSlopes(int x, CollisionData material, bool impact)
    {
        PrepareFamily(typeof(WeatherSeed), []);
        Floor();
        engine.World.ForegroundLayout.AddMap((112, 128), material);
        var seed = (WeatherSeed) Spawn(typeof(WeatherSeed));
        seed.Origin = (x, 116);
        TickWeatherSeed(seed);
        Assert.Equal(impact, seed.MarkedToRemove);
        Assert.Equal(new Vector(x, impact ? (FixedSingle) 118.25 : (FixedSingle) 120.25), seed.Origin);
    }

    [Fact]
    public void WeatherSeedBrokenBeforeReleaseDoesNotHatch()
    {
        PrepareFamily(typeof(WeatherSeed), []);
        PrepareEnemyExplosion();
        Floor();
        var seed = (WeatherSeed) Spawn(typeof(WeatherSeed));
        seed.Carried = true;
        TickWeatherSeed(seed);
        var commands = new List<byte>();
        engine.NativeSoundRequested += request => commands.Add(request.Command);
        seed.SmallHealthDropOdd = seed.SmallAmmoDropOdd = 0;
        seed.NothingDropOdd = 100;
        seed.Break();
        Assert.True(seed.MarkedToRemove);
        Assert.DoesNotContain((byte) 0x2C, commands);
        Assert.DoesNotContain(engine.Entities, child => child is Rightod or Sabottein);
    }

    private static void TickWeatherSeed(WeatherSeed seed)
    {
        seed.PreThink();
        seed.DoFrame();
        seed.PostThink();
    }
}
