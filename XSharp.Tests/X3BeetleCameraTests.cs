using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3BeetleCameraRetainsUpperLandingWhenCrossingTheShaftDoor(bool earlyCrossing)
    {
        using var zip = OpenCameraPackage("03");
        using var input = zip.GetEntry("entities/entities.json")!.Open();
        using var doc = JsonDocument.Parse(input);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(12, 24));
        Set("partition", new Partition<Entity>(new Box(0, 0, 6144, 3072), 12, 24));
        Set("cameraConstraints", new List<Vector>());
        PrepareCameraLocks(doc.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("ClassName").GetString() == "trigger_camera_lock"));
        var player = Target();
        player.CheckTouchingEntities = true;
        player.Origin = (4473, 1537);
        PrepareFacingSprite<X3CameraBoundsController>("CameraStub", "Original", 1);
        var camera = engine.Camera;
        camera.SetOrigin(4480, 1569, false);
        camera.FocusOn = player;
        camera.NoConstraints = false;
        engine.CameraConstraintsBox = new Box(4352, 1280, 256, 1248);
        var bounds = engine.Entities.Create<X3CameraBoundsController>().Target;
        bounds.Spawn();
        engine.CompleteGameplaySpawns();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var locks = engine.Entities.OfType<CameraLockTrigger>().ToArray();

        void Follow(int y)
        {
            bounds.BeforePlayerUpdate(player);
            player.Origin = (4473, y);
            player.UpdatePartition(true);
            camera.SetOrigin(4480, y - 96 + 128, false);
            scanner.OnCameraUpdated();
            engine.CompleteGameplaySpawns();
            foreach (var field in locks.Where(t => t.Alive && !t.MarkedToRemove))
            {
                field.PreThink();
                field.DoFrame();
                field.PostThink();
            }
            bounds.PreThink();
            bounds.DoFrame();
            bounds.PostThink();
            bounds.OnCameraUpdated();
        }

        for (int y = 1537; y >= 1471; y--)
        {
            Follow(y);
            Follow(y);
        }
        Assert.Equal(2304, bounds.RequestedBounds.MaxY);
        var upper = Assert.Single(locks.Where(t => t.Origin == new Vector(4480, 1408) && t.MaximumY == 1504));
        Assert.True(upper.Alive);
        Assert.Equal(new Vector(4352, 1280), upper.Hitbox.LeftTop);
        Follow(1470);
        Assert.Equal(1280, bounds.RequestedBounds.MaxY);
        Assert.Equal(1374, camera.Top.Floor());
        Follow(1470);
        for (int t = 1; t <= (earlyCrossing ? 32 : 47); t++)
        {
            Follow(System.Math.Max(1454, 1470 - (t + 1) / 2));
            Assert.Equal(1374 - 2 * t, camera.Top.Floor());
        }
        if (earlyCrossing)
        {
            // A short dash jump reaches the panel before the last 30 pixels
            // of the vertical transition, while the upper request is active.
            Assert.Equal(1310, camera.Top.Floor());
            player.Origin = (4582, 1455);
            player.StartBossDoorCrossing(holdCameraTriggers: true);
            camera.NoConstraints = true;
            camera.FocusOn = null;
            for (int t = 1; t <= 16; t++)
            {
                bounds.BeforePlayerUpdate(player);
                bounds.OnCameraUpdated();
                Assert.Equal(new Vector(4352, System.Math.Max(1280, 1310 - 2 * t)), camera.LeftTop);
            }
        }
        else Follow(1455);
        Assert.Equal(new Vector(4352, 1280), camera.LeftTop);

        foreach (var type in new[] { typeof(BossDoor), typeof(BossDoorSprite) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var door = engine.Entities.Create<BossDoor>(new
        {
            Origin = new Vector(4600, 1447),
            AwaysVisible = false,
            Style = BossDoorStyle.Room,
            Orientation = BossDoorOrientation.VERTICAL
        }).Target;
        door.LockDestination(camera);
        camera.SetOrigin(4736, 1408, false);
        bounds.CompleteDoorScroll(horizontalScroll: true);
        Assert.Equal(4608, bounds.EffectiveBounds.MinX);
        Assert.Equal(1280, bounds.EffectiveBounds.MaxY);
        Assert.Equal(1280, bounds.RequestedBounds.MaxY);
    }
}
