using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(16)]
    public void X1IntroCheckpointCompetesForTheFirstFreeControllerUntilCrossing(int occupied)
    {
        engine.UseOriginalObjectSlots = true;
        var trigger = PrepareCheckpointTrigger(1, 0, 3649, 384);
        var pool = CameraEventSpawner.IntroEventSlots(engine).Pool;
        for (int i = 0; i < occupied; i++)
            Assert.True(pool.TryAllocate(5000 + i, out _));
        engine.Camera.SetOrigin(3649, 384, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        if (occupied == 16)
        {
            Assert.False(trigger.Spawning || trigger.Alive);
            Assert.Equal(0, trigger.CameraEventSlotAddress);
            return;
        }

        Assert.True(trigger.Spawning);
        Assert.Equal(0x1D48, trigger.CameraEventSlotAddress);
        Assert.True(pool.TryGetOwnedSlot(trigger.Index, out var slot));
        Assert.Equal(0x1D48, slot.Address);
        engine.spawnedEntities.Remove(trigger);
        FinishSpawn(trigger);
        engine.Player.Origin = (3649, 384);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.False(trigger.Triggered);
        Assert.False(pool.IsVacant(4));
        engine.Player.Origin = (3650, 384);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.True(trigger.Triggered);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        FinishRemoval(trigger);
        Assert.True(pool.IsVacant(4));
        Assert.Equal(0, trigger.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData("0100000000410E0080010B0106FB0000", true)]
    [InlineData("0101000000410E0080010B0106FB0000", false)]
    public void X1IntroCheckpointRestoresItsControllerBeforeTheCameraRescan(string record, bool pending)
    {
        engine.UseOriginalObjectSlots = true;
        var trigger = PrepareCheckpointTrigger(1, 0, 3649, 384);
        engine.Camera.SetOrigin(3649, 384, false);
        var ram = new byte[8192];
        // Intro clip 2, samples 37 and 38. The first dispatch increments +1 once.
        Convert.FromHexString(record).CopyTo(ram, 0x1D48);
        engine.RestoreX1CameraLocks(ram);
        engine.RestartImportedCameraEvents([]);
        Assert.Equal(pending, trigger.Spawning);
        Assert.Equal(!pending, trigger.Alive);
        Assert.Equal(pending, engine.spawnedEntities.Contains(trigger));
        Assert.Equal(0x1D48, trigger.CameraEventSlotAddress);
        var pool = CameraEventSpawner.IntroEventSlots(engine).Pool;
        Assert.True(pool.IsVacant(0));
        Assert.False(pool.IsVacant(4));
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.False(trigger.Triggered);
    }

    [Theory]
    [InlineData(0, 0)] // Vacant record with stale coordinates.
    [InlineData(1, 2)] // The lock and splitter phase is invalid for a checkpoint.
    [InlineData(5, 0x42)]
    [InlineData(8, 0x81)]
    [InlineData(11, 0x02)]
    [InlineData(11, 0x41)]
    [InlineData(11, 0x81)]
    public void X1IntroCheckpointIgnoresUnrelatedControllerRecords(int offset, byte value)
    {
        engine.UseOriginalObjectSlots = true;
        var trigger = PrepareCheckpointTrigger(1, 0, 3649, 384);
        var ram = new byte[8192];
        Convert.FromHexString("0101000000410E0080010B0106FB0000").CopyTo(ram, 0x1D48);
        ram[0x1D48 + offset] = value;
        engine.RestoreX1CameraLocks(ram);
        Assert.False(trigger.Spawning || trigger.Alive);
        Assert.Equal(0, trigger.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(0x01, 100.75, 240, 101, 240)]
    [InlineData(0x81, 101, 240, 100.75, 240)]
    [InlineData(0x41, 300, 100.75, 300, 101)]
    [InlineData(0xC1, 300, 101, 300, 100.75)]
    public void NativeCheckpointTestsIntegerAxisWithoutChangingCamera(int parameter,
        double beforeX, double beforeY, double afterX, double afterY)
    {
        var trigger = PrepareCheckpointTrigger(parameter, 0);
        Assert.True(trigger.SpawnOnNear);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(trigger);
        var original = engine.CameraConstraintsBox;
        void Step(double x, double y)
        {
            engine.Player.Origin = new Vector(x, y);
            trigger.PreThink();
            trigger.DoFrame();
        }
        Step(beforeX, beforeY);
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Step(afterX, afterY);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.Equal(original, engine.CameraConstraintsBox);
        Assert.True(trigger.Triggered);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void NativeCheckpointDoesNotReapplyOrRegress(int current)
    {
        var trigger = PrepareCheckpointTrigger(1, current);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(trigger);
        engine.Player.Origin = (110, 100);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.Equal(current, engine.CurrentCheckpoint.Point);
        Assert.False(trigger.Triggered);
    }

    [Fact]
    public void NativeCheckpointRearmsAfterRetreatAndChecksSideBeforeRetirement()
    {
        var trigger = PrepareCheckpointTrigger(1, 0);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        FinishSpawn(trigger);
        engine.Player.Origin = (99, 100);
        engine.Camera.SetOrigin(293, 128, false);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.True(trigger.KilledOnOffscreen);
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        FinishRemoval(trigger);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(224, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(trigger.Spawning);
        FinishSpawn(trigger);
        engine.Player.Origin = (101, 100);
        engine.Camera.SetOrigin(293, 128, false);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
    }

    [Fact]
    public void AuthoredCheckpointRetainsTouchActivation()
    {
        var trigger = PrepareCheckpointTrigger(null, 0);
        Assert.False(trigger.SpawnOnNear);
        FinishSpawn(trigger);
        engine.Player.CheckTouchingEntities = true;
        engine.Player.Origin = (110, 100);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.True(trigger.Triggered);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
    }

    private CheckpointTriggerOnce PrepareCheckpointTrigger(int? parameter, int current, int x = 100, int y = 100)
    {
        PrepareEventSpawning();
        Target();
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(Checkpoint), typeof(CheckpointTriggerOnce) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        for (ushort i = 0; i < 3; i++)
        {
            Checkpoint checkpoint = engine.AddCheckpoint(i, new Box(i * 16, 0, 512, 256), default, default, default, default, 0);
            FinishSpawn(checkpoint);
        }
        engine.CurrentCheckpoint = engine.Checkpoints[current];
        var fixture = LevelPackageTests.Fixture();
        fixture["checkpoints/checkpoints.json"] = JsonSerializer.SerializeToNode(new[] { new { }, new { }, new { } })!;
        if (parameter.HasValue)
            fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[] {
                new { type = 2, id = 0x0B, x, y, subtype = parameter.Value }
            })!;
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_checkpoint", Properties = new { id = 1, origin = new { x, y } }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        return Assert.Single(engine.Entities.OfType<CheckpointTriggerOnce>());
    }
}
