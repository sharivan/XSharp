using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1ElevatorArrivalReleasesOnlyTheRightLimitUntilThePlayerIsCentered()
    {
        // The top of the shaft translated left by $480. The pre-scroll
        // player stays at 248 pixels on screen when the release starts.
        var player = PinnedX1Player(376);
        var camera = engine.Camera;
        camera.RequestX1FollowWindow(new(128, 0, 512, 768), 96);
        for (int left = 128; left < 248; left += 2)
        {
            camera.PostThink();
            Assert.Equal((FixedSingle)left, camera.Left);
            Assert.Equal(128, camera.FollowSnapshot.Left);
            Assert.Equal(left + 2, camera.FollowSnapshot.Right);
            Assert.Equal((FixedSingle)376, player.Origin.X);
        }

        camera.PostThink();
        Assert.Equal((FixedSingle)248, camera.Left);
        Assert.Null(camera.FollowSnapshot.Left);
        Assert.Null(camera.FollowSnapshot.Right);
        Assert.Equal((FixedSingle)640, engine.CameraConstraintsBox.Right);
    }

    [Fact]
    public void X1CameraKeepsAnAlreadyMatchedRightLimitWhenOpeningLeft()
    {
        PinnedX1Player(136);
        var camera = engine.Camera;
        engine.CameraConstraintsBox = new(0, 0, 384, 768);
        for (int left = 128; left >= 116; left -= 2)
        {
            camera.PostThink();
            Assert.Equal((FixedSingle)left, camera.Left);
            Assert.Equal(left - 2, camera.FollowSnapshot.Left);
            Assert.Equal(128, camera.FollowSnapshot.Right);
        }
    }
}
