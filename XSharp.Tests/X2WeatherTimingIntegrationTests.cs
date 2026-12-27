using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2WeatherControllerSuppliesTheQueueBeforeTheSmallPoolVisit()
    {
        var (weather, _) = PrepareWeatherSlots();
        byte counter = 244;
        var initial = X2WeatherHandlerTests.State(new(default, 0, 4, 0, 0, 0, 0), counter);
        initial[0x1F53] = 1;
        engine.RestoreX2WeatherSlots(initial);
        weather.RestoreWeather(initial, counter);
        Assert.Equal(0x1878, weather.CameraEventSlotAddress);
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(initial));

        // Run the live selector for 64 wet visits and the first 51 dry visits.
        // StepScenery does not advance the shared frame counter.
        for (int i = 0; i < 64 + 51; i++)
        {
            weather.AlignLogicClock(unchecked(++counter));
            engine.Player.Origin = (i < 64 ? 577 : 575, 943);
            StepScenery(weather);
        }
        var memory = X2SpriteSmallPoolTests.DelayedState();
        ushort seed = engine.RNG.Value;
        var queue = weather.QueueForVisit(memory);
        Assert.Equal(new X2WeatherQueueInput(550, 1, 0), queue);
        Assert.Equal(queue, weather.QueueForVisit(memory));
        Assert.Equal(seed, engine.RNG.Value);

        var clock = new SnesNtscCpuClock(3300442892L, 108, 123, oddField: true);
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, queue, X2SpriteSmallPoolTests.Bounds());
        Assert.True(pass.Work.ReplacedIdle);
        Assert.Equal(3300601424L, clock.MasterCycles);
        Assert.Equal(queue, weather.QueueForVisit(memory));

        // Only the ordinary controller visit consumes the budget and seed.
        weather.AlignLogicClock(unchecked(++counter));
        engine.Player.Origin = (495, 943);
        StepScenery(weather);
        Assert.Throws<NotSupportedException>(() => weather.QueueForVisit(memory));
        var after = pass.SmallObjects.Value.Weather.Value.Next;
        var next = X2WeatherHandlerTests.State(after, unchecked(++counter));
        Assert.Equal(new X2WeatherQueueInput(549, 1, 0), weather.QueueForVisit(next));
    }
}
