using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;
using Phase = XSharp.Bosses.X3.VoltCatfishPhase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CatfishChargeTests
{
    [Fact]
    public void ConsecutiveChargesMirrorBothOrbsAtTheLandingAnchor()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(5, 2, levelTest: true);
        var game = stage.Game;
        var boss = game.Entities.OfType<VoltCatfish>().Single();
        string Status() => $"{boss.Origin} {boss.Control?.Phase} X {game.Player?.Origin} camera {game.Camera.LeftTop}";
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, Landed: true, InputLocked: false }; i++)
            stage.Tick();
        for (int i = 0; i < 240 && !game.Player.CrossingBossDoor; i++) stage.Tick(Keys.RIGHT);
        Assert.True(game.Player.CrossingBossDoor, Status());
        for (int i = 0; i < 660 && boss.Control?.Phase != Phase.JumpStart; i++) stage.Tick();
        Assert.True(boss.Control?.Phase == Phase.JumpStart, Status());
        game.PlayerGodMode = true;
        game.Player.Hurt(boss, 17);
        Assert.Equal(15, boss.Health.Floor());
        var seen = new HashSet<Direction>();
        for (int turn = 0; turn < 2; turn++)
        {
            for (int i = 0; i < 1600 && boss.Control.Phase != Phase.ChargePause; i++) stage.Tick();
            Assert.True(boss.Control.Phase == Phase.ChargePause, Status());
            var glow = Assert.Single(game.Entities.OfType<VoltCatfishCharge>().Where(e => e.Alive));
            seen.Add(boss.Direction);
            var frames = new HashSet<int>();
            for (int i = 0; i < 12; i++)
            {
                Assert.True(glow.Visible, Status());
                Assert.Equal(boss.Origin.RoundToFloor(), glow.Origin.RoundToFloor());
                Assert.Equal(boss.Direction, glow.Direction);
                frames.Add(glow.CurrentAnimation.CurrentFrame);
                stage.Tick();
            }
            Assert.Equal(Enumerable.Range(46, 6), frames.Order());
            for (int i = 0; i < 36 && boss.Control.Phase == Phase.ChargePause; i++) stage.Tick();
            if (turn == 0)
                game.Player.Origin = (game.Camera.Left + (boss.Direction == Direction.RIGHT ? 224 : 32), game.Player.Origin.Y);
        }
        Assert.Equal(2, seen.Count);
    }
}
