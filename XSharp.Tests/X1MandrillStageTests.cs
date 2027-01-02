using System.Reflection;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PunchDislodgesXAndWaitsUntilAfterTheRebound(bool strict)
    {
        using var stage = new PackagedStage(strict) { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var boss = Enter(stage);
        var player = stage.Game.Player;
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        player.Invincible = true;
        for (int i = 0; i < 60 && !player.BlockedLeft; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.BlockedLeft);
        for (int i = 0; i < 18; i++) stage.Tick(Keys.LEFT | Keys.JUMP);
        for (int i = 0; i < 30 && !player.WallSliding; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.WallSliding, $"Expected wall contact, got {player.State} at {player.Origin}");
        var hp = player.Health;
        typeof(SparkMandrillControl).GetProperty("State")!.SetValue(boss.Control, Phase.Impact);
        typeof(SparkMandrillControl).GetProperty("Timer")!.SetValue(boss.Control, 15);
        stage.Tick(Keys.LEFT);
        Assert.True(player.IsEncounterHeldBy(boss));
        Assert.False(player.IsCaptured);
        var start = player.Origin;
        stage.Tick(Keys.LEFT);
        Assert.False(player.WallSliding);
        Assert.Equal(start, player.Origin);
        bool fell = false, bounced = false;
        for (int i = 0; i < 110 && player.IsEncounterHeldBy(boss); i++)
        {
            var y = player.Origin.Y;
            player.Invincible = true;
            stage.Tick(Keys.LEFT | Keys.JUMP);
            if (player.Origin.Y > start.Y) fell = true;
            if (fell && player.Origin.Y < y) bounced = true;
        }
        Assert.True(fell && bounced);
        Assert.False(player.InputLocked);
        Assert.Equal(hp, player.Health);
    }

    [Fact]
    public void EntranceSubtractsFromSceneryAndThenBodyWithoutWashingOutPlayer()
    {
        using var stage = new PackagedStage(false, keepFrames: true);
        var boss = Enter(stage);
        CheckEntrance(stage, boss);
    }

    private static void CheckEntrance(PackagedStage stage, Mandrill boss)
    {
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
    [InlineData("x1")]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void LethalHitAdvancesTheBodyDuringTheHoldAndStopsDrawingAtTheLastScatter(string profile)
    {
        bool strict = profile == "x1-strict";
        using var stage = new PackagedStage(strict) { ProfileOverride = profile switch
        {
            "x2" => PlayerProfile.X2, "x3" => PlayerProfile.X3,
            _ => strict ? PlayerProfile.X1Strict : PlayerProfile.X1
        } };
        var boss = Enter(stage);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        typeof(Mandrill).GetField("pendingDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(boss, (byte)boss.Control.Health);
        stage.Tick();
        CheckDefeat(stage, boss, strict);
    }

    [Theory]
    [InlineData(false, Phase.ClimbRise)]
    [InlineData(true, Phase.Impact)]
    public void FortressRematchAcceptsTheLastBusterShotAndRunsTheDefeatHold(bool strict, Phase lethalFrom)
    {
        using var stage = new PackagedStage(strict, nativeCameraBounds: true)
            { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        stage.LoadX1(11, 0, levelTest: true);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<Mandrill>());
        Assert.True(boss.Fortress);
        for (int t = 0; t < 330; t++) stage.Tick();

        // Approach the second door through the camera columns. Jumping
        // straight to the door misses the event in the original slot pool.
        var player = game.Player;
        game.CameraConstraintsBox = new Box(1024, 512, 256, 224);
        player.Origin = (1216, 675);
        player.StopMoving();
        player.UpdatePartition(true);
        var scan = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        for (int x = 128; x <= 1152; x += 16)
        {
            game.Camera.SetOrigin((x, 640), false);
            scan.OnCameraUpdated();
        }

        bool crossed = false;
        for (int t = 0; t < 600 && (!boss.Alive || boss.Control.State == Phase.Admission); t++)
        {
            player.Invincible = true;
            stage.Tick(!game.BossBattle && player.Origin.X < 1408 ? Keys.RIGHT : Keys.NONE);
            crossed |= player.CrossingBossDoor;
        }
        Assert.True(crossed);
        Assert.Same(boss, game.Boss);
        Assert.Equal(new Vector(1280, 512), game.Camera.LeftTop);
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        CheckEntrance(stage, boss);
        for (int t = 0; t < 600 && boss.Control.State <= Phase.Ready; t++) stage.Tick();
        Assert.Equal(32, boss.Control.Health);

        // Only pad input and player invincibility during combat. Keep
        // firing while changing direction outside the close-range band.
        var prior = boss.Control.State;
        var arcs = new HashSet<SparkMandrillSparkState>();
        for (int t = 0; t < 5000 && boss.Control.State != Phase.Defeat; t++)
        {
            prior = boss.Control.State;
            player.Invincible = true;
            Keys keys = player.Origin.X < boss.Origin.X - 24 ? Keys.RIGHT :
                player.Origin.X > boss.Origin.X + 24 ? Keys.LEFT : Keys.NONE;
            stage.Tick(t % 9 == 0 ? keys | Keys.SHOT : keys);
            foreach (var shot in game.Entities.OfType<MandrillShot>())
            {
                if (shot.Ice || !shot.Visible || !shot.Alive || shot.MarkedToRemove) continue;
                arcs.Add(shot.Spark.State);
                Assert.Same(game.GetPaletteByName("X1.SparkMandrill.Spark"), shot.Palette);
            }
        }
        Assert.Contains(SparkMandrillSparkState.Horizontal, arcs);
        Assert.Contains(SparkMandrillSparkState.Vertical, arcs);
        Assert.Equal(lethalFrom, prior);
        Assert.Equal(0, boss.Control.Health);
        CheckDefeat(stage, boss, strict);
    }

    private static void CheckDefeat(PackagedStage stage, Mandrill boss, bool strict)
    {
        Assert.Equal(Phase.Defeat, boss.Control.State);
        Assert.Equal(strict, boss.UseX1DefeatSequence);
        for (int u = 0; u <= 375; u++)
        {
            if (u > 0) stage.Tick();
            int expected = u switch { < 2 => 3, < 4 => 4, < 16 when u % 4 >= 2 => 6, _ => 5 };
            Assert.True(boss.Pose == expected, $"u{u} pose {boss.Pose}, expected {expected}");
            Assert.Equal(u < 374, boss.Visible);
            if (boss.Visible) Assert.Equal(expected, boss.CurrentAnimation.CurrentFrame);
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
