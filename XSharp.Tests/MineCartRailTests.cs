using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private MineCart PlaceMineCart(int x, int y)
    {
        PrepareEventSpawning();
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", "03.xlevel"));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(x, y, false);
        PrepareFacingSprite<MineCart>(MineCart.Data.Key, "Original", MineCart.Data.Art.Frames.Length);
        Target().Origin = (x - 71, y - 24);
        var cart = engine.Entities.Create<MineCart>().Target;
        cart.Origin = (x, y);
        cart.Spawn();
        FinishSpawn(cart);
        return cart;
    }

    [Theory]
    [InlineData(282, 366, 367)]
    [InlineData(1774, 2394, 2386)]
    [InlineData(5847, 1104, 1101)]
    public void MineCartFindsTheRailBeforeBoarding(int x, int spawnY, int restingY)
    {
        var cart = PlaceMineCart(x, spawnY);
        for (int tick = 0; tick < 4; tick++)
        {
            StepCart(cart);
            Assert.Equal(new Vector(x, restingY), cart.Origin);
            Assert.Equal(Vector.NULL_VECTOR, cart.Velocity);
        }
        var player = engine.Player;
        player.Origin = (x, cart.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
        StepCart(cart);
        Assert.Equal(new Vector(x, restingY), cart.Origin);
        Assert.Equal(cart.Hitbox.Top, player.Hitbox.Bottom);
    }

    [Theory]
    [InlineData(282, 366, "x1-cart-rail.csv", 411)]
    [InlineData(5847, 1104, "x1-cart-final.csv", 547)]
    public void MineCartFollowsTheNativeRailWithRider(int x, int y, string reference, int visits)
    {
        var cart = PlaceMineCart(x, y);
        var player = engine.Player;
        var path = Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity", reference);
        int t = 0;
        foreach (var line in File.ReadLines(path).Skip(1))
        {
            var row = line.Split(',').Select(int.Parse).ToArray();
            Assert.Equal(++t, row[0]);
            if (t == 4)
                player.Origin = (cart.Origin.X, cart.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
            engine.Camera.SetOrigin(cart.Origin.X, cart.Origin.Y, false);
            StepCart(cart);
            Assert.False(cart.MarkedToRemove);
            Assert.Equal((t, row[1], row[2], row[3], row[4]),
                (t, cart.Origin.X.RawValue >> 8, cart.Origin.Y.RawValue >> 8,
                    cart.Velocity.X.RawValue >> 8, -(cart.Velocity.Y.RawValue >> 8)));
            Assert.Equal((t, row[5], row[6]), (t, cart.CurrentAnimation.CurrentFrame, cart.Direction == Direction.RIGHT ? 1 : 0));
            const System.Reflection.BindingFlags fields = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var mode = typeof(MineCart).GetField("mode", fields)!.GetValue(cart)!.ToString();
            Assert.Equal((t, row[7] switch
            {
                0 => "Idle", 2 when row[8] == 0 => "StartRoll", 2 => "Roll", 4 => "Rise", 6 => "Fall",
                _ => throw new InvalidDataException(line)
            }), (t, mode));
            Assert.Equal((t, row[9]), (t, (int)(byte)typeof(MineCart).GetField("contact", fields)!.GetValue(cart)!));
            if (t >= 4)
                Assert.Equal((t, row[10], row[11] + 13), (t, player.Origin.X.Floor(), player.Hitbox.Bottom.Floor()));
        }
        Assert.Equal(visits, t);
    }

    private MineCart BoardCart(int x, int y, Action? placeRail = null)
    {
        PrepareEventSpawning();
        Floor();
        placeRail?.Invoke();
        PrepareFacingSprite<MineCart>(MineCart.Data.Key, "Original", MineCart.Data.Art.Frames.Length);
        var player = Target();
        var cart = engine.Entities.Create<MineCart>().Target;
        cart.Origin = (x, y);
        cart.Spawn();
        FinishSpawn(cart);
        player.Origin = (x, cart.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
        StepCart(cart);
        StepCart(cart); // $88:98B6 initializes the rolling clock before the first displacement.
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
        Assert.Equal(Direction.RIGHT, cart.Direction);
        Assert.Equal(1, cart.Velocity.X);
        StepCart(cart);
        Assert.Equal(Direction.RIGHT, cart.Direction);
        Assert.Equal(-1, cart.Velocity.X);
        for (int i = 0; i < 9; i++) StepCart(cart);
        Assert.Equal(new Vector(118, 175), cart.Origin);
        Assert.Equal(Direction.LEFT, cart.Direction);
        Assert.InRange(cart.CurrentAnimation.CurrentFrame, 0, 1);
    }

    [Fact]
    public void MineCartFollowsFirstQuarterSlopeWithDeckOverhangingTheNextCell()
    {
        var cart = BoardCart(90, 111, () =>
        {
            var layout = engine.World.ForegroundLayout;
            layout.AddMap((80, 128), CollisionData.SOLID);
            for (int i = 0; i < 4; i++)
            {
                layout.AddMap((96 + 16 * i, 128), (CollisionData)(12 - i));
                layout.AddMap((96 + 16 * i, 144), CollisionData.DOWN_SLOPE_BASE);
            }
            layout.AddMap((160, 144), CollisionData.SOLID);
        });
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
