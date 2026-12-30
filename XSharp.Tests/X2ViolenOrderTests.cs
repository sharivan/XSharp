using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;
[Collection("Engine singleton")]
public sealed class X2ViolenOrderTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BodyCoversTheFlailAndItsLinksFromDescentThroughTheFirstAttack(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(9, 2);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<Violen>());
        for (int i = 0; i < 860 && boss.WeaponPart is not { Alive: true }; i++)
            stage.Tick(Keys.RIGHT);
        var weapon = Assert.IsType<ViolenWeapon>(boss.WeaponPart);
        var links = game.Entities.OfType<ViolenEffect>().Where(p => p.IsLink).ToArray();
        Assert.Equal(7, links.Length);
        bool descent = false, landing = false, idle = false, extended = false;
        for (int t = 0; t < 430; t++)
        {
            stage.Tick();
            Assert.True(boss.Alive && weapon.Alive);
            Assert.Equal((byte?)2, boss.ReleasedQueue);
            Assert.Equal((byte?)4, weapon.ReleasedQueue);
            Assert.Equal(boss.Layer, weapon.Layer);
            Assert.True(weapon.Priority < boss.Priority);
            foreach (var link in links)
            {
                Assert.True(link.Alive && link.Visible);
                Assert.Equal((byte?)6, link.ReleasedQueue);
                Assert.Equal(weapon.Layer, link.Layer);
                Assert.True(link.Priority < weapon.Priority);
            }
            int pose = boss.CurrentAnimation.CurrentFrame;
            int flail = weapon.CurrentAnimation.CurrentFrame;
            descent |= pose == 5 && flail == 17;
            landing |= pose is 1 or 2 && flail is 18 or 19;
            idle |= pose == 0 && flail == 17;
            extended |= flail == 23 && System.Math.Abs((weapon.Origin.X - boss.Origin.X).Floor()) > 32;
            if (descent && landing && idle && extended) return;
        }
        Assert.Fail($"Missing pose. Descent {descent}, landing {landing}, idle {idle}, extended {extended}");
    }
}
