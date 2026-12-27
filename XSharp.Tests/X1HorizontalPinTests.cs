using System.Reflection;
using XSharp.Bosses.X1;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private BeeBlader CreateHoldingBee(int target)
    {
        var actor = new BeeBlader { Alive = true };
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var motion = new BeeBladerMotion(((target + 240) << 8) + 192);
        typeof(BeeBlader).GetProperty("Motion", fields)!.SetValue(actor, motion);
        typeof(BeeBlader).GetField("publishedLeft", fields)!.SetValue(actor, engine.CameraConstraintsBox.Left);
        typeof(BeeBlader).GetField("publishedRight", fields)!.SetValue(actor, engine.CameraConstraintsBox.Right);
        typeof(BeeBlader).GetField("ownsLock", fields)!.SetValue(actor, true);
        return actor;
    }

    [Theory]
    [InlineData(128, 163)]
    [InlineData(171, 132)]
    public void X1HorizontalPinKeepsItsTargetWhileThePublishedBoxCloses(int start, int target)
    {
        PinnedX1Player(240);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new(0, 192, 768, 480);
        var camera = engine.Camera;
        var actor = CreateHoldingBee(target);
        int travel = System.Math.Abs(target - start);
        for (int step = 0; step <= travel + 2; step += 2)
        {
            int left = start + System.Math.Sign(target - start) * System.Math.Min(step, travel);
            camera.SetOrigin((left + 128, 320), false);
            actor.OnCameraUpdated();
            var current = engine.CameraConstraintsBox;
            Assert.Equal((FixedSingle)System.Math.Min(target, left + 2), current.Left);
            Assert.Equal((FixedSingle)(System.Math.Max(target, left - 2) + 256), current.Right);
            Assert.Equal(new Box(target, 192, 256, 480),
                MovieSceneTrace.X1CameraRequest([actor], current, camera));
            Assert.Equal(current, engine.CameraConstraintsBox);
        }
    }

    [Fact]
    public void X1HorizontalPinReadsOnlyLiveOwnersAndDoesNotChangeOwnership()
    {
        PinnedX1Player(240);
        var camera = engine.Camera;
        var actor = CreateHoldingBee(128);
        var box = engine.CameraConstraintsBox;
        Box? ReadPin() => MovieSceneTrace.X1CameraRequest([actor], engine.CameraConstraintsBox, camera);
        Assert.Equal(box, ReadPin());
        actor.Alive = false;
        Assert.Null(ReadPin());
        actor.Alive = true;
        engine.CameraConstraintsBox = new(127, 0, 257, 768);
        Assert.Null(ReadPin());
        engine.CameraConstraintsBox = box;
        Assert.Equal(box, ReadPin());
        engine.CameraConstraintsBox = new(128, 16, 256, 704);
        Assert.Equal(engine.CameraConstraintsBox, ReadPin());
        engine.CameraConstraintsBox = new(128, 0, 257, 768);
        actor.OnCameraUpdated();
        engine.CameraConstraintsBox = box;
        Assert.Null(ReadPin());
    }

    [Fact]
    public void X1HorizontalPinDoesNotChooseBetweenInconsistentOwners()
    {
        PinnedX1Player(240);
        var first = CreateHoldingBee(128);
        var second = CreateHoldingBee(129);
        Assert.Throws<InvalidDataException>(() =>
            MovieSceneTrace.X1CameraRequest([first, second], engine.CameraConstraintsBox, engine.Camera));
    }
}
