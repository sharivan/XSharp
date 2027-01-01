using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1AirportPassengerTests
{
    private static void EnterAirport(PackagedStage stage)
    {
        stage.LoadX1(5, 0);
        var game = stage.Game;
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        for (int i = 0; i < 120; i++) stage.Tick();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CrossingScriptStartsTheLiftsAndReplacesPassengersAcrossTheGap(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        EnterAirport(stage);
        var game = stage.Game;
        var x = game.Player;
        x.NoClip = x.Invincible = true;
        x.Origin = (1400, 779);
        game.Camera.NoConstraints = true;
        game.Camera.FocusOn = x;
        game.Camera.SetOrigin(x.Origin, false);
        for (int i = 0; i < 10; i++) stage.Tick();
        int Lifts() => game.Entities.OfType<PathPlatform>().Count(d => d.Alive && d.Parent?.TargetName == "airport_lifts");
        Assert.Equal(0, Lifts());
        var passengers = new HashSet<int>();
        for (int i = 0; i < 350; i++)
        {
            stage.Tick(Keys.RIGHT);
            if (x.Origin.X > 1650 && x.Origin.X < 3400) Assert.Equal(12, Lifts());
            var rider = Riders(game).SingleOrDefault();
            if (rider is { Visible: true })
            {
                Assert.Equal(rider.Carrier.Target.PixelOrigin - (0, 19), rider.PixelOrigin);
                passengers.Add(rider.PixelOrigin.X.Floor());
            }
        }
        Assert.True(x.Origin.X >= 3480);
        Assert.Equal(new[] { 1968, 2624, 3120 }, passengers.Order());
        Assert.Equal(0, Lifts());
        Assert.Empty(Riders(game));
        passengers.Clear();
        for (int i = 0; i < 380 && x.Origin.X >= 1480; i++)
        {
            stage.Tick(Keys.LEFT);
            if (x.Origin.X > 1650 && x.Origin.X < 3400) Assert.Equal(12, Lifts());
            if (Riders(game).SingleOrDefault() is { Visible: true } rider)
                passengers.Add(rider.PixelOrigin.X.Floor());
        }
        Assert.True(x.Origin.X < 1480);
        Assert.Equal(new[] { 2128, 2624, 3120 }, passengers.Order());
        Assert.Equal(0, Lifts());
        Assert.Empty(Riders(game));
    }

    [Theory]
    [InlineData(560, 1120, -1, true)]
    [InlineData(624, 1184, 1, true)]
    [InlineData(560, 1120, -1, false)]
    [InlineData(624, 1184, 1, false)]
    public void CircuitCarriesTheLastStepButCannotSupportXBesideTheRail(int x, int y, int dy, bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        EnterAirport(stage);
        var game = stage.Game;
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (464, 1040);
        var player = game.Player;
        player.Invincible = true;
        var points = game.Entities.OfType<PathPlatformPoint>().Where(a => a.TargetName == "airport_circuit").ToArray();
        Assert.Equal(10, points.Length);
        foreach (var point in points) point.StartPath();
        game.CompleteGameplaySpawns();
        var deck = Assert.Single(game.Entities.OfType<PathPlatform>(), d => d.Alive && d.Origin == new Vector(x, y));
        Assert.Equal(x - 15, deck.Hitbox.Left.Floor());
        Assert.Equal(y - 19, deck.Hitbox.Top.Floor());
        int side = slots ? 1 : -1;
        player.Origin = (x + side * 21, y + dy - 32);
        for (int t = 1; t <= 8; t++)
        {
            stage.Tick();
            Assert.Equal(new Vector(x, y + dy * t), deck.Origin);
            Assert.Equal(Direction.DOWN, deck.GetPlayerSolidContact(player).BlockingSides);
            Assert.Equal(deck.PixelOrigin + (side * 21, -32), player.PixelOrigin);
        }
        player.Origin += (side, 0);
        stage.Tick();
        Assert.Equal(deck.PixelOrigin + (side * 22, -32), player.PixelOrigin);
        Assert.Equal(Direction.NONE, deck.GetPlayerSolidContact(player).BlockingSides);
        stage.Tick();
        Assert.Equal(deck.PixelOrigin + (side * 22, -32 - dy), player.PixelOrigin);
        Assert.Equal(Direction.NONE, deck.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(dy < 0 ? (side > 0 ? Direction.LEFT : Direction.RIGHT) : Direction.NONE, deck.GetPlayerSolidContact(player).WallJumpSide);
        for (int i = 0; i < 8; i++) stage.Tick();
        Assert.False(player.Landed);
        Assert.True(player.Velocity.Y > 0);

        // Isolate the item pass from the player's gravity and inputs.
        foreach (var sign in new[] { -1, 1 })
        {
            var wall = sign < 0 ? Direction.RIGHT : Direction.LEFT;
            Check(20, -30, 21, -30, wall, wall);
            Check(21, -31, 21, -31, wall, wall);
            Check(22, -31, 22, -31, Direction.NONE, wall);
            Check(29, -31, 29, -31, Direction.NONE, wall);
            Check(30, -31, 30, -31, Direction.NONE, Direction.NONE);
            Check(0, 8, 0, 8, Direction.UP, Direction.NONE);
            Check(0, 9, 0, 9, Direction.NONE, Direction.NONE);
            Check(20, -31, 20, -32, Direction.DOWN, Direction.NONE);
            Check(22, -32 - dy, 22, -32, Direction.NONE, Direction.NONE);

            void Check(int dx, int offset, int afterX, int afterY, Direction block, Direction jump)
            {
                player.Origin = deck.PixelOrigin + (sign * dx, dy + offset);
                deck.PreThink();
                deck.DoFrame();
                deck.PostThink();
                Assert.Equal(deck.PixelOrigin + (sign * afterX, afterY), player.PixelOrigin);
                Assert.Equal(block, deck.GetPlayerSolidContact(player).BlockingSides);
                Assert.Equal(jump, deck.GetPlayerSolidContact(player).WallJumpSide);
            }
        }
    }

    private static PathPlatform StartLifts(PackagedStage stage)
    {
        EnterAirport(stage);
        var game = stage.Game;
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (1648, 640);
        game.Player.Origin = (1810, 742);
        // The camera is staged above the gap. Keep X in the air so
        // the death freeze cannot interrupt the platform physics pass.
        game.Player.NoClip = true;
        game.Player.Invincible = true;
        var points = game.Entities.OfType<PathPlatformPoint>().Where(a => a.TargetName == "airport_lifts").ToArray();
        Assert.Equal(12, points.Length);
        foreach (var point in points) point.StartPath();
        game.CompleteGameplaySpawns();
        return Assert.Single(game.Entities.OfType<PathPlatform>(), d => d.Alive && d.Origin.X == 1968);
    }

    private static Flamer[] Riders(BaseEngine game) =>
        game.Entities.OfType<Flamer>().Where(f => (f.Alive || f.Spawning) && !f.MarkedToRemove).ToArray();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LiftReturnConsumesTheCounterAndKeepsThePassengerOnTheMovingDeck(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var deck = StartLifts(stage);
        var game = stage.Game;
        for (int t = 0; t < 9; t++) stage.Tick();
        game.Camera.LeftTop = (1649, 640);
        stage.Tick();
        Assert.Empty(Riders(game));
        game.Camera.LeftTop = (1648, 640);
        for (int t = 0; t < 10; t++) stage.Tick();
        game.Camera.LeftTop = (1649, 640);
        stage.Tick();
        var rider = Assert.Single(Riders(game));
        Assert.True(rider.FollowsCarrier);
        Assert.Same(deck, rider.Carrier.Target);
        Assert.Equal(6, rider.Health.Floor());
        Assert.False(rider.Visible);
        game.Camera.LeftTop = (1800, 640);
        bool rising = false, falling = false;
        for (int t = 0; t < 150; t++)
        {
            stage.Tick();
            Assert.Same(rider, Assert.Single(Riders(game)));
            Assert.Equal(deck.PixelOrigin - (0, 19), rider.PixelOrigin);
            rising |= deck.Velocity.Y < 0;
            falling |= deck.Velocity.Y > 0;
        }
        Assert.True(rising && falling);
        game.Camera.LeftTop = (1648, 640);
        stage.Tick();
        Assert.Empty(Riders(game));
        Assert.True(deck.Alive);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FlameLinksBlockTheSecondLiftUntilAnotherReturn(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var first = StartLifts(stage);
        var game = stage.Game;
        game.Player.Origin = (1900, 693);
        for (int t = 0; t < 20; t++) stage.Tick();
        game.Camera.LeftTop = (1728, 640);
        for (int t = 0; t < 20; t++) stage.Tick();
        var rider = Assert.Single(Riders(game));
        Assert.Equal(2, game.Entities.OfType<FlamerFlame>().Count());
        game.Player.Hurt(rider, 10);
        stage.Tick();
        Assert.True(first.Alive);
        Assert.Empty(Riders(game));
        Assert.NotEmpty(game.Entities.OfType<FlamerFlame>());
        game.Camera.LeftTop = (1729, 640);
        for (int t = 0; t < 15; t++) stage.Tick();
        Assert.Empty(game.Entities.OfType<FlamerFlame>());
        Assert.Empty(Riders(game));
        game.Camera.LeftTop = (1728, 640);
        for (int t = 0; t < 10; t++) stage.Tick();
        game.Camera.LeftTop = (1729, 640);
        stage.Tick();
        var second = Assert.Single(Riders(game));
        var deck = Assert.IsType<PathPlatform>(second.Carrier.Target);
        Assert.Equal(2048, deck.Origin.X.Floor());
        stage.Tick();
        Assert.Equal(deck.PixelOrigin - (0, 19), second.PixelOrigin);
    }

    [Fact]
    public void FailedLiftReturnNeedsTenFreshOutsidePassesEvenAfterASlotOpens()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var deck = StartLifts(stage);
        var game = stage.Game;
        var pool = SnesObjectPoolController.GetOrCreate(game, 0x0E68, 64, 15).Pool;
        int next = 10000;
        while (pool.HasFree) Assert.True(pool.TryAllocate(next++, out _));
        for (int t = 0; t < 10; t++) stage.Tick();
        game.Camera.LeftTop = (1649, 640);
        stage.Tick();
        Assert.Empty(Riders(game));
        pool.Release(next - 1, new Vector(1968, 690));
        stage.Tick();
        Assert.Empty(Riders(game));
        game.Camera.LeftTop = (1648, 640);
        for (int t = 0; t < 10; t++) stage.Tick();
        game.Camera.LeftTop = (1649, 640);
        stage.Tick();
        var rider = Assert.Single(Riders(game));
        Assert.Equal(new Vector(1968, 690), rider.PixelOrigin);
        stage.Tick();
        Assert.Equal(deck.PixelOrigin - (0, 19), rider.PixelOrigin);
    }
}
