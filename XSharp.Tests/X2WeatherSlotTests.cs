using System.Buffers.Binary;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private const ushort WeatherOwner = 0x18B8;
    private const ushort WeatherHelper = 0x1358;

    private static byte[] WeatherSlots()
    {
        var ram = new byte[8192];
        ram[0x1FAD] = 2;
        ram[0x1F53] = 1;
        ram[WeatherOwner] = 1;
        ram[WeatherOwner + 1] = 2;
        ram[WeatherOwner + 3] = ram[WeatherOwner + 11] = 4;
        ram[WeatherOwner + 10] = 0x19;
        ram[WeatherOwner + 16] = 24;
        ram[WeatherOwner + 31] = 7;
        ram[WeatherHelper] = 1;
        ram[WeatherHelper + 10] = 0x19;
        ram[WeatherHelper + 4] = 0x35;
        ram[WeatherHelper + 7] = 0x72;
        ram[WeatherHelper + 0x28] = 0xA0;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(WeatherHelper + 0x37), WeatherOwner);
        return ram;
    }

    private (WeatherSelectionController, X2ActorDispatcher) PrepareWeatherSlots()
    {
        PrepareX2CameraPool(true);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        Target().Origin = (0x1381, 100);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        FinishSpawn(dispatcher);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(X2WeatherHelper).AssemblyQualifiedName!] =
            new(typeof(X2WeatherHelper)) { Called = true };
        return (SpawnTestController<WeatherSelectionController>(), dispatcher);
    }

    [Fact]
    public void X2WeatherSlotsRestoreSeparateLogicalActorsAndRetireInPoolOrder()
    {
        var (weather, dispatcher) = PrepareWeatherSlots();
        var ram = WeatherSlots();
        engine.RestoreX2WeatherSlots(ram);
        weather.RestoreWeather(ram, 0);
        var helper = Assert.Single(engine.Entities.OfType<X2WeatherHelper>());
        Assert.True(helper.Alive);
        Assert.True(((Entity)helper).UpdateBeforePlayerMotion);
        Assert.False(helper.UpdateAfterCamera);
        Assert.True(helper.ControllerPriority < weather.ControllerPriority);
        var frame = new MovieSceneActors.Frame(engine);
        Assert.Equal(WeatherOwner, Assert.Single(frame.OwnedSlots(weather)));
        var actor = X2MovieActor(weather, dispatcher);
        Assert.Equal(24, actor.GetProperty("region").GetInt32());
        Assert.Equal(7, actor.GetProperty("hold").GetInt32());
        var wind = X2MovieActor(helper, dispatcher);
        Assert.Equal(WeatherHelper, wind.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(WeatherOwner, wind.GetProperty("controller").GetProperty("owner").GetInt32());
        Assert.Equal(0xA0, helper.Response);

        // The import reserves the precise address, never the next free one.
        var slots = (IX2ProjectileSlotSource)dispatcher;
        Assert.True(slots.ReserveProjectile(new AclandaProjectile { Index = 70 }, out var before));
        Assert.Equal(0x1318, before.Address);
        Assert.True(slots.ReserveProjectile(new AclandaProjectile { Index = 71 }, out var after));
        Assert.Equal(0x1398, after.Address);

        StepScenery(helper);
        Assert.Equal(0, helper.Response);
        StepScenery(weather);
        Assert.Equal((byte)1, weather.AppliedWeather);
        Assert.Equal(6, X2MovieActor(weather, dispatcher).GetProperty("hold").GetInt32());
        engine.Player.Origin = (0x1780, 100);
        StepScenery(helper);
        StepScenery(weather);
        Assert.True(weather.MarkedToRemove);
        Assert.Equal(0, weather.CameraEventSlotAddress);
        Assert.False(helper.MarkedToRemove);
        StepScenery(helper);
        Assert.True(helper.MarkedToRemove);
        Assert.True(slots.ReserveProjectile(new AclandaProjectile { Index = 72 }, out var reused));
        Assert.Equal(WeatherHelper, reused.Address);
        Assert.Equal(0x35, reused.FractionX);
        Assert.Equal(0x72, reused.FractionY);
    }

    [Theory]
    [InlineData("duplicate-owner")]
    [InlineData("pending")]
    [InlineData("wrong-stage")]
    [InlineData("disabled")]
    [InlineData("claimed")]
    [InlineData("two-controllers")]
    public void X2WeatherSlotsRefuseUnprovenOwners(string reason)
    {
        var (weather, _) = PrepareWeatherSlots();
        var ram = WeatherSlots();
        switch (reason)
        {
            case "duplicate-owner":
                // The duplicate guard reads a word, including nonzero +01.
                ram[0x1819] = 2;
                ram[0x1822] = 0x19;
                break;
            case "pending": ram[WeatherOwner + 1] = 0; break;
            case "wrong-stage": ram[0x1FAD] = 8; break;
            case "disabled": engine.UseOriginalObjectSlots = false; break;
            case "claimed":
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
                Assert.True(pool.Pool.TryAllocateAt(70, (WeatherOwner - 0x1818) / 32, out _));
                break;
            case "two-controllers": SpawnTestController<WeatherSelectionController>(); break;
        }
        engine.RestoreX2WeatherSlots(ram);
        Assert.Equal(0, weather.CameraEventSlotAddress);
        Assert.Empty(engine.Entities.OfType<X2WeatherHelper>());
    }

    [Theory]
    [InlineData("duplicate-helper")]
    [InlineData("missing")]
    [InlineData("other-owner")]
    [InlineData("other-id")]
    [InlineData("claimed")]
    public void X2WeatherSlotsPreserveOwnerWithoutInventingAHelper(string reason)
    {
        var (weather, dispatcher) = PrepareWeatherSlots();
        var ram = WeatherSlots();
        switch (reason)
        {
            case "duplicate-helper": ram.AsSpan(WeatherHelper, 64).CopyTo(ram.AsSpan(0x1318)); break;
            case "missing": ram[WeatherHelper] = 0; break;
            case "other-owner": ram[WeatherHelper + 0x37] = 0x18; break;
            case "other-id": ram[WeatherHelper + 10] = 0x29; break;
            case "claimed":
                var slots = (IX2ProjectileSlotSource)dispatcher;
                Assert.True(slots.ReserveProjectile(new AclandaProjectile { Index = 70 }, out _));
                Assert.True(slots.ReserveProjectile(new AclandaProjectile { Index = 71 }, out _));
                break;
        }
        engine.RestoreX2WeatherSlots(ram);
        Assert.Equal(WeatherOwner, weather.CameraEventSlotAddress);
        Assert.Empty(engine.Entities.OfType<X2WeatherHelper>());
    }

    [Fact]
    public void X2WeatherSlotsLeaveMissingQueueStateUnavailable()
    {
        var (weather, dispatcher) = PrepareWeatherSlots();
        var ram = WeatherSlots();
        ram[WeatherOwner + 2] = 8;
        engine.RestoreX2WeatherSlots(ram);
        weather.RestoreWeather(ram, 0);
        StepScenery(weather);
        Assert.Equal(0, weather.Candidate);
        Assert.Null(weather.AppliedWeather);
        var actor = X2MovieActor(weather, dispatcher);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, actor.GetProperty("action").ValueKind);
        Assert.Equal(24, actor.GetProperty("region").GetInt32());
    }
}
