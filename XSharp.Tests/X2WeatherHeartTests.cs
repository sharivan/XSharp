using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed record SilentWeatherPickup : CustomCommonAudioProfile
    {
        protected override NativeAudioCue CollectionOverride(CollectionAudioAction action) => null!;
    }

    [Fact]
    public void X2WeatherSkipsThePickupHookForAFullLifeBarAndOtherMaps()
    {
        var (weather, _) = PrepareWeatherSlots();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.HealthCapacity = 32;
        engine.Player.Health = 10;
        engine.Player.Origin = (495, 943);
        engine.CommonAudio = new SilentWeatherPickup();
        var initial = WeatherSlots();
        engine.RestoreX2WeatherSlots(initial);
        weather.RestoreWeather(initial, initial[0x9CC]);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.StartHeartTankAcquiring();
        Assert.False(engine.Freezing);
        Assert.False(weather.CandidateDefined);
        Assert.Equal(0, draws);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)3);
        engine.HealthCapacity = 26;
        engine.StartHeartTankAcquiring();
        Assert.True(engine.Freezing);
        Assert.False(weather.CandidateDefined);
        Assert.Equal(0, draws);
    }

    [Theory]
    [InlineData(26, 89)]
    [InlineData(31, 85)]
    public void X2WireWeatherRunsBeforeHeartContactAndWaitsThroughRelease(int capacity, int held)
    {
        var (weather, _) = PrepareWeatherSlots();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.HealthCapacity = capacity;
        engine.Player.Health = 10;
        engine.Player.Origin = (495, 943);
        engine.CommonAudio = new SilentWeatherPickup();
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null) fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        Set("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS)
            .Select(_ => new List<Engine.Entities.HUD.HUD>()).ToArray());
        var initial = WeatherSlots();
        initial[WeatherOwner + 16] = 0;
        initial[WeatherOwner + 31] = 0;
        initial[0x9CC] = 4;
        engine.RestoreX2WeatherSlots(initial);
        weather.RestoreWeather(initial, initial[0x9CC]);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var finish = typeof(BaseEngine).GetMethod("CompleteLogicalFrame", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        void Begin()
        {
            engine.BeginEntityUpdateFrame();
            frame.SetValue(engine, engine.FrameCounter + 1);
            effects.Invoke(engine, null);
        }

        Begin();
        engine.StartHeartTankAcquiring();
        Assert.True(engine.Freezing);
        finish.Invoke(engine, [true]);
        Assert.Equal(1, draws);
        Assert.Equal((byte)3, weather.Region);
        for (int tick = 1; tick <= held; tick++)
        {
            Begin();
            Assert.Equal(tick != held, engine.Freezing);
            if (!engine.Freezing)
            {
                weather.PreThink();
                engine.AdvanceAfterCameraControllers(false);
                weather.PostThink();
            }
            Assert.Equal(1, draws);
        }
        Assert.Equal(System.Math.Min(capacity + 2, 32), engine.HealthCapacity);
        initial[WeatherOwner + 16] = 3;
        initial[0x9CC] = (byte)(held + 6);
        Assert.Equal(new X2WeatherQueueInput(600, 0, 0), weather.QueueForVisit(initial));
        Begin();
        weather.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        weather.PostThink();
        Assert.Equal(2, draws);
        initial[0x9CC]++;
        Assert.Equal(new X2WeatherQueueInput(599, 0, 0), weather.QueueForVisit(initial));
    }
}
