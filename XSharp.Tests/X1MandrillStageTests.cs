using System.Reflection;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Graphics;
using Xunit;
using Phase = XSharp.Bosses.X1.SparkMandrillState;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1MandrillStageTests
{
    private static Mandrill Enter(PackagedStage stage)
    {
        stage.LoadX1(6, 2, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Mandrill>(game.Boss);
        for (int i = 0; i < 1200 && (!boss.Alive || boss.Control.State == Phase.Admission); i++)
        {
            game.Player.Invincible = true;
            stage.Tick(i < 330 ? Keys.NONE : Keys.RIGHT);
        }
        Assert.True(boss.Alive, $"Player {game.Player.Origin}, boss {boss.Origin}, camera {game.Camera.LeftTop}");
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        Assert.Equal(1, boss.Control.Brightness);
        return boss;
    }

    [Fact]
    public void EntranceSubtractsFromSceneryAndThenBodyWithoutWashingOutPlayer()
    {
        using var stage = new PackagedStage(false, keepFrames: true);
        var boss = Enter(stage);
        var game = stage.Game;
        for (int t = 1; t <= 212; t++)
        {
            if (t > 1) stage.Tick();
            int level = System.Math.Clamp(System.Math.Min(t, 211 - t), 0, 31);
            Assert.Equal(level, boss.Control.Brightness);
            Assert.Equal(t >= 61, boss.Visible);
            if (t >= 60) Assert.Equal(t switch { < 68 or (>= 100 and < 108) or (>= 140 and < 148) => 14,
                < 180 => 15, _ => 13 }, boss.Pose);
            for (int i = 0; i < 32; i++)
            {
                var input = new Color(i * 8, 248 - i * 8, 128, 99);
                var dark = new Color(System.Math.Max(0, input.R - 8 * level), System.Math.Max(0, input.G - 8 * level),
                    System.Math.Max(0, input.B - 8 * level), 99);
                Assert.Equal(dark, FadingControl.Apply(input, game.World.ForegroundLayout.FadingControl));
                Assert.Equal(dark, FadingControl.Apply(input, game.World.BackgroundLayout.FadingControl));
                Assert.Equal(t < 180 ? input : dark, FadingControl.Apply(input, boss.FadingControl));
                Assert.Equal(input, FadingControl.Apply(input, game.FadingControl));
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LethalHitAdvancesTheBodyDuringTheHoldAndStopsDrawingAtTheLastScatter(bool strict)
    {
        using var stage = new PackagedStage(strict) { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var boss = Enter(stage);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        typeof(Mandrill).GetField("pendingDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(boss, (byte)boss.Control.Health);
        stage.Tick();
        Assert.Equal(Phase.Defeat, boss.Control.State);
        Assert.Equal(strict, boss.UseX1DefeatSequence);
        for (int u = 0; u <= 375; u++)
        {
            if (u > 0) stage.Tick();
            int expected = u switch { < 2 => 3, < 4 => 4, < 16 when u % 4 >= 2 => 6, _ => 5 };
            Assert.True(boss.Pose == expected, $"u{u} pose {boss.Pose}, expected {expected}");
            Assert.Equal(u < 374, boss.Visible);
        }
    }

    [Fact]
    public void BothArcsKeepObjectPaletteSixUntilRetired()
    {
        using var stage = new PackagedStage(false);
        var boss = Enter(stage);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        // Observe the first real pair. The actor can start another discharge before retirement.
        var game = stage.Game;
        for (int t = 0; t < 1200 && !game.Entities.OfType<MandrillShot>().Any(s => s.Visible && s.Alive); t++)
        {
            game.Player.Invincible = true;
            stage.Tick();
        }
        var shots = game.Entities.OfType<MandrillShot>().Where(s => s.Visible && s.Alive && !s.Ice).ToArray();
        Assert.Equal(2, shots.Length);
        for (int i = 0; i < 120; i++)
        {
            if (i > 0) stage.Tick();
            foreach (var shot in shots)
            {
                Assert.True(shot.Visible && shot.Alive && !shot.MarkedToRemove);
                Assert.Equal("X1.SparkMandrill.Spark", shot.PaletteName);
                Assert.Same(stage.Game.GetPaletteByName(shot.PaletteName), shot.Palette);
            }
        }
    }
}
