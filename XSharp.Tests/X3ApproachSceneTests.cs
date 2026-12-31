using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Engine.Entities.Objects;
using Moq.Protected;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ApproachSceneTests
{
    private static void Enter(PackagedStage stage, int level, int left, int top, int x, int y, int scanDistance = 9)
    {
        stage.LoadX3(level, 0, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 480 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++) stage.Tick();
        var player = game.Player;
        Assert.True(player.Alive);
        for (int t = 0; t < 30; t++) stage.Tick();
        var camera = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        camera.OnCameraConstraintsRequested(new Box(left, top, 256, 224));
        player.Origin = (x, y);
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        var viewport = game.Camera;
        for (int cx = left - scanDistance; cx <= left; cx++)
        {
            viewport.SetOrigin(viewport.Origin + new Vector(cx, top) - viewport.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        camera.CompleteDoorScroll(true);
        camera.CompleteDoorScroll(false);
    }

    [Fact]
    public void RexDoorIsAlreadyOpenBeforeTheCrossingAndUsesTheLongClosingScript()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = PlayerProfile.X3 };
        Enter(stage, 10, 2304, 512, 2512, 575);
        var game = stage.Game;
        var player = game.Player;
        var door = game.Entities.OfType<BossDoor>().Single(d => d.Origin == new Vector(2552, 567));
        for (int i = 0; i < 30 && !player.CrossingBossDoor; i++) stage.Tick(Keys.RIGHT);
        var panel = game.Entities.OfType<BossDoorSprite>().Single(p => p.Door == door);

        // BSNES $1518, $09DC, $1E5D. Enter $04, post $06, then integrate $74.
        void Check(BossDoorState state, int left, int x, int fraction)
        {
            Assert.Equal(state, door.State);
            Assert.Equal(left, game.Camera.Left.Floor());
            Assert.Equal(x, player.Origin.X.Floor());
            Assert.Equal(fraction, (player.Origin.X.RawValue >> 8) & 255);
            Assert.True(player.InputLocked);
        }
        Check(BossDoorState.OPENING, 2304, 2533, 160);
        Assert.False(panel.Visible);
        stage.Tick(Keys.RIGHT);
        Check(BossDoorState.OPEN, 2304, 2533, 160);
        Assert.Equal(116, player.Velocity.X.RawValue >> 8);
        stage.Tick(Keys.RIGHT);
        Check(BossDoorState.OPEN, 2306, 2534, 20);
        stage.Tick(Keys.RIGHT);
        Check(BossDoorState.OPEN, 2309, 2534, 136);
        for (int i = 0; i < 115; i++) stage.Tick(Keys.RIGHT);
        Check(BossDoorState.OPEN, 2560, 2586, 164);
        stage.Tick();
        Check(BossDoorState.CLOSING, 2560, 2587, 24);
        Assert.True(panel.Visible);
        Assert.Equal(575, player.Origin.Y.Floor());
        var closing = game.GetSpriteSheetByName(panel.SpriteSheetName).GetFrameSequence("Closing");
        using var panelColors = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var panelImage = new byte[16 * 48 * 4];
        // The first placement is blank. The remaining 15 visits of pose 8
        // submit tile $FA, visible along the two sides of the panel.
        (int Column, int Visits)[] cells = [
            (0, 1), (10, 15), (9, 4), (8, 4), (3, 2), (4, 4), (3, 2), (2, 16), (5, 4),
            (6, 4), (7, 4), (2, 4), (5, 4), (6, 4), (7, 4), (3, 2), (4, 4)
        ];
        foreach (var (column, visits) in cells)
        for (int i = 0; i < visits; i++)
        {
            Check(BossDoorState.CLOSING, 2560, 2587, 24);
            var cell = closing[panel.CurrentAnimation.CurrentFrame];
            X3DopplerOverlay.AppendPixels(panelColors, panelImage, cell.Texture);
            var source = cell.SourceBox;
            Assert.Equal(column * 32, source.Left.Floor());
            Assert.Equal(16, source.Width.Floor());
            Assert.Equal(new Vector(2568, 567), panel.Origin);
            stage.Tick();
        }
        Assert.Equal("89A6F1526F23BE10015BF0509AEDAAB0F5C59DA0033569A385EDACE5B1525DD5",
            Convert.ToHexString(panelColors.GetHashAndReset()));
        Assert.Equal(687, player.Origin.Y.Floor());
        Assert.Equal(BossDoorState.READY, door.State);
        Assert.False(player.CrossingBossDoor);
        Assert.True(player.InputLocked);
        var rex = Assert.Single(game.Entities.OfType<Rex>());
        Assert.True(rex.Alive);
        Assert.Equal(2848, rex.Origin.X.Floor());
        Assert.Equal(2, rex.Control.Action);
        Assert.Equal(8, rex.Control.Remaining);
        var held = player.Origin;
        // $01:E248 restores the pre-door VX without permitting movement
        // during $1E. Count enemy dispatches, not video presentations.
        void Waiting()
        {
            Assert.True(player.InputLocked);
            Assert.Equal(held, player.Origin);
            Assert.Equal(376, player.Velocity.X.RawValue >> 8);
        }
        Waiting();
        stage.Tick(Keys.LEFT);
        Assert.Equal(2847, rex.Origin.X.Floor());
        Assert.Equal(7, rex.Control.Remaining);
        for (int i = 1; i < 319; i++)
        {
            Waiting();
            Assert.Equal(2, rex.Control.Action);
            stage.Tick(Keys.LEFT);
        }
        Waiting();
        Assert.Equal(4, rex.Control.Action);
        Assert.Equal(2688, rex.Origin.X.Floor());
        Assert.Equal(8, rex.Control.Image);
        stage.Tick();
        Assert.Equal(RexPhase.Combat, rex.Control.Phase);
        stage.Tick();
        var zero = Assert.Single(game.Entities.OfType<RexPartner>());
        Assert.Equal(RexPartnerControl.Step.Fall, zero.Control.Phase);
        Assert.Equal(new Vector(2752, 512), zero.Origin);
        for (int i = 0; i < 16; i++) stage.Tick();
        Assert.Equal(RexPartnerControl.Step.Land, zero.Control.Phase);
        Assert.Equal(679, zero.Origin.Y.Floor());
        for (int i = 0; i < 8; i++) stage.Tick();
        Waiting();
        Assert.Equal(RexPartnerControl.Step.FirstMessage, zero.Control.Phase);
        var hud = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>());
        Assert.Equal(0x48, hud.InitialMessageId);
        Assert.Equal(X3CapsuleDialogueWindowControl.Phase.WaitForFont, hud.WindowState!.Value.Phase);
        stage.Tick();
        Assert.Equal(X3CapsuleDialogueWindowControl.Phase.WaitForPaletteBackup, hud.WindowState!.Value.Phase);
        stage.Tick();
        Assert.Equal(X3CapsuleDialogueWindowControl.Phase.Initialize, hud.WindowState!.Value.Phase);
    }

    [Fact]
    public void RexEntranceMatchesRoomClocksAndCompositedActorsThroughFirstDamage()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = PlayerProfile.X3 };
        Enter(stage, 10, 2304, 512, 2512, 575);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var player = game.Player;
        for (int i = 0; i < 30 && !player.CrossingBossDoor; i++) stage.Tick(Keys.RIGHT);
        Assert.True(player.CrossingBossDoor);
        var rex = Assert.Single(game.Entities.OfType<Rex>());
        var calls = Mock.Get(game).Invocations;
        using var colors = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var indexed = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var text = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int textVisits = 0;
        var words = new byte[256 * 224 * 4];
        using var clocks = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var ink = new byte[256 * 224];
        var textures = new HashSet<ITexture>();
        var record = new List<int>(28);

        void Include(Sprite? actor)
        {
            if (actor is not { Alive: true, Visible: true }) return;
            var animation = actor.CurrentAnimation;
            textures.Add(actor.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[animation.CurrentFrame].Texture);
        }

        // Align at the door once. The inputs are those of linux_x3_rex.py.
        player.AlignX3TaskClock(18);
        player.AlignX3LogicClock(72);
        int visits = 0;
        for (int n = 1247; n <= 2375; n++)
        {
            // The terrain write spans two displays. The clocks do not advance
            // between them. Compare the completed pass after the pilot ran.
            if (n == 1748) continue;
            if (n > 1247)
            {
                var keys = n <= 1365 ? Keys.RIGHT : Keys.NONE;
                if (n >= 1530 && n % 6 < 2) keys |= Keys.JUMP;
                if (n >= 2200 && n % 24 < 3) keys |= Keys.SHOT;
                stage.Tick(keys);
            }
            if (n < 1448) continue;
            visits++;

            var body = rex.Control;
            var pilot = game.Entities.OfType<RexAttachment>().FirstOrDefault();
            var zero = game.Entities.OfType<RexPartner>().FirstOrDefault();
            var hud = game.Entities.OfType<X3CapsuleDialogueHUD>().FirstOrDefault(m => m.Alive);
            var scroll = game.ObserveForegroundScroll();
            var timers = game.Entities.OfType<RexTimer>().ToArray();
            Assert.Equal(3, timers.Length);
            int ticks = timers[0].Control.Ticks;
            Assert.All(timers, t => Assert.Equal(ticks, t.Control.Ticks));

            // Same little-endian int fields as actor_clocks. Positions retain
            // the low byte and velocity is signed.
            record.Clear();
            record.AddRange([player.X3TaskCounter, player.X3LogicCounter, scroll.X.Floor(), scroll.Y.Floor(),
                player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8, rex.Countdown, ticks,
                (int)body.Phase, body.Action, body.Step, body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8,
                body.Velocity.RawValue >> 8, rex.Health.Floor(), body.Flash, body.Flags, body.Remaining, body.Image]);
            if (zero?.Control is { Phase: not RexPartnerControl.Step.Start } partner)
                record.AddRange([(int)partner.Phase, partner.Origin.X.RawValue >> 8, partner.Origin.Y.RawValue >> 8,
                    partner.Timer, partner.Flags, partner.Remaining, partner.Image]);
            if (hud?.WindowState is { } window)
            {
                record.AddRange([window.HalfWidth, window.HalfHeight]);
                if (window.HalfWidth > 0 && window.HalfHeight > 0)
                {
                    textVisits++;
                    Assert.True(hud.Visible);
                    hud.Render(game);
                    X3DopplerOverlay.AppendPixels(text, words, hud.SpriteSheet.GetFrame(0).Texture);
                }
            }
            clocks.AppendData(MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(record)));

            textures.Clear();
            Include(rex);
            Include(pilot);
            Include(zero);
            calls.Clear();
            game.DrawWorldActors(0);
            game.DrawWorldActors(1);
            var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                textures.Contains((ITexture)c.Arguments[0])).ToArray();
            Array.Clear(ink);
            var pixels = X2IndexedActorPlane.Compose(scroll, draws, ink);
            indexed.AppendData(ink);
            colors.AppendData(MemoryMarshal.AsBytes(pixels.AsSpan()));
        }
        Assert.Equal(927, visits);
        Assert.Equal(426, textVisits);
        Assert.Equal("3ADEA9E7BE39E16940BBBBFF3FC0051E8FCCB5521F1834EB209F53C92AC83AAB",
            Convert.ToHexString(text.GetHashAndReset()));
        Assert.Equal("11db3dc89429fb6d84c292c0f91d2452ce04a0ec266d6b95a46d7acaca2e145f",
            Convert.ToHexStringLower(indexed.GetHashAndReset()));
        Assert.Equal("61571f904c6e73ab73497435bcf06034e073922aad973f9b6aa951a6604eaf79",
            Convert.ToHexStringLower(colors.GetHashAndReset()));
        Assert.Equal("8028015a180bb04b6bdfe97f60055c4129b89adbe3cbd53a7fd98f288658ee77",
            Convert.ToHexStringLower(clocks.GetHashAndReset()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrawfishFlashClearsTheBackdropAndKeepsSupportedPassesOnTheDevice(bool accelerated)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = PlayerProfile.X3 };
        Enter(stage, 6, 5376, 2560, 5424, 2735);
        var game = stage.Game;
        var body = Assert.Single(game.Entities.OfType<CrawfishControlUnit>());
        for (int i = 0; i < 15 && !body.Alive; i++) stage.Tick();
        Assert.True(body.Alive);
        body.Break();
        for (int i = 0; i < 160 && body.FixedWhite != 9; i++) stage.Tick();
        Assert.Equal((byte)9, body.FixedWhite);

        int reads = 0, uploads = 0;
        var levels = new List<byte>();
        var clears = new List<Color>();
        using var capture = new SnesPassCapture(game, 256, 224);
        capture.Read = (_, _) => reads++;
        capture.Upload = _ => uploads++;
        var mock = Mock.Get(game).Protected();
        mock.Setup("Clear", ItExpr.IsAny<Color>()).Callback<Color>(clears.Add);
        if (accelerated)
        {
            mock.SetupGet<bool>("SupportsSnesFixedWhite").Returns(true);
            mock.Setup("DrawSnesFixedWhite", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<byte>())
                .Callback<ITexture, byte>((_, level) => levels.Add(level));
        }
        Assert.True((bool)capture.Call("RenderStageColor", Color.FromBgra(0xFF1020FFu))!);
        Assert.Equal(Color.FromBgra(0xFF5A6BFFu), clears[0]);
        Assert.Equal(reads, uploads);
        if (accelerated)
        {
            Assert.Equal(0, reads);
            Assert.True(levels.Count >= 2);
            Assert.All(levels, level => Assert.Equal((byte)9, level));
        }
        else
        {
            Assert.True(reads >= 2);
            Assert.Empty(levels);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3CrawfishCoreLowersTheBusterDuringAutomaticApproach(bool visiting)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true)
        {
            ProfileOverride = visiting ? PlayerProfile.X1Strict : PlayerProfile.X3
        };
        Enter(stage, 6, 5376, 2560, 5424, 2735);
        var game = stage.Game;
        var player = game.Player;
        var body = Assert.Single(game.Entities.OfType<CrawfishControlUnit>());
        for (int i = 0; i < 15 && !body.Alive; i++) stage.Tick();
        Assert.True(body.Alive);
        for (int i = 0; i < 10; i++) stage.Tick();
        stage.Tick(Keys.SHOT);
        Assert.True(player.Shooting);
        body.Break();
        for (int i = 0; i < 4 && !player.InputLocked; i++) stage.Tick();
        Assert.True(player.InputLocked);
        stage.Tick();
        Assert.False(player.Shooting);
        for (int i = 0; i < 65; i++) stage.Tick(Keys.LEFT);
        Assert.InRange(player.Origin.X.Floor(), 5471, 5473);
        Assert.True(player.Standing);
        Assert.False(player.Shooting);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RexApproachAndDialogueIgnoreMovementUntilZeroLeaves(bool visiting)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
        {
            ProfileOverride = visiting ? PlayerProfile.X1Strict : PlayerProfile.X3
        };
        Enter(stage, 10, 2304, 512, 2512, 575);
        var game = stage.Game;
        var player = game.Player;
        var body = Assert.Single(game.Entities.OfType<Rex>());
        for (int i = 0; i < 240 && !body.Alive; i++) stage.Tick(Keys.RIGHT);
        Assert.True(body.Alive);
        Assert.True(player.CrossingBossDoor);
        X3CapsuleDialogueHUD Window() => game.Entities.OfType<X3CapsuleDialogueHUD>().SingleOrDefault(h => h.Alive);
        for (int i = 0; i < 620 && Window() == null; i++) stage.Tick();
        var first = Assert.IsType<X3CapsuleDialogueHUD>(Window());
        var pilot = Assert.Single(game.Entities.OfType<RexAttachment>());
        // $01:D3B2 adds one row to the parent's OBJ selector, including
        // the contact update. Compare rendered colors, not just OAM metadata.
        void CheckPilot(bool flashing, bool render = false)
        {
            Assert.True(pilot.Visible);
            Assert.Equal((byte)(flashing ? 1 : 5), pilot.OriginalObjectPalette);
            Assert.Equal(flashing ? new Color(232, 224, 64, 255) : new Color(96, 160, 96, 255),
                pilot.Palette.GetColor(2));
            if (!render) return;
            var pose = game.GetSpriteSheetByName(Rex.Sheet).GetFrameSequence("Original")[pilot.CurrentAnimation.CurrentFrame];
            var calls = Mock.Get(game).Invocations;
            int before = calls.Count;
            game.DrawWorldActors(pilot.ObjectPlane);
            Assert.Contains(calls.Skip(before), call => call.Method.Name == nameof(BaseEngine.RenderSprite)
                && ReferenceEquals(call.Arguments[0], pose.Texture) && ReferenceEquals(call.Arguments[1], pilot.Palette));
        }
        CheckPilot(false, render: true);
        Assert.Equal(new Color(64, 64, 64, 255), body.Palette.GetColor(2));
        Assert.Equal(new Color(96, 160, 224, 255), Assert.Single(game.Entities.OfType<RexPartner>()).Palette.GetColor(2));
        Assert.Equal(0x48, first.InitialMessageId);
        var held = player.Origin;
        for (int i = 0; i < 1050 && first.Alive; i++)
        {
            Assert.True(player.InputLocked, $"first dialogue at {i}");
            Assert.Equal(held, player.Origin);
            stage.Tick(Keys.LEFT | ((i & 1) == 0 ? Keys.JUMP : Keys.NONE));
        }
        Assert.False(first.Alive);
        var zero = Assert.Single(game.Entities.OfType<RexPartner>());
        for (int i = 0; i < 220 && (!body.CheckTouchingEntities || player.InputLocked); i++) stage.Tick();
        Assert.Equal(RexPartnerControl.Step.Watch, zero.Control.Phase);
        Assert.False(player.InputLocked);
        // The release visit itself still belongs to the wait controller.
        for (int t = 0; t < 4; t++) stage.Tick();
        stage.Tick(Keys.SHOT);
        Assert.True(player.Shooting);
        var normal = body.Palette;
        for (int t = 0; t < 25 && body.Health == 32; t++) stage.Tick();
        Assert.InRange(body.Health.Floor(), 1, 31);
        Assert.Equal(60, body.Control.Flash);
        Assert.NotSame(normal, body.Palette);
        CheckPilot(true, render: true);
        for (int t = 1; t <= 60; t++)
        {
            stage.Tick();
            Assert.Equal(60 - t, body.Control.Flash);
            bool flash = t < 60 && (player.X3LogicCounter & 2) == 0;
            Assert.Equal(flash, body.OriginalObjectPalette == 0);
            Assert.Equal(flash, body.Palette != normal);
            CheckPilot(flash);
        }
        stage.Tick(Keys.SHOT);
        Assert.True(player.Shooting);
        player.Hurt(body, 32);
        bool walked = false;
        for (int i = 0; i < 600 && Window() == null; i++)
        {
            stage.Tick();
            if (i > 2 && body.Control.Phase == RexPhase.Defeat) Assert.False(player.Shooting);
            if (zero.Control.Phase != RexPartnerControl.Step.Approach || !player.Walking) continue;
            walked = true;
            Assert.True(player.InputLocked);
            Assert.False(player.Shooting);
        }
        Assert.True(walked);
        var last = Assert.IsType<X3CapsuleDialogueHUD>(Window());
        Assert.Equal(0x49, last.InitialMessageId);
        Assert.InRange(player.Origin.X.Floor(), zero.Control.Target - 1, zero.Control.Target + 1);
        Assert.True(player.Standing);
        Assert.False(player.Shooting);
        for (int i = 0; i < 1450 && zero.Alive; i++)
        {
            if (last.Alive) Assert.True(player.InputLocked);
            stage.Tick((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
        }
        Assert.False(zero.Alive);
        Assert.False(player.InputLocked);
    }

    [Fact]
    public void WormSeekerTintsTheHeadAndLinksThroughTheirSharedIndexedSheet()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        Enter(stage, 8, 2560, 768, 2590, 944, scanDistance: 80);
        var game = stage.Game;
        var head = Assert.Single(game.Entities.OfType<WormSeeker>());
        var player = game.Player;
        game.ObjectTile = 1; // The entry door selects this set before the worm loads set 3.
        for (int i = 0; i < 300 && (!head.Alive || !head.Visible || !head.CheckTouchingEntities ||
                game.Entities.OfType<WormSeekerLink>().Count(s => s.Visible) < 2); i++)
            stage.Tick();
        Assert.True(head.CheckTouchingEntities);
        var links = game.Entities.OfType<WormSeekerLink>().Where(s => s.Visible).ToArray();
        Assert.NotEmpty(links);
        Assert.NotNull(head.Palette);
        Assert.All(links, link => Assert.Same(head.Palette, link.Palette));
        var source = head.Palette.GetColor(1);
        var frames = game.GetSpriteSheetByName(nameof(WormSeeker)).GetFrameSequence("Original");
        void Check(WormSeekerPart part, Color expected)
        {
            var texture = frames[part.CurrentAnimation.CurrentFrame].Texture;
            Assert.Equal(Format.L8, texture.Format);
            // Capture the submitted palette. Render restores the normal one on return.
            var calls = Mock.Get(game).Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)
                && ReferenceEquals(i.Arguments[0], texture)).ToArray();
            Assert.NotEmpty(calls);
            Assert.All(calls, i => Assert.Equal(expected, Assert.IsAssignableFrom<Palette>(i.Arguments[1]).GetColor(1)));
        }
        Assert.True(head.Visible);
        game.DrawWorldActors(head.ObjectPlane);
        Check(head, source);
        player.Hurt(head, 64);
        Assert.Equal(WormSeeker.Phase.Defeat, head.Action);
        foreach (int visit in new[] { 163, 339 })
        {
            for (int i = 0; i < 360 && head.DefeatVisit < visit - 1; i++) stage.Tick();
            stage.TickAndRender(default);
            Assert.Equal(visit, head.DefeatVisit);
            Assert.True(head.Visible);
            var target = visit == 163 ? new Color(248, 248, 248, 255) : new Color(0, 0, 0, 255);
            Check(head, target);
            Assert.All(links, link => Check(link, target));
            Assert.Equal(source, head.Palette.GetColor(1));
        }
    }
}
