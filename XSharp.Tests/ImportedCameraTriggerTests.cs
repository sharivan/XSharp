using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("X2", true, true)]
    [InlineData("X2", true, false)]
    [InlineData("X2", false, true)]
    [InlineData("X2", false, false)]
    [InlineData("X3", true, true)]
    [InlineData("X3", true, false)]
    [InlineData("X3", false, true)]
    [InlineData("X3", false, false)]
    public void ImportedCameraReleasesOldSplittersBeforeRescanning(string game, bool limited, bool pending)
    {
        PrepareCameraLocks(rows: [], game: game, limited: limited);
        var player = Target();
        // X2/00 placements 3 and 11. Only group zero exists in this fixture.
        ChangeDynamicPropertyTrigger Place(int x) => engine.AddChangeDynamicPropertyTrigger(
            (x, 640), DynamicProperty.OBJECT_TILE, 0, 0, SplitterTriggerOrientation.VERTICAL, true).Target;
        var previous = Place(3584);
        var destination = Place(4304);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(3584, 640, false);
        scanner.OnCameraUpdated();
        Assert.True(previous.Spawning);
        Assert.Equal(limited ? 0x1D18 : 0, previous.CameraEventSlotAddress);
        var crossings = new List<SplitterTriggerDirection>();
        previous.SplitterTriggerEvent += (_, _, side) => crossings.Add(side);
        void Observe(int x)
        {
            player.Origin = (x, 640);
            previous.PreThink();
            previous.DoFrame();
        }
        if (!pending)
        {
            engine.spawnedEntities.Remove(previous);
            FinishSpawn(previous);
            Observe(3583);
            Assert.Equal(SplitterTriggerDirection.BACKWARD, previous.LastObservedSide(player));
        }

        player.Origin = (4304, 640);
        engine.Camera.SetOrigin(4304, 640, false);
        engine.RestartImportedCameraEvents([]);
        Assert.False(previous.Alive || previous.Spawning || previous.MarkedToRemove);
        Assert.False(engine.spawnedEntities.Contains(previous) || engine.removedEntities.Contains(previous));
        Assert.True(previous.KilledOnOffscreen);
        Assert.Equal(0, previous.CameraEventSlotAddress);
        Assert.True(destination.Spawning);
        Assert.Equal(limited ? 0x1D18 : 0, destination.CameraEventSlotAddress);

        // A second import can replace a pending placement before the next update.
        engine.Camera.SetOrigin(3584, 640, false);
        engine.RestartImportedCameraEvents([]);
        Assert.False(destination.Alive || destination.Spawning || destination.MarkedToRemove);
        Assert.True(previous.Spawning);
        Assert.Equal(limited ? 0x1D18 : 0, previous.CameraEventSlotAddress);
        engine.spawnedEntities.Remove(previous);
        FinishSpawn(previous);
        Observe(3584);
        Assert.Empty(crossings);
        Observe(3583);
        Assert.Equal(SplitterTriggerDirection.BACKWARD, Assert.Single(crossings));
    }

    [Theory]
    [InlineData("X2", true)]
    [InlineData("X2", false)]
    [InlineData("X3", true)]
    [InlineData("X3", false)]
    public void ImportedCameraUsesLockRectanglesAndRetiresAxisMarkersWithoutFiring(string game, bool pending)
    {
        PrepareCameraLocks(game: game);
        var player = Target();
        foreach (var type in new[] { typeof(Checkpoint), typeof(CheckpointTriggerOnce), typeof(PlayerCrossingTrigger) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        for (ushort i = 0; i < 2; i++)
            FinishSpawn(engine.AddCheckpoint(i, new Box(0, 0, 1024, 256), default, default, default, default, 0).Target);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[0]);
        var narrow = Assert.Single(engine.Entities.OfType<CameraLockTrigger>());
        var wide = engine.AddCameraLockTrigger(new Box(320, 96, 320, 64), [], Vector.NULL_VECTOR).Target;
        var resident = engine.AddCameraLockTrigger(new Box(10, 96, 16, 64), []).Target;
        var marker = engine.AddCheckpointTrigger(1, (320, 128), CheckpointActivation.PastX).Target;
        var crossing = engine.Entities.Create<PlayerCrossingTrigger>(new { Origin = new Vector(320, 128) }).Target;
        crossing.Place(false);
        var destination = engine.AddCameraLockTrigger(new Box(640, 96, 32, 64), [], Vector.NULL_VECTOR).Target;
        engine.Camera.SetOrigin(320, 128, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        foreach (var trigger in new BaseTrigger[] { narrow, wide, marker, crossing })
        {
            Assert.True(trigger.Spawning);
            if (pending) continue;
            engine.spawnedEntities.Remove(trigger);
            FinishSpawn(trigger);
        }
        int crossings = 0;
        crossing.OnForward += (_, _) => crossings++;
        if (!pending)
        {
            player.Origin = (319, 128);
            crossing.PreThink();
            crossing.DoFrame();
            Assert.Equal(SplitterTriggerDirection.BACKWARD, crossing.LastObservedSide(player));
        }
        ushort wideSlot = wide.CameraEventSlotAddress;
        Assert.NotEqual(0, wideSlot);
        player.Origin = (640, 128);
        engine.Camera.SetOrigin(640, 128, false);
        engine.RestartImportedCameraEvents([]);

        foreach (var trigger in new BaseTrigger[] { narrow, marker, crossing })
        {
            Assert.True(trigger.KilledOnOffscreen);
            Assert.False(trigger.Alive || trigger.Spawning || trigger.MarkedToRemove);
            Assert.Equal(0, trigger.CameraEventSlotAddress);
        }
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.False(marker.Triggered);
        Assert.Equal(0, crossings);
        Assert.True(resident.Spawning);
        Assert.Equal(pending, wide.Spawning);
        Assert.Equal(!pending, wide.Alive);
        Assert.Equal(wideSlot, wide.CameraEventSlotAddress);
        Assert.True(destination.Spawning);
        Assert.Equal(0x1D18, destination.CameraEventSlotAddress);
    }
}
