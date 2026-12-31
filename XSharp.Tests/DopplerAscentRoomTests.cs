using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerAscentRoomTests
{
    public enum CameraMode { Room, FreeOnAscent, FreeFromCheckpoint }

    private static DopplerSigmaAscent BeginAscent(PackagedStage stage, bool armor, bool walkRight, bool freeFromCheckpoint = false)
    {
        var game = stage.Game;
        stage.LoadX3(13, 0);
        for (int i = 0; i < 435; i++) stage.Tick();
        stage.Game.NoCameraConstraints = freeFromCheckpoint;
        if (armor)
        {
            var profile = game.PlayerProfile.SourceGame;
            var part = new ArmorPartEquipment(profile == OriginalGame.X1 ? OriginalGame.X1 : OriginalGame.X2);
            game.GameManager.Context.ArmorEquipment = new ArmorLoadout { Helmet = part, Body = part, Arms = part, Legs = part };
        }
        DopplerSigmaRetryTests.ReachHatch(stage);
        var player = game.Player;
        foreach (bool kaiser in new[] { false, true })
        {
            var boss = DopplerSigmaRetryTests.EnterBattle(stage, kaiser, expectMessage: true);
            player.Hurt(boss, 32);
            Assert.True(boss.Exploding);
            if (kaiser)
                for (int i = 0; i < 1600 && boss.Alive; i++) stage.Tick(Keys.SHOT);
        }
        for (int i = 0; i < 400 && !game.Entities.OfType<DopplerSigmaAscent>().Any(); i++)
            stage.Tick(walkRight && i < 79 ? Keys.RIGHT : Keys.NONE);
        return Assert.Single(game.Entities.OfType<DopplerSigmaAscent>());
    }

    [Theory]
    [InlineData(true, OriginalGame.X3, false, CameraMode.Room)]
    [InlineData(false, OriginalGame.X3, false, CameraMode.Room)]
    [InlineData(true, OriginalGame.X3, true, CameraMode.Room)]
    [InlineData(true, OriginalGame.X2, false, CameraMode.Room)]
    [InlineData(true, OriginalGame.X1, true, CameraMode.Room)]
    [InlineData(true, OriginalGame.X3, false, CameraMode.FreeOnAscent)]
    [InlineData(true, OriginalGame.X3, true, CameraMode.FreeFromCheckpoint)]
    public void TheRoomTriggerCannotHoldTheAscentAtItsFirstPixel(bool slots, OriginalGame profile, bool armor, CameraMode camera)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true)
        {
            IncludePlayerBanks = true,
            ProfileOverride = profile switch
            {
                OriginalGame.X1 => PlayerProfile.X1Strict,
                OriginalGame.X2 => PlayerProfile.X2,
                _ => PlayerProfile.X3
            }
        };
        var ascent = BeginAscent(stage, armor, walkRight: true, freeFromCheckpoint: camera == CameraMode.FreeFromCheckpoint);
        var game = stage.Game;
        var player = game.Player;
        var controller = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        if (camera == CameraMode.FreeOnAscent) game.NoCameraConstraints = true;
        bool recoiled = false;
        for (int i = 0; i <= 320; i++)
        {
            stage.Tick();
            recoiled |= player.TakingDamage;
            if (i < 249) continue;
            // The live capture first writes 2559 at 8467. The camera
            // still shows 2560 until 8468, one visit behind both edges.
            int expected = 2560 - (i - 248);
            Assert.Equal((expected, expected), (ascent.Control.Top, ascent.Control.Bottom));
            Assert.Equal(expected, game.CameraConstraintsBox.Top.Floor());
            if (camera != CameraMode.Room) continue;
            Assert.Equal(expected + 1, game.Camera.Top.Floor());
            var bands = game.Entities.OfType<DopplerSigmaSurface>();
            Assert.Equal(expected + 1 + 196, Assert.Single(bands, a => !a.SolidBand).Control.Y);
            Assert.Equal(expected + 1 + 240, Assert.Single(bands, a => a.SolidBand).Control.Y);
            Assert.Equal((expected, expected), (controller.EffectiveBounds.MinY, controller.EffectiveBounds.MaxY));
            Assert.Equal((expected, expected), (controller.RequestedBounds.MinY, controller.RequestedBounds.MaxY));
        }
        Assert.True(recoiled);
        Assert.True(player.Alive && !player.Dying);
        Assert.Equal(camera != CameraMode.Room, game.NoCameraConstraints);
        if (camera != CameraMode.Room) Assert.True(game.Camera.Top > 2560);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheCheckpointRouteReachesTheCorridorWithoutRepositioningThePlayer(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = true };
        BeginAscent(stage, armor: false, walkRight: false);
        var game = stage.Game;
        var player = game.Player;
        var corridor = Assert.Single(game.Entities.OfType<DopplerCorridor>());
        var controller = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        int tick = 0;
        int health = player.Health.Floor();
        foreach (var keys in DopplerSigmaStageTests.CorridorRoute())
        {
            stage.Tick(keys);
            Assert.True(player.Alive && !player.Dying);
            Assert.Equal(health - (tick >= 807 ? 1 : 0) - (tick >= 992 ? 1 : 0), player.Health.Floor());
            // The upper rectangle submits X on 1207. The scene owns only Y.
            // X starts expanding after the next follow, as before the fix.
            if (tick is >= 1206 and <= 1209)
            {
                Assert.Equal(tick < 1207 ? 1792 : 2560, controller.RequestedBounds.MaxX);
                Assert.Equal(tick switch { 1209 => 1799, 1208 => 1796, _ => 1792 }, controller.EffectiveBounds.MaxX);
                Assert.Equal(tick == 1209 ? 1796 : 1792, game.Camera.Left.Floor());
                Assert.Equal(2560 - (tick - 249), game.Camera.Top.Floor());
            }
            if (corridor.Started) break;
            ++tick;
        }
        Assert.True(corridor.Started);
        Assert.Equal(1240, tick);
        Assert.Equal((1903, 1569), (game.Camera.Left.Floor(), game.Camera.Top.Floor()));
        Assert.Equal((2033, 1695), (player.Origin.X.Floor(), player.Origin.Y.Floor()));
        Assert.True(player.InputLocked);
    }
}
