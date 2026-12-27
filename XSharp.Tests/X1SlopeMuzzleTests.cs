using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    // Ride 345, 349 and opening 424. Translate the floor by whole tiles.
    [InlineData(CollisionData.SLOPE_8_4, 10 * 256 + 98, 163, true)]
    [InlineData(CollisionData.SLOPE_4_0, 8 * 256 + 54, 163, true)]
    [InlineData(CollisionData.SLOPE_0_4, 2 * 256 + 136, 65, false)]
    public void X1GroundMuzzleUsesMovedXAndTheYBeforeFloorAdjustment(
        CollisionData slope, int x, int fractionY, bool dash)
    {
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), slope);
        foreground.AddMap((128, 144), dash ? CollisionData.UP_SLOPE_BASE : CollisionData.DOWN_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        if (dash)
        {
            player.Dash(Direction.RIGHT);
            player.Velocity = (player.Physics.DashSpeed, 0);
        }
        else
            player.Walk(Direction.RIGHT);

        Assert.True(SnesSlopeSurface.TryGetHeight(slope, x >> 8, out int height));
        player.Origin = (128 + FixedSingle.FromSubpixels(x), 128);
        var surface = Functions.GetMapBoundingBoxFromPos((128, 128)).Top + height;
        player.Origin += (0, surface + FixedSingle.FromSubpixels(fractionY) - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();
        var before = player.Origin;
        var input = dash ? Keys.RIGHT | Keys.DASH : Keys.RIGHT;
        player.PushKeys(input);
        player.PushKeys(input);
        player.Tick(input);

        Assert.True(player.Origin.X > before.X);
        Assert.Equal(before.Y + (dash ? -1 : 1), player.Origin.Y);
        Assert.Equal(player.Origin.X, player.X1GunAnchor.X);
        Assert.Equal(before.Y, player.X1GunAnchor.Y);
    }
}
