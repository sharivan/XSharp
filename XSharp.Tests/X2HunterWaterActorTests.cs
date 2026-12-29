using System.Reflection;
using XSharp.Engine.Entities.Objects;
using System.Text.Json.Nodes;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, true, 3, 1, 0, true)]
    [InlineData(true, true, 3, 1, 1, false)]
    [InlineData(true, false, 3, 1, 0, false)]
    [InlineData(false, true, 3, 1, 0, false)]
    [InlineData(true, true, 4, 1, 0, false)]
    [InlineData(true, true, 3, 2, 0, false)]
    public void X2HunterWaterMarkerRequiresTheOriginalTypeAndOptionalBoss(
        bool enabled, bool registered, int stage, int type, int variant, bool admit)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        PrepareEventSpawning();
        var level = new LevelDefinition("hunter", () => Stream.Null);
        var manager = new CampaignGameManager("hunter", [level], level.Id) { SourceGame = OriginalGame.X2 };
        manager.Context.X2HunterRooms = new(0, 3, 0);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        if (registered) engine.Content.Register(OriginalGame.X2, 0x36, (_, _, _) => null!, typeof(OverdriveOstrich));
        var fixture = LevelPackageTests.Fixture();
        var metadata = fixture["level.json"];
        metadata["game"] = "X2";
        metadata["id"] = $"X2/{stage:00}";
        metadata["stageId"] = stage;
        metadata["nativeControllers"] = enabled;
        metadata["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        var point = new Vector(160, 192);
        fixture["events/native.json"] = new JsonArray(new JsonObject
        {
            ["index"] = 0, ["type"] = type, ["id"] = 0x36, ["subtype"] = variant, ["match"] = 0,
            ["x"] = point.X.Floor(), ["y"] = point.Y.Floor()
        });
        fixture["entities/entities.json"] = new JsonArray();
        using var stream = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(stream));
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", (ushort)stage);
        loader.ApplyEntities(engine);
        var markers = engine.Entities.OfType<IX2CameraEffectPlacement>().OfType<IPlayerControlSource>().ToArray();
        Assert.Equal(admit ? 1 : 0, markers.Length);
        if (admit) Assert.Equal(point, ((Entity)markers[0]).Origin);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2HunterWaterMarkerRetainsTheSeaExitAcrossAdmission(bool limited, bool early)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        PrepareEventSpawning();
        using var graphics = new StageGraphics(engine);
        var stage = PalettePackage("X2", 3);
        var loader = new JsonLevelLoader(stage);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", (ushort)3);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        Set("cameraConstraints", new List<Vector>());
        var level = new LevelDefinition("hunter", () => Stream.Null);
        var manager = new CampaignGameManager("hunter", [level], level.Id) { SourceGame = OriginalGame.X2 };
        manager.Context.X2HunterRooms = new(0, 3, 0);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.UseOriginalObjectSlots = limited;
        engine.Content.Register(OriginalGame.X2, 0x36, (_, _, _) => null!, typeof(OverdriveOstrich));
        var point = new Vector(3232, 704);
        X2HunterGate.PlaceNative(engine, point);
        var gate = Assert.Single(engine.Entities.OfType<X2HunterGate>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var player = Target();
        player.Origin = new Vector(3120, 688);
        int requests = 0;
        engine.Content.RegisterEntityFactory("logic_x2_hunter_room", (owner, position) =>
        {
            Assert.Same(engine, owner);
            Assert.Equal(point, position);
            Assert.False(player.InputLocked);
            requests++;
            return gate;
        });

        scanner.OnCameraUpdated();
        Assert.False(gate.Alive || gate.Spawning || gate.SeaCleared);
        if (early)
        {
            X2HunterGate.SignalSeaExit(engine);
            Assert.True(gate.SeaCleared);
        }
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(3200, 640, false);
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(gate.Alive);
        Assert.Equal(limited ? 0x1818 : 0, (int)gate.CameraEventSlotAddress);
        if (!early)
        {
            player.Origin = new Vector(3120, 687);
            TickRecoveryActor(gate);
            Assert.False(gate.ControlsPlayer(player) || player.InputLocked);
            X2HunterGate.SignalSeaExit(engine);
            player.Origin = new Vector(3120, 688);
        }
        TickRecoveryActor(gate);
        Assert.False(gate.ControlsPlayer(player) || player.InputLocked);
        player.Origin = new Vector(3120, 687);
        TickRecoveryActor(gate);
        Assert.True(gate.ControlsPlayer(player) && player.InputLocked);
        Assert.Equal(688, player.WaterReference);
        foreach (var cell in X2HunterScene.CrabEntrance)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", cell.Map), engine.World.ForegroundLayout.GetMapFrom(cell.Position));
        player.Velocity = new Vector(3, 1);
        for (int i = 1; i <= 48; i++)
        {
            var hold = gate.AdvancePlayerControl(player);
            Assert.Equal((player.Velocity, default(Vector)), (hold.Velocity, hold.Motion));
            engine.AdvanceX2WaterGate();
            TickRecoveryActor(gate);
            Assert.Equal(i == 48 ? 0x10E0 : 688 + i, player.WaterReference);
            Assert.True(gate.ControlsPlayer(player));
        }

        foreach (var name in new[] { "doorLanding", "doorFloorReached" })
            typeof(Player).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
        foreach (var pose in new[] { PlayerState.STAND, PlayerState.WALK, PlayerState.STAND })
        {
            var step = gate.AdvancePlayerControl(player);
            Assert.Equal(pose, step.Pose);
            Assert.Equal(0, requests);
            player.Velocity = step.Velocity;
            TickRecoveryActor(gate);
        }
        Assert.Equal(1, requests);
        Assert.False(gate.ControlsPlayer(player) || player.InputLocked);
        Assert.True(gate.MarkedToRemove);
    }

    [Fact]
    public void X2HunterEntranceResolvesEveryMapBeforeTheFirstWrite()
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var stage = PalettePackage("X2", 3);
        var loader = new JsonLevelLoader(stage);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", (ushort)3);
        var layout = engine.World.ForegroundLayout;
        var cells = X2HunterScene.CrabEntrance.ToArray();
        var originals = cells.Select(cell => layout.GetMapFrom(cell.Position)).ToArray();
        cells[^1] = cells[^1] with { Map = ushort.MaxValue };
        Assert.False(X2HunterScene.Apply(engine, cells));
        Assert.True(originals.SequenceEqual(X2HunterScene.CrabEntrance.ToArray().Select(cell => layout.GetMapFrom(cell.Position))));
        cells[^1] = cells[^1] with { Position = new Vector(-1, -1), Map = 0 };
        Assert.False(X2HunterScene.Apply(engine, cells));
        Assert.True(originals.SequenceEqual(X2HunterScene.CrabEntrance.ToArray().Select(cell => layout.GetMapFrom(cell.Position))));
        Assert.True(X2HunterScene.Apply(engine, X2HunterScene.CrabEntrance));
        Assert.False(originals.SequenceEqual(X2HunterScene.CrabEntrance.ToArray().Select(cell => layout.GetMapFrom(cell.Position))));
    }
}
