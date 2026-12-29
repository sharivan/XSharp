using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherAdmissionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WeatherReceiversAreDistinctFromTheAutomaticOwner(bool aclanda)
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X2EnemiesModule { EnableAclanda = aclanda });
        var placement = Assert.Single(registry.RegisteredObjects, e => e.EventId == 0x20);
        Assert.Equal(OriginalGame.X2, placement.Game);
        Assert.Equal((ushort)0, placement.Subtype);
    }

    [Fact]
    public void X2WeatherHighRegionCompletesTheBridgeBeforeStartingTheStorm()
    {
        var phase = new X2WeatherTransition();
        for (int t = 0; t <= 106; t++)
        {
            phase.Advance(9, 8, (byte)t);
            Assert.Equal((byte)(t < 106 ? 1 : 3), phase.AppliedWeather);
            Assert.Equal((byte)(t < 21 ? 0 : t < 106 ? 4 : 8), phase.Action);
        }
        Assert.Equal((byte)2, phase.Phase);
        Assert.Null(phase.TimingControls);
    }
}
