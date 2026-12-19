using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PinnedX1Player(FixedSingle x)
    {
        for (int column = 6; column < 26; column++)
            engine.World.ForegroundLayout.AddMap((column * 16, 320), CollisionData.SOLID);
        // Prepare enters idle and latches support at the current feet. The
        // walking tests start with floor contact from the preceding update.
        var player = engine.Entities.Create<Probe>(new { Origin = new Vector(x, 303) }).Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        Assert.True(player.Landed);
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new(128, 0, 256, 768);
        var camera = engine.Camera;
        camera.Size = (256, 224);
        camera.NoConstraints = false;
        camera.SetOrigin((256, 303), false);
        camera.FocusOn = player;
        camera.PostThink();
        return player;
    }

    [Theory]
    [InlineData(true, 376, 120, 240, 104)]
    [InlineData(false, 136, 120, 0, 136)]
    public void X1CameraLimitsThePlayerIntegerAfterWalkingWithoutChangingSpeed(
        bool right, int x, int startFraction, int firstFraction, int secondFraction)
    {
        // Right edge is X1 Intro samples 2345..2347 translated by -2436.
        var player = PinnedX1Player(x + FixedSingle.FromSubpixels(startFraction));
        var key = right ? Keys.RIGHT : Keys.LEFT;
        player.Walk(right ? Direction.RIGHT : Direction.LEFT);
        player.PushKeys(key);
        player.PushKeys(key);
        var speed = FixedSingle.FromSubpixels(right ? 376 : -376);
        foreach (int fraction in new[] { firstFraction, secondFraction })
        {
            var before = player.Origin;
            player.Tick(key);
            Assert.Equal(before.X + speed, player.Origin.X);
            engine.Camera.PostThink();
            Assert.Equal(x + FixedSingle.FromSubpixels(fraction), player.Origin.X);
            Assert.Equal(speed, player.ControllerVelocity.X);
            Assert.True(player.WalkingOnly);
            Assert.Equal((FixedSingle)128, engine.Camera.Left);
        }
    }

    [Fact]
    public void X1CameraUsesTheOldLockOnceThenOpensWithThePlayersIntegerMovement()
    {
        // Clip 0 samples 2410..2415. At 2411 the actor releases both limits
        // after player movement but before the camera consumes the old lock.
        var player = PinnedX1Player(376.4375);
        player.Walk(Direction.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        var samples = new[]
        {
            (Keys.RIGHT, 376.90625, 128),
            (Keys.RIGHT, 378.375, 130),
            (Keys.RIGHT, 379.84375, 134),
            (Keys.RIGHT, 381.3125, 137),
            (Keys.NONE, 381.3125, 141)
        };
        foreach (var (key, x, left) in samples)
        {
            player.Tick(key);
            engine.CameraConstraintsBox = new(0, 0, 768, 768);
            engine.Camera.PostThink();
            Assert.Equal((FixedSingle)x, player.Origin.X);
            Assert.Equal((FixedSingle)left, engine.Camera.Left);
            Assert.Equal(FixedSingle.FromSubpixels(376), player.ControllerVelocity.X);
        }
    }

    [Fact]
    public void X1CameraReleasesLeftAndStopsLimitingFollowWhenCentered()
    {
        var player = PinnedX1Player(136);
        var camera = engine.Camera;
        engine.CameraConstraintsBox = new(0, 0, 768, 768);
        camera.PostThink();
        Assert.Equal((FixedSingle)128, camera.Left);
        player.Origin = (134, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)126, camera.Left);
        player.Origin = (133, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)122, camera.Left);
        player.Origin = (250, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)122, camera.Left);
        player.Origin = (220, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)114, camera.Left);
    }
}
