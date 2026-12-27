using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void BasicMovementsCroakerFinishesTheVolleyBeforeTakingTheNewWeatherDecision()
    {
        Prepare(typeof(CroakerHopper));
        var player = Target();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((620, 896), false);
        player.Origin = (515, 924);
        var weather = StartSpongeWeather();
        VisitSpongeWeather(weather, 20);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        body.Origin = (656, 884);

        // Captured slot $0D18. Start at its allocation dispatch (1848).
        TickCroaker(body, 2);
        Assert.Equal(CroakerHopperAction.Volley, body.Action);
        TickCroaker(body, 41);
        player.Origin = (577, 925);
        VisitSpongeWeather(weather, 1); // 1890, only the candidate changed.
        Assert.Equal((byte) 1, weather.AppliedWeather);
        TickCroaker(body);
        VisitSpongeWeather(weather, 1); // 1891, applied weather has now changed.
        Assert.Equal((byte) 0, weather.AppliedWeather);
        TickCroaker(body, 58); // 1949
        Assert.Equal(CroakerHopperAction.Volley, body.Action);
        Assert.Equal(new Vector(656, 884), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(25, body.Pose.Frame);
        TickCroaker(body, 34);
        Assert.Equal(CroakerHopperAction.Decide, body.Action);
        TickCroaker(body);
        Assert.Equal(CroakerHopperAction.Retreat, body.Action);
    }

    [Fact]
    public void ExplicitActiveConditionOverridesPublishedWeather()
    {
        Prepare(typeof(CroakerHopper));
        Target().Origin = (100, 100);
        var weather = StartSpongeWeather();
        VisitSpongeWeather(weather, 1);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        body.Condition = CroakerHopperCondition.Active;
        TickCroaker(body, 2);
        Assert.Equal(CroakerHopperAction.DoubleHop, body.Action);
    }
}
