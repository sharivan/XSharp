using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1KuwangerUpperEdgeUsesIntegerAscentUntilTheFocusBandIsReached()
    {
        var player = PinnedX1Player(256);
        var camera = engine.Camera;
        // The opening has the lower edge pinned and the upper edge
        // two pixels above the screen. Translate the vertical range.
        engine.CameraConstraintsBox = new Box(128, 0, 256, 352);
        camera.SetOrigin((256, 256), false);
        camera.RestoreX1Follow(128, 128, 256, null, (126, 128, 287));

        void Step(int y, int top, int limit)
        {
            player.Origin = (256, y);
            camera.PostThink();
            Assert.Equal((FixedSingle)top, camera.Top);
            Assert.Equal((FixedSingle)limit, camera.FollowSnapshot.Top);
        }
        Step(287, 128, 126);
        Step(281, 128, 120);
        Step(277, 128, 122);
        Step(272, 128, 121);

        // The carry from the focus subtraction admits excess zero,
        // while screen Y 97 still leaves a moving upper edge.
        camera.RestoreX1Follow(128, 128, 256, null, (125, 128, 227));
        Step(225, 128, 124);
        Step(224, 128, 0);
        Step(222, 126, 0);
    }

    [Fact]
    public void X1KuwangerRegionNarrowsLeftAfterTheScrollAndReleasesTopIndependently()
    {
        var player = PinnedX1Player(FixedSingle.FromSubpixels(65272));
        var camera = engine.Camera;
        // Before Iceless, translated by (-1280, -2432). The region
        // requests a pinned X as the player walks across the boundary.
        var old = new Box(0, 128, 512, 224);
        engine.CameraConstraintsBox = old;
        camera.SetOrigin((254, 256), false);
        camera.RestoreX1Follow(null, 0, 254, null, (128, 128, 303));
        var next = new Box(256, 0, 256, 352);
        engine.CameraConstraintsBox = next;
        camera.RecordX1RegionWindow(old, next);

        void Step(int x, int left, int activeLeft, int top)
        {
            var origin = new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(77616));
            player.Origin = origin;
            camera.PostThink();
            Assert.Equal(origin, player.Origin);
            Assert.Equal((FixedSingle)left, camera.Left);
            Assert.Equal((FixedSingle)128, camera.Top);
            Assert.Equal(activeLeft, camera.FollowSnapshot.Left);
            Assert.Equal(256, camera.FollowSnapshot.Right);
            Assert.Equal((FixedSingle)top, camera.FollowSnapshot.Top);
            Assert.Equal(next, engine.CameraConstraintsBox);
        }

        Step(65648, 128, 0, 128);
        Step(66533, 131, 133, 126);
        Step(67418, 135, 137, 126);
        Step(68303, 138, 140, 126);
    }

    [Fact]
    public void X1KuwangerRegionClosesTheRightEdgeOnlyAfterItsEventPass()
    {
        var player = PinnedX1Player(128);
        player.Origin = (128, 303);
        var camera = engine.Camera;
        var old = new Box(0, 0, 512, 768);
        engine.CameraConstraintsBox = old;
        camera.SetOrigin((128, 303), false);
        camera.RestoreX1Follow(null, 0, 128, null, null);
        var next = new Box(0, 0, 256, 768);
        engine.CameraConstraintsBox = next;
        camera.RecordX1RegionWindow(old, next);
        camera.PostThink();
        Assert.Equal(0, camera.FollowSnapshot.Left);
        Assert.Equal(256, camera.FollowSnapshot.Right);
        camera.PostThink();
        Assert.Equal(0, camera.FollowSnapshot.Left);
        Assert.Equal(0, camera.FollowSnapshot.Right);
        Assert.Equal((FixedSingle)128, player.Origin.X);
    }
}
