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
}
