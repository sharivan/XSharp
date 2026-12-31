using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RematchLifetimeTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GatorTakesOverTheDescentAndXStandsOnTheMovingOilBeforeRelease(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();
        Assert.True(game.TryReloadRoom(9));
        stage.Tick();
        var player = game.Player;
        Assert.True(player.PlayerSpawning);
        Assert.Equal(new Vector(816, 1280), player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        // t=0 is the first $03:B6A1 dispatch after the room reload.
        for (int t = 0; t <= 179; t++)
        {
            stage.Tick();
            var boss = Assert.IsType<WheelGator>(game.Boss);
            Assert.False(player.Dying || player.DeadByAbiss);
            Assert.Equal(t < 179, player.InputLocked);
            Assert.Equal(t > 0, boss.Visible);
            if (t == 0)
            {
                Assert.True(player.PlayerSpawning);
                Assert.Equal(PlayerState.SPAWN, player.State);
                Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            }
            else
            {
                Assert.False(player.PlayerSpawning);
                Assert.Equal(t < 46 ? PlayerState.FALL : PlayerState.STAND, player.State);
            }
            if (t == 1)
            {
                Assert.Equal(new Vector(816, 1280), player.Origin);
                Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
                Assert.Equal(new Vector(952, 1512), boss.PixelOrigin);
            }
            if (t == 44) Assert.Equal(new Vector(816, 1464), player.Origin);
            if (t >= 44) Assert.Equal(new Vector(0, 5.5), player.Velocity);
            if (t is 45 or 46) Assert.Equal(new Vector(816, 1471.75), player.Origin);
            if (t == 52) Assert.Equal(new Vector(816, 1470.75), player.Origin);
            if (t >= 46) Assert.True(player.Landed);
        }
        Assert.Equal(new Vector(816, 1473.75), player.Origin);
        Assert.True(game.BossBattle && game.Boss.Health == 32);
    }

    private static X2Maverick ReachBattle(PackagedStage stage, ushort point, List<byte> music)
    {
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();
        game.NativeMusicRequested += (g, c) => { if (g == OriginalGame.X2) music.Add(c); };
        Assert.True(game.TryReloadRoom(point));
        for (int i = 0; i < 850; i++)
        {
            stage.Tick();
            var player = game.Player;
            Assert.False(player.Dying, $"Fell out of room {point} at {player.Origin}.");
            if (game.Boss is not X2Maverick boss || boss.Health != 32 || player.InputLocked) continue;
            Assert.Equal(point, boss.RematchCheckpoint);
            Assert.True(boss.Alive && game.BossBattle);
            return boss;
        }
        throw new InvalidOperationException($"Rematch {point} never released the player.");
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    public void DeathLeavesTheEncounterInPlaceUntilTheHubIsRestored(ushort point)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var music = new List<byte>();
        var boss = ReachBattle(stage, point, music);
        var game = stage.Game;
        var player = game.Player;
        var view = game.Camera.LeftTop;
        player.Die();
        bool burst = false;
        for (int t = 0; t < 350 && game.CurrentCheckpoint.Point == point; t++)
        {
            stage.Tick();
            if (game.CurrentCheckpoint.Point != point) break;
            burst |= !player.Alive;
            Assert.Same(boss, game.Boss);
            Assert.True(game.BossBattle && boss.Alive && !boss.MarkedToRemove);
            if (boss is BubbleCrab crab)
            {
                Assert.Equal(view, game.Camera.LeftTop);
                Assert.InRange(crab.Waterline, 1136, 1168);
                Assert.Equal(crab.Waterline, crab.GetSurfaceY(view));
                Assert.InRange(game.CurrentWaterSurface ?? -1, 1136, 1168);
            }
        }
        Assert.True(burst);
        Assert.Equal(1, game.CurrentCheckpoint.Point);
        Assert.False(game.BossBattle);
        Assert.Equal(0, game.X2RematchMask);
        Assert.Null(game.CurrentWaterSurface);
        Assert.Equal([0x27, 0x1A], music.Take(2));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(8)]
    public void OnlyOneStageRequestOnSuccessfulReturnToTheHub(ushort point)
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        var music = new List<byte>();
        var boss = ReachBattle(stage, point, music);
        var game = stage.Game;
        game.TryUnlockWeapon(BaseEngine.SpeedBurnerWeaponId);
        Assert.True(game.TrySelectWeapon(BaseEngine.SpeedBurnerWeaponId));
        // Test the shared handoff, independently of each explosion's duration.
        typeof(Boss).GetMethod("NotifyDefeated", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        Assert.Equal(point, game.CurrentCheckpoint.Point);
        stage.Tick();
        Assert.Equal(1, game.CurrentCheckpoint.Point);
        Assert.Equal(1 << (point - 2), game.X2RematchMask);
        Assert.Null(game.SelectedSpecialWeapon);
        for (int i = 0; i < 60; i++) stage.Tick();
        Assert.Equal([0x27, 0x1A, 0x2C], music);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReturningFromTheRefightReleasesBothUpperLimitsForThePadClimb(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var boss = ReachBattle(stage, 4, []);
        var game = stage.Game;
        typeof(Boss).GetMethod("NotifyDefeated", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        stage.Tick();
        Assert.Equal(1, game.CurrentCheckpoint.Point);
        Assert.Equal(768, game.CameraConstraintsBox.Top.Floor());
        for (int i = 0; i < 40; i++) stage.Tick();
        var control = NativeCameraBoundsController.FindX2(game)!;
        Assert.Equal(512, control.RequestedBounds.MinY);
        Assert.Equal(512, control.EffectiveBounds.MinY);
        Assert.Equal(784, control.EffectiveBounds.MaxY);

        // test_x2_ostrich_rematch drives the same right-hand ascent.
        for (int i = 40; i < 205; i++)
        {
            bool jump = i is < 70 or >= 72 and < 99 or >= 135 and < 158 or >= 160 and < 183;
            stage.Tick(Keys.RIGHT | (jump ? Keys.JUMP : Keys.NONE));
        }
        Assert.True(game.Camera.Top < 768, $"{game.Camera.LeftTop} with X at {game.Player.Origin}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OstrichReleasesTheEntranceAndFollowsAcrossBothSidesOfTheRematch(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        ReachBattle(stage, 8, []);
        var game = stage.Game;
        var control = NativeCameraBoundsController.FindX2(game)!;
        var limit = control.RequestedBounds;
        Assert.Equal((0, 3840, 1816, 1816), (limit.MinX, limit.MaxX, limit.MinY, limit.MaxY));
        Assert.Equal(new Box(64, 96, 128, 32), game.Camera.NativeFocusScreenBounds);
        Assert.Equal(new Vector(1536, 1808), game.Camera.LeftTop);
        var active = control.EffectiveBounds;
        Assert.Equal((1534, 1538, 1810, 1810), (active.MinX, active.MaxX, active.MinY, active.MaxY));
        game.Player.Invincible = true;
        for (int i = 0; i < 224; i++) stage.Tick(Keys.RIGHT);
        Assert.True(game.Camera.Left > 1536 && game.Player.Origin.X > 1792, $"{game.Camera.LeftTop} with X at {game.Player.Origin}");
        for (int i = 0; i < 410; i++) stage.Tick(Keys.LEFT);
        Assert.True(game.Camera.Left < 1536 && game.Player.Origin.X < 1536, $"{game.Camera.LeftTop} with X at {game.Player.Origin}");
        Assert.Equal(1816, game.Camera.Top.Floor());
    }
}
