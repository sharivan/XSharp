using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (BackgroundFollow Follow, Func<int, int, bool> StepVisible) PrepareGreenhouseTransition()
    {
        PrepareEventSpawning();
        var player = Target();
        var follow = SpawnTestController<BackgroundFollow>();
        follow.TargetName = "greenhouse_background";
        var type = typeof(BackgroundTransition);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var marker = engine.Entities.Create<BackgroundTransition>(new
        {
            Origin = new Vector(1920, 640),
            Target = follow.TargetName,
            MinimumX = 1728,
            FirstX = 2128,
            SecondX = 2704,
            MaximumX = 3008,
            MaximumY = 1024,
            HiddenTicks = 20,
            FirstPage = new Vector(0, 1280),
            SecondPage = new Vector(256, 1280),
            RisePixels = 256,
            RiseStep = 16
        }).Target;
        marker.Spawn();
        FinishSpawn(marker);

        bool StepVisible(int x, int y)
        {
            player.Origin = (x, y);
            StepScenery(follow);
            StepScenery(marker);
            return ((IBackgroundScrollSource) follow).BackgroundVisible;
        }
        return (follow, StepVisible);
    }

    private (BackgroundFollow Follow, BackgroundTransition Marker, Action<int> Scan)
        LoadBackgroundEntrance(int stage, int x, int y, string game = "X2", bool nativeSource = false)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        _ = Target();
        using var zip = OpenCameraPackage(stage.ToString("D2"), game);
        using var native = zip.GetEntry("events/native.json")!.Open();
        using var events = JsonDocument.Parse(native);
        using var stream = zip.GetEntry("entities/entities.json")!.Open();
        using var entities = JsonDocument.Parse(stream);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        fixture["level.json"]["stageId"] = stage;
        if (nativeSource)
        {
            using var metadata = zip.GetEntry("level.json")!.Open();
            using var level = JsonDocument.Parse(metadata);
            foreach (string field in new[] { "id", "sourceSha1" })
                fixture["level.json"][field] = level.RootElement.GetProperty(field).GetString();
            fixture["level.json"]["nativeControllers"] = true;
        }
        int[] selectors = (game, stage) switch
        {
            ("X1", 5) => [3],
            ("X1", 6) => [13],
            ("X2", 2) => [12],
            ("X2", 7) => [14, 15],
            _ => throw new ArgumentOutOfRangeException(nameof(stage))
        };
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(events.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 2 && selectors.Contains(row.GetProperty("id").GetInt32())).ToArray())!;
        fixture["entities/entities.json"] = JsonSerializer.SerializeToNode(entities.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("ClassName").GetString() is "env_background_follow" or "env_background_transition")
            .OrderBy(row => y == 896 && row.GetProperty("ClassName").GetString() == "env_background_follow").ToArray())!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        foreach (var type in new[] { typeof(BackgroundTransition), typeof(BackgroundFollow) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var follow = Assert.Single(engine.Entities.OfType<BackgroundFollow>());
        var placements = engine.Entities.OfType<BackgroundTransition>().ToArray();
        Assert.Equal(stage switch { 6 => 1, 7 => 3, _ => 2 }, placements.Length);
        var marker = Assert.Single(placements.Where(e => e.Origin.Y == y));
        Assert.True(marker.SpawnOnNear && marker.SpawnOnCameraColumn && !marker.Respawnable);
        Assert.Equal(new Vector(x, y), marker.ProximitySpawnOrigin);
        Assert.Equal(stage switch
        {
            2 => "greenhouse_background",
            5 => "airport_background",
            6 => "power_plant_background",
            _ => "desert_background"
        }, follow.TargetName);
        Assert.Equal(follow.TargetName, marker.Target);
        engine.CompleteGameplaySpawns();
        Assert.True(follow.ControllerPriority < marker.ControllerPriority);

        void Scan(int left)
        {
            engine.Camera.SetOrigin(left + 128, y, false);
            scanner.OnCameraUpdated();
        }
        // The upper airport marker is sixteen pixels into its 32-pixel column.
        int enteringLeft = (x & ~31) - 256;
        Scan(enteringLeft - 1);
        Assert.False(marker.Spawning);
        Scan(enteringLeft);
        Assert.True(marker.Spawning);
        Assert.Equal(game == "X1" ? 0x1D08 : 0x1D18, marker.CameraEventSlotAddress);
        Assert.Single(placements.Where(e => e.Spawning));
        engine.CompleteGameplaySpawns();
        return (follow, marker, Scan);
    }

    private void AdvanceBackgroundEntrance(BackgroundFollow follow, BackgroundTransition marker)
    {
        follow.PreThink();
        marker.PreThink();
        engine.AdvanceAfterCameraControllers(false);
    }

    [Theory]
    [InlineData(640)]
    [InlineData(896)]
    public void X2BackgroundTransitionRoundTripsEachEntranceAndReservesAController(int y)
    {
        var (follow, marker, Scan) = LoadBackgroundEntrance(2, 1920, y);
        var player = engine.Player;
        player.Origin = (2128, y);
        AdvanceBackgroundEntrance(follow, marker);
        Assert.False(follow.BackgroundVisible);
        Assert.Equal(new Vector(0, 1280), follow.BackgroundCameraPosition);
        AdvanceBackgroundEntrance(follow, marker);
        Assert.Equal(new Vector(0, 1536), follow.BackgroundCameraPosition);
        player.Origin = (1727, y);
        StepScenery(marker);
        Assert.True(marker.MarkedToRemove && marker.KilledOnOffscreen);
        FinishRemoval(marker);
        Scan(1663);
        Scan(1664);
        Assert.True(marker.Spawning);
        FinishSpawn(marker);
        player.Origin = (3008, 1024);
        StepScenery(marker);
        Assert.False(marker.MarkedToRemove);
        player.Origin = (3008, 1023);
        StepScenery(marker);
        Assert.True(marker.MarkedToRemove && !marker.KilledOnOffscreen);
        FinishRemoval(marker);
        Scan(1663);
        Scan(1664);
        Assert.False(marker.Spawning);
    }

    [Theory]
    [InlineData(1536, 4784, 1600, 1152)]
    [InlineData(1696, 5312, 5935, 1152)]
    [InlineData(6112, 384, 0, 256)]
    public void X2BackgroundTransitionDesertHoldsSecondPageAfterBothRises(int x, int y, int playerX, int playerY)
    {
        var (follow, marker, _) = LoadBackgroundEntrance(7, x, y);
        engine.Player.Origin = (playerX, playerY);
        for (int tick = 0; tick <= 34; tick++)
        {
            AdvanceBackgroundEntrance(follow, marker);
            Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
            Assert.Equal(tick == 34, follow.BackgroundVisible);
            int riseTick = tick % 17;
            int height = riseTick == 0 ? 0 : 256 - (riseTick - 1) * 16;
            Assert.Equal(new Vector(tick < 17 ? 0 : 256, 256 + height), follow.BackgroundCameraPosition);
        }
        Assert.False(marker.MarkedToRemove);
        if (marker.BandMode == BackgroundBandMode.Horizontal)
        {
            engine.Player.Origin = (playerX, 1151);
            AdvanceBackgroundEntrance(follow, marker);
            Assert.True(marker.MarkedToRemove && !marker.KilledOnOffscreen);
            Assert.True(follow.BackgroundVisible);
            Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
            Assert.Equal(new Vector(256, 256), follow.BackgroundCameraPosition);
        }
    }

    [Theory]
    [InlineData(1536, 4784, 1599, 1152, false)]
    [InlineData(1696, 5312, 5936, 1152, false)]
    [InlineData(6112, 384, 2000, 255, true)]
    public void X2BackgroundTransitionDesertInterruptionHandlesPendingRiseByAxis(
        int x, int y, int outerX, int outerY, bool keepsRise)
    {
        var (follow, marker, _) = LoadBackgroundEntrance(7, x, y);
        engine.Player.Origin = (1600, 1152);
        AdvanceBackgroundEntrance(follow, marker);
        Assert.Equal(new Vector(0, 256), follow.BackgroundCameraPosition);
        engine.Player.Origin = (outerX, outerY);
        AdvanceBackgroundEntrance(follow, marker);
        Assert.False(follow.BackgroundVisible);
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        var anchor = new Vector(8, 12);
        follow.ApplyCameraAnchor(anchor);
        Assert.Equal(keepsRise ? new Vector(0, 512) : engine.Camera.LeftTop.RoundToFloor() + anchor,
            follow.BackgroundCameraPosition);
        for (int tick = 1; tick <= 20; tick++)
        {
            AdvanceBackgroundEntrance(follow, marker);
            Assert.Equal(tick == 20, follow.BackgroundVisible);
        }
        Assert.False(marker.MarkedToRemove);
    }

    private static byte[] X2TrackingPage(byte stage)
    {
        var ram = new byte[8192];
        ram[0xD0] = ram[0x9D9] = 2;
        ram[0xD1] = ram[0xD2] = 4;
        ram[0x1FAD] = stage;
        ram[0x1E99] = 2;
        ram[0x1E9D] = 244;
        ram[0x1E9E] = 1;
        ram[0x1EA0] = 143;
        ram[0x1EA2] = 240;
        ram[0x1EA3] = 255;
        ram[0x1EA4] = 7;
        return ram;
    }

    [Theory]
    [InlineData(2, 1920, 640)]
    [InlineData(7, 1536, 4784)]
    public void X2BackgroundTransitionRestoresTheSelectedTrackingPageOnce(byte stage, int x, int y)
    {
        var (follow, _, _) = LoadBackgroundEntrance(stage, x, y, nativeSource: true);
        var ram = X2TrackingPage(stage);
        engine.RestoreX2Scenery(ram);
        Array.Clear(ram);
        Assert.False(follow.X2CheckpointTracking);
        Assert.Equal(new Vector(500, 143), follow.BackgroundCameraPosition);
        Assert.Equal(new Vector(-16, 7), follow.Offset);
        engine.Camera.SetOrigin(new Vector(1256, 384), false);
        StepScenery(follow);
        Assert.Equal(new Vector(516, 135), follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2BackgroundTransitionRecognizesAnAllocatedReadyTask(bool allocated)
    {
        var (follow, _, _) = LoadBackgroundEntrance(2, 1920, 640, nativeSource: true);
        var original = follow.BackgroundCameraPosition;
        var ram = X2TrackingPage(2);
        ram[0x9D9] = 0;
        ram[0xD2] = 2;
        ram[0xD3] = 1;
        ram[0x1CF8] = allocated ? (byte)1 : (byte)0;
        ram[0x1D02] = 10;
        engine.RestoreX2Scenery(ram);
        Assert.Equal(allocated ? new Vector(500, 143) : original, follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(0xD3)]
    [InlineData(0x9D9)]
    [InlineData(0x1EAA)]
    [InlineData(0x1F3A)]
    [InlineData(0x1E99)]
    public void X2BackgroundTransitionSkipsAnInactiveOrInterruptedPage(int address)
    {
        var (follow, _, _) = LoadBackgroundEntrance(2, 1920, 896, nativeSource: true);
        var original = follow.BackgroundCameraPosition;
        var ram = X2TrackingPage(2);
        ram[address] ^= 1;
        engine.RestoreX2Scenery(ram);
        Assert.Equal(original, follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2BackgroundTransitionSkipsAnUnverifiedOrOverriddenOwner(bool scripted)
    {
        var (follow, _, _) = LoadBackgroundEntrance(2, 1920, 640, nativeSource: scripted);
        var original = follow.BackgroundCameraPosition;
        if (scripted) SpawnTestController<BackgroundScroll>();
        engine.RestoreX2Scenery(X2TrackingPage(2));
        Assert.Equal(original, follow.BackgroundCameraPosition);
    }

    [Fact]
    public void X2BackgroundTransitionDesertChecksDuplicatesByAxisBeforeRetiringAboveTheGate()
    {
        var (follow, first, _) = LoadBackgroundEntrance(7, 1536, 4784);
        var vertical = SpawnTestController<BackgroundTransition>();
        vertical.Target = follow.TargetName;
        vertical.BandMode = BackgroundBandMode.Vertical;
        vertical.MinimumY = 256;
        vertical.FirstPage = new Vector(0, 256);
        engine.Player.Origin = (1000, 1152);
        StepScenery(first);
        StepScenery(vertical);
        Assert.False(first.MarkedToRemove || vertical.MarkedToRemove);
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
        var duplicate = SpawnTestController<BackgroundTransition>();
        duplicate.Target = follow.TargetName;
        duplicate.BandMode = BackgroundBandMode.Horizontal;
        duplicate.MinimumY = 1152;
        engine.Player.Origin = (1000, 1151);
        StepScenery(duplicate);
        Assert.True(duplicate.MarkedToRemove && duplicate.KilledOnOffscreen);
        StepScenery(first);
        Assert.True(first.MarkedToRemove && !first.KilledOnOffscreen);
        Assert.False(vertical.MarkedToRemove);
    }

    [Fact]
    public void X2BackgroundTransitionDuplicateRetiresBeforeTheFirstAction()
    {
        PrepareEventSpawning();
        var player = Target();
        var follow = SpawnTestController<BackgroundFollow>();
        follow.TargetName = "receiver";
        var first = SpawnTestController<BackgroundTransition>();
        var second = SpawnTestController<BackgroundTransition>();
        foreach (var marker in new[] { first, second })
        {
            marker.Target = follow.TargetName;
            marker.MaximumX = marker.MaximumY = 1024;
            marker.FirstX = 200;
            marker.SecondX = 400;
        }
        player.Origin = (300, 100);
        StepScenery(first);
        Assert.True(first.MarkedToRemove && first.KilledOnOffscreen);
        Assert.True(follow.BackgroundVisible);
        StepScenery(second);
        Assert.False(second.MarkedToRemove);
        Assert.False(follow.BackgroundVisible);
    }

    [Theory]
    [InlineData(2128)]
    [InlineData(2703)]
    public void X2BackgroundTransitionHidesBothPageRisesThenHoldsTheSecondPage(int x)
    {
        var (follow, stepVisible) = PrepareGreenhouseTransition();
        foreach (int pageX in new[] { 0, 256 })
        {
            // The marker requests each page on ticks 0 and 17. The receiver starts rising one tick later.
            Assert.False(stepVisible(x, 1023));
            Assert.Equal(new Vector(pageX, 1280), follow.BackgroundCameraPosition);
            for (int y = 1536; y > 1280; y -= 16)
            {
                Assert.False(stepVisible(x, 1023));
                Assert.Equal(new Vector(pageX, y), follow.BackgroundCameraPosition);
            }
        }
        Assert.True(stepVisible(x, 1023));
        Assert.Equal(new Vector(256, 1280), follow.BackgroundCameraPosition);
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
        engine.Camera.SetOrigin(320, 192, false);
        Assert.True(stepVisible(x, 1023));
        Assert.Equal(new Vector(256, 1280), follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(1728, 1024)]
    [InlineData(2127, 1023)]
    [InlineData(2704, 1023)]
    [InlineData(3007, 1023)]
    [InlineData(2128, 1024)] // A rejected first crossing leaves the initial outer action running.
    public void X2BackgroundTransitionOuterActionHidesForTwentyTicksWithoutRetriggering(int x, int entryY)
    {
        var (follow, stepVisible) = PrepareGreenhouseTransition();
        Assert.False(stepVisible(x, entryY));
        for (int tick = 1; tick < 20; tick++)
            Assert.False(stepVisible(x, 1023));
        Assert.True(stepVisible(x, 1023));
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.True(stepVisible(x, 1023));
    }

    [Fact]
    public void X2BackgroundTransitionRejectedRightCrossingKeepsTheRiseAndRemembersTheBand()
    {
        var (follow, stepVisible) = PrepareGreenhouseTransition();
        for (int tick = 0; tick < 8; tick++)
            Assert.False(stepVisible(2703, 1023));
        Assert.False(stepVisible(2704, 1024));
        for (int tick = 9; tick < 34; tick++)
            Assert.False(stepVisible(2704, 1023));
        Assert.True(stepVisible(2704, 1023));
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
        Assert.Equal(new Vector(256, 1280), follow.BackgroundCameraPosition);
        Assert.False(stepVisible(2703, 1023));
        Assert.Equal(new Vector(0, 1280), follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(2127, 1024)]
    [InlineData(2704, 1023)]
    public void X2BackgroundTransitionOuterCrossingInterruptsRiseAndReentryRestartsIt(int x, int y)
    {
        var (follow, stepVisible) = PrepareGreenhouseTransition();
        Assert.False(stepVisible(2128, 1023));
        Assert.False(stepVisible(2128, 1023));
        Assert.False(stepVisible(x, y));
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.Equal(new Vector(0, 1520), follow.BackgroundCameraPosition);
        // The camera's top left is (0, 0). Half tracking corrects the large Y gap on its next update.
        Assert.False(stepVisible(x, y));
        Assert.Equal(new Vector(0, 256), follow.BackgroundCameraPosition);
        Assert.False(stepVisible(2128, 1023));
        Assert.Equal(new Vector(0, 1280), follow.BackgroundCameraPosition);
        for (int tick = 1; tick < 34; tick++)
            Assert.False(stepVisible(2128, 1023));
        Assert.True(stepVisible(2128, 1023));
        Assert.Equal(new Vector(256, 1280), follow.BackgroundCameraPosition);
    }

    [Fact]
    public void X2BackgroundTransitionSkippingTheMiddleBandRestartsTheOuterCountdown()
    {
        var (follow, stepVisible) = PrepareGreenhouseTransition();
        for (int tick = 0; tick < 19; tick++)
            Assert.False(stepVisible(2127, 1023));
        for (int tick = 0; tick < 20; tick++)
            Assert.False(stepVisible(2704, 1023));
        Assert.True(stepVisible(2704, 1023));
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
    }
}
