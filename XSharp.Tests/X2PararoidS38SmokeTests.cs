using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 2976, 352, 0, 512, 2806, 256, PararoidS38Entrance.Assembly)]
    [InlineData(1, 4000, 1888, 2816, 256, 3830, 1792, PararoidS38Entrance.Underground)]
    public void PararoidS38SmokeEntersThePlacementColumnBeforePositioningTheCamera(
        int source, int eventX, int eventY, int startX, int startY,
        int targetX, int targetY, PararoidS38Entrance entrance)
    {
        PrepareX2CameraPool(false);
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 4096), 16, 32));
        Prepare(typeof(PararoidS38));
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x12, engine,
            (ushort) source, (eventX, eventY), out var actor));
        var body = Assert.IsType<PararoidS38>(actor);
        Assert.Equal(entrance, body.Entrance);
        Assert.True(body.MatchesEncounterPlacement);
        Assert.True(body.SpawnOnCameraColumn);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());

        void Scan(int left, int top)
        {
            // Camera.Origin is the midpoint of the camera's square tracking area.
            engine.Camera.SetOrigin(left + 128, top + 128, false);
            Assert.Equal(new Vector(left, top), engine.Camera.LeftTop);
            scanner.OnCameraUpdated();
        }

        Scan(startX, startY);
        // The previous direct teleport skips the interior column. Waiting
        // at the target cannot expose the missing record.
        for (int i = 0; i < 20; i++)
            Scan(targetX, targetY);
        Assert.False(body.Spawning);
        Assert.False(body.Alive);

        Scan(startX, startY);
        int crossing = (eventX & ~31) - engine.Camera.Width.Floor();
        Scan(crossing - 1, targetY);
        Assert.False(body.Spawning);
        Scan(crossing, targetY);
        Assert.True(body.Spawning);
        Scan(targetX, targetY);
        Assert.True(body.Spawning);
        Assert.Equal(new Vector(eventX, eventY), body.Origin);
    }
}
