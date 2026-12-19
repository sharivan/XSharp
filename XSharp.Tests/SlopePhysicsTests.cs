using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void PenguinOpeningApexResolvesAnUphillStep()
    {
        // Opening movie 640..641, entering a shallow slope from the left.
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), CollisionData.SLOPE_16_12);
        foreground.AddMap((128, 144), CollisionData.UP_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.AscendingJump(20);
        player.ClearFloorContact();
        var speed = FixedSingle.FromSubpixels(376);
        player.SetAirSpeed(speed);
        player.Velocity = (speed, FixedSingle.FromSubpixels(-19));
        player.Origin = (FixedSingle.FromSubpixels(220960) - 736, FixedSingle.FromSubpixels(291257) - 1008);
        var input = Keys.RIGHT;
        player.PushKeys(input);
        player.PushKeys(input);
        player.Tick(input);
        Assert.Equal(FixedSingle.FromSubpixels(221336) - 736, player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(290809) - 1008, player.Origin.Y);
        Assert.True(player.Falling);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
    }

    [Fact]
    public void PenguinSlopeAtJumpApexWaitsForCenterContact()
    {
        // Ride Armor movie 371..374, translated by whole tiles.
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), CollisionData.SLOPE_16_8);
        foreground.AddMap((144, 128), CollisionData.SLOPE_8_0);
        foreground.AddMap((160, 128), CollisionData.SOLID);
        foreground.AddMap((128, 144), CollisionData.UP_SLOPE_BASE);
        foreground.AddMap((144, 144), CollisionData.UP_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.AscendingJump(20);
        player.ClearFloorContact();
        var speed = FixedSingle.FromSubpixels(885);
        player.SetAirSpeed(speed);
        player.Velocity = (speed, FixedSingle.FromSubpixels(-19));
        player.Origin = (FixedSingle.FromSubpixels(1434692) - 5472, FixedSingle.FromSubpixels(146068) - 448);
        var input = Keys.RIGHT | Keys.DASH | Keys.JUMP;
        player.PushKeys(input);
        player.PushKeys(input);

        void Step(int x, int y, int vx, int vy)
        {
            player.Tick(input);
            Assert.Equal(FixedSingle.FromSubpixels(x) - 5472, player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(y) - 448, player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(vx), player.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(vy), player.Velocity.Y);
        }

        Step(1435577, 146113, 885, 45);
        Assert.True(player.GoingUp);
        Step(1436462, 145665, 885, 64);
        Assert.True(player.Falling);
        Step(1436838, 145665, 376, 0);
        Assert.True(player.Walking);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GroundDashContinuesFromDescendingSlopeOntoLevelFloor(bool right)
    {
        int slopeX = right ? 128 : 144;
        int floorX = right ? 144 : 128;
        var slope = right ? CollisionData.SLOPE_12_16 : CollisionData.SLOPE_16_12;
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((slopeX, 128), slope);
        foreground.AddMap((slopeX, 144), right ? CollisionData.DOWN_SLOPE_BASE : CollisionData.UP_SLOPE_BASE);
        foreground.AddMap((floorX, 144), CollisionData.SOLID);
        foreground.AddMap((floorX + (right ? 16 : -16), 144), CollisionData.SOLID);

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var direction = right ? Direction.RIGHT : Direction.LEFT;
        player.Dash(direction);
        var horizontalSpeed = right ? player.Physics.DashSpeed : -player.Physics.DashSpeed;
        player.Velocity = (horizontalSpeed, 0);
        player.Origin = (right ? 141.75 : 147.25, 128);
        var levelFloor = Functions.GetMapBoundingBoxFromPos((floorX, 144)).Top;
        player.Origin += (0, levelFloor - 1 + FixedSingle.HALF - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();
        Assert.True(player.Landed);

        var input = (right ? Keys.RIGHT : Keys.LEFT) | Keys.DASH;
        player.PushKeys(input);
        player.PushKeys(input);
        var start = player.Origin;
        player.Tick(input);

        Assert.Equal((start.X + horizontalSpeed, start.Y + 1), (player.Origin.X, player.Origin.Y));
        player.Tick(input);
        Assert.True(player.Dashing);
        Assert.Equal((start.X + horizontalSpeed * 2, start.Y + 1), (player.Origin.X, player.Origin.Y));
        Assert.Equal(horizontalSpeed, player.Velocity.X);
    }

    [Fact]
    public void StandingOnSlopeKeepsCenterContactBesideHigherFlatTile()
    {
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), CollisionData.SLOPE_4_0);
        foreground.AddMap((144, 128), CollisionData.SOLID);

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (FixedSingle.FromSubpixels(142 * 256 + 128), 128);
        Assert.True(SnesSlopeSurface.TryGetHeight(CollisionData.SLOPE_4_0, 14, out int height));
        var slopeTop = Functions.GetMapBoundingBoxFromPos((128, 128)).Top;
        player.Origin += (0, slopeTop + height + FixedSingle.HALF - player.CollisionBox.Bottom);
        var standingOrigin = player.Origin;

        Assert.True(player.WorldCollider.LandedOnBlock);
        player.ConfirmFloorContact();
        player.Tick(Keys.NONE);

        Assert.True(player.Standing);
        Assert.Equal(standingOrigin, player.Origin);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PlayerCanWalkOnASlopeBesideAWaterSurface(bool slopeOnRight)
    {
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((slopeOnRight ? 112 : 128, 128), CollisionData.WATER_SURFACE);
        foreground.AddMap((slopeOnRight ? 128 : 112, 128),
            slopeOnRight ? CollisionData.SLOPE_0_8 : CollisionData.SLOPE_8_0);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (128, 128);
        player.Origin += (0, 132 - player.CollisionBox.Bottom);
        var direction = slopeOnRight ? Direction.RIGHT : Direction.LEFT;
        player.Walk(direction);

        Assert.True(player.WorldCollider.LandedOnSlope);
        Assert.True(player.WorldCollider.DownMaskFlags.HasFlag(CollisionFlags.SLOPE | CollisionFlags.SHIFT1));
        var before = player.Origin;
        player.Tick(slopeOnRight ? Keys.RIGHT : Keys.LEFT);

        Assert.Equal(direction.GetHorizontalSignal(), (player.Origin.X - before.X).Signal);
        Assert.True(player.WorldCollider.LandedSlope.HCathetus > 0);
    }
}
