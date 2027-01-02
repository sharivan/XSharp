using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3VileArenaTests
{
    [Theory]
    [InlineData(2, false, false)]
    [InlineData(5, true, false)]
    [InlineData(6, false, true)]
    public void ReturningFromVilePreservesTheVisitEvenWhenHisDialogueWasFirst(
        int host, bool levelTest, bool previousDialogue)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(host, 0, levelTest);
        var game = stage.Game;
        var manager = game.GameManager;
        var level = game.CurrentLevelDefinition;
        if (previousDialogue)
            manager.CompleteX3Dialogue(game, 0x31);

        Assert.True(game.TryTransferVileStage());
        Assert.Equal(9, game.CurrentStage);
        manager.CompleteX3Dialogue(game, 0x1A);
        manager.RestoreState(manager.CaptureState());
        game.ReloadLevel();
        Assert.True(manager.HasSeenX3Dialogue(game, 0x1A));
        Assert.True(game.TryTransferVileStage());
        Assert.Equal(host, game.CurrentStage);
        Assert.True(manager.HasSeenX3Dialogue(game, 0x1A));
        Assert.Equal(previousDialogue, manager.HasSeenX3Dialogue(game, 0x31));
        Assert.Equal(level.Id, manager.Context.X3DialogueLevel);
        Assert.Null(manager.Context.VileOrigin);

        game.ReloadLevel();
        Assert.True(manager.HasSeenX3Dialogue(game, 0x1A));
        manager.OnLevelLoaded(game, new Engine.Levels.LevelDefinition("another", () => Stream.Null));
        Assert.False(manager.HasSeenX3Dialogue(game, 0x1A));
        Assert.False(manager.HasSeenX3Dialogue(game, 0x31));
    }

    [Fact]
    public void EscapeDigitsStartOnTheFirstVisibleScanlineOfBg3RowFour()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(9, 1, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 480 && game.Player is not { Alive: true, InputLocked: false }; i++) stage.Tick();
        for (int i = 0; i < 100 && game.Entities.OfType<VileCountdown>().Count(t => t.Alive) < 2; i++)
            stage.Tick(Keys.RIGHT);
        var timer = game.Entities.OfType<VileCountdown>().Where(t => t.Alive).ToArray();
        Assert.Equal(2, timer.Length);
        Assert.Equal(new Vector(120, 31), Assert.Single(timer, t => t.IsTens).Offset);
        Assert.Equal(new Vector(128, 31), Assert.Single(timer, t => !t.IsTens).Offset);
    }

    [Fact]
    public void BothUndergroundLiftsRemainBehindThePlayer()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(9, 0, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 480 && game.Player is not { Alive: true, InputLocked: false }; i++) stage.Tick();
        var player = game.Player;
        Assert.True(player.Alive);
        Assert.True(game.LevelAssetsPrecached);
        Assert.True(game.CanSpawnOptionalEntity(typeof(VileShaftRock)));
        Assert.True(game.CanSpawnOptionalEntity(typeof(VileRockFragment)));
        var lifts = game.Entities.OfType<VileLift>().ToArray();
        Assert.Equal(2, lifts.Length);
        foreach (var lift in lifts)
        {
            if (!lift.Alive && !lift.Spawning) lift.Spawn();
            stage.Tick();
            Assert.True(lift.Alive);
            Assert.True(lift.Layer < player.Layer || lift.Layer == player.Layer && lift.Priority < player.Priority,
                $"Lift {lift.Layer}/{lift.Priority}, player {player.Layer}/{player.Priority}");
            Assert.Equal((byte) 6, lift.ReleasedQueue);
        }
    }

    [Fact]
    public void FortressEntrancePlaysNativeDialogueAndArmorWreckPersistsThroughEjection()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(9, 0, levelTest: true);
        var game = stage.Game;
        var boss = game.Entities.OfType<VileMkII>().Single();
        for (int i = 0; i < 480 && game.Player is not { Alive: true, Landed: true, InputLocked: false }; i++) stage.Tick();
        var player = game.Player;
        var songs = new List<byte>();
        game.NativeMusicRequested += (_, id) => songs.Add(id);
        var camera = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var bounds = new Box(1792, 512, 256, 224);
        camera.OnCameraConstraintsRequested(bounds);
        player.Origin = (2000, 655);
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

        game.PlayerGodMode = true;
        player.Hurt(boss, 32);
        var c = boss.Control;
        Assert.Equal(VilePhase.Eject, c.Phase);
        var armor = game.Entities.OfType<VileArmorPart>().Single(p => p.OriginalObjectPalette == 4);
        Assert.Equal(new Vector(192, 160), c.WreckPosition);
        Assert.True(player.InputLocked);
        var smoke = new HashSet<X3SmallExplosionEffect>();
        for (int t = 1; t <= 189; t++)
        {
            stage.Tick();
            Assert.Equal(System.Math.Max(0, 96 - t), c.WreckTimer);
            if (t < 96)
            {
                Assert.Equal(boss.Room + c.WreckPosition, armor.Origin);
                Assert.Equal((c.WreckTimer & (c.WreckTimer < 20 ? 3 : 1)) == 0, armor.Visible);
            }
            else Assert.False(armor.Alive && !armor.MarkedToRemove);
            foreach (var burst in game.Entities.OfType<X3SmallExplosionEffect>().Where(a => a.Alive || a.Spawning))
                if (smoke.Add(burst))
                {
                    var offset = burst.Origin - armor.Origin;
                    Assert.InRange(offset.X.Floor(), -7, 24);
                    Assert.InRange(offset.Y.Floor(), 0, 31);
                }
            Assert.Equal(System.Math.Min(11, t / 8), smoke.Count);
            Assert.Equal(t >= 54, boss.Visible);
            Assert.Equal(t < 189, player.InputLocked);
        }
        Assert.Equal(11, smoke.Count);
        Assert.Equal(VilePhase.Jump, c.Phase);
    }
}
