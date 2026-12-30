using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X2TestWeather : Entity, IX2WeatherSource
    {
        public byte? AppliedWeather { get; set; }
        public bool LightningBlocked { get; set; }
        public void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter) => throw new NotSupportedException();
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(0, true, false)]
    [InlineData(1, true, false)]
    [InlineData(2, false, null)]
    [InlineData(3, false, true)]
    [InlineData(4, true, false)]
    [InlineData(null, true, true)]
    [InlineData(null, false, false)]
    public void X2SkyFarmerSamplesTheAppliedWeatherOnlyAtAllocation(int? applied, bool authored, bool? rain)
    {
        PrepareX2CameraPool(false);
        PrepareFamily(typeof(SkyFarmer), []);
        Floor();
        Target().Origin = (160, 100);
        var weather = SpawnTestController<X2TestWeather>();
        weather.AppliedWeather = (byte?)applied;
        var farmer = engine.Entities.Create<SkyFarmer>(new { Origin = new Vector(100, 100) }).Target;
        farmer.Rainy = authored;
        farmer.Spawn();
        farmer.NotifySpawn();
        farmer.PostSpawn();
        Assert.Equal(!rain.HasValue, farmer.MarkedToRemove);
        if (!rain.HasValue)
        {
            Assert.Empty(engine.Entities.OfType<WeatherSeed>());
            return;
        }
        var capsule = Assert.Single(engine.Entities.OfType<WeatherSeed>());
        Assert.Equal(rain.Value, capsule.Rainy);
        weather.AppliedWeather = 2;
        farmer.KillOnOffscreen = false;
        farmer.CheckTouchingEntities = false;
        CompleteSpawns();
        farmer.PreThink();
        farmer.DoFrame();
        farmer.PostThink();
        Assert.False(farmer.MarkedToRemove);
        Assert.True(capsule.Carried);
        Assert.Equal(rain.Value, capsule.Rainy);
    }

    [Fact]
    public void X2RightodRechecksTheLiveWeatherBeforeWakingAndCharging()
    {
        PrepareX2CameraPool(false);
        Prepare(typeof(Rightod));
        Floor();
        Target().Origin = (0xC80, 100);
        var weather = SpawnTestController<X2TestWeather>();
        weather.AppliedWeather = 2;
        var body = (Rightod)Spawn(typeof(Rightod));
        body.KillOnOffscreen = false;
        body.CheckTouchingEntities = false;
        body.Origin = (0xC00, 100);
        body.Weather = RightodWeather.Clear;
        void Step(int count)
        {
            while (count-- > 0)
            {
                body.PreThink();
                body.DoFrame();
                body.PostThink();
            }
        }

        Step(80);
        Assert.Equal(60, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0xC00, 100), body.Origin);
        weather.AppliedWeather = 1;
        Step(55);
        Assert.Equal(58, body.CurrentAnimation.CurrentFrame);
        Step(1);
        Assert.Equal(55, body.CurrentAnimation.CurrentFrame);
        weather.AppliedWeather = 3;
        Step(35);
        Assert.Equal(74, body.CurrentAnimation.CurrentFrame);
        Step(1);
        Assert.Equal(22, body.CurrentAnimation.CurrentFrame);
        Assert.True(body.Origin.X > 0xC00);
        // An unavailable controller keeps the authored clear-weather fallback.
        weather.AppliedWeather = null;
        Step(36);
        Assert.Equal(55, body.CurrentAnimation.CurrentFrame);
    }
}
