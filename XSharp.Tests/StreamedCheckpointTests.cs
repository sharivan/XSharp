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

    private CheckpointTriggerOnce PrepareCheckpointTrigger(int? parameter, int current)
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
                new { type = 2, id = 0x0B, x = 100, y = 100, subtype = parameter.Value }
            })!;
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_checkpoint", Properties = new { id = 1, origin = new { x = 100, y = 100 } }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        return Assert.Single(engine.Entities.OfType<CheckpointTriggerOnce>());
    }
}
