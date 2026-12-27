using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WeatherSelectionController StartSpongeWeather()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(WeatherSelectionController).AssemblyQualifiedName!] =
            new(typeof(WeatherSelectionController)) { Called = true };
        var weather = engine.Entities.Create<WeatherSelectionController>().Target;
        weather.Spawn();
        weather.NotifySpawn();
        weather.PostSpawn();
        return weather;
    }

    private static void VisitSpongeWeather(WeatherSelectionController weather, int count)
    {
        for (int i = 0; i < count; i++)
        {
            weather.PreThink();
            weather.DoFrame();
            weather.PostThink();
        }
    }

    [Fact]
    public void CroakerHopperWeatherFirstBandChoosesVolleyInsteadOfProximity()
    {
        Prepare(typeof(CroakerHopper));
        Target().Origin = (100, 100);
        var weather = StartSpongeWeather();
        VisitSpongeWeather(weather, 1);
        Assert.Equal(0, weather.Candidate);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        TickCroaker(body, 2);
        Assert.Equal(CroakerHopperAction.Volley, body.Action);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public void CroakerHopperWeatherTransitionUsesPublishedValueAtDecision(int visits, bool retreat)
    {
        Prepare(typeof(CroakerHopper));
        var player = Target();
        player.Origin = (576, 100);
        var weather = StartSpongeWeather();
        VisitSpongeWeather(weather, 20);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        body.Origin = (590, 100);
        TickCroaker(body);
        player.Origin = (577, 100);
        VisitSpongeWeather(weather, visits);
        Assert.Equal(2, weather.Candidate);
        TickCroaker(body);
        Assert.Equal(retreat ? CroakerHopperAction.Retreat : CroakerHopperAction.Volley, body.Action);
    }
}
