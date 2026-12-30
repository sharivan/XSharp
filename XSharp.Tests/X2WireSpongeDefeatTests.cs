using System.Reflection;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using Xunit;
using Phase = XSharp.Bosses.X2.WireSpongeControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2WireSpongeDefeatTests
{
    [Fact]
    public void TheLastExplosionDoesNotRestoreTheBodyWhileRemovalIsPending()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(2, 2);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int i = 0; i < 1200; i++)
        {
            var actor = game.Boss as WireSponge;
            if (actor?.Control.State == Phase.Choose) break;
            stage.Tick(actor == null || actor.Control.State == Phase.Entry ? Keys.RIGHT : Keys.NONE);
        }
        var boss = Assert.IsType<WireSponge>(game.Boss);
        Assert.Equal(Phase.Choose, boss.Control.State);
        game.Player.Invincible = true;
        boss.Health = 1;
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.Health))!.SetValue(boss.Control, (byte)1);
        BusterLemon shot = game.Entities.Create<BusterLemon>(new { Shooter = game.Player, Origin = boss.Hitbox.Center });
        shot.Spawn();
        for (int i = 0; i < 160 && !boss.Exploding; i++) stage.Tick();
        Assert.True(boss.Exploding);
        Assert.Equal(0, boss.ExplodingFrameCounter);

        // $2A:C02C stops submitting at count 488. Sponge reads the terminal
        // flag at 581, and stays in the world queue for that last draw.
        var calls = Mock.Get(game).Invocations;
        int BodyDraws()
        {
            calls.Clear();
            game.DrawWorldActors(0);
            game.DrawWorldActors(1);
            return calls.Count(c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                && ReferenceEquals(c.Arguments[1], boss.Palette));
        }

        for (int count = 0; count <= 581; count++)
        {
            stage.Tick();
            Assert.Equal(count < 581, boss.Exploding);
            Assert.Equal(count + 1, boss.ExplodingFrameCounter);
            if (count is 3 or 487) Assert.Equal(1, BodyDraws());
            if (count >= 488) Assert.Equal(0, BodyDraws());
        }
        Assert.Equal(Phase.Complete, boss.Control.State);
        Assert.True(boss.Alive);
        stage.Tick();
        Assert.False(boss.Alive);
        Assert.Equal(0, BodyDraws());
    }
}
