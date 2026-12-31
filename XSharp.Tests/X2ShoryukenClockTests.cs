using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2ShoryukenClockTests
{
    [Theory]
    [InlineData(254)]
    [InlineData(255)]
    public void FlameFollowsTheImportedCounterAcrossWrap(byte initial)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        var game = stage.Game;
        for (int i = 0; i < 370; i++) stage.Tick();
        var player = game.Player;
        game.PlayerHasShoryuken = true;
        player.Health = 32;
        player.Invincible = true;
        foreach (var input in new[] { Keys.RIGHT, Keys.DOWN, Keys.DOWN | Keys.RIGHT, Keys.SHOT })
            stage.Tick(input);
        for (int i = 0; i < 5; i++) stage.Tick();
        Assert.True(player.Shoryukening);
        Assert.DoesNotContain(game.Entities.OfType<X2ShoryukenWeapon>(), w => w.Alive);

        game.AlignX2LogicClock((byte)(initial - 1));
        int trails = 0;
        for (int i = 0; i < 5; i++)
        {
            stage.Tick();
            byte tick = unchecked((byte)(initial + i));
            var weapon = Assert.Single(game.Entities.OfType<X2ShoryukenWeapon>(), w => w.Alive);
            Assert.Equal(tick, ILogicClockSource.GetTick(weapon));
            Assert.True(player.ShoryukenDamaging);
            Assert.Equal(player.Origin.RoundToFloor(), weapon.Origin);
            Assert.Equal((FixedSingle)((tick & 1) == 0 ? 48 : 0), weapon.Damage);
            trails += tick & 1;
            Assert.Equal(trails, game.Entities.OfType<X2ShoryukenTrailEffect>().Count(t => t.Alive));
        }
    }
}
