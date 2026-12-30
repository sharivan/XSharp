using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3VileArenaTests
{
    [Fact]
    public void TheFirstEntranceUsesMessage1A()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(9, 0, levelTest: true);
        var game = stage.Game;
        var boss = game.Entities.OfType<VileMkII>().Single();
        for (int i = 0; i < 480 && game.Player is not { Alive:true, Landed:true, InputLocked:false }; i++) stage.Tick();
        var player = game.Player;
        var songs = new List<byte>();
        game.NativeMusicRequested += (_, id) => songs.Add(id);
        var camera = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var bounds = new Box(1792, 512, 256, 224);
        camera.OnCameraConstraintsRequested(bounds);
        player.Origin = (2000,655);
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        var viewport = game.Camera;
        for (int x = 1783; x <= 1792; x++)
        {
            viewport.SetOrigin(viewport.Origin + new Vector(x, 512) - viewport.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        camera.CompleteDoorScroll(true);
        camera.CompleteDoorScroll(false);
        var door = game.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle && d.Origin.X == 2040);
        for (int i = 0; i < 110 && !player.CrossingBossDoor; i++) stage.Tick(Keys.RIGHT);
        Assert.True(player.CrossingBossDoor, $"Door {door.Origin} {door.State} active {door.Alive}, X {player.Origin}, camera {viewport.LeftTop}");
        var fade = Assert.IsAssignableFrom<IStageMusicEffect>(door);
        var first = fade.StageMusicGain;
        for (int i = 0; i < 410 && boss.Control.Phase != VilePhase.Dialogue; i++) stage.Tick();
        Assert.True(boss.Control.Phase == VilePhase.Dialogue, $"Boss {boss.Origin} {boss.Control.Phase} active {boss.Alive}, X {player.Origin}, camera {viewport.LeftTop}");
        stage.Tick();
        Assert.True(player.InputLocked);
        Assert.True(fade.StageMusicGain < first, $"{first} -> {fade.StageMusicGain}");
        Assert.Empty(game.Entities.OfType<Dialogue>().Where(h => h.Alive));
        var hud = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>().Where(h => h.Alive));
        Assert.Equal(0x1A, hud.InitialMessageId);
        Assert.DoesNotContain((byte)0x1A, songs);
        bool printed = false;
        for (int i = 0; i < 1350 && boss.Control.Phase == VilePhase.Dialogue; i++)
        {
            Assert.True(player.InputLocked);
            printed |= hud.TextState.HasValue;
            stage.Tick((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
        }
        Assert.True(printed);
        Assert.Equal(VilePhase.Fill, boss.Control.Phase);
        Assert.False(hud.Alive);
        for (int i = 0; i < 90 && !boss.Control.Fighting; i++) stage.Tick();
        Assert.True(boss.Control.Fighting);
        Assert.False(player.InputLocked);
        Assert.Equal(32, boss.Control.Fill);
        Assert.Equal(0x1A, Assert.Single(songs));
    }
}
