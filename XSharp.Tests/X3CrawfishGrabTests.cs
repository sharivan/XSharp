using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CrawfishGrabTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstDashPostsAContactOrHeldPoseBeforeTheNextSqueeze(bool invulnerable)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(6, 2, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        var boss = Assert.Single(game.Entities.OfType<CrushCrawfish>());

        void Until(Func<bool> ready, int budget, Keys input = Keys.NONE)
        {
            while (!ready() && budget-- > 0) stage.Tick(input);
            Assert.True(ready(), $"Crawfish {boss.Control.State}/{boss.Control.Step} at {boss.Origin}, X at {player.Origin}");
        }

        Until(() => player is { Alive: true, PlayerSpawning: false, Landed: true, InputLocked: false }, 480);
        Until(() => player.CrossingBossDoor, 240, Keys.RIGHT);
        Until(() => boss.Alive && boss.Control.Mode == 2 && !player.InputLocked, 820);
        var health = player.Health;
        if (invulnerable) player.MakeInvincible(120);
        Until(() => player.CaptureOwner == boss, 45, Keys.RIGHT);
        Assert.Null(player.X2CapturePresentation);
        Assert.Equal(health - (invulnerable ? 0 : 1), player.Health);
        for (int t = 0; t < 60; t++)
        {
            stage.Tick(t < 30 ? Keys.RIGHT : (t & 1) == 0 ? Keys.LEFT : Keys.NONE);
            if (t == 59) break;
            Assert.Same(boss, player.CaptureOwner);
            Assert.Equal(boss.Control.HeldPlayerOrigin, player.Origin.RoundToFloor());
            var pose = Assert.IsType<Player.X1AirPose>(player.X2CapturePresentation);
            if (t < 31 && invulnerable)
            {
                Assert.Equal(t < 8 ? 0x33 : 0x34, pose.Image);
                Assert.Equal(8 - (t & 7), pose.Ticks);
            }
            else if (t == 30)
            {
                // $04:CD6A is called after the player's first fall cell.
                Assert.Equal(0x19, pose.Image);
                Assert.Equal(4, pose.Ticks);
            }
            else
            {
                int age = t < 30 ? t : t - 31;
                int expected = age switch
                {
                    < 4 or 29 => 0x33,
                    6 or 7 or 10 or 11 or 14 or 15 => 0x35,
                    _ => 0x34
                };
                Assert.Equal(expected, pose.Image);
            }
            Assert.True(player.Visible);
        }
        Assert.Equal(health - (invulnerable ? 1 : 2), player.Health);
        Assert.False(player.IsCaptured);
        Assert.True(player.Falling);
        Assert.Null(player.X2CapturePresentation);
        Assert.Equal(8, boss.Control.State);
    }
}
