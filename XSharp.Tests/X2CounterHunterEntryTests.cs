using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CounterHunterEntryTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ThirdFortressBeamClearsThePipeAtTheLeftFootOnEntryAndRetry(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(11, 1);
        var game = stage.Game;
        Player? previous = null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            for (int i = 0; i < 700 && !(game.Player != previous && game.Player is { Alive: true }); i++)
                stage.Tick();
            var player = game.Player;
            Assert.NotSame(previous, player);
            Assert.True(player.Alive);
            Assert.Equal(1, game.CurrentCheckpoint.Point);
            Assert.Equal(new Vector(1280, 2048), game.Camera.LeftTop);
            for (int t = 1; t <= 23; t++)
            {
                if (t > 1) stage.Tick();
                Assert.Equal(new Vector(1344, System.Math.Min(2048 + 8 * t, 2223)), player.Origin);
                Assert.Equal(new Vector(0, 8), player.Velocity);
                Assert.Equal(t >= 8, player.CheckCollisionWithWorld);
                Assert.Equal(t == 23 ? PlayerState.SPAWN_END : PlayerState.SPAWN, player.State);
            }
            for (int i = 0; i < 36 && !player.Standing; i++) stage.Tick();
            Assert.True(player.Standing && player.Landed);
            for (int i = 0; i < 10; i++) stage.Tick(Keys.RIGHT);
            Assert.True(player.Origin.X > 1344);
            if (attempt == 0)
            {
                previous = player;
                player.Die();
            }
        }
    }
}
