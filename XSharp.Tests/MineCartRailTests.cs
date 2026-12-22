using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private MineCart BoardCart(int x, int y)
    {
        PrepareEventSpawning();
        Floor();
        PrepareFacingSprite<MineCart>(MineCart.Data.Key, "Original", MineCart.Data.Art.Frames.Length);
        var player = Target();
        var cart = engine.Entities.Create<MineCart>().Target;
        cart.Origin = (x, y);
        cart.Spawn();
        FinishSpawn(cart);
        player.Origin = (x, cart.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
        StepCart(cart);
        return cart;
    }

    private static void StepCart(MineCart cart)
    {
        cart.PreThink();
        cart.DoFrame();
        cart.PostThink();
    }

    [Fact]
    public void MineCartDoesNotCarryAnAscendingRider()
    {
        var cart = BoardCart(100, 175);
        var player = engine.Player;
        var position = player.Origin;
        player.Velocity = (0, -2);
        StepCart(cart);
        Assert.Equal(101, cart.Origin.X);
        Assert.Equal(position, player.Origin);
    }

    [Fact]
    public void MineCartDescendsBetweenSolidWallsWithoutReattachingToTheirSides()
    {
        var cart = BoardCart(128, 64);
        var layout = engine.World.ForegroundLayout;
        for (int y = 48; y < 192; y += 16)
        {
            layout.AddMap((96, y), CollisionData.SOLID);
            layout.AddMap((160, y), CollisionData.SOLID);
        }
        for (int tick = 0; tick < 120; tick++)
        {
            StepCart(cart);
            Assert.InRange(cart.Origin.X.Floor(), 127, 144);
        }
        Assert.Equal(175, cart.Origin.Y.Floor());
    }

    [Fact]
    public void MineCartUsesLeadingTerrainProbeAndLeavesRealWallAfterOneReversal()
    {
        var cart = BoardCart(100, 175);
        engine.World.ForegroundLayout.AddMap((144, 176), CollisionData.SOLID);
        for (int i = 0; i < 28; i++) StepCart(cart);
        Assert.Equal(new Vector(128, 175), cart.Origin);
        Assert.Equal(Direction.RIGHT, cart.Direction);
        StepCart(cart);
        Assert.Equal(Direction.LEFT, cart.Direction);
        Assert.Equal(-1, cart.Velocity.X);
        for (int i = 0; i < 10; i++) StepCart(cart);
        Assert.Equal(new Vector(118, 175), cart.Origin);
        Assert.Equal(Direction.LEFT, cart.Direction);
        Assert.InRange(cart.CurrentAnimation.CurrentFrame, 0, 1);
    }

    [Fact]
    public void MineCartFollowsFirstQuarterSlopeWithDeckOverhangingTheNextCell()
    {
        var cart = BoardCart(90, 111);
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((80, 128), CollisionData.SOLID);
        for (int i = 0; i < 4; i++)
        {
            layout.AddMap((96 + 16 * i, 128), (CollisionData)(12 - i));
            layout.AddMap((96 + 16 * i, 144), CollisionData.DOWN_SLOPE_BASE);
        }
        layout.AddMap((160, 144), CollisionData.SOLID);
        for (int tick = 0; tick < 50 && cart.Origin.X < 160; tick++)
        {
            var previous = cart.Origin;
            StepCart(cart);
            Assert.True(cart.Origin.X > previous.X);
            int offset = System.Math.Clamp(cart.Origin.X.Floor() - 95, 0, 64);
            Assert.Equal(111 + offset / 4, cart.Origin.Y);
        }
        Assert.True(cart.Origin.X >= 160);
        Assert.InRange((double)cart.Velocity.X, 3.5, 5);
    }
}
