using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Levels;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1RangdaLoadTests
{
    [Theory]
    [InlineData(false, 0, 0)]
    [InlineData(true, 1, 59)]
    [InlineData(false, 2, 61)]
    public void X1RangdaSupersedesTheBosspiderDeparture(bool pool, ushort checkpoint, int elapsed)
    {
        using var level = new PackagedStage(pool, keepFrames: true, nativeCameraBounds: true);
        level.LoadX1(9, 4, levelTest: true);
        var game = level.Game;
        game.PlayerPhysics = (pool ? Engine.Players.PlayerProfile.X1Strict : Engine.Players.PlayerProfile.X1).Physics;
        for (int t = 0; t < 330; t++) level.Tick();
        var boss = Assert.IsType<Bosspider>(game.Boss);
        for (int t = 0; t < 1350 && boss.State != BosspiderState.VULNERABLE; t++)
        {
            game.Player.Invincible = true;
            level.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
        }
        Assert.Equal(BosspiderState.VULNERABLE, boss.State);
        boss.Die();
        for (int t = 0; t < 1500 && !(game.FadingControl.Fading &&
            game.FadingControl.FadingFrames == 60 && game.FadingControl.OnFadingComplete != null); t++)
            level.Tick();
        Assert.True(game.FadingControl.Fading);
        Assert.Equal(60, game.FadingControl.FadingFrames);
        for (int t = 0; t < elapsed; t++) level.Tick();

        var path = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X1", "10.xlevel");
        var definition = LevelDefinition.FromFile(NativeStageFiles.Resolve(path));
        var loads = new List<int>();
        game.LevelLoading += engine => loads.Add(engine.CurrentStage);
        game.LoadLevel(definition, checkpoint);
        for (int t = 0; t < 320; t++)
        {
            if (t % 32 == 0) level.TickAndRender(Keys.NONE);
            else level.Tick();
        }
        Assert.Equal(new[] { 10 }, loads);
        Assert.Equal(checkpoint, game.CurrentCheckpoint.Point);
        Assert.False(game.SpawningBlackScreen);
        Assert.False(game.FreezingSprites);
        Assert.False(game.FadingControl.Fading);
        Assert.Equal(0, game.FadingControl.FadingLevel.X);
        Assert.Equal(15, game.SceneBrightness);
        Assert.True(game.Player is { Alive: true, InputLocked: false, PlayerSpawning: false, Visible: true });
        var start = game.Player.Origin;
        for (int t = 0; t < 45; t++) level.Tick(Keys.RIGHT);
        Assert.True(game.Player.Origin.X > start.X);
    }
}
