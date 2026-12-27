using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class VerticalCameraRegion : CameraLockTrigger
    {
        public void Enter(Entity player) => OnStartTrigger(player);
        public void Repeat(Entity player) => OnTrigger(player);
    }

    private VerticalCameraRegion CreateVerticalRegion(bool imported, int maximum)
    {
        if (engine.CameraConstraints == null)
            Set("cameraConstraints", new List<Vector>());
        var type = typeof(VerticalCameraRegion);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var region = engine.Entities.Create<VerticalCameraRegion>().Target;
        region.MaximumY = maximum + 224;
        if (imported) region.X1RegionIndex = 0;
        return region;
    }

    [Theory]
    [InlineData(192, 448, true, 192, 194)]
    [InlineData(448, 192, true, 448, 192)]
    [InlineData(192, 448, false, 194, 194)]
    [InlineData(448, 192, false, 192, 192)]
    public void X1RegionBottomChangesAfterFollowOnlyForNativeCameraEvents(
        ushort initial, ushort next, bool imported, int first, int second)
    {
        var player = PinnedX1Player(240);
        player.Origin = (240, 287);
        var camera = engine.Camera;
        engine.RestoreX1CameraState(X1VerticalFollowMemory(287, initial, initial), 128, 192, 240);
        camera.SetOrigin((256, 320), false);
        var region = CreateVerticalRegion(imported, next);
        region.Enter(player);
        region.Repeat(player);
        Assert.Equal((FixedSingle)(next + 224), engine.CameraConstraintsBox.Bottom);
        camera.PostThink();
        Assert.Equal((FixedSingle)(next + 224), camera.FollowSnapshot.RequestedBottom);
        Assert.Equal((FixedSingle)(first + 224), camera.FollowSnapshot.Bottom);
        region.Repeat(player);
        camera.PostThink();
        Assert.Equal((FixedSingle)(second + 224), camera.FollowSnapshot.Bottom);
        Assert.Equal((FixedSingle)192, camera.Top);
    }

    [Fact]
    public void X1RegionBottomUsesOnePreEventRequestAcrossOverlappingLocks()
    {
        var player = PinnedX1Player(240);
        player.Origin = (240, 337);
        var camera = engine.Camera;
        engine.RestoreX1CameraState(X1VerticalFollowMemory(337, 192, 192), 128, 192, 240);
        camera.SetOrigin((256, 320), false);
        CreateVerticalRegion(true, 448).Enter(player);
        CreateVerticalRegion(true, 200).Enter(player);
        Assert.Equal((FixedSingle)424, engine.CameraConstraintsBox.Bottom);
        foreach (int expected in new[] { 192, 192, 194, 196, 198, 200 })
        {
            camera.PostThink();
            Assert.Equal((FixedSingle)expected, camera.Top);
        }
        Assert.Equal((FixedSingle)424, camera.FollowSnapshot.Bottom);
    }

    [Fact]
    public void X1RegionBottomDoesNotOverrideASubsequentNonRegionRequest()
    {
        var player = PinnedX1Player(240);
        player.Origin = (240, 287);
        var camera = engine.Camera;
        engine.RestoreX1CameraState(X1VerticalFollowMemory(287, 192, 192), 128, 192, 240);
        camera.SetOrigin((256, 320), false);
        CreateVerticalRegion(true, 448).Enter(player);
        engine.CameraConstraintsBox = new(128, 192, 256, 225);
        camera.PostThink();
        Assert.Equal((FixedSingle)417, camera.FollowSnapshot.Bottom);
    }
}
