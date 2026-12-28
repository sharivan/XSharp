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
    [Theory]
    [InlineData(0x01, 101, 100)]
    [InlineData(0x81, 100, 100)]
    [InlineData(0x41, 100, 101)]
    [InlineData(0xC1, 100, 100)]
    public void X1DoorHoldsEachMarkerUntilThePlayerIsReleased(int parameter, int x, int y)
    {
        var marker = PrepareCheckpointTrigger(parameter, 0);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(marker);
        var player = engine.Player;
        player.StartBossDoorCrossing();
        player.Origin = (x, y);
        StepScenery(marker);
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.True(marker.Alive && !marker.MarkedToRemove && !marker.Triggered);
        player.StopBossDoorCrossing();
        marker.CheckAxis();
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.True(marker.Triggered);
        Assert.Equal(1u, marker.Triggers);
    }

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
        Assert.Equal(0u, trigger.Triggers);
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

    [Theory]
    [InlineData(null, 110, 100)]
    [InlineData(1, 110, 350)]
    [InlineData(0x81, 95, 350)]
    [InlineData(0x41, 350, 110)]
    [InlineData(0xC1, 350, 95)]
    public void CheckpointSignalFiresExactlyWhenProgressIsRecorded(int? parameter, int x, int y)
    {
        var field = PrepareCheckpointTrigger(parameter, 0, connectOutput: true);
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        var timer = Assert.Single(engine.Entities.OfType<LogicalTimer>());
        FinishSpawn(timer);
        if (parameter.HasValue)
            Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(field);
        var hits = new List<(Entity Actor, int Point)>();
        field.TriggerEvent += (_, actor) => hits.Add((actor, engine.CurrentCheckpoint.Point));
        void Step()
        {
            player.Origin = (x, y);
            player.UpdatePartition(true);
            field.PreThink();
            field.DoFrame();
            engine.EntityOutputs.Drain();
        }
        field.Disable();
        Step();
        Assert.False(field.Triggered);
        field.Enable();
        Step();
        Assert.True(field.Triggered);
        Assert.Equal((player, 1), Assert.Single(hits));
        Assert.Equal(1u, field.Triggers);
        Assert.Equal(1, timer.TickCounter);
        if (parameter.HasValue) return;
        Step();
        field.Disable();
        field.Enable();
        Step();
        Step();
        Assert.Single(hits);
        Assert.Equal(1, timer.TickCounter);
    }

    [Fact]
    public void NumericCheckpointReferencesStayInsideTheOutputScope()
    {
        PrepareCheckpointTrigger(null, 0);
        var allowed = engine.Checkpoints[1].Target;
        var io = new EntityOutputSystem(engine, () => 0, entity => ReferenceEquals(entity, allowed));

        Assert.Same(allowed, io.ResolveReference(new("1", typeof(Checkpoint))));
        Assert.Null(io.ResolveReference(new("2", typeof(Checkpoint))));
        Assert.Null(io.ResolveReference(new("3", typeof(Checkpoint))));
    }

    [Fact]
    public void NumericCheckpointReferencesIgnoreRemovalBeforeTheFactoryReleasesTheSlot()
    {
        PrepareCheckpointTrigger(null, 0);
        var point = engine.Checkpoints[1].Target;
        var io = engine.EntityOutputs;
        Assert.Same(point, io.ResolveReference(new("1", typeof(Checkpoint))));

        point.Kill();
        Assert.True(point.MarkedToRemove);
        Assert.Null(io.ResolveReference(new("1", typeof(Checkpoint))));
    }

    [Fact]
    public void NumericCheckpointReferencesAllowMissingHandlesInRestoredTables()
    {
        PrepareCheckpointTrigger(null, 0);
        Get<List<EntityReference<Checkpoint>>>("checkpoints")[1] = null;
        Assert.Null(engine.EntityOutputs.ResolveReference(new("1", typeof(Checkpoint))));
        Assert.Same(engine.Checkpoints[2].Target, engine.EntityOutputs.ResolveReference(new("2", typeof(Checkpoint))));
    }

    [Theory]
    [InlineData("trigger_checkpoint_once", "1")]
    [InlineData("trigger_checkpoint_splitter", "2")]
    public void AuthoredCheckpointLinksResolveNumericPointFromPackage(string name, string point)
    {
        PrepareCheckpointTrigger(null, 0);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CheckpointSplitterTrigger).AssemblyQualifiedName!] =
            new(typeof(CheckpointSplitterTrigger)) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = name, Properties = new { targetname = "authored", Checkpoint = point, origin = new { x = 100, y = 100 } }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var field = Assert.Single(engine.Entities.Where(e => e.TargetName == "authored"));
        FinishSpawn(field);
        var actual = field is CheckpointTriggerOnce once ? once.Checkpoint : ((CheckpointSplitterTrigger)field).Checkpoint;
        Assert.Same(engine.Checkpoints[int.Parse(point)].Target, actual);
    }

    private CheckpointTriggerOnce PrepareCheckpointTrigger(int? parameter, int current, int x = 100, int y = 100, bool connectOutput = false)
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
        var entities = fixture["entities/entities.json"].AsArray();
        var marker = JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_checkpoint", Properties = new { id = 1, origin = new { x, y } }
        })!;
        entities.Add(marker);
        if (connectOutput)
        {
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(LogicalTimer).AssemblyQualifiedName!] =
                new(typeof(LogicalTimer)) { Called = true };
            marker["EditorId"] = Guid.NewGuid().ToString();
            marker["Outputs"] = JsonSerializer.SerializeToNode(new[] {
                new { id = Guid.NewGuid(), output = "OnTrigger", target = "sink", input = "Increment", parameter = "1" }
            });
            entities.Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = "logic_timer", Properties = new { targetname = "sink", Interval = 300 }
            }));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        return Assert.Single(engine.Entities.OfType<CheckpointTriggerOnce>());
    }
}
