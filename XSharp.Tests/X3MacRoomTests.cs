using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3MacRoomTests
{
    [MacRoomFact]
    public void OnlyTheReleasedHangerStartsTheSwapAfterTheDoorAndLinkedFight()
        => FightAndRescue(null);

    [MacRoomFact]
    public void AVisitingX1PilotRecoversHisOwnMovementAndWeaponsAfterTheRescue()
        => FightAndRescue(Engine.Players.PlayerProfile.X1Strict);

    [MacRoomFact]
    public void ArmoredXStaysVisibleOnTheHangerWhileZeroIsPlaying() => FightAndRescue(null, armored: true);

    private static void FightAndRescue(Engine.Players.PlayerProfile? profile, bool armored = false)
    {
        using var stage = new PackagedStage(true, keepFrames: armored, nativeCameraBounds: true) { ProfileOverride = profile };
        X3MacStageTests.Arrival(stage);
        var engine = stage.Game;
        var player = engine.Player;
        if (armored) X3IntroArmorStageTests.Equip(engine);
        var previous = player.Physics;
        var scene = Assert.Single(engine.Entities.OfType<X3RescueScene>());
        Assert.False(scene.BlocksRoomDoor);
        var camera = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        // The preceding camera regions install top 512 and bottom
        // 736. The 256-pixel scrolling page has only 224 visible rows.
        var bounds = new Box(5888, 512, 512, 224);
        Assert.Equal(player, engine.Camera.FocusOn);
        camera.OnCameraConstraintsRequested(bounds);
        Assert.True(player.TryLockSceneInput(camera));
        Assert.True(player.TryEnterX3IntroZero(camera, (6096, 679)));
        player.ReleaseSceneInput(camera);
        player.Origin = (6096, 679);
        var viewport = engine.Camera;
        // The isolated room seed starts just after the stage event.
        // Retain the actual camera crossing so the placement can enter.
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        int edge = scene.ProximitySpawnOrigin.X.Floor() - viewport.Width.Floor();
        for (int x = edge - 1; x <= edge; x++)
        {
            viewport.SetOrigin(viewport.Origin + new Vector(x, 512) - viewport.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        Assert.True(scene.Spawning || scene.Alive);
        viewport.SetOrigin(viewport.Origin + new Vector(5888, 512) - viewport.LeftTop, false);
        camera.CompleteDoorScroll(true);
        camera.CompleteDoorScroll(false);
        Assert.True(camera.TrySetSceneBounds(bounds, out _));
        var log = new List<string>();
        string prior = "";
        var phases = new HashSet<X3RescueScene.Stage>();
        for (int i = 0; i < 530; i++)
        {
            stage.Tick(player.CrossingBossDoor || scene.BlocksRoomDoor ? Keys.NONE : Keys.RIGHT);
            var body = scene.Fighter;
            phases.Add(scene.Phase);
            string row = $"{scene.Phase} {player.CrossingBossDoor} {player.InputLocked} {body?.Body.Phase}";
            if (row != prior)
            {
                log.Add($"{i} {row} {player.Origin} {engine.Camera.LeftTop}");
                prior = row;
            }
            if (body?.Active == true) break;
        }
        Assert.True(scene.Fighter?.Active == true, string.Join(Environment.NewLine, log));
        Assert.Contains(X3RescueScene.Stage.Door, phases);
        Assert.Contains(X3RescueScene.Stage.Delay, phases);
        Assert.Equal(X3RescueScene.Stage.Fight, scene.Phase);
        Assert.Equal(new Vector(6144, 512), engine.WorldCameraLeftTop);
        Assert.True(scene.BlocksRoomDoor);
        Assert.False(player.InputLocked);
        var mac = Assert.IsType<X3MacArena>(scene.Fighter);
        var hanger = Assert.IsType<Hangerter>(scene.Holder);
        Assert.Equal(new Vector(6320, 671), mac.Origin.RoundToFloor());
        Assert.Equal(new Vector(6272, 560), hanger.Origin.RoundToFloor());
        Assert.Equal(32, (int)mac.Health);
        Assert.True(hanger.IsLinked);
        if (armored)
        {
            Assert.True(player.PlayingX3Zero);
            var captive = Assert.Single(engine.Entities.OfType<X3RescuePilot>(),
                s => s.Visible && s.SpriteSheetName == Mac.CapturedSheet);
            X3IntroArmorStageTests.CheckCaptive(engine, captive, right: false);
        }
        Assert.Same(mac, hanger.LinkedActor.Target);
        hanger.Hurt(hanger, 5);
        Assert.Equal(5, (int)hanger.Health);
        mac.Hurt(mac, 3);
        Assert.Equal(60, mac.Body.Flash);
        Assert.Equal(29, (int)mac.Health);
        for (int i = 1; i < 60; i++) stage.Tick();
        Assert.Equal(1, mac.Body.Flash);
        mac.Hurt(mac, 3);
        Assert.Equal(29, (int)mac.Health);
        stage.Tick();
        mac.Hurt(mac, 29);
        Assert.Equal(180, mac.Destruction);
        Assert.True(scene.BlocksRoomDoor);
        for (int i = 0; i < 180; i++) stage.Tick();
        Assert.Equal(0, mac.Destruction);
        Assert.True(mac.Alive);
        hanger.Hurt(hanger, 5);
        Assert.Equal(5, (int)hanger.Health);
        stage.Tick();
        Assert.True(mac.MarkedToRemove || !mac.Alive);
        hanger.Hurt(hanger, 5);
        Assert.True(hanger.PendingDestruction);
        bool swapped = false, spoke = false;
        for (int i = 0; i < 800 && scene.BlocksRoomDoor; i++)
        {
            stage.Tick(scene.Fixed?.Phase == X3MacRescueControl.Stage.Message ? Keys.SHOT : Keys.NONE);
            if (scene.Fixed is { Zero: true, Submitted: true })
            {
                var partner = Assert.Single(engine.Entities.OfType<X3RescuePilot>(),
                    s => s.Visible && s.SpriteSheetName == Player.X3ZeroBodySheet);
                Assert.Equal(Direction.RIGHT, partner.DefaultDirection);
                Assert.Equal(Direction.RIGHT, partner.Direction);
                swapped = true;
            }
            if (engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(h => h.Alive && h.InitialMessageId == 0x3B))
                spoke = true;
        }
        Assert.True(swapped && spoke);
        Assert.False(scene.BlocksRoomDoor);
        Assert.False(player.PlayingX3Zero);
        Assert.False(player.InputLocked);
        Assert.Equal(16, (int)player.Health);
        Assert.Same(previous, player.Physics);
        if (profile != null)
        {
            Assert.Same(profile, engine.PlayerProfile);
            Assert.True(player.UsesX1Charge);
        }
    }
}
