using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe SurfacePlayer(CollisionData surface, string profile, int x = 136)
    {
        var layout = engine.World.ForegroundLayout;
        for (int column = 64; column < 208; column += 16)
            layout.AddMap((column, 128), surface);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (x + 0.25, 112);
        SnesSlopeSurface.TryGetHeight(surface, x % 16, out int height);
        player.Origin += (0, Functions.GetMapBoundingBoxFromPos((128, 128)).Top +
            (surface.IsSlope() ? height : 0) + FixedSingle.HALF - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();
        return player;
    }

    [Theory]
    [InlineData(false, 10)]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    public void WhirlpoolOnlyStartsOnANewPressAndKeepsUnderwaterJumpSpeed(bool alreadyHeld, int duration)
    {
        var player = WaterPlayer(CollisionData.WATER, "x1-strict");
        for (int y = 32; y < 128; y += 16)
            engine.World.ForegroundLayout.AddMap((128, y), CollisionData.WATER);
        player.Origin = (136, 120);
        player.ClearFloorContact();
        player.Fall();
        player.Tick(alreadyHeld ? Keys.JUMP : Keys.NONE);
        player.Velocity = (0, 0);
        // Snes9x, first column. The controller adds its own one-pixel
        // lift after each player visit, independently of these velocities.
        foreach (int speed in new[] { 1363, 1330, 1297, 1264, 1231, 1198, 1165, 1132, 1099, 1066 }.Take(duration))
        {
            player.GrantWhirlpoolJump();
            var before = player.Origin;
            player.Tick(Keys.JUMP);
            if (alreadyHeld)
            {
                Assert.True(player.Falling);
                Assert.True(player.Velocity.Y >= 0);
                return;
            }
            Assert.Equal(FixedSingle.FromSubpixels(-speed), player.Velocity.Y);
            Assert.Equal(before.Y - FixedSingle.FromSubpixels(speed == 1363 ? 0 : speed), player.Origin.Y);
            player.Origin -= (0, 1);
        }
        player.GrantWhirlpoolJump();
        var release = player.Origin;
        player.Tick(Keys.NONE);
        Assert.True(player.Falling);
        Assert.Equal(release.Y + FixedSingle.FromSubpixels(64), player.Origin.Y);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WhirlpoolContactPermitsOneAirborneJumpOnTheNextPlayerVisit(bool immediate)
    {
        var player = WaterPlayer(CollisionData.WATER, "x1-strict");
        player.Origin = (136, 127);
        player.ClearFloorContact();
        player.Fall();
        player.GrantWhirlpoolJump();
        if (!immediate) player.Tick(Keys.NONE);
        var before = player.Origin;
        player.Tick(Keys.JUMP);
        Assert.Equal(immediate, player.Velocity.Y < 0);
        if (!immediate) return;
        Assert.Equal(before, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
    }

    [Theory]
    [InlineData("x1", true, false, true)]
    [InlineData("x1-strict", true, false, true)]
    [InlineData("x2", true, true, true)]
    [InlineData("x2", false, true, false)]
    [InlineData("x3", true, true, false)]
    [InlineData("x3", false, true, false)]
    public void SplashJumpUsesTheSelectedPhysicsAndIncomingAirSpeed(string profile, bool dash, bool jumps, bool fast)
    {
        var player = WaterPlayer(CollisionData.WATER_SURFACE, profile);
        player.Origin = (136, 127);
        player.ClearFloorContact();
        player.Fall();
        var speed = dash ? player.Physics.DashSpeed : player.Physics.WalkingSpeed;
        player.SetAirSpeed(speed);
        player.Velocity = (speed, 1);
        Assert.True(player.WorldCollider.TouchingWaterSurface);
        for (int i = 0; i < 4; i++)
        {
            player.Tick(Keys.RIGHT | Keys.JUMP);
            Assert.Equal(jumps, player.Velocity.Y < 0);
            Assert.Equal(fast ? player.Physics.DashSpeed : player.Physics.WalkingSpeed, player.AirSpeed);
            if (i > 0) Assert.Equal(player.AirSpeed, player.Velocity.X);
        }
    }

    [Theory]
    [InlineData("x1-strict", CollisionData.LEFT_CONVEYOR, -128)]
    [InlineData("x2", CollisionData.RIGHT_CONVEYOR, 128)]
    [InlineData("x3", CollisionData.LEFT_CONVEYOR, -128)]
    [InlineData("x3", CollisionData.RIGHT_CONVEYOR, 128)]
    [InlineData("x1-strict", CollisionData.LEFT_CONVEYOR_SLOPE_12_8, -256)]
    [InlineData("x1-strict", CollisionData.RIGHT_CONVEYOR_SLOPE_8_12, 256)]
    public void SurfaceConveyorCarriesWithoutChangingWalkSpeed(string profile, CollisionData surface, int subpixels)
    {
        var player = SurfacePlayer(surface, profile);
        var start = player.Origin;
        for (int i = 1; i <= 6; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(start.X + FixedSingle.FromSubpixels(subpixels * i), player.Origin.X);
            Assert.Equal(0, player.Velocity.X);
            Assert.True(player.Standing);
        }
    }

    [Fact]
    public void SurfaceConveyorSamplesTheNewFootAndDoesNotFollowAJump()
    {
        var player = SurfacePlayer(CollisionData.RIGHT_CONVEYOR, "x3");
        var start = player.Origin;
        player.Tick(Keys.NONE);
        Assert.Equal(start.X + FixedSingle.HALF, player.Origin.X);
        player.AscendingJump(12);
        player.ClearFloorContact();
        player.Velocity = (0, -3);
        player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < start.Y);
        Assert.Equal(start.X + FixedSingle.HALF, player.Origin.X);
    }

    [Theory]
    [InlineData("x2", CollisionData.SLIPPERY_SLOPE_8_0, -1)]
    [InlineData("x2", CollisionData.SLIPPERY_SLOPE_0_8, 1)]
    [InlineData("x3", CollisionData.SLIPPERY_SLOPE_12_8, -1)]
    [InlineData("x3", CollisionData.SLIPPERY_SLOPE_8_12, 1)]
    public void SurfaceIceSlidesDownhillEvenWithoutInput(string profile, CollisionData material, int direction)
    {
        var player = SurfacePlayer(material, profile);
        var start = player.Origin;
        // X2 $00:CF10 and X3 $00:D9F7 arm the slope after the first
        // movement visit. Initial support alone does not supply drift.
        player.Tick(Keys.NONE);
        Assert.Equal(start, player.Origin);
        Assert.True(player.Standing);
        player.Tick(Keys.NONE);
        Assert.Equal(start.X + FixedSingle.FromSubpixels(direction * 1016), player.Origin.X);
        Assert.Equal(0, player.Velocity.X);
        Assert.True(player.Standing);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void SurfaceIceKeepsMomentumAfterReleasingTheDirection(int direction)
    {
        var player = SurfacePlayer(CollisionData.SLIPPERY_BORDER_FLOOR, "x3");
        var input = direction > 0 ? Keys.RIGHT : Keys.LEFT;
        player.Walk(direction > 0 ? Direction.RIGHT : Direction.LEFT);
        player.PushKeys(input);
        player.PushKeys(input);
        for (int i = 0; i < 6; i++) player.Tick(input);
        for (int i = 0; i < 4; i++) player.Tick(Keys.NONE);
        var start = player.Origin;
        player.Tick(Keys.NONE);
        var first = (player.Origin.X - start.X) * direction;
        Assert.True(first > 0);
        start = player.Origin;
        player.Tick(Keys.NONE);
        Assert.Equal(first - FixedSingle.FromSubpixels(direction > 0 ? 15 : 17), (player.Origin.X - start.X) * direction);
        for (int i = 0; i < 35; i++) player.Tick(Keys.NONE);
        start = player.Origin;
        player.Tick(Keys.NONE);
        Assert.Equal(start, player.Origin);
    }

    [Fact]
    public void SurfaceMudSinksToTheSolidBottomAndLetsThePlayerJumpOut()
    {
        var player = SurfacePlayer(CollisionData.MUD, "x1-strict");
        for (int x = 64; x < 208; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 144), CollisionData.SOLID);
        // Start exactly on the material boundary.
        player.Origin -= (0, FixedSingle.HALF);
        var start = player.Origin;
        for (int i = 1; i <= 128; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(start.Y + FixedSingle.FromSubpixels(32 * i), player.Origin.Y);
            Assert.True(player.Landed);
        }
        for (int i = 0; i < 8; i++) player.Tick(Keys.NONE);
        Assert.Equal(start.Y + 16, player.Origin.Y);
        Assert.False(player.BlockedUp);
        for (int i = 0; i < 6; i++) player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < start.Y);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SurfaceMudHalvesWholeSideStepsButRetainsFractions(bool right)
    {
        var player = SurfacePlayer(CollisionData.MUD, "x1-strict");
        player.Origin += (0, 10);
        player.Walk(right ? Direction.RIGHT : Direction.LEFT);
        var keys = right ? Keys.RIGHT : Keys.LEFT;
        player.PushKeys(keys);
        player.PushKeys(keys);
        var start = player.Origin;
        player.Tick(keys);
        var requested = start.X + player.Velocity.X;
        int pixels = requested.Floor() - start.X.Floor();
        Assert.NotEqual(0, pixels);
        Assert.Equal(requested - (pixels - pixels / 2), player.Origin.X);
        Assert.True(player.Walking);
    }

    [Fact]
    public void SurfaceConveyorDoesNotPushThroughAWall()
    {
        var player = SurfacePlayer(CollisionData.RIGHT_CONVEYOR, "x3", 148);
        for (int y = 80; y < 128; y += 16)
            engine.World.ForegroundLayout.AddMap((160, y), CollisionData.SOLID);
        for (int tick = 0; tick < 28; tick++) player.Tick(Keys.NONE);
        Assert.True(player.BlockedRight);
        Assert.True(player.CollisionBox.Right.Floor() <= 160);
        Assert.True(player.Standing);
    }
}
