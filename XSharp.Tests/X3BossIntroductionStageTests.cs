using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3BossIntroductionStageTests
{
    private static void Approach(PackagedStage stage, int left, int top, int playerX = 48, int playerY = 159)
    {
        var game = stage.Game;
        for (int i = 0; i < 480 && game.Player is not { Alive: true, Landed: true, InputLocked: false }; i++)
            stage.Tick();
        var camera = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        camera.OnCameraConstraintsRequested(new Box(left, top, 256, 224));
        game.Player.Origin = (left + playerX, top + playerY);
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        var view = game.Camera;
        for (int x = left - 160; x <= left; x++)
        {
            view.SetOrigin(view.Origin + new Vector(x, top) - view.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        camera.CompleteDoorScroll(true);
        camera.CompleteDoorScroll(false);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void OfficerRetainsTheRoomChoiceSeparatelyFromTheIntroduction(bool bit, bool seen)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(2, 0, levelTest: true);
        var game = stage.Game;
        var session = game.GameManager.Context;
        string[] weapons = ["acid_burst", "triad_thunder", "spinning_blade", "gravity_well",
            "ray_splasher", "parasitic_bomb", "tornado_fang"];
        foreach (string weapon in weapons.Take(bit ? 4 : 7)) session.WeaponEnergy[weapon] = 0;

        // A remembered room can exist before the introduction. Conversely
        // the stored history can outlive selection of this particular room.
        var mask = bit ? X3BossIntroduction.Bit : X3BossIntroduction.Byte;
        var initial = seen ? X3BossIntroduction.All : X3BossIntroduction.All & ~mask;
        session.X3BossIntroductions = initial;
        if (!seen)
        {
            if (bit) session.BitEncounter = new(2);
            else session.ByteEncounter = new(2);
        }

        Approach(stage, 2816, 1280);
        PoliceOfficer actor = bit ? Assert.Single(game.Entities.OfType<BitOfficer>()) :
            Assert.Single(game.Entities.OfType<ByteOfficer>());
        Assert.True(actor.Alive || actor.Spawning);
        bool Dialog() => actor is BitOfficer first ? first.Control.Phase == BitPhase.Introduction :
            ((ByteOfficer)actor).Control.Phase == BytePhase.Introduction;
        bool Fill() => actor is BitOfficer first ? first.Control.Phase == BitPhase.Fill :
            ((ByteOfficer)actor).Control.Phase == BytePhase.Fill;
        for (int i = 0; i < 320 && !Dialog() && !Fill(); i++)
        {
            Assert.Equal(initial, session.X3BossIntroductions);
            stage.Tick();
        }
        Assert.True(Dialog() || Fill());
        Assert.Equal(!seen, Dialog());
        Assert.Equal(seen, Fill());
        Assert.Equal(X3BossIntroduction.All, session.X3BossIntroductions);
        Assert.Equal(new X3PoliceEncounter(2), bit ? session.BitEncounter : session.ByteEncounter);
        Assert.True(game.Player.InputLocked);
        if (!seen)
        {
            stage.Tick();
            Assert.Single(game.Entities.OfType<Dialogue>().Where(h => h.Alive));
            for (int t = 0; t < 900 && Dialog(); t++)
            {
                Assert.True(game.Player.InputLocked);
                stage.Tick(t % 2 == 0 ? Keys.JUMP : Keys.NONE);
            }
            Assert.True(Fill());
        }

        int first = seen ? 120 : 2;
        for (int t = 1; t <= first + 64; t++)
        {
            Assert.True(game.Player.InputLocked);
            Assert.DoesNotContain(game.Entities.OfType<Dialogue>(), h => h.Active || h.Spawning);
            stage.Tick();
            Assert.Equal(System.Math.Clamp((t - first + 2) / 2, 0, 32), actor.Health.Floor());
            Assert.Equal(t < first + 64, Fill());
        }
        Assert.False(game.Player.InputLocked);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void VileFortressSkipsTheWindowOnlyAfterItsFirstRequest(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(9, 0, levelTest: true);
        var game = stage.Game;
        var session = game.GameManager.Context;
        session.X3BossIntroductions = X3BossIntroduction.Bit;
        var songs = new List<byte>();
        game.NativeMusicRequested += (_, id) => songs.Add(id);

        void Enter(bool seen)
        {
            Approach(stage, 1792, 512, 208, 143);
            var boss = Assert.Single(game.Entities.OfType<VileMkII>());
            var player = game.Player;
            for (int i = 0; i < 110 && !player.CrossingBossDoor; i++) stage.Tick(Keys.RIGHT);
            Assert.True(player.CrossingBossDoor);
            songs.Clear();
            for (int i = 0; i < 410 && boss.Control.Phase == VilePhase.Arrival; i++)
            {
                if (!seen) Assert.Equal(X3BossIntroduction.Bit, session.X3BossIntroductions);
                stage.Tick();
            }
            Assert.Equal(seen ? VilePhase.Fill : VilePhase.Dialogue, boss.Control.Phase);
            Assert.True(player.InputLocked);
            Assert.Equal(X3BossIntroduction.Bit | X3BossIntroduction.VileFortress, session.X3BossIntroductions);
            if (!seen)
            {
                stage.Tick();
                var window = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>().Where(h => h.Alive));
                Assert.Equal(0x1A, window.InitialMessageId);
                return;
            }
            Assert.Equal(120, boss.Control.Timer);
            for (int t = 1; t <= 184; t++)
            {
                Assert.DoesNotContain(game.Entities.OfType<X3CapsuleDialogueHUD>(), h => h.Alive || h.Spawning);
                Assert.True(player.InputLocked);
                Assert.DoesNotContain((byte)0x1A, songs);
                stage.Tick();
                Assert.Equal(System.Math.Clamp((t - 118) / 2, 0, 32), boss.Control.Fill);
                Assert.Equal(t == 184, boss.Control.Fighting);
            }
            Assert.False(player.InputLocked);
            Assert.Equal(0x1A, Assert.Single(songs));
        }
        Enter(false);
        game.ReloadLevel(9, 0);
        Enter(true);
    }
}
