using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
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
