using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CheckpointEntryTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MothThirdCheckpointFacesLeftUntilTheFirstTurn(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(1, 3);
        var game = stage.Game;
        for (int tick = 0; tick <= 302; tick++)
        {
            stage.Tick();
            if (tick < 272) continue;
            var x = game.Player;
            Assert.Equal(Direction.LEFT, x.Direction);
            Assert.Equal(4224, x.Origin.X.Floor());
            Assert.Equal(0, x.Layer);
            if (tick <= 274)
                Assert.Equal(tick < 274 ? 1536 : 1544, x.Origin.Y.Floor());
            if (tick >= 274)
                Assert.Equal(tick < 294 ? PlayerState.SPAWN : tick < 302 ? PlayerState.SPAWN_END : PlayerState.STAND, x.State);
        }
        stage.Tick(Keys.RIGHT);
        Assert.Equal(Direction.RIGHT, game.Player.Direction);
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    [InlineData(3, true)]
    public void PlacedEnemiesWaitThroughReadyInBothSlotModes(int number, bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(number, 1);
        var game = stage.Game;
        for (int tick = 0; tick <= 275; tick++)
        {
            stage.Tick();
            Assert.Equal(tick is >= 141 and <= 270, game.ReadyHUD is { Alive: true, Visible: true });
            Assert.Equal(tick >= 274, game.Player.Alive);
            if (number == 2)
            {
                Assert.Equal(tick >= 272, game.AliveEntities.Any(e => e is CroakerHopper));
                Assert.DoesNotContain(game.AliveEntities, e => e is CroakerHopperProjectile);
            }
            else
            {
                Assert.Equal(tick >= 272, game.AliveEntities.Any(e => e is SeaCanthller));
                Assert.Equal(tick >= 273, game.AliveEntities.Any(e => e is SeaCanthllerPart));
            }
            if (tick >= 272) Assert.Equal(Direction.RIGHT, game.Player.Direction);
        }
    }
}
