using System.Text.Json;
using XSharp.Engine;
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
    private CameraLockTrigger[] PrepareIntroLocks(bool nativeSlots = true, bool nativeEvents = true)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = nativeSlots;
        foreach (var type in new[] { typeof(CameraLockTrigger), typeof(HighwayLight), typeof(ChangeDynamicPropertyTrigger) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 0;
        var entities = fixture["entities/entities.json"].AsArray();
        entities.Clear();
        foreach (int left in new[] { 2496, 2560 })
            entities.Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = "trigger_camera_lock", Properties = new
                {
                    boudingBox = new { origin = new { x = left, y = 256 }, mins = new { x = 0, y = 0 }, maxs = new { x = 63, y = 144 } },
                    extensions = Array.Empty<object>(), MaximumY = left == 2496 ? 480 : 736
                }
            }));
        if (nativeEvents)
            fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[]
            {
                new { type = 2, id = 0, subtype = 0, x = 2528, y = 328 },
                new { type = 2, id = 0, subtype = 1, x = 2592, y = 328 }
            })!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        engine.Entities.Create<HighwayLight>().Target.Spawn();
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        return engine.Entities.OfType<CameraLockTrigger>().OrderBy(t => t.Origin.X.Floor()).ToArray();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void X1IntroLocksKeepAuthoredAndUnboundedTriggersResident(bool nativeSlots, bool nativeEvents)
    {
        foreach (var region in PrepareIntroLocks(nativeSlots, nativeEvents))
        {
            Assert.True(region.Spawning);
            Assert.False(region.SpawnOnNear);
            Assert.Null(region.CameraEntryOffset);
        }
    }

    private CameraLockTrigger[] PrepareSigmaTwoLocks(bool originalSlots)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = originalSlots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)10);
        var type = typeof(CameraLockTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 10;
        var entities = fixture["entities/entities.json"].AsArray();
        entities.Clear();
        // Both placements at (4704,144) refer to different rectangles. The second
        // placement is outside its rectangle. The rounded center would be (4704,112).
        foreach (var (top, height, limit) in new[] { (128, 32, 736), (96, 31, 224) })
            entities.Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = "trigger_camera_lock",
                Properties = new
                {
                    boudingBox = new { origin = new { x = 4672, y = top }, mins = new { x = 0, y = 0 }, maxs = new { x = 64, y = height } },
                    CameraEntryOffset = new { x = 32, y = 144 - top },
                    extensions = Array.Empty<object>(),
                    MaximumY = limit
                }
            }));
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[]
        {
            new { type = 2, id = 0, subtype = 10, x = 4704, y = 144 },
            new { type = 2, id = 0, subtype = 11, x = 4704, y = 144 }
        })!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        return engine.Entities.OfType<CameraLockTrigger>().ToArray();
    }

    [Fact]
    public void SigmaTwoImportRestoresOnlyTheLockMatchingTheSavedIndex()
    {
        var triggers = PrepareSigmaTwoLocks(true);
        var memory = new byte[8192];
        // The phase-2 placement words have become scratch space. The region
        // selector survives in +0B. Leave slot 0 free for the next admission.
        memory[0x1D38] = 1;
        memory[0x1D39] = 2;
        memory[0x1D43] = 11;
        engine.RestoreX1CameraLocks(memory);
        Assert.False(triggers[0].Alive || triggers[0].Spawning);
        Assert.True(triggers[1].Alive && !triggers[1].Spawning);
        Assert.Equal(0x1D38, triggers[1].CameraEventSlotAddress);
        Assert.True(CameraEventSpawner.X1EventSlots(engine).Pool.IsVacant(0));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SigmaTwoLocksShareTheirEntryPixelButKeepBothRegionsInSourceOrder(bool originalSlots)
    {
        var locks = PrepareSigmaTwoLocks(originalSlots);
        Assert.Equal(2, locks.Length);
        Assert.Equal(736, locks[0].MaximumY!.Value.Floor());
        Assert.Equal(224, locks[1].MaximumY!.Value.Floor());
        Assert.Equal(128, locks[0].Hitbox.Top.Floor());
        Assert.Equal(96, locks[1].Hitbox.Top.Floor());
        if (!originalSlots)
        {
            Assert.All(locks, trigger =>
            {
                Assert.True(trigger.Spawning);
                Assert.False(trigger.SpawnOnNear);
                Assert.Null(trigger.CameraEntryOffset);
                Assert.Null(trigger.X1RegionIndex);
            });
            return;
        }
        Assert.Equal((byte)10, locks[0].X1RegionIndex);
        Assert.Equal((byte)11, locks[1].X1RegionIndex);
        Assert.All(locks, trigger => Assert.Equal(new Vector(4704, 144), trigger.ProximitySpawnOrigin));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(4447 + 128, 128, false);
        scanner.OnCameraUpdated();
        Assert.All(locks, trigger => Assert.False(trigger.Spawning));
        engine.Camera.SetOrigin(4448 + 128, 128, false);
        scanner.OnCameraUpdated();
        Assert.All(locks, trigger => Assert.True(trigger.Spawning));
        Assert.Equal(0x1D08, locks[0].CameraEventSlotAddress);
        Assert.Equal(0x1D18, locks[1].CameraEventSlotAddress);
    }

    [Fact]
    public void X1IntroLocksFollowTheCameraColumnAndRetireAfterScroll()
    {
        var locks = PrepareIntroLocks();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(2271 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(locks[0].Spawning);
        engine.Camera.SetOrigin(2272 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        Assert.True(locks[0].Spawning);
        Assert.False(locks[1].Spawning);
        Assert.Equal(0x1D18, locks[0].CameraEventSlotAddress);
        engine.spawnedEntities.Remove(locks[0]);
        FinishSpawn(locks[0]);
        Assert.Equal(new Vector(2528, 328), locks[0].Origin);
        Assert.Equal(2496, locks[0].Hitbox.Left.Floor());
        Assert.Equal(2559, locks[0].Hitbox.Right.Floor());
        engine.Camera.SetOrigin(2623 + 128, 256 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(locks[0].Alive);
        engine.Camera.SetOrigin(2624 + 128, 256 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.False(locks[0].Alive);
        Assert.True(locks[0].KilledOnOffscreen);
        Assert.Equal(0, locks[0].CameraEventSlotAddress);
    }

    [Fact]
    public void X1IntroLocksRestoreTheSplitterSlotBeforeTheCameraRescan()
    {
        PrepareIntroLocks();
        var line = engine.AddChangeDynamicPropertyTrigger(new Vector(5024, 384), DynamicProperty.OBJECT_TILE,
            6, 5, SplitterTriggerOrientation.VERTICAL, true).Target;
        engine.Camera.SetOrigin(4900 + 128, 256 + 128, false);
        var memory = new byte[8192];
        Convert.FromHexString("0102000064A0130F8001155679FB0000").CopyTo(memory, 0x1D28);
        engine.RestoreX1CameraLocks(memory);
        engine.RestartImportedCameraEvents([]);
        Assert.True(line.Alive && !line.Spawning);
        Assert.Equal(0x1D28, line.CameraEventSlotAddress);
        Assert.True(CameraEventSpawner.IntroEventSlots(engine).Pool.IsVacant(1));
    }

    [Fact]
    public void X1IntroLocksRestorePendingControllerInTheLastSixteenByteRecord()
    {
        var region = PrepareIntroLocks()[0];
        var memory = new byte[8192];
        Convert.FromHexString("0100000000E0090048010000BBFA0000").CopyTo(memory, 0x1DF8);
        engine.RestoreX1CameraLocks(memory);
        Assert.True(region.Spawning && !region.Alive);
        Assert.Equal(0x1DF8, region.CameraEventSlotAddress);
        var slots = CameraEventSpawner.IntroEventSlots(engine).Pool;
        Assert.False(slots.IsVacant(15));
        Assert.True(slots.IsVacant(14));
    }

    [Theory]
    [InlineData(0x1D18, 0x1D38)]
    [InlineData(0x1D38, 0x1D18)]
    public void X1RepeatedCameraRegionReservesThePendingPlacement(int active, int pending)
    {
        var locks = PrepareIntroLocks();
        // Reuse one selector at two positions, as in stage 01. Only the
        // pending slot retains the placement coordinates after import.
        locks[1].X1RegionIndex = locks[0].X1RegionIndex;
        var memory = new byte[8192];
        Convert.FromHexString("0102000046E64302C3000000BBFA0000").CopyTo(memory, active);
        Convert.FromHexString("0100000000E0090048010000BBFA0000").CopyTo(memory, pending);
        engine.RestoreX1CameraLocks(memory);
        Assert.Equal(pending, locks[0].CameraEventSlotAddress);
        Assert.True(locks[0].Spawning && !locks[0].Alive);
        Assert.Equal(active, locks[1].CameraEventSlotAddress);
        Assert.True(locks[1].Alive && !locks[1].Spawning);
    }

    [Fact]
    public void X1IntroLocksKeepNoncontiguousSlotsAndInitializedStateOnImport()
    {
        var locks = PrepareIntroLocks();
        engine.Camera.SetOrigin(2577 + 128, 259 + 128, false);
        var memory = new byte[8192];
        Convert.FromHexString("0102000046E64302C3000000BBFA0000").CopyTo(memory, 0x1D18);
        Convert.FromHexString("0102000050E64302C3000001C0FA0000").CopyTo(memory, 0x1D38);
        engine.RestoreX1CameraLocks(memory);
        engine.RestartImportedCameraEvents([]);
        Assert.All(locks, actor => Assert.True(actor.Alive && !actor.Spawning));
        Assert.Equal(0x1D18, locks[0].CameraEventSlotAddress);
        Assert.Equal(0x1D38, locks[1].CameraEventSlotAddress);
    }
}
