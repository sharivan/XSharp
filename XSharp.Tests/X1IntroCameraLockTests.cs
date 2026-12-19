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
