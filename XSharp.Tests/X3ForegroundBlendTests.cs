using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX3ForegroundBlend(bool exported, bool native = true, bool highBit = true,
        int minimum = 0x0400, int maximum = 0x07F0)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        foreach (var type in new[] { typeof(ForegroundBlend), typeof(CameraLockTrigger), typeof(X3CameraBoundsController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };

        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = 4;
        fixture["level.json"]["nativeControllers"] = native;
        using var zip = OpenCameraPackage("04");
        using var eventsStream = zip.GetEntry("events/native.json")!.Open();
        using var events = JsonDocument.Parse(eventsStream);
        var markers = events.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 2 && row.GetProperty("id").GetInt32() == 8 &&
            (highBit || row.GetProperty("subtype").GetInt32() == 0)).ToArray();
        Assert.Equal(highBit ? 2 : 1, markers.Length);
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(markers)!;
        using var entitiesStream = zip.GetEntry("entities/entities.json")!.Open();
        using var entries = JsonDocument.Parse(entitiesStream);
        var locks = entries.RootElement.EnumerateArray().Where(row =>
        {
            if (row.GetProperty("ClassName").GetString() != "trigger_camera_lock") return false;
            var props = row.GetProperty("Properties");
            var box = props.TryGetProperty("boundingBox", out var bounds) ? bounds : props.GetProperty("boudingBox");
            return JsonLevelLoader.Bounds(box).Origin + JsonLevelLoader.Position(props.GetProperty("CameraEntryOffset"))
                == new Vector(1152, 1920);
        }).ToArray();
        Assert.Equal(2, locks.Length);
        var rows = fixture["entities/entities.json"].AsArray();
        rows.Clear();
        rows.Add(JsonSerializer.SerializeToNode(locks[0]));
        if (exported)
            rows.Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = "env_foreground_blend",
                Properties = new
                {
                    origin = new { x = 1152, y = 1920 }, MinimumPlayerX = minimum, MaximumPlayerX = maximum,
                    SpawnOnNear = true, SpawnOnCameraColumn = true, Respawnable = true, KillOnOffscreen = false
                }
            }));
        rows.Add(JsonSerializer.SerializeToNode(locks[1]));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
    }

    private static void TickForegroundBlend(ForegroundBlend blend)
    {
        blend.PreThink();
        blend.DoFrame();
        blend.PostThink();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3ForegroundBlendAdmitsBetweenBothLocksAndTracksPlayerXOnly(bool exported)
    {
        PrepareX3ForegroundBlend(exported);
        var player = Target();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var blend = Assert.Single(engine.Entities.OfType<ForegroundBlend>());
        Assert.Equal(new Vector(1152, 1920), blend.Origin);
        player.Origin = (1024, 1920);
        engine.Camera.SetOrigin(895 + 128, 1792 + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(blend.Spawning || blend.Active);
        engine.Camera.SetOrigin(896 + 128, 1792 + 128, false);
        scanner.OnCameraUpdated();
        Assert.True(blend.Spawning);
        Assert.Equal(0x1D28, blend.CameraEventSlotAddress);
        Assert.Equal(new ushort[] { 0x1D18, 0x1D38 },
            engine.Entities.OfType<CameraLockTrigger>().Select(e => e.CameraEventSlotAddress).Order().ToArray());
        FinishSpawn(blend);
        TickForegroundBlend(blend);
        Assert.True(blend.Active);
        Assert.False(blend.DisplayedActive);
        Assert.False(blend.BlendUpperBackground);

        engine.Camera.SetOrigin(1920, 384, false);
        player.Origin = (2031, 384);
        TickForegroundBlend(blend);
        Assert.True(blend.Active);
        Assert.True(blend.DisplayedActive);
        Assert.False(blend.MarkedToRemove);
        player.Origin = (2032, 384);
        TickForegroundBlend(blend);
        Assert.False(blend.Active);
        Assert.True(blend.MarkedToRemove && blend.KilledOnOffscreen);
        Assert.True(blend.DisplayedActive);
        FinishRemoval(blend);
        Assert.False(blend.DisplayedActive);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3ForegroundBlendKeepsItsSlotAcrossTheRoomPanelUntilTheReleasePass(bool exported)
    {
        PrepareX3ForegroundBlend(exported);
        var player = Target();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var blend = Assert.Single(engine.Entities.OfType<ForegroundBlend>());
        player.Origin = (1025, 1919);
        engine.Camera.SetOrigin(897 + 128, 1792 + 128, false);
        scanner.OnCameraUpdated();
        FinishSpawn(blend);
        TickForegroundBlend(blend);
        Assert.True(blend.Active);
        Assert.Equal(0x1D28, blend.CameraEventSlotAddress);

        // The player passes the right edge long before the panel finishes.
        player.StartBossDoorCrossing(holdCameraTriggers: true);
        foreach (int x in new[] { 2021, 2031, 2032 }.Concat(Enumerable.Repeat(2075, 187)))
        {
            player.Origin = (x, x < 2075 ? 623 : 687);
            TickForegroundBlend(blend);
            Assert.True(blend.Active && !blend.MarkedToRemove, $"Premature release at X={x}");
            Assert.True(blend.DisplayedActive);
            Assert.Equal(0x1D28, blend.CameraEventSlotAddress);
        }

        // Closing ends in the door sprite's post-think, before the late
        // controllers. The player may remain locked past this point.
        blend.PreThink();
        if (!blend.UpdateAfterCamera) blend.DoFrame();
        player.RestoreRoomExitSpeed(0);
        Assert.True(player.CrossingBossDoor && !player.DoorHoldsCameraTriggers);
        engine.AdvanceAfterCameraControllers(spritesFrozen: true);
        blend.PostThink();
        Assert.False(blend.Active);
        Assert.True(blend.MarkedToRemove && blend.KilledOnOffscreen);
        Assert.Equal(0, blend.CameraEventSlotAddress);
        Assert.True(blend.DisplayedActive);
        FinishRemoval(blend);
        Assert.False(blend.DisplayedActive);
    }

    [Fact]
    public void X3ForegroundBlendRejectedOnFirstTickRequiresAnotherCameraAdmission()
    {
        PrepareX3ForegroundBlend(false);
        var player = Target();
        player.Origin = (1023, 1920);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var blend = Assert.Single(engine.Entities.OfType<ForegroundBlend>());
        engine.Camera.SetOrigin(896 + 128, 1792 + 128, false);
        scanner.OnCameraUpdated();
        FinishSpawn(blend);
        TickForegroundBlend(blend);
        Assert.False(blend.Active);
        Assert.False(blend.DisplayedActive);
        Assert.True(blend.MarkedToRemove && blend.KilledOnOffscreen);
        FinishRemoval(blend);
        player.Origin = (1024, 1920);
        scanner.OnCameraUpdated();
        Assert.False(blend.Spawning);
        engine.Camera.SetOrigin(895 + 128, 1792 + 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(896 + 128, 1792 + 128, false);
        scanner.OnCameraUpdated();
        Assert.True(blend.Spawning);
        FinishSpawn(blend);
        TickForegroundBlend(blend);
        Assert.True(blend.Active);
        Assert.False(blend.DisplayedActive);
        TickForegroundBlend(blend);
        Assert.True(blend.DisplayedActive);
        blend.Kill();
        Assert.False(blend.DisplayedActive);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void X3ForegroundBlendLegacyRecoveryRequiresNativeControllersAndTheHighBit(bool native, bool highBit)
    {
        PrepareX3ForegroundBlend(false, native, highBit);
        Assert.Empty(engine.Entities.OfType<ForegroundBlend>());
    }

    [Fact]
    public void X3ForegroundBlendAuthoredIntervalTakesPrecedenceOverLegacyLimits()
    {
        PrepareX3ForegroundBlend(true, minimum: 1100, maximum: 1600);
        var blend = Assert.Single(engine.Entities.OfType<ForegroundBlend>());
        Assert.Equal((1100, 1600), (blend.MinimumPlayerX, blend.MaximumPlayerX));
    }

    [Fact]
    public void ForegroundBlendWithoutAnIntervalKeepsItsCrossingInputs()
    {
        PrepareEventSpawning();
        Target().Origin = (1023, 128);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(ForegroundBlend).AssemblyQualifiedName!] =
            new(typeof(ForegroundBlend)) { Called = true };
        var blend = engine.Entities.Create<ForegroundBlend>(null).Target;
        blend.Spawn();
        FinishSpawn(blend);
        blend.StartBlend();
        Assert.True(blend.DisplayedActive);
        Assert.False(blend.UpdateAfterCamera);
        TickForegroundBlend(blend);
        Assert.True(blend.Active);
        blend.StopBlend();
        Assert.False(blend.DisplayedActive);
        TickForegroundBlend(blend);
        Assert.False(blend.Active || blend.MarkedToRemove);
    }
}
