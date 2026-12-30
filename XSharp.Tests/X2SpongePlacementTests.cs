using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareSpongeMarkers(bool slots, int stage = 2, bool native = true, int parameter = 0,
        int displacement = 0, bool observer = true, bool orb = false)
    {
        if (orb)
        {
            PrepareReinforcedBlocks(0x20, true);
            engine.UseOriginalObjectSlots = slots;
            PrepareFacingSprite<X2WeatherOrb>(X2WeatherOrb.SheetName, "Original", 7);
        }
        else
            PrepareX2CameraPool(slots);
        Target().Origin = (0x14FF, 100);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        foreach (var type in new[] { typeof(X2RightodObserver), typeof(X2RightodLightning) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = stage;
        fixture["level.json"]["nativeControllers"] = native;
        var events = new JsonArray();
        if (observer)
            events.Add(new JsonObject
            {
                ["type"] = 1, ["id"] = 0x21, ["subtype"] = parameter, ["x"] = 1376, ["y"] = 352
            });
        void AddBody(int id, int delta)
        {
            events.Add(new JsonObject
            {
                ["type"] = 3, ["id"] = id, ["subtype"] = parameter, ["x"] = 1376 + delta, ["y"] = 352
            });
            fixture["entities/entities.json"].AsArray().Add(new JsonObject
            {
                ["ClassName"] = "original_object", ["Properties"] = new JsonObject
                {
                    ["id"] = id, ["subid"] = parameter,
                    ["origin"] = new JsonObject { ["x"] = 1376, ["y"] = 352 }
                }
            });
        }
        if (orb) AddBody(0x20, 0);
        AddBody(0x2B, displacement);
        fixture["events/native.json"] = events;
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        engine.CompleteGameplaySpawns();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SpongeMarkersEnterTogetherAndOnlyTheLightningCountdownPauses(bool slots)
    {
        PrepareSpongeMarkers(slots);
        var observer = Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        Assert.False(observer.Alive || bolt.Alive);
        engine.Camera.SetOrigin(1376, 352, false);
        engine.NotifyCameraUpdated();
        Assert.True(observer.Spawning && bolt.Spawning);
        Assert.Equal(slots ? 0x1818 : 0, observer.CameraEventSlotAddress);
        Assert.Equal(slots, ((ICameraEnemyMarker)bolt).HasPendingEnemySlot);
        engine.CompleteGameplaySpawns();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.Player.Origin = (0x1500, 100);
        StepScenery(bolt);
        Assert.True(bolt.Skipped);
        Assert.False(bolt.WaitKnown);
        engine.Player.Origin = (0x14FF, 100);
        StepScenery(bolt);
        Assert.True(bolt.WaitKnown);
        Assert.Equal(0, bolt.Step);
        StepScenery(bolt);
        Assert.Equal(120, bolt.Remaining);
        StepScenery(bolt);
        Assert.Equal(119, bolt.Remaining);
        engine.Player.Origin = (0x177F, 100);
        StepScenery(observer);
        StepScenery(bolt);
        Assert.Equal(119, bolt.Remaining);
        Assert.False(observer.MarkedToRemove || bolt.MarkedToRemove);
        engine.Player.Origin = (0x1780, 100);
        StepScenery(observer);
        StepScenery(bolt);
        Assert.True(observer.MarkedToRemove && bolt.MarkedToRemove);
        Assert.Equal(0, observer.CameraEventSlotAddress);
        Assert.Equal(0, draws);
        if (!slots) return;
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 77 }, out var record));
        Assert.Equal(0x0D18, record.Address);
    }

    [Theory]
    [InlineData(1, true, 0, 0, true, false, false)]
    [InlineData(2, false, 0, 0, true, false, false)]
    [InlineData(2, true, 1, 0, true, false, false)]
    [InlineData(2, true, 0, 1, true, true, false)]
    [InlineData(2, true, 0, 0, false, false, true)]
    public void SpongeMarkersRequireTheirOwnNativeEvent(int stage, bool native, int parameter,
        int delta, bool hasObserver, bool expectsObserver, bool expectsBolt)
    {
        PrepareSpongeMarkers(true, stage, native, parameter, delta, hasObserver);
        Assert.Equal(expectsObserver, engine.Entities.OfType<X2RightodObserver>().Any());
        Assert.Equal(expectsBolt, engine.Entities.OfType<X2RightodLightning>().Any());
    }

    [Theory]
    [InlineData(40, 14, false, true)]
    [InlineData(39, 15, true, false)]
    [InlineData(40, 15, false, false)]
    [InlineData(39, 14, true, true)]
    public void SpongeMarkersNeverBorrowTheOtherPool(int effects, int enemies, bool small, bool body)
    {
        PrepareSpongeMarkers(true);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < effects; i++)
            Assert.True(pool.TryAllocate(4000 + i, out _));
        for (int i = 0; i < enemies; i++)
            Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 + i }, out _));
        engine.Camera.SetOrigin(1376, 352, false);
        engine.NotifyCameraUpdated();
        var observer = Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        Assert.Equal(small, observer.Spawning);
        Assert.Equal(body, bolt.Spawning);
        Assert.Equal(small ? 0x1CF8 : 0, observer.CameraEventSlotAddress);
        Assert.Equal(body, ((ICameraEnemyMarker)bolt).HasPendingEnemySlot);
        if (body)
            Assert.Equal(14, bolt.ControllerPriority);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    public void SpongePedestalAdmitsTheOrbBeforeTheBolt(int busy)
    {
        PrepareSpongeMarkers(true, orb: true);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var orb = Assert.Single(engine.Entities.OfType<X2WeatherOrb>());
        orb.CreateResources();
        for (int i = 0; i < busy; i++)
            Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 + i }, out _));
        engine.Camera.SetOrigin(1376, 352, false);
        engine.NotifyCameraUpdated();
        var observer = Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        Assert.True(observer.Spawning);
        Assert.Equal(busy < 15, orb.Spawning);
        Assert.Equal(busy < 14, bolt.Spawning);
        if (bolt.Spawning)
            Assert.Equal(busy + 1, bolt.ControllerPriority);
    }

    [Fact]
    public void SpongeImportReusesBothPlacementsAndKeepsTheActiveTimer()
    {
        PrepareSpongeMarkers(true);
        var observer = Assert.Single(engine.Entities.OfType<X2RightodObserver>());
        var bolt = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        byte[] low = new byte[8192];
        low[0x1FAD] = 2;
        const ushort small = 0x1878, enemy = 0x0D98;
        foreach (ushort address in new[] { small, enemy })
        {
            low[address] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(low.AsSpan(address + 5), 1376);
            BinaryPrimitives.WriteUInt16LittleEndian(low.AsSpan(address + 8), 352);
        }
        low[small + 1] = 1;
        low[small + 10] = 0x21;
        low[enemy + 1] = low[enemy + 3] = 2;
        low[enemy + 10] = 0x2B;
        low[enemy + 0x33] = 33;
        BinaryPrimitives.WriteUInt16LittleEndian(low.AsSpan(enemy + 0x20), 0xCD6A);
        engine.RestoreX2RightodControllers(low);
        engine.RestoreX2RightodControllers(low);
        Assert.Same(observer, Assert.Single(engine.Entities.OfType<X2RightodObserver>()));
        Assert.Same(bolt, Assert.Single(engine.Entities.OfType<X2RightodLightning>()));
        Assert.True(observer.Alive && bolt.Alive);
        Assert.Equal(small, observer.CameraEventSlotAddress);
        Assert.Equal(2, bolt.ControllerPriority);
        Assert.Equal(33, bolt.Remaining);
        StepScenery(bolt);
        Assert.Equal(32, bolt.Remaining);
    }
}
