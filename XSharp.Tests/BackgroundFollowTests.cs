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
    [InlineData(BackgroundFollowMode.Full, 11, 13)]
    [InlineData(BackgroundFollowMode.Half, 5, 6)]
    [InlineData(BackgroundFollowMode.HalfX, 5, 13)]
    [InlineData(BackgroundFollowMode.HalfY, 11, 6)]
    [InlineData(BackgroundFollowMode.Hold, 0, 0)]
    public void BackgroundFollowUsesIntegerCameraAxes(BackgroundFollowMode mode, int x, int y)
    {
        Assert.Equal(new Vector(x, y), BackgroundFollow.Advance(default, (11.75, 13.75), default, mode));
    }

    [Theory]
    [InlineData(15, 15)]
    [InlineData(16, 16)]
    [InlineData(263, 16)]
    [InlineData(264, 8)]
    [InlineData(512, 256)]
    public void BackgroundFollowCorrectsOnePageInEitherDirection(int distance, int expected)
    {
        Assert.Equal(new Vector(expected, -expected),
            BackgroundFollow.Advance(default, default, (distance, -distance), BackgroundFollowMode.Full));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BackgroundFollowSplitterLatchesAndPersistsBeyondRetirement(bool horizontal)
    {
        PrepareEventSpawning();
        var player = Target();
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(Checkpoint), typeof(BackgroundFollow), typeof(BackgroundScrollTrigger) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Checkpoint checkpoint = engine.AddCheckpoint(1, new(0, 0, 512, 256), default, default, (256, 384), (-128, 32), 0);
        FinishSpawn(checkpoint);
        engine.CurrentCheckpoint = checkpoint;
        var fixture = LevelPackageTests.Fixture();
        var entities = fixture["entities/entities.json"].AsArray();
        entities.Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "env_background_follow", Properties = new { CheckpointModes = "Half,HalfX" }
        }));
        entities.Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_background_scroll",
            Properties = new
            {
                origin = new { x = 100, y = 100 }, Orientation = horizontal ? "Horizontal" : "Vertical",
                ForwardMode = "Unchanged", ForwardOffset = new { x = 128, y = -32 },
                BackwardMode = "HalfY", BackwardOffset = new { x = -512, y = 0 }
            }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var follow = Assert.Single(engine.Entities.OfType<BackgroundFollow>());
        var trigger = Assert.Single(engine.Entities.OfType<BackgroundScrollTrigger>());
        FinishSpawn(follow);
        Assert.Equal(new Vector(256, 384), follow.BackgroundCameraPosition);
        Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(trigger.Spawning);
        FinishSpawn(trigger);
        var sides = new List<SplitterTriggerDirection>();
        trigger.SplitterTriggerEvent += (_, _, side) => sides.Add(side);
        void Step(int position)
        {
            player.Origin = horizontal ? (232, position) : (position, 232);
            trigger.PreThink();
            trigger.DoFrame();
        }
        Step(99);
        Assert.Empty(sides);
        Assert.Equal(new Vector(-128, 32), follow.Offset);
        Step(100);
        Step(101);
        Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        Assert.Equal(new Vector(128, -32), follow.Offset);
        engine.Camera.SetOrigin(293, 128, false);
        Step(99);
        Assert.True(trigger.KilledOnOffscreen);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD, SplitterTriggerDirection.BACKWARD }, sides);
        Assert.Equal(BackgroundFollowMode.HalfY, follow.Mode);
        Assert.Equal(new Vector(-512, 0), follow.Offset);
    }
}
