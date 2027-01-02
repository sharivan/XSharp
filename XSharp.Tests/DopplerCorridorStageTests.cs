using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X3.DopplerCorridorControl;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerCorridorStageTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void CorridorUsesUpperWindowsAndReleasesPrintingOnTheNativePass(bool originalSlots, bool alternate, bool saber)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        var scene = EnterRoom(stage);
        var game = stage.Game;
        game.GameManager.Context.X3ZeroUnavailable = alternate;
        game.PlayerHasZSaber = saber;
        foreach (var (message, opening, duration) in new[]
                 { (0x50, 100, 201), (0x18, 99, 264), alternate ? (1, 99, 809) : (0, 100, 733) })
        {
            for (int wait = 0; wait < 700 && scene.CurrentMessage == null; wait++)
                stage.Tick(Keys.RIGHT | Keys.SHOT);
            Assert.Equal((byte?)message, scene.CurrentMessage);
            var hud = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>(), h => h.Alive && !h.MarkedToRemove);
            for (int t = 0; t < duration - 1; t++)
            {
                Assert.Equal((byte?)message, scene.CurrentMessage);
                if (t < opening) Assert.Null(hud.TextState);
                if (t == opening)
                {
                    Assert.NotNull(hud.TextState);
                    Assert.Equal(96, (int)hud.WindowState.Value.HalfWidth);
                    Assert.Equal(32, (int)hud.WindowState.Value.HalfHeight);
                }
                stage.Tick(Keys.RIGHT | Keys.SHOT);
            }
            Assert.Null(scene.CurrentMessage);
            Assert.True(hud.Alive);
            if (message >= 0x18) Assert.Equal(message == 0x50 ? 2 : 10, scene.Control.Action);
            stage.Tick(Keys.RIGHT | Keys.SHOT);
            Assert.False(hud.Alive);
            if (message >= 0x18) Assert.Equal(message == 0x50 ? 4 : 12, scene.Control.Action);
            Assert.Equal(saber, game.PlayerHasZSaber);
        }
    }

    private static DopplerCorridor EnterRoom(PackagedStage stage, bool available = true)
    {
        stage.LoadX3(13, 0);
        var game = stage.Game;
        for (int i = 0; i < 480 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        var camera = game.Camera;
        var scene = Assert.Single(game.Entities.OfType<DopplerCorridor>());
        var bounds = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        Assert.False(scene.Alive);
        // Admit the unmodified event through the vertical camera scan.
        foreach (int top in new[] { 1761, 1760, 1536 })
        {
            camera.SetOrigin(camera.Origin + new Vector(1904, top) - camera.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        bounds.CompleteDoorScroll(true);
        bounds.CompleteDoorScroll(false);
        Assert.True(bounds.TrySetSceneBounds(new Box(1792, 1536, 1024, 224), out _));
        player.Origin = (Trigger - 1, 1695);
        player.Velocity = Vector.NULL_VECTOR;
        stage.Tick();
        Assert.Equal(available, scene.Alive);
        Assert.False(scene.Started);
        Assert.False(player.InputLocked);
        return scene;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void StageMusicFadesWhenXStopsBeforeTheFirstMessage(bool originalSlots, bool replaceTrack)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.MountX3Music(0x1B, 0x31);
        var scene = EnterRoom(stage);
        var game = stage.Game;
        var channel = game.GetSoundChannelByIndex(3);
        Assert.True(game.PlayNativeMusic(OriginalGame.X3, 0x1B));
        for (int i = 0; i < 700 && scene.Control.Action == 0; i++)
        {
            Assert.True(channel.Playing);
            stage.Tick(Keys.RIGHT);
        }
        Assert.Equal(2, scene.Control.Action);
        var effect = Assert.IsAssignableFrom<IStageMusicEffect>(scene);
        var fade = new NativeMusicFadeControl();
        fade.Submit(0xF6, 1, delay: 2);
        for (int i = 0; i < 260; i++)
        {
            if (i == 40 && replaceTrack) Assert.True(game.PlayNativeMusic(OriginalGame.X3, 0x31));
            stage.Tick(Keys.SHOT);
            fade.Advance();
            bool replaced = replaceTrack && i >= 40;
            Assert.Equal(replaced || fade.EffectiveLevel > 0, channel.Playing);
            if (channel.Playing) Assert.Equal(replaced ? 1f : fade.Gain, effect.StageMusicGain);
        }
        Assert.Equal(replaceTrack, channel.Playing);
    }

    [Fact]
    public void MissingOptionalArtDoesNotClaimThePilot()
    {
        const string path = "Objects/X3/DopplerCorridor.bin";
        using var stage = new PackagedStage(true, nativeCameraBounds: true) { IncludeStageObject = p => p != path };
        // The optional plug-in can supply a second copy of the bank.
        var objects = (System.Collections.IDictionary)typeof(EnemyContentRegistry)
            .GetField("objectAssets", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(stage.Game.Content)!;
        objects.Remove(path);
        var scene = EnterRoom(stage, available: false);
        for (int i = 0; i < 24; i++) stage.Tick(Keys.RIGHT);
        Assert.True(stage.Game.Player.PixelOrigin.X.Floor() > Trigger);
        Assert.False(scene.Started || stage.Game.Player.InputLocked);
    }

    [Fact]
    public void TheFullEnemyPoolConsumesOnlyTheMarkerAndReleasesControlAtTheTarget()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var scene = EnterRoom(stage);
        var game = stage.Game;
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        var held = new List<int>();
        while (pool.HasFree)
        {
            int owner = int.MaxValue - held.Count;
            Assert.True(pool.TryAllocate(owner, out _));
            held.Add(owner);
        }
        Assert.NotEmpty(held);
        for (int i = 0; i < 32 && !scene.Started; i++) stage.Tick(Keys.RIGHT);
        Assert.True(scene.Started, $"{game.Player.Origin}, {game.Player.State}, scene {scene.Alive}");
        Assert.True(game.Player.InputLocked);
        foreach (int owner in held) pool.ReleaseController(owner);

        for (int i = 0; i < 540 && scene.Alive; i++) stage.Tick();
        Assert.False(scene.Alive);
        Assert.Empty(game.Entities.OfType<DopplerCorridorSigma>());
        Assert.False(game.Player.InputLocked || game.Player.Invincible);
        Assert.Equal(Destination - 1, game.Player.PixelOrigin.X.Floor());
        Assert.Empty(Assert.IsType<CampaignContext>(game.GameManager.Context).CompletedStages);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CancelingTheFlightRestoresCameraAndContactUnlessThePilotDied(bool die)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var scene = EnterRoom(stage);
        var game = stage.Game;
        var player = game.Player;
        var bounds = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        game.GameManager.Context.X3ZeroUnavailable = true;
        var saved = (player.CheckCollisionWithWorld, player.CheckCollisionWithSolidSprites, player.CanGoOutOfCameraBounds);
        int completions = 0;
        game.X3FinalStageCompleted += _ => completions++;
        for (int i = 0; i < 2000 && scene.Control.Action != 12; i++) stage.Tick(Keys.RIGHT | Keys.SHOT);
        Assert.Equal(12, scene.Control.Action);
        var before = bounds.RequestedBounds;
        var floor = player.Origin;
        for (int i = 0; i < 2400 && player.Visible; i++) stage.Tick(Keys.LEFT | Keys.SHOT);
        Assert.True(scene.Launched);
        Assert.False(scene.Finished || player.Visible || player.CheckCollisionWithWorld || player.CheckCollisionWithSolidSprites);
        Assert.True(player.InputLocked && player.CanGoOutOfCameraBounds);
        Assert.NotEqual(before, bounds.RequestedBounds);
        if (die) player.Die();
        else scene.Kill();
        Assert.True(scene.MarkedToRemove);
        stage.Tick();
        Assert.Equal(0, completions);
        Assert.False(game.ConfigureX3StageFlash());
        Assert.Empty(Assert.IsType<CampaignContext>(game.GameManager.Context).CompletedStages);
        if (die)
        {
            Assert.True(player.Dying && player.Invincible);
            return;
        }
        Assert.Equal(before, bounds.RequestedBounds);
        Assert.Equal(saved, (player.CheckCollisionWithWorld, player.CheckCollisionWithSolidSprites, player.CanGoOutOfCameraBounds));
        Assert.True(player.Visible && player.Alive && !player.Invincible);
        Assert.Equal(floor, player.Origin);
        Assert.False(player.Teleporting || player.InputLocked);
    }

    private sealed class Campaign(LevelDefinition room, LevelDefinition selector)
        : CampaignGameManager("final", [room, selector], room.Id)
    {
        public int Clears { get; private set; }
        public int NormalTeleports { get; private set; }

        public override void CompleteStage(string id)
        {
            Clears++;
            base.CompleteStage(id);
        }

        public override void OnPlayerTeleportCompleted(BaseEngine engine) => NormalTeleports++;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AFinalCampaignExitUsesItsHandlerOrTheAuthoredSelectionLevelOnce(bool owner)
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        var scene = EnterRoom(stage);
        var game = stage.Game;
        var room = game.CurrentLevelDefinition;
        var selector = LevelDefinition.FromFile(NativeStageFiles.Resolve(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X3", "01.xlevel")));
        var campaign = new Campaign(room, selector) { StageSelectionLevelId = selector.Id, SourceGame = OriginalGame.X3 };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(game, campaign);
        int calls = 0;
        if (owner)
            game.X3FinalStageCompleted += e =>
            {
                Assert.Same(game, e);
                Assert.Same(room, e.CurrentLevelDefinition);
                Assert.Equal(1, campaign.Clears);
                calls++;
            };

        for (int i = 0; i < 3600 && !scene.Finished; i++)
        {
            Assert.Equal(0, campaign.Clears);
            stage.Tick(Keys.RIGHT | Keys.SHOT);
        }
        Assert.True(scene.Finished);
        Assert.Equal(44, scene.Control.Window.Exit);
        Assert.True(game.FadingControl.Fading);
        Assert.Equal(1, campaign.Clears);
        Assert.Equal(room.Id, Assert.Single(campaign.Context.CompletedStages));
        Assert.False(game.FinishX3Corridor(game.Player));
        var last = game.Player.Origin;
        for (int i = 1; i <= 90; i++)
        {
            stage.Tick();
            if (i <= 60) Assert.Equal(last, game.Player.Origin);
            Assert.Equal(owner && i > 60 ? 1 : 0, calls);
            Assert.Same(!owner && i > 60 ? selector : room, game.CurrentLevelDefinition);
            Assert.Equal(1, campaign.Clears);
            Assert.Equal(0, campaign.NormalTeleports);
        }
    }

    private static void CheckAddition(BaseEngine game, DopplerCorridor scene, bool alternate)
    {
        Assert.True(game.ConfigureX3StageFlash());
        var frame = (SnesWindowColorFrame)typeof(BaseEngine).GetField("snesColor",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(game)!;
        var (left, right, top, bottom) = scene.ColorWindow!.Value;
        Assert.Equal(alternate ? (123, 124, 142, 143) : (142, 143, 114, 115), (left, right, top, bottom));
        const int dark = unchecked((int)0xFF000000), light = unchecked((int)0xFF7B7B7B);
        foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.Bg2, SnesColorLayer.ObjectHigh,
                     SnesColorLayer.ObjectLow, SnesColorLayer.Backdrop })
        {
            int[] pixels = Enumerable.Repeat(dark, 256 * 224).ToArray();
            frame.Apply(pixels, 256, 224, layer);
            int expected = layer is SnesColorLayer.ObjectLow or SnesColorLayer.Backdrop ? dark : light;
            Assert.Equal(expected, pixels[top * 256 + left]);
            Assert.Equal(expected, pixels[top * 256 + right]);
            Assert.Equal(dark, pixels[top * 256 + left - 1]);
            Assert.Equal(dark, pixels[top * 256 + right + 1]);
            Assert.Equal(dark, pixels[(top - 1) * 256 + left]);
            Assert.Equal(dark, pixels[bottom * 256 + left]);
        }
    }

    private static void CheckPose(Sprite sprite, Vector origin, int image, byte queue, byte palette)
    {
        Assert.True(sprite.Visible);
        Assert.Equal(origin, sprite.Origin);
        Assert.Equal(image, sprite.CurrentAnimation.CurrentFrame);
        Assert.Equal((byte)2, sprite.OriginalObjectPriority);
        Assert.Equal(palette, sprite.OriginalObjectPalette);
        Assert.Equal(queue, sprite.ReleasedQueue);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void TheClimbRunsBothInterventionsAndRestartsAnIsolatedStage(bool originalSlots, bool alternate)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        DopplerSigmaStageTests.BeginAscent(stage);
        var game = stage.Game;
        var player = game.Player;
        game.GameManager.Context.X3ZeroUnavailable = alternate;
        var scene = Assert.Single(game.Entities.OfType<DopplerCorridor>());
        var cues = new List<byte>();
        var messages = new List<byte>();
        game.NativeMusicRequested += (_, cue) => cues.Add(cue);
        int elapsed = -1, window = -1, orbit = 0, poses = 0;
        var sword = new List<int>();
        bool launch = false;
        bool opened = false;
        var whites = new HashSet<int>();
        int pulse = 0;
        foreach (var keys in DopplerSigmaStageTests.CorridorRoute().Concat(Enumerable.Repeat(Keys.RIGHT, 4000)))
        {
            elapsed++;
            var c = scene.Control;
            var input = scene.Started ? Keys.LEFT | Keys.JUMP | Keys.SHOT : keys;
            if (orbit == 50 || c.PartnerVisible && poses == 104 || c.RequestsBlade) stage.TickAndRender(input);
            else stage.Tick(input);
            if (!scene.Started) continue;
            if (c.PartnerAction is 2 or 4)
            {
                int[] maps = [0x11, 0x1D, 0x42, 0x10];
                for (int i = 0; i < maps.Length; i++)
                {
                    var pos = new Vector(2640 + 16 * i, 1544) + Consts.WORLD_OFFSET;
                    var actual = game.World.ForegroundLayout.GetMapFrom(pos);
                    var expected = game.ResolveLevelMap("ForegroundTilemap", maps[i]);
                    if (c.PartnerAction == 4) Assert.Same(expected, actual);
                    else if (i == 1) Assert.NotSame(expected, actual);
                }
                opened |= c.PartnerAction == 4;
            }
            Assert.True(player.InputLocked && player.Invincible && !player.Dying);
            Assert.Equal(originalSlots, scene.BodyAddress != 0);
            if (scene.CurrentMessage is byte id && (messages.Count == 0 || messages[^1] != id))
                messages.Add(id);
            if (c.Action >= 2) Assert.Equal(new Vector(2560, 1536), game.Camera.LeftTop);
            if (c.Action == 2) Assert.Equal(new Vector(Destination, 1695), player.PixelOrigin);
            if (c.Paired) Assert.Equal(alternate, c.Doppler);
            if (c.BodyVisible)
                CheckPose(Assert.Single(game.Entities.OfType<DopplerCorridorSigma>()), c.Origin, c.Image, 2, 4);
            if (c.Action == 6)
            {
                orbit++;
                var mirror = Assert.Single(game.Entities.OfType<DopplerCorridorPart>());
                Assert.Equal(c.ReflectionVisible, mirror.Visible);
                if (mirror.Visible) CheckPose(mirror, c.Reflection, c.Image, 2, 4);
            }
            if (c.PartnerVisible)
            {
                poses++;
                var friend = Assert.Single(game.Entities.OfType<DopplerCorridorPart>(), e => e.OriginalObjectPalette == 6);
                Assert.Equal(alternate ? "X3.DopplerRescue" : Player.X3ZeroBodySheet, friend.SpriteSheetName);
                Assert.Equal(alternate ? Direction.LEFT : Direction.RIGHT, friend.DefaultDirection);
                Assert.Equal(Direction.RIGHT, friend.Direction);
                CheckPose(friend, c.Partner, c.PartnerImage, alternate ? (byte)4 : (byte)0, 6);
                foreach (var blade in game.Entities.OfType<DopplerCorridorPart>()
                    .Where(e => e.Visible && e.SpriteSheetName == Player.X3ZeroBladeSheet))
                {
                    Assert.False(alternate);
                    Assert.Equal(Direction.RIGHT, blade.DefaultDirection);
                    Assert.Equal(friend.Direction, blade.Direction);
                    CheckPose(blade, c.Partner, blade.CurrentAnimation.CurrentFrame, 0, 7);
                    sword.Add(blade.CurrentAnimation.CurrentFrame);
                }
            }
            if (scene.Launched)
            {
                launch = true;
                Assert.False(player.CheckCollisionWithWorld || player.CheckCollisionWithSolidSprites);
            }
            if (c.Action == 24 && !scene.Finished)
            {
                Assert.True(scene.CameraShakeActive);
                Assert.Equal(pulse, scene.CameraShakeOffset.Y.Floor());
                pulse = 3 - pulse;
                whites.Add(scene.WhiteSteps);
            }
            if (c.Window.Step > 0 && window < 0)
            {
                window = elapsed;
                CheckAddition(game, scene, alternate);
            }
            if (scene.Finished) break;
        }
        Assert.Equal(Enumerable.Range(0, 32), whites.Order());
        Assert.True(opened);
        Assert.True(scene.Finished && launch && player.Teleporting && !player.Visible);
        Assert.True(player.PixelOrigin.Y.Floor() < 1472);
        Assert.Equal(alternate ? 353 : 355, elapsed - window);
        Assert.Equal(128, orbit);
        if (alternate) Assert.Empty(sword);
        else Assert.Equal(new[] { 2, 3, 3, 3, 7, 3, 3 }
            .SelectMany((duration, image) => Enumerable.Repeat(image, duration)), sword);
        Assert.True(poses > 1000);
        Assert.Equal(new byte[] { 0x50, 0x18, alternate ? (byte)1 : (byte)0 }, messages);
        Assert.Equal(alternate ? (byte)0x22 : (byte)0x31, Assert.Single(cues));
        for (int i = 0; i < 72; i++) stage.Tick();
        Assert.Equal(13, game.CurrentStage);
        Assert.NotSame(player, game.Player);
        Assert.NotSame(scene, Assert.Single(game.Entities.OfType<DopplerCorridor>()));
        Assert.False(game.ConfigureX3StageFlash());
    }
}
