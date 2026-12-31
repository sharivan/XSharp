using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Menus;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RematchPauseTests
{
    [Theory]
    [InlineData(0, false, 0)]
    [InlineData(31, false, 0)]
    [InlineData(32, true, 0)]
    [InlineData(33, true, 0)]
    [InlineData(418, true, 1)]
    [InlineData(480, true, 32)]
    [InlineData(481, true, 32)]
    [InlineData(482, false, 32)]
    public void StartRetainsTheDecidingActorVisit(int visit, bool locked, int health)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();
        Assert.True(game.TryReloadRoom(8));
        for (int i = 0; i < visit; i++) stage.Tick();

        // $00:E52E samples before the player. $00:9F3E decides after
        // the boss pass, even on the first lock, first gain and release.
        long frame = game.FrameCounter;
        stage.Tick(Keys.START);
        Assert.True(game.Paused);
        Assert.Equal(frame + 1, game.FrameCounter);
        Assert.True(game.Player.Keys.HasFlag(Keys.START));
        Assert.False(game.Player.LastKeys.HasFlag(Keys.START));
        Assert.Equal(locked, game.Player.InputLocked);
        Assert.Equal(locked, game.BossIntroducing);
        Assert.Equal(health, (game.Boss as OverdriveOstrich)?.Control.Health ?? 0);
        if (visit == 0) Assert.True(game.Player.PlayerSpawning);
        if (visit == 32) Assert.True(game.Player.Landed && !game.Player.PlayerSpawning);

        var pos = game.Player.Origin;
        var camera = game.Camera.LeftTop;
        ushort seed = game.RNG.Value;
        for (int i = 0; i < 40; i++) stage.Tick();
        Assert.Equal(NativePauseMenuPhase.Active, game.NativePausePhase);
        Assert.Equal(frame + 1, game.FrameCounter);
        Assert.Equal(pos, game.Player.Origin);
        Assert.Equal(camera, game.Camera.LeftTop);
        Assert.Equal(seed, game.RNG.Value);
        Assert.Equal(health, (game.Boss as OverdriveOstrich)?.Control.Health ?? 0);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void OstrichHoldAcceptsANewStartWithoutReleasingX(bool limited, bool filling)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();

        // An unrelated lock in the hub still blocks Start.
        game.Player.InputLocked = true;
        stage.Tick(Keys.START);
        Assert.False(game.Paused);
        game.Player.InputLocked = false;
        stage.Tick();
        Assert.True(game.TryReloadRoom(8));
        for (int i = 0; i < 680; i++)
        {
            stage.Tick();
            if (game.Boss is OverdriveOstrich actor && game.Player.InputLocked &&
                !game.Player.PlayerSpawning && (!filling || actor.Control.Health > 0)) break;
        }

        var boss = Assert.IsType<OverdriveOstrich>(game.Boss);
        var body = boss.Control;
        var player = game.Player;
        Assert.True(game.BossIntroducing && player.InputLocked && boss.Rematch);
        Assert.Equal(filling, body.Health > 0);
        Assert.True(player.CanEnterNativePauseMenu);
        // A sample already held at the preceding poll is not a new edge.
        player.PushKeys(Keys.START);
        stage.Tick(Keys.START);
        Assert.False(game.Paused);
        stage.Tick();

        long sampled = game.FrameCounter;
        stage.Tick(Keys.START);
        Assert.Equal(sampled + 1, game.FrameCounter);
        var before = (body.Mode, body.Step, body.Timer, body.Health, body.Frame,
            body.Origin, body.Velocity, player.Origin, player.Velocity, game.Camera.LeftTop);
        long frame = game.FrameCounter, tick = ILogicClockSource.GetTick(boss);
        ushort seed = game.RNG.Value;
        Assert.True(game.Paused);
        Assert.Equal(NativePauseMenuPhase.Opening, game.NativePausePhase);
        for (int i = 0; i < NativePauseMenuTiming.X2.ActiveAt; i++) stage.Tick();
        Assert.Equal(NativePauseMenuPhase.Active, game.NativePausePhase);
        stage.Tick();
        stage.Tick(Keys.START);
        Assert.Equal(NativePauseMenuPhase.Closing, game.NativePausePhase);
        for (int i = 0; i < 100 && game.Paused; i++)
        {
            Assert.Equal(before, (body.Mode, body.Step, body.Timer, body.Health, body.Frame,
                body.Origin, body.Velocity, player.Origin, player.Velocity, game.Camera.LeftTop));
            Assert.Equal(seed, game.RNG.Value);
            Assert.Equal(frame, game.FrameCounter);
            Assert.Equal(tick, ILogicClockSource.GetTick(boss));
            stage.Tick();
        }
        Assert.False(game.Paused);
        Assert.Equal(frame + 1, game.FrameCounter);
        Assert.Equal((tick + 1) & 255, ILogicClockSource.GetTick(boss) & 255);
        Assert.True(player.InputLocked && game.BossIntroducing);
        for (int i = 0; i < 660 && player.InputLocked; i++) stage.Tick();
        Assert.False(player.InputLocked || game.BossIntroducing);
        Assert.Same(boss, game.Boss);
        Assert.Equal(32, body.Health);
    }
}
