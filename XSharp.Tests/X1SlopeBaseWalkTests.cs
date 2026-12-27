using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X1 Rev 1, continuous Penguin movie, slots $0BA8 and +$2E.
    // Low WRAM SHA-256 bde56202c5682849f3b26274502c6453d6eb7116f152b6169595b29af56e72d9.
    [Fact]
    public void X1SlopeBaseLandingBesideTheEdgeUsesTheUpperMaterialBeforeFalling()
    {
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((112, 128), CollisionData.SLOPE_8_16);
        layout.AddMap((112, 144), CollisionData.DOWN_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Fall();
        player.ClearFloorContact();
        player.SetAirSpeed(FixedSingle.FromSubpixels(376));
        player.Velocity = (FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(704));
        static Vector Position(int x, int y) =>
            new(FixedSingle.FromSubpixels(x) - 1696, FixedSingle.FromSubpixels(y) - 1232);
        player.Origin = Position(467824, 347791);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);

        void Step(int x, int y, int vx, int vy, PlayerState state)
        {
            player.Tick(Keys.RIGHT);
            Assert.Equal(state, player.State);
            Assert.Equal(Position(x, y), player.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), player.Velocity);
        }

        // 1125..1129. On contact the center already passed the edge.
        // The rear probe still publishes $03 for the next two steps.
        Step(468200, 348047, 376, 768, PlayerState.FALL);
        Step(468656, 348047, 456, 0, PlayerState.WALK);
        Step(469112, 348047, 456, 0, PlayerState.WALK);
        Step(469112, 348047, 456, 0, PlayerState.FALL);
        Step(469488, 348111, 376, 64, PlayerState.FALL);
    }

    [Theory]
    [InlineData(false, CollisionData.SLOPE_8_16, 456)]
    [InlineData(false, CollisionData.SLOPE_12_16, 408)]
    [InlineData(false, CollisionData.SLOPE_16_8, 376)]
    [InlineData(false, CollisionData.NONE, 376)]
    [InlineData(true, CollisionData.SLOPE_16_8, 456)]
    [InlineData(true, CollisionData.SLOPE_16_12, 408)]
    [InlineData(true, CollisionData.SLOPE_8_16, 376)]
    [InlineData(true, CollisionData.NONE, 376)]
    public void X1SlopeBaseTrailingFootResamplesOnlyTheSupportingColumn(bool left, CollisionData upper, int speed)
    {
        var layout = engine.World.ForegroundLayout;
        int column = left ? 144 : 112;
        if (upper != CollisionData.NONE)
            layout.AddMap((column, 128), upper);
        layout.AddMap((column, 144), left ? CollisionData.UP_SLOPE_BASE : CollisionData.DOWN_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        int x = left ? 140 : 132;
        player.Origin = (x, 127);
        player.ConfirmFloorContact();
        var keys = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(keys);
        player.PushKeys(keys);
        player.Tick(keys);
        var vx = FixedSingle.FromSubpixels(left ? -speed : speed);
        Assert.Equal(PlayerState.WALK, player.State);
        Assert.Equal(vx, player.Velocity.X);
        Assert.Equal(x + vx, player.Origin.X);
    }
}
