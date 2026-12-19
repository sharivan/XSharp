using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("Vertical", 2, 5)]
    [InlineData("Horizontal", 4, 6)]
    public void DebrisMaterialUsesCheckpointUntilCrossingAndRestoresOnReset(string orientation, int forward, int backward)
    {
        PrepareEventSpawning();
        var player = Target();
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(Checkpoint), typeof(PlayerCrossingTrigger), typeof(DebrisMaterial) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Checkpoint checkpoint = engine.AddCheckpoint(1, new(0, 0, 512, 256), default, default, default, default, 0);
        FinishSpawn(checkpoint);
        engine.CurrentCheckpoint = checkpoint;
        var fixture = LevelPackageTests.Fixture();
        var entities = fixture["entities/entities.json"].AsArray();
        entities.Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "env_debris_material",
            Properties = new { targetname = "debris", CheckpointMaterials = "0,3" }
        }));
        entities.Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_player_crossing",
            Properties = new { origin = new { x = 100, y = 100 }, orientation, targetname = "boundary" },
            Outputs = new[] {
                new { id = Guid.NewGuid(), output = "OnForward", target = "debris", input = "SetMaterial", parameter = forward.ToString() },
                new { id = Guid.NewGuid(), output = "OnBackward", target = "debris", input = "SetMaterial", parameter = backward.ToString() }
            }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var material = Assert.Single(engine.Entities.OfType<DebrisMaterial>());
        FinishSpawn(material);
        var trigger = Assert.Single(engine.Entities.OfType<PlayerCrossingTrigger>());
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(trigger);
        void Step(int position, int expected)
        {
            player.Origin = orientation == "Vertical" ? (position, 220) : (220, position);
            trigger.PreThink();
            trigger.DoFrame();
            engine.EntityOutputs.Drain();
            Assert.Equal(expected, material.Material);
        }
        Step(99, 3);
        Step(100, forward);
        Step(99, backward);
        material.Reset();
        Step(98, 3);
    }

    [Theory]
    [InlineData("Vertical")]
    [InlineData("Horizontal")]
    public void PlayerCrossingRoutesOutputsOnceIncludingLastFrame(string orientation)
    {
        PrepareEventSpawning();
        var player = Target();
        foreach (var type in new[] { typeof(PlayerCrossingTrigger), typeof(LogicalTimer) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_player_crossing",
            Properties = new { origin = new { x = 100, y = 100 }, orientation, targetname = "boundary" },
            Outputs = new[] {
                new { id = Guid.NewGuid(), output = "OnForward", target = "sink", input = "Increment", parameter = "1" },
                new { id = Guid.NewGuid(), output = "OnBackward", target = "sink", input = "Increment", parameter = "10" }
            }
        }));
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "logic_timer",
            Properties = new { targetname = "sink", StartDisabled = true }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var trigger = Assert.Single(engine.Entities.OfType<PlayerCrossingTrigger>());
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(trigger);
        var sink = Assert.Single(engine.Entities.OfType<LogicalTimer>());
        FinishSpawn(sink);
        trigger.OnForward += (source, activator) =>
        {
            Assert.Same(trigger, source);
            Assert.Same(player, activator);
        };
        void Step(int position, int count)
        {
            player.Origin = orientation == "Vertical" ? (position, 220) : (220, position);
            trigger.PreThink();
            trigger.DoFrame();
            engine.EntityOutputs.Drain();
            Assert.Equal(count, sink.TickCounter);
        }
        Step(99, 0);
        Step(100, 1);
        Step(110, 1);
        engine.Camera.SetOrigin(293, 128, false);
        Step(99, 11);
        Assert.True(trigger.KilledOnOffscreen);
    }

    [Fact]
    public void X1StreamedSplitterRearmsWhenMovieImportReplacesCheckpointCamera()
    {
        PrepareEventSpawning();
        Target();
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var checkpoint = engine.AddChangeDynamicPropertyTrigger((3568, 384), DynamicProperty.OBJECT_TILE,
            5, 4, SplitterTriggerOrientation.VERTICAL, true).Target;
        var destination = engine.AddChangeDynamicPropertyTrigger((6656, 384), DynamicProperty.OBJECT_TILE,
            7, 6, SplitterTriggerOrientation.VERTICAL, true).Target;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        FinishSpawn(scanner);
        engine.Camera.SetOrigin(3568, 384, false);
        engine.NotifyCameraUpdated();
        Assert.True(checkpoint.Spawning);
        FinishSpawn(checkpoint);
        engine.Camera.SetOrigin(6656, 384, false);
        engine.RestartImportedCameraEvents([]);
        Assert.False(checkpoint.Alive || checkpoint.MarkedToRemove || checkpoint.Spawning);
        Assert.True(checkpoint.KilledOnOffscreen);
        Assert.True(destination.Spawning);
        Assert.False(destination.Alive);
    }

    [Theory]
    [InlineData(0, 0, true)] // The camera reserved a new line. Its controller has not run.
    [InlineData(2, 0, false)]
    [InlineData(2, 2, false)]
    public void X1ImportedDynamicLineRetainsItsLastSideBeforeTheFirstInput(byte phase, byte previous, bool pending)
    {
        PrepareEventSpawning();
        var player = Target();
        using var archive = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var line = engine.AddChangeDynamicPropertyTrigger((5024, 384), DynamicProperty.OBJECT_TILE,
            6, 5, SplitterTriggerOrientation.VERTICAL, true).Target;
        FinishSpawn(Assert.Single(engine.Entities.OfType<CameraEventSpawner>()));
        engine.Camera.SetOrigin(5110, 384, false);
        engine.RestartImportedCameraEvents([]);
        var crossings = new List<SplitterTriggerDirection>();
        line.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);
        var ram = new byte[8192];
        // Jamminger movie sample zero. Keep position, kind and property values
        // fixed while varying the controller phase and prior side independently.
        Convert.FromHexString("0102000064A0130F8001155679FB0000").CopyTo(ram, 0x1D28);
        ram[0x1D29] = phase;
        ram[0x1D2A] = previous;
        engine.RestoreX1DynamicLines(ram);
        Assert.Equal(pending, line.Spawning);
        Assert.Equal(!pending, line.Alive);
        Assert.Equal(pending, engine.spawnedEntities.Contains(line));
        Assert.Empty(crossings);
        SplitterTriggerDirection? imported = pending ? null : previous == 0
            ? SplitterTriggerDirection.FORWARD : SplitterTriggerDirection.BACKWARD;
        Assert.Equal(imported, line.LastObservedSide(player));
        if (pending)
            return;

        // The fixture only has graphics group zero. Exercise the first
        // crossing independently of the selection of a real graphics bank.
        line.Forward = line.Backward = 0;
        player.Origin = (previous == 0 ? 5023 : 5024, 384);
        // Moving X does not update the latch until the line is dispatched.
        Assert.Equal(imported, line.LastObservedSide(player));
        line.PreThink();
        line.DoFrame();
        Assert.Equal(previous == 0 ? SplitterTriggerDirection.BACKWARD : SplitterTriggerDirection.FORWARD,
            Assert.Single(crossings));
        Assert.Equal(crossings[0], line.LastObservedSide(player));
    }

    // X1 Intro. Integer left edge immediately before and after the last camera step
    // for each dynamic property line. Group 6 survives the movie boundary.
    [Theory]
    [InlineData(448, 512, 513)]
    [InlineData(896, 960, 961)]
    [InlineData(1408, 1472, 1474)]
    [InlineData(2128, 2192, 2193, DynamicProperty.PALETTE)]
    [InlineData(2432, 2496, 2497)]
    [InlineData(3568, 3632, 3633)]
    [InlineData(4352, 4416, 4418, DynamicProperty.PALETTE)]
    [InlineData(4800, 4864, 4865, DynamicProperty.BACKGROUND_TILE)]
    [InlineData(5024, 5087, 5089)]
    [InlineData(6144, 6208, 6209, DynamicProperty.PALETTE)]
    [InlineData(6656, 6720, 6722)]
    public void X1StreamedSplitterRetiresWhenCurrentScrollLeavesTheLiveArea(int x, int before, int after,
        DynamicProperty property = DynamicProperty.OBJECT_TILE)
    {
        PrepareEventSpawning();
        var player = Target();
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        using var archive = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var trigger = engine.AddChangeDynamicPropertyTrigger((x, 384), property,
            0, 0, SplitterTriggerOrientation.VERTICAL, true).Target;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        FinishSpawn(scanner);
        engine.Camera.SetOrigin(x, 400, false);
        engine.NotifyCameraUpdated();
        Assert.True(trigger.Spawning);
        FinishSpawn(trigger);
        var crossings = new List<SplitterTriggerDirection>();
        trigger.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);

        void Step(int playerX, int newLeft)
        {
            player.Origin = (playerX, 384);
            trigger.PreThink();
            trigger.DoFrame();
            Assert.False(trigger.MarkedToRemove);
            engine.Camera.SetOrigin(newLeft + 128, 400, false);
            Assert.Equal(newLeft, engine.Camera.Left.Floor());
            engine.NotifyCameraUpdated();
        }
        Step(x - 1, before);
        Assert.True(trigger.Alive);
        Assert.Empty(crossings);
        Step(x, after);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD }, crossings);
        Assert.True(trigger.KilledOnOffscreen);
        Assert.False(trigger.Alive || trigger.Spawning || trigger.MarkedToRemove);
        Assert.DoesNotContain(trigger, engine.AliveEntities);
        Assert.DoesNotContain(trigger, (IReadOnlySet<Entity>)engine.removedEntities);
        Assert.Same(trigger, engine.Entities[trigger.Index]);
    }

    [Theory]
    [InlineData("X1", true)]
    [InlineData("X1", false)]
    [InlineData("X2", true)]
    [InlineData("X3", true)]
    public void StreamedSplitterObservesBeyondTouchBoxUntilCameraRetirement(string game, bool native)
    {
        PrepareEventSpawning();
        var player = Target();
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[] {
            new { type = 2, id = native ? 0x15 : 0x18, x = 100, y = 100, subtype = 0 }
        });
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_change_dynamic_property",
            Properties = new { origin = new { x = 100, y = 100 }, prop = "objectTile",
                orientation = "vertical", forward = 0, backward = 0 }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var trigger = Assert.Single(engine.Entities.OfType<ChangeDynamicPropertyTrigger>());
        Assert.Equal(native, trigger.SpawnOnNear);
        if (native)
            Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(trigger.Spawning);
        FinishSpawn(trigger);
        var crossings = new List<SplitterTriggerDirection>();
        trigger.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);
        void Step(int x)
        {
            player.Origin = (x, 232);
            trigger.PreThink();
            trigger.DoFrame();
            if (game == "X1")
                engine.NotifyCameraUpdated();
        }
        Step(99);
        Assert.Empty(crossings);
        if (native)
            Assert.Equal(SplitterTriggerDirection.BACKWARD, trigger.LastObservedSide(player));
        Step(100);
        if (!native)
        {
            Assert.Empty(crossings);
            return;
        }
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD }, crossings);
        Assert.Equal(SplitterTriggerDirection.FORWARD, trigger.LastObservedSide(player));
        engine.Camera.SetOrigin(292, 128, false);
        Step(100);
        Assert.False(trigger.MarkedToRemove);
        engine.Camera.SetOrigin(293, 128, false);
        Step(99);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD, SplitterTriggerDirection.BACKWARD }, crossings);
        Assert.True(trigger.KilledOnOffscreen);
        if (game != "X1")
            FinishRemoval(trigger);
        Assert.False(trigger.Alive);
        Assert.Null(trigger.LastObservedSide(player));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(224, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(trigger.Spawning);
        Assert.Null(trigger.LastObservedSide(player));
        FinishSpawn(trigger);
        Assert.Null(trigger.LastObservedSide(player));
        Step(101);
        Assert.Equal(SplitterTriggerDirection.FORWARD, trigger.LastObservedSide(player));
        Assert.Equal(2, crossings.Count);
        Step(99);
        Assert.Equal(3, crossings.Count);
    }
}
