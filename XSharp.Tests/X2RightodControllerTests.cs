using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private const ushort RightodObserver = 0x18F8;
    private const ushort RightodLightning = 0xD58;

    private (X2ActorDispatcher Dispatcher, byte[] Ram) PrepareRightodControllers()
    {
        var (weather, dispatcher) = PrepareWeatherSlots();
        foreach (var type in new[] { typeof(X2RightodObserver), typeof(X2RightodLightning) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var ram = WeatherSlots();
        weather.RestoreWeather(ram, 0);
        ram[RightodObserver] = ram[RightodObserver + 1] = 1;
        ram[RightodObserver + 10] = 0x21;
        ram[RightodLightning] = 1;
        ram[RightodLightning + 1] = ram[RightodLightning + 3] = 2;
        ram[RightodLightning + 4] = 123;
        ram[RightodLightning + 10] = 0x2B;
        ram[RightodLightning + 0x33] = 2;
        ram[RightodLightning + 0x37] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(RightodLightning + 0x20), 0xCD6A);
        return (dispatcher, ram);
    }

    [Fact]
    public void X2RightodControllersShareNeitherSlotsNorTimersWithHatchlings()
    {
        var (dispatcher, ram) = PrepareRightodControllers();
        engine.RestoreX2RightodControllers(ram);
        var observer = Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        Assert.Empty(engine.Entities.OfType<Rightod>());
        Assert.Equal((RightodLightning - 0xD18) / 64, bolt.ControllerPriority);
        Assert.Equal(200 + (RightodObserver - 0x1818) / 32, observer.ControllerPriority);
        Assert.Equal(RightodObserver, Assert.Single(new MovieSceneActors.Frame(engine).OwnedSlots(observer)));
        var actor = X2MovieActor(bolt, dispatcher);
        Assert.Equal(RightodLightning, actor.GetProperty("ownedSlots")[0].GetInt32());
        Assert.True(actor.GetProperty("controller").GetProperty("skipped").GetBoolean());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 }, out var before));
        Assert.Equal(0xD18, before.Address);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 71 }, out var after));
        Assert.Equal(0xD98, after.Address);

        foreach (int x in new[] { 0x1500, 0x177F })
        {
            engine.Player.Origin = (x, 100);
            StepScenery(observer);
            StepScenery(bolt);
            Assert.False(observer.MarkedToRemove || bolt.MarkedToRemove);
            Assert.True(bolt.Skipped);
            Assert.Equal(2, bolt.Remaining);
        }
        engine.Player.Origin = (0x14FF, 100);
        StepScenery(bolt);
        Assert.False(bolt.Skipped);
        Assert.Equal(1, bolt.Remaining);
        StepScenery(bolt);
        Assert.Equal(0, bolt.Step);
        Assert.Equal(0, bolt.Remaining);
        StepScenery(bolt);
        Assert.Equal(2, bolt.Step);
        Assert.Equal(120, bolt.Remaining);

        engine.Player.Origin = (0x1780, 100);
        StepScenery(observer);
        StepScenery(bolt);
        Assert.True(observer.MarkedToRemove && bolt.MarkedToRemove);
        Assert.Equal(0, observer.CameraEventSlotAddress);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 72 }, out var reused));
        Assert.Equal(RightodLightning, reused.Address);
        Assert.Equal(123, reused.FractionX);
    }

    [Fact]
    public void X2RightodLightningSetupUsesOneVisitAndDoesNotTickWhileSkipped()
    {
        var (dispatcher, ram) = PrepareRightodControllers();
        ram[RightodLightning + 3] = 0;
        ram[RightodLightning + 0x33] = 222; // Left behind by a prior occupant.
        engine.RestoreX2RightodControllers(ram);
        engine.RestoreX2RightodControllers(ram);
        var observer = Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());

        engine.Player.Origin = (0x1500, 100);
        StepScenery(bolt);
        Assert.Equal(0, bolt.Step);
        Assert.Equal(222, bolt.Remaining);
        engine.Player.Origin = (0x14FF, 100);
        StepScenery(bolt);
        Assert.Equal(120, bolt.Remaining);
        for (int i = 0; i < 119; ++i) StepScenery(bolt);
        Assert.Equal(1, bolt.Remaining);
        engine.Player.Origin = (0x1500, 100);
        StepScenery(bolt);
        Assert.Equal(1, bolt.Remaining);

        // Unsigned BCS retires both records for word $FFFF.
        engine.Player.Origin = (-1, 100);
        StepScenery(observer);
        StepScenery(bolt);
        Assert.True(observer.MarkedToRemove && bolt.MarkedToRemove);
        Assert.Equal(JsonValueKind.Null, X2MovieActor(bolt, dispatcher).ValueKind);
    }

    [Theory]
    [InlineData("inactive-slot")]
    [InlineData("two-markers")]
    [InlineData("attachment")]
    [InlineData("observer-setup")]
    [InlineData("observer-owned")]
    public void X2RightodObserverDoesNotBorrowAnUnsupportedOrOccupiedSlot(string reason)
    {
        var (_, ram) = PrepareRightodControllers();
        switch (reason)
        {
            case "inactive-slot": ram[RightodObserver] = 0; break;
            case "two-markers": ram.AsSpan(RightodObserver, 32).CopyTo(ram.AsSpan(0x1818)); break;
            case "attachment": ram[0x1F60] = 1; break;
            case "observer-setup": ram[RightodObserver + 1] = 0; break;
            case "observer-owned":
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
                Assert.True(pool.Pool.TryAllocateAt(77, (RightodObserver - 0x1818) / 32, out _));
                break;
        }
        engine.RestoreX2RightodControllers(ram);
        Assert.Empty(engine.Entities.OfType<X2RightodObserver>());
        Assert.Single(engine.Entities.OfType<X2RightodLightning>());
    }

    [Theory]
    [InlineData("pending")]
    [InlineData("strike")]
    [InlineData("selecting")]
    [InlineData("bad-countdown")]
    [InlineData("duplicate")]
    [InlineData("other-definition")]
    [InlineData("occupied")]
    public void X2RightodLightningRequiresAnUnambiguousInitializedWait(string reason)
    {
        var (dispatcher, ram) = PrepareRightodControllers();
        switch (reason)
        {
            case "pending": ram[RightodLightning + 1] = 0; break;
            case "strike": ram[RightodLightning + 2] = 4; break;
            case "selecting": ram[RightodLightning + 3] = 4; break;
            case "bad-countdown": ram[RightodLightning + 0x33] = 121; break;
            case "duplicate": ram.AsSpan(RightodLightning, 64).CopyTo(ram.AsSpan(0xD98)); break;
            case "other-definition": ram[RightodLightning + 0x20] = 0; break;
            case "occupied":
                Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 }, out _));
                Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 71 }, out _));
                break;
        }
        engine.RestoreX2RightodControllers(ram);
        Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        Assert.Empty(engine.Entities.OfType<X2RightodLightning>());
    }

    [Fact]
    public void X2RightodLightningStopsPublishingTheWaitWhenTheWeatherGateIsUnknown()
    {
        var (dispatcher, ram) = PrepareRightodControllers();
        ram[WeatherOwner + 2] = 8;
        Assert.Single(engine.Entities.OfType<XSharp.Gameplay.X2.WeatherSelectionController>()).RestoreWeather(ram, 0);
        engine.RestoreX2RightodControllers(ram);
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        engine.Player.Origin = (0x14FF, 100);
        StepScenery(bolt);
        Assert.Equal(1, bolt.Remaining);
        StepScenery(bolt);
        var actor = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        Assert.Equal(JsonValueKind.Null, actor.GetProperty("remaining").ValueKind);
        Assert.Equal(JsonValueKind.Null, actor.GetProperty("step").ValueKind);
        Assert.False(actor.GetProperty("skipped").GetBoolean());
    }
}
