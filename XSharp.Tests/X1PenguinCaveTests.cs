using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void TighteningLowerBoundAllowsOneLastFollowThenClosesTwoPixelsAtATime()
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (300, 411);
        var camera = engine.Camera;
        camera.Size = (256, 224);
        camera.NoConstraints = false;
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new(0, 0, 768, 768);
        camera.SetOrigin((300, 411), false);
        camera.FocusOn = player;
        camera.PostThink();

        // Capsule frames 1563..1578 translated up one scene.
        engine.CameraConstraintsBox = new(0, 0, 768, 480);
        camera.PostThink();
        Assert.Equal((FixedSingle)283, camera.Top);
        player.Origin = (300, 412);
        camera.PostThink();
        Assert.Equal((FixedSingle)284, camera.Top);
        for (int top = 282; top >= 256; top -= 2)
        {
            camera.PostThink();
            Assert.Equal((FixedSingle)top, camera.Top);
        }
        camera.PostThink();
        Assert.Equal((FixedSingle)256, camera.Top);
    }

    [Fact]
    public void RideLandingPulseFeedsTheNextVerticalFollowBeforeItIsClamped()
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var camera = engine.Camera;
        camera.Size = (256, 224);
        camera.SetOrigin((300, 362), false);
        player.Origin = (300, 333);
        camera.FocusOn = player;
        // Ride 86..88 translated up by 500 pixels. Only the first update
        // receives the prior +2 pulse. The next rise reaches the upper band.
        camera.CarryVerticalShake(2);
        player.Origin = (300, 332);
        camera.PostThink();
        Assert.Equal((FixedSingle)236, camera.Top);
        player.Origin = (300, 330);
        camera.PostThink();
        Assert.Equal((FixedSingle)234, camera.Top);
        player.Origin = (300, 332);
        camera.PostThink();
        Assert.Equal((FixedSingle)234, camera.Top);
    }

    [Fact]
    public void ReturningCameraStopsWhenTheMovingFocusMeetsIt()
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (285, 300);
        var camera = engine.Camera;
        camera.Size = (256, 224);
        camera.SetOrigin((300, 300), false);
        camera.RestoreFocus(player, 2);

        camera.PostThink();
        Assert.Equal((FixedSingle)298, camera.Origin.X);
        player.Origin = (298, 300);
        camera.PostThink();

        Assert.Equal((FixedSingle)298, camera.Origin.X);
        Assert.False(camera.Moving);
    }

    [Theory]
    [InlineData(1257, 1135)]
    [InlineData(1231, 1135)]
    [InlineData(1230, 1134)]
    [InlineData(1264, 1136)]
    public void X1StrictCameraKeepsTheVerticalBandDuringCaveJumps(int y, int top)
    {
        Probe player = engine.Entities.Create<Probe>(new { Origin = new XSharp.Math.Fixed.Geometry.Vector(128, 239) });
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((128, 239), false);
        engine.Camera.FocusOn = player;
        player.Origin = (128, y - 1024);
        engine.Camera.PostThink();
        Assert.Equal((FixedSingle)(top - 1024), engine.Camera.Top);
    }

    [Fact]
    public void X1StrictPenguinCaveWalkOffRequestsFallBeforeDisplacement()
    {
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        // Cave frames 271..273. The center foot has just cleared the ledge.
        player.Origin = (FixedSingle.FromSubpixels(428088 - 1536 * 256), FixedSingle.FromSubpixels(290729 - 1024 * 256));
        player.Walk(Direction.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        var lastWalk = player.Origin;
        player.Tick(Keys.RIGHT);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(lastWalk, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(0), player.Velocity.Y);
        player.Tick(Keys.RIGHT);
        Assert.Equal(FixedSingle.FromSubpixels(428464 - 1536 * 256), player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(290793 - 1024 * 256), player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
        Assert.Equal(PlayerState.FALL, player.State);
    }

    [Fact]
    public void X1StrictCaveDescentWaitsForCenterFootBeforeLanding()
    {
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((192, 240), CollisionData.SLOPE_0_8);
        layout.AddMap((208, 240), CollisionData.SLOPE_8_16);
        layout.AddMap((192, 256), CollisionData.DOWN_SLOPE_BASE);
        layout.AddMap((208, 256), CollisionData.DOWN_SLOPE_BASE);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Fall();
        player.Origin = (X(445384), Y(319529));
        player.Velocity = (Speed(376), Speed(1472));
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        Check(445760, 321001, 376, 1472);
        Check(446136, 321193, 376, 1472);
        Check(446592, 321449, 456, 0);
        for (int index = 1; index <= 9; index++)
            Check(446592 + index * 456, 321449 + (index - (index >= 7 ? 1 : 0)) * 256, 456, 0);
        Check(451152, 323497, 456, 0);

        static FixedSingle Speed(int value) => FixedSingle.FromSubpixels(value);
        static FixedSingle X(int value) => Speed(value - 1536 * 256);
        static FixedSingle Y(int value) => Speed(value - 1024 * 256);
        void Check(int x, int y, int vx, int vy)
        {
            player.Tick(Keys.RIGHT);
            Assert.Equal(X(x), player.Origin.X);
            Assert.Equal(Y(y), player.Origin.Y);
            Assert.Equal(Speed(vx), player.Velocity.X);
            Assert.Equal(Speed(vy), player.Velocity.Y);
        }
    }
}
