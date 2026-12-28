using System.Text.Json.Nodes;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CarryArmWithoutStageServicesPreservesTheIdleContract()
    {
        Prepare(typeof(CarryArm));
        Floor();
        var player = Target();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var arm = (CarryArm) Spawn(typeof(CarryArm));
        Assert.Null(arm.Encounter);
        Assert.True(arm.UsesGenericController);
        arm.KillOnOffscreen = false;
        Vector start = arm.Origin;
        arm.LaunchVelocity = arm.Velocity = (3, -4);
        for (int tick = 0; tick < 240; tick++)
        {
            player.Origin = start + (tick < 120 ? 48 : -48, 0);
            arm.PreThink();
            arm.DoFrame();
            arm.PostThink();
            CompleteSpawns();
            Assert.Equal(start, arm.Origin);
            Assert.Equal(Vector.NULL_VECTOR, arm.Velocity);
            Assert.Equal("Idle", arm.CurrentAnimationName);
            Assert.False(player.InputLocked);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Single(engine.Entities.OfType<ContentEnemy>());
        }
        Assert.Empty(requests);
        Assert.Equal(240, arm.ControllerAge);
        Assert.False(arm.MarkedToRemove);
    }

    [Fact]
    public void CarryArmRejectsClearedEncounterAndRunsOnlyWhenBound()
    {
        Prepare(typeof(CarryArm));
        var sequence = new CarryArmEncounter { Disabled = true };
        CarryArm arm = engine.Entities.Create<CarryArm>(new { Origin = new Vector(100, 100), Encounter = sequence });
        arm.Spawn();
        arm.CreateResources();
        arm.NotifySpawn();
        Assert.False(arm.UsesGenericController);
        Assert.True(arm.MarkedToRemove);
        Assert.Equal(CarryArmPhase.Finished, sequence.Phase);
        Assert.Equal(CarryArmRequest.None, sequence.Request);
    }

    [Fact]
    public void CarryArmBoundPlacementMovesOnlyOncePerLoweringTick()
    {
        Prepare(typeof(CarryArm));
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        var sequence = new CarryArmEncounter { FirstPayloadActive = true, CapsuleActive = true };
        CarryArm arm = engine.Entities.Create<CarryArm>(new { Origin = new Vector(0x14C0, 0x548), Encounter = sequence });
        arm.Spawn();
        arm.CreateResources();
        arm.NotifySpawn();
        arm.PostSpawn();
        Assert.False(sequence.FirstPayloadActive);
        Assert.False(sequence.CapsuleActive);
        for (int tick = 1; tick <= 101; tick++)
        {
            arm.PreThink();
            arm.DoFrame();
            arm.PostThink();
            Assert.Equal(tick, arm.ControllerAge);
            Assert.Equal(tick >= 100, arm.Visible);
        }
        Assert.Equal(CarryArmPhase.Lowering, sequence.Phase);
        Assert.Equal(new Vector(0x14C0, 0x548 + FixedSingle.HALF), arm.Origin);
        Assert.Equal(new Vector(0, FixedSingle.HALF), arm.Velocity);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CarryArmSnapshotRetainsTheBoundEncounterAndNextMovement(bool named, bool viaPlacement)
    {
        Prepare(typeof(CarryArm));
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        var encounter = new CarryArmEncounter();
        var origin = new Vector(0x14C0, 0x548);
        CarryArm arm = viaPlacement
            ? engine.Entities.Create<CarryArm>(new { Origin = origin, Encounter = encounter }).Target
            : engine.Entities.Create<CarryArm>(new { Origin = origin }).Target;
        if (!viaPlacement)
            arm.Encounter = encounter;
        arm.Spawn();
        arm.CreateResources();
        arm.NotifySpawn();
        arm.PostSpawn();
        for (int i = 0; i < 101; i++)
        {
            arm.PreThink();
            arm.DoFrame();
            arm.PostThink();
        }
        Assert.Equal(CarryArmPhase.Lowering, encounter.Phase);
        encounter.FirstPayloadActive = true;
        int index = arm.Index;
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes))
        {
            if (named) writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }

        arm.PreThink();
        arm.DoFrame();
        arm.PostThink();
        using var saved = new MemoryStream(bytes.ToArray());
        using var reader = new EngineBinarySerializer(saved);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();

        var restored = Assert.IsType<CarryArm>(engine.Entities[index]);
        var binding = Assert.IsType<CarryArmEncounter>(restored.Encounter);
        Assert.NotSame(encounter, binding);
        Assert.True(binding.FirstPayloadActive);
        Assert.Equal(101, restored.ControllerAge);
        Assert.Equal(CarryArmPhase.Lowering, binding.Phase);
        restored.PreThink();
        restored.DoFrame();
        restored.PostThink();
        Assert.Equal(arm.Origin, restored.Origin);
        Assert.Equal(arm.Velocity, restored.Velocity);
        Assert.Equal(encounter.LinkY, binding.LinkY);
        Assert.Equal(encounter.BodyY, binding.BodyY);
        Assert.Equal(encounter.Age, restored.ControllerAge);
    }

    [Fact]
    public void CarryArmHoldsAtCameraAndTransitionBoundaries()
    {
        var arm = new CarryArmEncounter();
        arm.Reset(0x500);
        arm.Advance(0x137F);
        Assert.Equal(CarryArmPhase.WaitForArena, arm.Phase);
        arm.Advance(0x1380);
        Assert.Equal(CarryArmRequest.LockArena, arm.Request);
        arm.Advance(0x13FF);
        Assert.Equal(CarryArmRequest.None, arm.Request);
        Assert.Equal(CarryArmPhase.WaitForScroll, arm.Phase);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmRequest.PrepareScreen, arm.Request);
        arm.TransitionBusy = true;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.WaitForEntrance, arm.Phase);
        arm.TransitionBusy = false;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmRequest.BeginEntrance, arm.Request);
        arm.TransitionBusy = true;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.Entering, arm.Phase);
        arm.TransitionBusy = false;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.LoweringScreen, arm.Phase);
        Assert.Equal(0x560, arm.ScreenY);
        AdvanceCarryArm(arm, 95);
        Assert.Equal(0x501, arm.ScreenY);
        Assert.Equal(CarryArmPhase.LoweringScreen, arm.Phase);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.Lowering, arm.Phase);
        Assert.Equal((FixedSingle) 0x548, arm.BodyY);
        Assert.Equal((FixedSingle) 0x560, arm.LinkY);
        AdvanceCarryArm(arm, 139);
        Assert.Equal(1421.5, (double) arm.BodyY);
        arm.Advance(0x1400);
        Assert.Equal((FixedSingle) 0x58E, arm.BodyY);
        Assert.Equal(1419.75, (double) arm.LinkY);
        Assert.Equal(CarryArmPhase.Lowering, arm.Phase);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.Deployed, arm.Phase);
        Assert.Equal(CarryArmRequest.ReleasePlayer, arm.Request);
        Assert.Equal(0x960, arm.TimeLeft);
    }

    [Theory]
    [InlineData(false, false, false, CarryArmRequest.SpawnCarrier)]
    [InlineData(false, true, false, CarryArmRequest.SpawnCarrier)]
    [InlineData(true, true, false, CarryArmRequest.SpawnCapsule)]
    [InlineData(false, false, true, CarryArmRequest.None)]
    [InlineData(true, true, true, CarryArmRequest.None)]
    public void CarryArmAllocatesOnlyAtCounterWrap(bool first, bool second, bool capsule, CarryArmRequest expected)
    {
        var arm = DeployedCarryArm();
        arm.FirstPayloadActive = first;
        arm.SecondPayloadActive = second;
        arm.CapsuleActive = capsule;
        AdvanceCarryArm(arm, 136);
        Assert.Equal(CarryArmRequest.None, arm.Request);
        Assert.Equal(0, arm.SpawnCounter);
        arm.Advance(0x1400);
        Assert.Equal(expected, arm.Request);
        Assert.Equal(capsule ? 0xC5 : 1, arm.SpawnCounter);
        // An occupied capsule shortens the retry. Rejected allocations keep the full interval.
        arm.FirstPayloadActive = arm.SecondPayloadActive = arm.CapsuleActive = false;
        AdvanceCarryArm(arm, capsule ? 59 : 255);
        Assert.Equal(CarryArmRequest.None, arm.Request);
        Assert.Equal(0, arm.SpawnCounter);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmRequest.SpawnCarrier, arm.Request);
    }

    [Fact]
    public void CarryArmWaitsForTheLastProjectileThenRaisesAndRestoresTheStage()
    {
        var arm = DeployedCarryArm();
        AdvanceCarryArm(arm, 2400);
        Assert.Equal(0, arm.TimeLeft);
        Assert.Equal(CarryArmPhase.Deployed, arm.Phase);
        arm.ExitProjectileActive = true;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.Deployed, arm.Phase);
        arm.ExitProjectileActive = false;
        arm.FirstPayloadActive = true;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.Deployed, arm.Phase);
        arm.FirstPayloadActive = false;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmRequest.RecenterPlayer, arm.Request);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.WaitForPlayer, arm.Phase);
        arm.PlayerReady = true;
        arm.Advance(0x1400);
        Assert.Equal(CarryArmRequest.RestorePlayer, arm.Request);
        Assert.Equal(0x80, arm.VerticalSpeed);
        AdvanceCarryArm(arm, 188);
        Assert.Equal((FixedSingle) 0x530, arm.BodyY);
        arm.Advance(0x1400);
        Assert.Equal(1327.5, (double) arm.BodyY);
        Assert.Equal(CarryArmPhase.Raising, arm.Phase);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.RaisingScreen, arm.Phase);
        arm.TransitionBusy = true;
        AdvanceCarryArm(arm, 96);
        Assert.Equal(CarryArmRequest.BeginExit, arm.Request);
        Assert.Equal(CarryArmPhase.Exiting, arm.Phase);
        arm.TransitionBusy = false;
        arm.Advance(0x1400);
        AdvanceCarryArm(arm, 60);
        Assert.Equal(CarryArmPhase.WaitForRelease, arm.Phase);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmRequest.UnlockArena, arm.Request);
        AdvanceCarryArm(arm, 119);
        Assert.Equal(CarryArmPhase.Restoring, arm.Phase);
        arm.Advance(0x1400);
        Assert.Equal(CarryArmPhase.Finished, arm.Phase);
        Assert.Equal(CarryArmRequest.Finish, arm.Request);
    }

    private static CarryArmEncounter DeployedCarryArm()
    {
        var arm = new CarryArmEncounter();
        arm.Reset(0x500);
        AdvanceCarryArm(arm, 4 + 96 + 140 + 1);
        Assert.Equal(CarryArmPhase.Deployed, arm.Phase);
        return arm;
    }

    private static void AdvanceCarryArm(CarryArmEncounter arm, int updates)
    {
        for (int i = 0; i < updates; i++)
            arm.Advance(0x1400);
    }

    private (CarryArm Arm, Player Player) SpawnCarryArmArena(int level = 1, OriginalGame mapGame = OriginalGame.X3)
    {
        PrepareEventSpawning();
        Set("partition", new Partition<Entity>(new Box(0, 0, 6144, 2048), 8, 24));
        Prepare(typeof(CarryArm));
        Prepare(typeof(MetaCapsule));
        foreach (var type in new[] { typeof(CarryArmPayload), typeof(MetaCapsuleShot) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };

        // The actor comes from X3 even when the map hosting it belongs to another game.
        engine.Content.RegisterModule(new X3EnemiesModule());
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = mapGame.ToString();
        fixture["level.json"]["stageId"] = level;
        fixture["entities/entities.json"] = JsonNode.Parse("""
            [{"ClassName":"original_object","Properties":{
              "game":"X3","id":15,"subid":0,"origin":{"x":5008,"y":1408}}}]
            """)!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        var loader = new JsonLevelLoader(package);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, loader.Stage);
        Assert.Equal(mapGame, engine.CurrentGame);
        loader.ApplyEntities(engine);
        var arm = Assert.Single(engine.Entities.OfType<CarryArm>());

        var player = Target();
        player.Origin = (0x1420, 0x590);
        engine.Camera.SetOrigin((0x13FF, 0x580), false);
        engine.CameraConstraintsBox = new Box(0x1200, 0x400, 0x600, 0x300);
        arm.Spawn();
        arm.NotifySpawn();
        arm.PostSpawn();
        return (arm, player);
    }

    private static void TickCarryArm(ContentEnemy actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Fact]
    public void CarryArmIgnoresCoincidentPlacementsOutsideStageOne()
    {
        var (arm, player) = SpawnCarryArmArena(2);
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        TickCarryArm(arm, 8);
        Assert.True(arm.UsesGenericController);
        Assert.Null(arm.Encounter);
        Assert.False(arm.GetInputOverlay(player).ReplaceInput);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void CarryArmStaysIdleAtTheX3ArenaCoordinatesOnOtherGames(OriginalGame mapGame)
    {
        var (arm, player) = SpawnCarryArmArena(mapGame: mapGame);
        var prior = engine.CameraConstraintsBox;
        TickCarryArm(arm);
        engine.Camera.SetOrigin((0x1400, 0x580), false);
        TickCarryArm(arm);

        Assert.True(arm.UsesGenericController);
        Assert.Null(arm.Encounter);
        Assert.Null(arm.Arena);
        Assert.Equal("Idle", arm.CurrentAnimationName);
        Assert.Equal(prior, engine.CameraConstraintsBox);
        Assert.Equal(Keys.SHOT, engine.ApplyPlayerInputEffects(player, Keys.SHOT));
    }

    [Fact]
    public void CarryArmLocksAtTheCameraBoundaryAndReleasesAnInterruptedScene()
    {
        var (arm, player) = SpawnCarryArmArena();
        var prior = engine.CameraConstraintsBox;
        Assert.False(arm.UsesGenericController);
        TickCarryArm(arm);
        Assert.Equal(prior, engine.CameraConstraintsBox);
        Assert.Equal(CarryArmPhase.WaitForArena, arm.Encounter!.Phase);
        engine.Camera.SetOrigin((0x1400, 0x580), false);
        TickCarryArm(arm);
        Assert.Equal(new Box(0x1400, 0x500, 256, 224), engine.CameraConstraintsBox);
        Assert.Equal(new PlayerInputOverlay(Keys.RIGHT, Keys.NONE, true), arm.GetInputOverlay(player));
        Assert.Equal(Keys.RIGHT, engine.ApplyPlayerInputEffects(player, Keys.SHOT));
        player.Origin = (0x1431, 0x590);
        TickCarryArm(arm);
        Assert.Equal(Keys.NONE, engine.ApplyPlayerInputEffects(player, Keys.SHOT));
        Assert.False(player.InputLocked);
        arm.Kill();
        Assert.Equal(prior, engine.CameraConstraintsBox);
        Assert.Equal(Keys.SHOT, engine.ApplyPlayerInputEffects(player, Keys.SHOT));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    public void CarryArmProtectsBothSpriteLayersAndRestoresOnCancellation(int priorPlayer, int priorVehicle)
    {
        var (arm, player) = SpawnCarryArmArena();
        var vehicle = engine.Entities.Create<LadderGapPhysicsTests.VehicleProbe>().Target;
        vehicle.Layer = priorVehicle;
        vehicle.Origin = player.Origin;
        vehicle.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.True(player.MountVehicle(vehicle));
        player.SetSceneLayer(priorPlayer == 1 ? SpriteLayerMode.AboveHighTiles : SpriteLayerMode.Automatic);
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        TickCarryArm(arm, 3);
        Assert.Equal((priorPlayer, priorVehicle), (player.Layer, vehicle.Layer));
        TickCarryArm(arm);
        Assert.Equal(CarryArmRequest.ProtectPlayer, arm.Encounter!.Request);
        Assert.Equal((1, 1), (player.Layer, vehicle.Layer));
        arm.Kill();
        Assert.Equal((priorPlayer, priorVehicle), (player.Layer, vehicle.Layer));
    }

    [Fact]
    public void CarryArmPreservesAnExternalCameraOverrideAndDropsControlWhenPlayerLeaves()
    {
        var (arm, player) = SpawnCarryArmArena();
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        TickCarryArm(arm);
        var external = new Box(200, 100, 512, 448);
        engine.CameraConstraintsBox = external;
        player.Alive = false;
        TickCarryArm(arm);
        Assert.True(arm.MarkedToRemove);
        Assert.Equal(external, engine.CameraConstraintsBox);
        Assert.False(arm.GetInputOverlay(player).ReplaceInput);
    }

    [Fact]
    public void CarryArmSamplesExistingFadeAndDoesNotConsumeAnotherControllersTransition()
    {
        var (arm, _) = SpawnCarryArmArena();
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        var fade = new FadingControl();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, fade);
        fade.Start(XSharp.Graphics.Color.Black, 2, FadingFlags.COLORS, FadingFlags.NONE);
        TickCarryArm(arm, 3);
        Assert.Equal(CarryArmPhase.WaitForEntrance, arm.Encounter!.Phase);
        Assert.True(fade.Fading);
        fade.Reset();
        TickCarryArm(arm);
        Assert.Equal(CarryArmRequest.BeginEntrance, arm.Encounter.Request);
        arm.Kill();
        Assert.False(fade.Fading);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CarryArmStagesTwoVisiblePayloadsAndOneCeilingCapsuleBeforeUnlocking(bool nativeSlots)
    {
        var (arm, player) = SpawnCarryArmArena();
        var slots = nativeSlots ? EnableX3ProjectileSlots() : null;
        var encounter = Assert.IsType<CarryArmEncounter>(arm.Encounter);
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        TickCarryArm(arm, 241);
        Assert.Equal(CarryArmPhase.Deployed, encounter.Phase);
        Assert.Equal(1, player.Layer);
        Assert.False(arm.GetInputOverlay(player).ReplaceInput);
        TickCarryArm(arm, 136);
        Assert.Empty(engine.Entities.OfType<CarryArmPayload>());
        TickCarryArm(arm);
        CompleteSpawns();
        var first = Assert.Single(engine.Entities.OfType<CarryArmPayload>());
        Assert.False(first.SecondBay);
        Assert.Equal(2, first.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 48, first.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 18, first.Health);
        Assert.Equal(0x0C, first.NativeProjectileId);
        Assert.Equal(new Vector(0x1401, 0x4E2), first.Origin);
        Assert.False(first.Released);
        for (int i = 0; i < 320 && first.Origin != new Vector(0x14B0, 0x588); i++)
            TickCarryArm(first);
        TickCarryArm(first, 59);
        Assert.False(first.Released);
        TickCarryArm(first);
        Assert.Equal(new Vector(0x14B0, 0x588), first.Origin);
        Assert.True(first.Released);
        Assert.True(first.AcceptShots);
        TickCarryArm(arm, 256);
        CompleteSpawns();
        var second = Assert.Single(engine.Entities.OfType<CarryArmPayload>(), child => child.SecondBay);
        TickCarryArm(second, 360);
        Assert.Equal(new Vector(0x14E8, 0x588), second.Origin);
        Assert.True(second.Released);
        TickCarryArm(arm, 255);
        Assert.Empty(engine.Entities.OfType<MetaCapsule>());
        TickCarryArm(arm);
        CompleteSpawns();
        var capsule = Assert.Single(engine.Entities.OfType<MetaCapsule>());
        Assert.True(capsule.CeilingMounted);
        Assert.True(capsule.SingleUse);
        Assert.Equal(CarryArmEncounter.CapsuleOrigin, capsule.Origin);
        TickCarryArm(capsule, 36);
        var spark = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        if (nativeSlots)
        {
            Assert.Equal(5, slots!.FreeCount);
            Assert.Equal(0x1398, spark.CameraEventSlotAddress);
            CompleteSpawns();
            TickCarryArm(spark);
        }
        TickCarryArm(arm, 2400 - 649 + 1);
        Assert.Equal(CarryArmPhase.Deployed, encounter.Phase);
        Assert.Single(engine.Entities.OfType<MetaCapsule>());
        first.Kill();
        second.Kill();
        TickCarryArm(arm);
        Assert.Equal(CarryArmPhase.Deployed, encounter.Phase);
        capsule.Kill();
        TickCarryArm(arm);
        Assert.True(encounter.ExitProjectileActive);
        Assert.Equal(CarryArmPhase.Deployed, encounter.Phase);
        if (nativeSlots)
        {
            TickCarryArm(spark);
            TickCarryArm(arm);
            Assert.True(encounter.ExitProjectileActive);
            Assert.Equal(7, slots!.FreeCount);
            TickCarryArm(spark);
            Assert.Equal(8, slots.FreeCount);
        }
        else
            spark.Kill();
        TickCarryArm(arm);
        Assert.False(encounter.ExitProjectileActive);
        Assert.Equal(CarryArmPhase.WaitForPlayer, encounter.Phase);
        Assert.Equal(Keys.RIGHT, arm.GetInputOverlay(player).Held);
        player.Origin = (0x1430, 0x590);
        TickCarryArm(arm);
        Assert.Equal(CarryArmPhase.Raising, encounter.Phase);
        Assert.Equal(0, player.Layer);
        TickCarryArm(arm, 189 + 1 + 96 + 60 + 1);
        Assert.Equal(CarryArmRequest.UnlockArena, encounter.Request);
        Assert.Equal((FixedSingle) 0x0C00, engine.CameraConstraintsBox.Left);
        Assert.Equal((FixedSingle) 0x1700, engine.CameraConstraintsBox.Right);
        TickCarryArm(arm, 120);
        Assert.True(arm.MarkedToRemove);
        Assert.False(arm.GetInputOverlay(player).ReplaceInput);
        Assert.Equal((FixedSingle) 0x400, engine.CameraConstraintsBox.Top);
        Assert.Equal((FixedSingle) 0x700, engine.CameraConstraintsBox.Bottom);
    }
}
