using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private T SpawnTestController<T>() where T : Entity, new()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(T).AssemblyQualifiedName!] = new(typeof(T)) { Called = true };
        var entity = engine.Entities.Create<T>().Target;
        entity.Spawn();
        FinishSpawn(entity);
        return entity;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void VolumeTriggerCheckpointReturnsOnlyAfterARealOutboundCrossing(bool forward)
    {
        PrepareCheckpointTrigger(null, 0);
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        var field = SpawnTestController<CheckpointSplitterTrigger>();
        field.Checkpoint = engine.Checkpoints[1];
        field.CheckpointDirection = forward ? SplitterTriggerDirection.FORWARD : SplitterTriggerDirection.BACKWARD;
        field.Origin = (100, 90);
        field.Hitbox = new Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        var before = engine.CurrentCheckpoint;
        var limits = engine.CameraConstraintsBox = new Box(3, 4, 384, 256);
        int high = forward ? 105 : 95, low = forward ? 95 : 105;
        StepVolume(field, player, high);
        StepVolume(field, player, low);
        Assert.Same(before, engine.CurrentCheckpoint);
        Assert.Equal(limits, engine.CameraConstraintsBox);
        StepVolume(field, player, high);
        Assert.Same(field.Checkpoint, engine.CurrentCheckpoint);
        StepVolume(field, player, low);
        Assert.Same(before, engine.CurrentCheckpoint);
        Assert.Equal(limits, engine.CameraConstraintsBox);
        StepVolume(field, player, high);
        engine.CurrentCheckpoint = engine.Checkpoints[2];
        StepVolume(field, player, low);
        Assert.Equal(2, engine.CurrentCheckpoint.Point);
    }

    [Fact]
    public void VolumeTriggerWithoutCheckpointNeverClearsExistingProgress()
    {
        PrepareCheckpointTrigger(null, 1);
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        var field = SpawnTestController<CheckpointTriggerOnce>();
        field.Origin = (90, 90);
        field.Hitbox = new Box(65, 55, 70, 70);
        field.UpdatePartition(true);
        StepVolume(field, player);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.False(field.Triggered);
    }

    [Fact]
    public void VolumeTriggerBlendForgetsThePreviousSideWhenDisabled()
    {
        PrepareEventSpawning();
        var player = Target();
        var blend = SpawnTestController<ForegroundBlend>();
        var field = SpawnTestController<ForegroundBlendTrigger>();
        field.Origin = (100, 90);
        StepVolume(field, player, 95);
        field.Disable();
        StepVolume(field, player, 105);
        field.Enable();
        StepVolume(field, player, 105);
        Assert.False(blend.Active);
        StepVolume(field, player, 95);
        StepVolume(field, player, 100);
        Assert.True(blend.Active);
        StepVolume(field, player, 99);
        Assert.False(blend.Active);
    }

    [Fact]
    public void VolumeTriggerTeleportUsesNonSolidDestinationMarker()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "landing" });
        var marker = SpawnTestController<TeleportDestination>();
        marker.Origin = (175, 82);
        marker.TargetName = "landing";
        Assert.False(marker.CheckTouchingEntities);
        StepVolume(field, player);
        Assert.Equal(marker.Origin, player.Origin);
    }

    [Fact]
    public void VolumeTriggerIntroCameraRequiresValidDestinationAndClampsTheFinalStep()
    {
        PrepareCheckpointTrigger(null, 0);
        var intro = SpawnTestController<CameraIntro>();
        intro.DestinationPoint = 3;
        Assert.False(intro.TryBegin());
        intro.DestinationPoint = 1;
        intro.PixelsPerFrame = 0;
        Assert.False(intro.TryBegin());
        intro.PixelsPerFrame = 4;
        Assert.True(intro.TryBegin());
        Assert.Equal(13, CameraIntro.Step(10, 13, 4));
        Assert.Equal(16, CameraIntro.Step(20, 13, 4));
    }
}

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void VolumeTriggerBinaryRestoreRetainsAuthoredOptionsAndTriggerState()
    {
        var once = OutputEntity<TriggerOnce>("once");
        var teleport = OutputEntity<TriggerTeleport>("move");
        var hurt = OutputEntity<TriggerHurt>("hurt");
        var repeat = OutputEntity<TriggerMultiple>("repeat");
        once.Disable();
        teleport.Destination = (90, 120);
        hurt.Damage = 4;
        repeat.Wait = 0.75;
        int[] indices = [once.Index, teleport.Index, hurt.Index, repeat.Index];
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        Assert.False(Assert.IsType<TriggerOnce>(engine.Entities[indices[0]]).Enabled);
        Assert.Equal(new Vector(90, 120), Assert.IsType<TriggerTeleport>(engine.Entities[indices[1]]).Destination);
        Assert.Equal(4, Assert.IsType<TriggerHurt>(engine.Entities[indices[2]]).Damage);
        Assert.Equal(0.75, Assert.IsType<TriggerMultiple>(engine.Entities[indices[3]]).Wait);
    }
}
