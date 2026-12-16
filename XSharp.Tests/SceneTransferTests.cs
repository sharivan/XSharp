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
    [Fact]
    public void SceneTransferOnlyMovesOnForwardCrossingAndPreservesMotion()
    {
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        var type = typeof(SceneTransferTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_scene_transfer",
            Properties = new
            {
                origin = new { x = 100, y = 100 }, Orientation = "Horizontal",
                Destination = new { x = 256, y = 2048 }
            }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        var actions = LevelEntityLoader.Prepare(LevelPackage.Read(archive));
        foreach (var action in actions) action(engine);
        var trigger = Assert.Single(engine.Entities.OfType<SplitterTrigger>());
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(trigger);
        engine.CameraConstraintsBox = new Box(0, 0, 8192, 8160);
        void Step(double y)
        {
            player.Origin = (80.5, y);
            trigger.PreThink();
            trigger.DoFrame();
        }
        Step(101);
        Step(99);
        Assert.Equal(Vector.NULL_VECTOR, engine.Camera.LeftTop);
        player.Velocity = (1.5, 4);
        Step(100.25);
        Assert.Equal(new Vector(256, 2048), engine.Camera.LeftTop);
        Assert.Equal(new Vector(336.5, 2148.25), player.Origin);
        Assert.Equal(player.Origin, player.LastOrigin);
        Assert.Equal(new Vector(1.5, 4), player.Velocity);
        Assert.Equal(new Vector(256, 0), engine.CameraConstraintsBox.LeftTop);
        Assert.Equal(new Vector(512, 8160), engine.CameraConstraintsBox.RightBottom);
    }
}
