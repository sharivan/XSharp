using XSharp.Engine;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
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
