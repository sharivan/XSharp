using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;
using Phase = XSharp.Bosses.X1.ArmoredArmadilloState;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1ArmadilloStageTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ChargedBusterTriggersGuardRecoilAndEightCounterShots(int profile)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true)
        {
            ProfileOverride = profile switch { 2 => PlayerProfile.X2, 3 => PlayerProfile.X3, _ => PlayerProfile.X1 }
        };
        stage.LoadX1(3, 2, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Armadillo>(game.Boss);
        var player = game.Player;
        game.PlayerGodMode = true;
        for (int t = 0; t < 1200 && (!boss.Alive || boss.Control.State < Phase.Jump); t++)
            stage.Tick(t < 330 ? Keys.NONE : Keys.RIGHT);
        Assert.True(boss.Alive, $"Player {player.Origin} boss {boss.Origin}");
        for (int i = 0; i < 1500 && boss.Control.State != Phase.Wait; i++) stage.Tick(Keys.SHOT);
        Assert.Equal(Phase.Wait, boss.Control.State);
        int sign = boss.Control.Facing;
        player.Origin = boss.Origin + (80 * sign, 4);
        player.Direction = sign > 0 ? Direction.LEFT : Direction.RIGHT;
        player.UpdatePartition(true);
        int x = boss.Origin.X.Floor();
        bool guarded = false;
        for (int i = 0; i < 30 && boss.Control.State != Phase.CounterStart; i++)
        {
            game.RNG.UpdateSeed(0x102);
            stage.Tick();
            guarded |= boss.Control.Guarding;
        }
        Assert.True(guarded, $"Boss {boss.Control.State} {boss.Origin}, HP {boss.Control.Health}, player {player.Origin}");
        Assert.Equal(Phase.CounterStart, boss.Control.State);
        for (int t = 0; t < 109; t++) stage.Tick();
        Assert.Equal(32, boss.Control.Health);
        Assert.Equal(x - sign * 4, boss.Origin.X.Floor());
        Assert.Equal(8, game.Entities.OfType<ArmadilloShot>().Count(s => s.Alive || s.Spawning));
    }
}
