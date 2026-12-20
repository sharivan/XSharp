using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Engine.Stages;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class StageClockProbe : LogicalEntity, ILogicClockSource
    {
        public byte LogicCounter { get; set; }
    }

    private static void StepScenery(Entity controller)
    {
        controller.PreThink();
        controller.DoFrame();
    }

    [Fact]
    public void StageEffectsMenuCannotReplaceGameplayScrollOrReceiveItsCrossings()
    {
        PrepareEventSpawning();
        var player = Target();
        var menu = engine.Stage.CreateLayout("settings");
        var menuScroll = SpawnTestController<BackgroundScroll>();
        var menuFollow = SpawnTestController<BackgroundFollow>();
        var menuBlend = SpawnTestController<ForegroundBlend>();
        menu.Attach(menuScroll);
        menu.Attach(menuFollow);
        menu.Attach(menuBlend);
        var follow = SpawnTestController<BackgroundFollow>();
        var blend = SpawnTestController<ForegroundBlend>();
        var line = SpawnTestController<BackgroundScrollTrigger>();
        var tint = SpawnTestController<ForegroundBlendTrigger>();
        line.Origin = tint.Origin = (100, 100);
        line.ForwardMode = BackgroundFollowMode.Full;
        line.ForwardOffset = (16, 32);
        foreach (int x in new[] { 99, 100 })
        {
            player.Origin = (x, 100);
            StepScenery(line);
            StepScenery(tint);
        }
        Assert.Equal(BackgroundFollowMode.Full, follow.Mode);
        Assert.True(blend.Active);
        Assert.Equal(BackgroundFollowMode.Half, menuFollow.Mode);
        Assert.False(menuBlend.Active);
        Assert.Same(follow, BackgroundLayout.FindScroll());
        menu.Detach(menuScroll);
        Assert.Same(menuScroll, BackgroundLayout.FindScroll());
        menuScroll.Disable();
        Assert.Same(follow, BackgroundLayout.FindScroll());
    }

    [Fact]
    public void StageEffectsMenuCrossingCannotObserveGameplayPlayer()
    {
        PrepareEventSpawning();
        var player = Target();
        var follow = SpawnTestController<BackgroundFollow>();
        var line = SpawnTestController<BackgroundScrollTrigger>();
        line.Origin = (100, 100);
        line.ForwardMode = BackgroundFollowMode.Full;
        engine.Stage.CreateLayout("settings").Attach(line);
        foreach (int x in new[] { 99, 100 })
        {
            player.Origin = (x, 100);
            StepScenery(line);
        }
        Assert.Null(line.LastObservedSide(player));
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
    }

    [Fact]
    public void StageEffectsSpawnCommandsOverrideDefaultsWithoutAnExtraShakeDraw()
    {
        PrepareEventSpawning();
        var shake = SpawnTestController<ScreenShake>();
        shake.DurationVariationMask = 31;
        shake.StartOnSpawn = true;
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        shake.SpawnEvent += _ => shake.StopShake();
        shake.Spawn();
        FinishSpawn(shake);
        StepScenery(shake);
        StepScenery(shake);
        Assert.Equal(Vector.NULL_VECTOR, shake.CameraShakeOffset);
        Assert.Equal(1, draws);

        var manual = SpawnTestController<ScreenShake>();
        manual.SpawnEvent += _ => manual.StartShake();
        manual.Spawn();
        FinishSpawn(manual);
        StepScenery(manual);
        StepScenery(manual);
        Assert.Equal(manual.Amplitude, manual.CameraShakeOffset);
    }

    [Fact]
    public void StageEffectsMenuIntroAndGroupDoNotClaimTheMap()
    {
        PrepareCheckpointTrigger(null, 0);
        var menu = engine.Stage.CreateLayout("settings");
        var intro = SpawnTestController<CameraIntro>();
        menu.Attach(intro);
        Assert.False(intro.TryBegin());
        var menuGroup = SpawnTestController<CameraGroup>();
        menu.Attach(menuGroup);
        var group = SpawnTestController<CameraGroup>();
        menuGroup.Members = group.Members = "test";
        Assert.True(group.CanSpawnFromProximity());
    }

    [Fact]
    public void StageEffectsMenuPaletteCannotSuppressTheSameMapProgram()
    {
        PrepareEventSpawning();
        var menu = engine.Stage.CreateLayout("settings");
        var copy = SpawnTestController<PaletteAnimation>();
        menu.Attach(copy);
        var program = SpawnTestController<PaletteAnimation>();
        Assert.False(program.MarkedToRemove);
        var duplicate = SpawnTestController<PaletteAnimation>();
        Assert.True(duplicate.MarkedToRemove);
    }

    [Fact]
    public void StageEffectsGatorControllersMatchCapturedScrollAndShakeWithAnIndependentMenuClock()
    {
        PrepareEventSpawning();
        var player = Target();
        var other = SpawnTestController<StageClockProbe>();
        other.LogicCounter = 1;
        engine.Stage.CreateLayout("settings").Attach(other);
        var clock = SpawnTestController<StageClockProbe>();
        foreach (var type in new[] { typeof(BackgroundScroll), typeof(ScreenShake) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };

        var root = NativeLevelAnimationTests.Root;
        using var level = ZipFile.OpenRead(Path.Combine(root, "XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel"));
        using var json = JsonDocument.Parse(level.GetEntry("entities/entities.json")!.Open());
        var fixture = LevelPackageTests.Fixture();
        var placements = fixture["entities/entities.json"].AsArray();
        foreach (var item in json.RootElement.EnumerateArray())
            if (item.GetProperty("ClassName").GetString() is "env_background_scroll" or "env_shake")
                placements.Add(JsonSerializer.SerializeToNode(item));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var load in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) load(engine);
        var scroll = Assert.Single(engine.Entities.OfType<BackgroundScroll>());
        var shake = Assert.Single(engine.Entities.OfType<ScreenShake>());
        Assert.False(scroll.UpdateAfterCamera);
        Assert.False(shake.ShakeBackground);

        int requests = 0, frames = 0;
        engine.RNG.Advanced += (_, _) => requests++;
        foreach (var line in File.ReadLines(Path.Combine(root, "docs/parity/native-level-animation/gator-presentation.csv")).Skip(1))
        {
            var row = line.Split(',').Select(int.Parse).ToArray();
            player.Origin = (row[2], 600);
            clock.LogicCounter = (byte)row[1];
            if (frames++ == 0)
            {
                engine.Camera.SetOrigin(128, row[3] + 128, false);
                FinishSpawn(scroll);
                FinishSpawn(shake);
            }
            else if (row[10] == 0)
            {
                // Only the requested duration was captured. Supply its five low
                // RNG bits independently of the unobserved actor draw schedule.
                if (row[9] != 0) engine.RNG.UpdateSeed((ushort)(row[9] - 32));
                StepScenery(scroll);
                StepScenery(shake);
                engine.Camera.SetOrigin(128, row[3] + 128, false);
            }
            Assert.Equal(new Vector(row[4], row[5]), scroll.BackgroundCameraPosition);
            Assert.Equal(new Vector(row[6] != 0 && row[8] < 128 ? 2 : 0, 0), shake.CameraShakeOffset);
        }
        Assert.Equal(1058, frames);
        Assert.Equal(16, requests);
        clock.LogicCounter = 0;
        player.Origin = (3840, 600);
        StepScenery(shake);
        Assert.Equal(16, requests);
    }

    [Fact]
    public void StageEffectsMenuPaletteUpdatesItsClockWithoutRecoloringTheStage()
    {
        PrepareEventSpawning();
        Target().Origin = (3000, 200);
        var palette = new AnimationPalette();
        engine.ForegroundPalette = engine.BackgroundPalette = palette;
        var controller = StagePalette();
        var menu = engine.Stage.CreateLayout("settings");
        var tiles = Assert.IsType<InterfaceTileLayout>(menu.Tiles);
        var privatePalette = new AnimationPalette();
        tiles.PreparedPalette = privatePalette;
        menu.Attach(controller);
        TickPalette(controller);
        Assert.NotEqual(default, privatePalette.GetColor(1));
        Assert.Equal(default, palette.GetColor(1));
        Assert.Equal(4, controller.Remaining);
        tiles.ResourceSource = InterfaceTileResources.GameplayForeground;
        TickPalette(controller);
        Assert.Equal(default, palette.GetColor(1));
        menu.Detach(controller);
        TickPalette(controller);
        Assert.NotEqual(default, palette.GetColor(1));
        Assert.Equal(2, controller.Remaining);
    }

    [Fact]
    public void StageEffectsMapScanDoesNotConsumeAnInterfaceCheckpointOrItsSlot()
    {
        engine.UseOriginalObjectSlots = true;
        var marker = PrepareCheckpointTrigger(1, 0, 3649, 384);
        var menu = engine.Stage.CreateLayout("settings");
        menu.Attach(marker);
        engine.Camera.SetOrigin(3649, 384, false);
        var scan = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scan.OnCameraUpdated();
        Assert.False(marker.Spawning);
        Assert.Equal(0, marker.CameraEventSlotAddress);
        menu.Detach(marker);
        scan.RestartScan();
        Assert.True(marker.Spawning);
        Assert.Equal(0x1D08, marker.CameraEventSlotAddress); // No earlier controller slots reserved.
    }

    [Fact]
    public void StageEffectsInactiveLayoutCannotClaimCheckpointOrDynamicPropertySide()
    {
        PrepareCheckpointTrigger(null, 0);
        var menu = engine.Stage.CreateLayout("settings");
        var marker = SpawnTestController<CheckpointTriggerOnce>();
        marker.Checkpoint = engine.Checkpoints[1];
        marker.Activation = CheckpointActivation.PastX;
        marker.Origin = (100, 100);
        var splitter = SpawnTestController<ChangeDynamicPropertyTrigger>();
        splitter.SpawnOnNear = true;
        splitter.Origin = (100, 100);
        menu.Attach(marker);
        menu.Attach(splitter);
        StepScenery(marker);
        StepScenery(splitter);
        Assert.False(marker.Triggered);
        Assert.Null(splitter.LastObservedSide(engine.Player));
        menu.Detach(marker);
        menu.Detach(splitter);
        StepScenery(marker);
        StepScenery(splitter);
        Assert.True(marker.Triggered);
        Assert.Equal(SplitterTriggerDirection.FORWARD, splitter.LastObservedSide(engine.Player));
    }
}
