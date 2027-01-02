using System.Reflection;
using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Graphics;
using Xunit;
using Phase = XSharp.Bosses.X1.SparkMandrillState;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1MandrillStageTests
{
    private static Mandrill Enter(PackagedStage stage)
    {
        stage.LoadX1(6, 2, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Mandrill>(game.Boss);
        for (int i = 0; i < 1200 && (!boss.Alive || boss.Control.State == Phase.Admission); i++)
        {
            game.Player.Invincible = true;
            stage.Tick(i < 330 ? Keys.NONE : Keys.RIGHT);
        }
        Assert.True(boss.Alive, $"Player {game.Player.Origin}, boss {boss.Origin}, camera {game.Camera.LeftTop}");
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        Assert.Equal(1, boss.Control.Brightness);
        return boss;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PunchDislodgesXAndWaitsUntilAfterTheRebound(bool strict)
    {
        using var stage = new PackagedStage(strict) { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var boss = Enter(stage);
        var player = stage.Game.Player;
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        player.Invincible = true;
        for (int i = 0; i < 60 && !player.BlockedLeft; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.BlockedLeft);
        for (int i = 0; i < 18; i++) stage.Tick(Keys.LEFT | Keys.JUMP);
        for (int i = 0; i < 30 && !player.WallSliding; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.WallSliding, $"Expected wall contact, got {player.State} at {player.Origin}");
        var hp = player.Health;
        typeof(SparkMandrillControl).GetProperty("State")!.SetValue(boss.Control, Phase.Impact);
        typeof(SparkMandrillControl).GetProperty("Timer")!.SetValue(boss.Control, 15);
        stage.Tick(Keys.LEFT);
        Assert.True(player.IsEncounterHeldBy(boss));
        Assert.False(player.IsCaptured);
        var start = player.Origin;
        stage.Tick(Keys.LEFT);
        Assert.False(player.WallSliding);
        Assert.Equal(start, player.Origin);
        bool fell = false, bounced = false;
        for (int i = 0; i < 110 && player.IsEncounterHeldBy(boss); i++)
        {
            var y = player.Origin.Y;
            player.Invincible = true;
            stage.Tick(Keys.LEFT | Keys.JUMP);
            if (player.Origin.Y > start.Y) fell = true;
            if (fell && player.Origin.Y < y) bounced = true;
        }
        Assert.True(fell && bounced);
        Assert.False(player.InputLocked);
        Assert.Equal(hp, player.Health);
    }

    [Fact]
    public void EntranceSubtractsFromSceneryAndThenBodyWithoutWashingOutPlayer()
    {
        using var stage = new PackagedStage(false, keepFrames: true);
        var raster = X2StageRaster.Attach(stage.Game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(stage.Game, raster);
        CheckEntrance(stage, boss, pixels);
    }

    private static void CheckEntrance(PackagedStage stage, Mandrill boss, MandrillPixels pixels)
    {
        var game = stage.Game;
        using var frames = boss.Fortress ? null : IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int t = 1; t <= 212; t++)
        {
            if (t > 1) stage.Tick();
            if (frames != null || t is 2 or 30 or 31 or 60 or 61 or 68 or 100 or 108 or 140 or 148 or 179 or 180 or 181 or 195 or 210 or 211)
                pixels.RenderEntrance(t, frames);
            int level = System.Math.Clamp(System.Math.Min(t, 211 - t), 0, 31);
            Assert.Equal(level, boss.Control.Brightness);
            Assert.Equal(t >= 61, boss.Visible);
            if (t >= 60) Assert.Equal(t switch { < 68 or (>= 100 and < 108) or (>= 140 and < 148) => 14,
                < 180 => 15, _ => 13 }, boss.Pose);
            pixels.Check(boss, boss.Pose, t >= 61, dark: t < 180 ? 0 : level);
            for (int i = 0; i < 32; i++)
            {
                var input = new Color(i * 8, 248 - i * 8, 128, 99);
                var dark = new Color(System.Math.Max(0, input.R - 8 * level), System.Math.Max(0, input.G - 8 * level),
                    System.Math.Max(0, input.B - 8 * level), 99);
                Assert.Equal(dark, FadingControl.Apply(input, game.World.ForegroundLayout.FadingControl));
                Assert.Equal(dark, FadingControl.Apply(input, game.World.BackgroundLayout.FadingControl));
                Assert.Equal(t < 180 ? input : dark, FadingControl.Apply(input, boss.FadingControl));
                Assert.Equal(input, FadingControl.Apply(input, game.FadingControl));
            }
        }
        // linux_x1_boss_entry.py, 1906..2117, RGB with the lower three bits cleared.
        if (frames != null)
            Assert.Equal("7A327E19C8458B9464F43BF8A20DA3D79AB64E174BACD34DD1805579DE7E8200",
                Convert.ToHexString(frames.GetHashAndReset()));
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void LethalHitAdvancesTheBodyDuringTheHoldAndStopsDrawingAtTheLastScatter(string profile)
    {
        bool strict = profile == "x1-strict";
        using var stage = new PackagedStage(strict, keepFrames: true) { ProfileOverride = profile switch
        {
            "x2" => PlayerProfile.X2, "x3" => PlayerProfile.X3,
            _ => strict ? PlayerProfile.X1Strict : PlayerProfile.X1
        } };
        var raster = X2StageRaster.Attach(stage.Game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(stage.Game, raster);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        typeof(Mandrill).GetField("pendingDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(boss, (byte)boss.Control.Health);
        stage.Tick();
        CheckDefeat(stage, boss, strict, pixels);
    }

    [Theory]
    [InlineData(false, Phase.ClimbRise)]
    [InlineData(true, Phase.Impact)]
    public void FortressRematchAcceptsTheLastBusterShotAndRunsTheDefeatHold(bool strict, Phase lethalFrom)
    {
        using var stage = new PackagedStage(strict, keepFrames: true, nativeCameraBounds: true)
            { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var raster = X2StageRaster.Attach(stage.Game);
        stage.LoadX1(11, 0, levelTest: true);
        using var pixels = new MandrillPixels(stage.Game, raster);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<Mandrill>());
        Assert.True(boss.Fortress);
        for (int t = 0; t < 330; t++) stage.Tick();

        // Approach the second door through the camera columns. Jumping
        // straight to the door misses the event in the original slot pool.
        var player = game.Player;
        game.CameraConstraintsBox = new Box(1024, 512, 256, 224);
        player.Origin = (1216, 675);
        player.StopMoving();
        player.UpdatePartition(true);
        var scan = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        for (int x = 128; x <= 1152; x += 16)
        {
            game.Camera.SetOrigin((x, 640), false);
            scan.OnCameraUpdated();
        }

        bool crossed = false;
        for (int t = 0; t < 600 && (!boss.Alive || boss.Control.State == Phase.Admission); t++)
        {
            player.Invincible = true;
            stage.Tick(!game.BossBattle && player.Origin.X < 1408 ? Keys.RIGHT : Keys.NONE);
            crossed |= player.CrossingBossDoor;
        }
        Assert.True(crossed);
        Assert.Same(boss, game.Boss);
        Assert.Equal(new Vector(1280, 512), game.Camera.LeftTop);
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        CheckEntrance(stage, boss, pixels);
        for (int t = 0; t < 600 && boss.Control.State <= Phase.Ready; t++) stage.Tick();
        Assert.Equal(32, boss.Control.Health);

        // Only pad input and player invincibility during combat. Keep
        // firing while changing direction outside the close-range band.
        var prior = boss.Control.State;
        var arcs = new HashSet<SparkMandrillSparkState>();
        for (int t = 0; t < 5000 && boss.Control.State != Phase.Defeat; t++)
        {
            prior = boss.Control.State;
            player.Invincible = true;
            Keys keys = player.Origin.X < boss.Origin.X - 24 ? Keys.RIGHT :
                player.Origin.X > boss.Origin.X + 24 ? Keys.LEFT : Keys.NONE;
            stage.Tick(t % 9 == 0 ? keys | Keys.SHOT : keys);
            foreach (var shot in game.Entities.OfType<MandrillShot>())
            {
                if (shot.Ice || !shot.Visible || !shot.Alive || shot.MarkedToRemove) continue;
                arcs.Add(shot.Spark.State);
                pixels.Check(shot, shot.CurrentAnimation.CurrentFrame, true);
                Assert.Same(game.GetPaletteByName("X1.SparkMandrill.Spark"), shot.Palette);
            }
        }
        Assert.Contains(SparkMandrillSparkState.Horizontal, arcs);
        Assert.Contains(SparkMandrillSparkState.Vertical, arcs);
        Assert.Equal(lethalFrom, prior);
        Assert.Equal(0, boss.Control.Health);
        CheckDefeat(stage, boss, strict, pixels);
    }

    private static void CheckDefeat(PackagedStage stage, Mandrill boss, bool strict, MandrillPixels pixels)
    {
        Assert.Equal(Phase.Defeat, boss.Control.State);
        Assert.Equal(strict, boss.UseX1DefeatSequence);
        for (int u = 0; u <= 375; u++)
        {
            if (u > 0) stage.Tick();
            int expected = u switch { < 2 => 3, < 4 => 4, < 16 when u % 4 >= 2 => 6, _ => 5 };
            Assert.True(boss.Pose == expected, $"u{u} pose {boss.Pose}, expected {expected}");
            Assert.Equal(u < 374, boss.Visible);
            if (boss.Visible) Assert.Equal(expected, boss.CurrentAnimation.CurrentFrame);
            // Effect tick zero follows the 60-visit hold. The strict profile
            // raises the black silhouette one five-bit step per tick from 283.
            int tick = u - 61;
            float fade = strict ? System.Math.Clamp((tick - 130) / 2, 0, 31) / 31f
                : System.Math.Clamp(tick - 165, 0, 59) / 59f;
            int gray = strict ? System.Math.Max(0, tick - 282) * 8 : 0;
            pixels.Check(boss, expected, u < 374, fade: fade, gray: gray);
            if (u is 0 or 2 or 4 or 6 or 16 or 59 or 61 or 120 or 175 or 250 or 301 or 355 or 373)
                pixels.CheckContribution(boss, u);
        }
    }

    [Fact]
    public void BothArcsKeepObjectPaletteSixUntilRetired()
    {
        using var stage = new PackagedStage(false, keepFrames: true);
        var raster = X2StageRaster.Attach(stage.Game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(stage.Game, raster);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        // Observe the first real pair. The actor can start another discharge before retirement.
        var game = stage.Game;
        for (int t = 0; t < 1200 && !game.Entities.OfType<MandrillShot>().Any(s => s.Visible && s.Alive); t++)
        {
            game.Player.Invincible = true;
            stage.Tick();
        }
        var shots = game.Entities.OfType<MandrillShot>().Where(s => s.Visible && s.Alive && !s.Ice).ToArray();
        Assert.Equal(2, shots.Length);
        for (int i = 0; i < 120; i++)
        {
            if (i > 0) stage.Tick();
            foreach (var shot in shots)
            {
                Assert.True(shot.Visible && shot.Alive && !shot.MarkedToRemove);
                pixels.Check(shot, shot.CurrentAnimation.CurrentFrame, true);
                if (i is 10 or 13 or 26 or 45 or 50 or 60 or 75 or 91 or 104 or 115)
                    pixels.CheckContribution(shot, i);
                Assert.Equal("X1.SparkMandrill.Spark", shot.PaletteName);
                Assert.Same(stage.Game.GetPaletteByName(shot.PaletteName), shot.Palette);
            }
        }
    }

    // Decode the source separately from the renderer's cropped L8 texture.
    // Index colors come from the body. The spark uses row 2 at the same indices.
    private sealed class MandrillPixels : IDisposable
    {
        private readonly BaseEngine game;
        private readonly X2StageRaster raster;
        private readonly SnesPassCapture pass;
        private readonly byte[] expected = new byte[256 * 224 * 3];
        private byte[]? scene;
        private readonly byte[] indices;
        private readonly int stride;
        private readonly Color[] body = MandrillAtlas.Palette(0);
        private readonly Color[] spark = MandrillAtlas.Palette(2);

        public MandrillPixels(BaseEngine game, X2StageRaster raster)
        {
            this.game = game;
            this.raster = raster;
            game.StageSize = (256, 224);
            game.DrawScale = 1;
            pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
            raster.Connect(pass);
            using var source = typeof(Mandrill).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Mandrill.png");
            var image = CommonEnemyArtTests.ReadPng(source!);
            stride = image.Width;
            indices = new byte[stride * image.Height];
            for (int i = 0; i < indices.Length; i++)
            {
                int at = 4 * i;
                if (image.Pixels[at + 3] == 0) continue;
                int index = Array.FindIndex(body, c => c.R == image.Pixels[at] &&
                    c.G == image.Pixels[at + 1] && c.B == image.Pixels[at + 2]);
                indices[i] = checked((byte)index);
            }
        }

        // Present the same completed tick in both player update orders.
        private byte[] Present()
        {
            var mode = typeof(BaseEngine).GetField("presentationOnly", BindingFlags.Instance | BindingFlags.NonPublic)!;
            mode.SetValue(game, true);
            try
            {
                raster.Start();
                game.Render(game);
            }
            finally { mode.SetValue(game, false); }
            return raster.Scanout().ToArray();
        }

        // Compare the pixels actually contributed by this actor. A shot or
        // explosion in front can obscure some of the separately checked mask.
        public void CheckContribution(Sprite actor, int tick)
        {
            Assert.True(actor.Visible);
            var full = Present();
            byte[] without;
            actor.Visible = false;
            try { without = Present(); }
            finally { actor.Visible = true; }
            // The Impact rematch can end while the camera is still shaking.
            // Isolated sprites use the logical camera, the scene uses the shaken one.
            var offset = game.WorldShakeOffset;
            int changed = 0;
            for (int i = 0; i < expected.Length; i += 3)
            {
                var sample = full.AsSpan(i, 3);
                if (sample.SequenceEqual(without.AsSpan(i, 3))) continue;
                int x = i / 3 % 256 + offset.X.Floor(), y = i / 768 + offset.Y.Floor();
                if ((uint)x >= 256 || (uint)y >= 224 || !sample.SequenceEqual(expected.AsSpan((y * 256 + x) * 3, 3)))
                    Assert.Fail($"{actor.GetType().Name} tick {tick} at {x},{y}, shake {offset}");
                changed++;
            }
            Assert.True(changed > 0, $"{actor.GetType().Name} at {tick} contributed no pixels at {actor.Origin}");
        }

        public void RenderEntrance(int tick, IncrementalHash? frames)
        {
            scene = Present();
            frames?.AppendData(scene);
            int lit = 0;
            for (int y = 36; y < 134; ++y)
            for (int x = 40; x < 136; ++x)
            {
                int i = (y * 256 + x) * 3;
                if ((scene[i] | scene[i + 1] | scene[i + 2]) != 0) lit++;
            }
            if (tick is >= 31 and <= 180) Assert.Equal(0, lit);
            if (tick is 2 or 211) Assert.True(lit > 500, $"Insufficient scenery at {tick}: {lit}");

            raster.StartActorPlane(unchecked((int)0xFF010101));
            game.Player.Render(null!);
            var player = raster.Scanout();
            int opaque = 0;
            for (int i = 0; i < player.Length; i += 3)
            {
                if (player[i] == 1) continue;
                opaque++;
                Assert.True(player.AsSpan(i, 3).SequenceEqual(scene.AsSpan(i, 3)),
                    $"Player at {i / 3 % 256},{i / 768}, tick {tick}");
            }
            Assert.True(opaque > 100, $"Player at {tick}: {opaque}");
        }

        public void Check(Sprite actor, int pose, bool visible, int dark = 0, float fade = 0, int gray = 0)
        {
            // A non-black matte distinguishes a black silhouette from a missing submission.
            raster.StartActorPlane(unchecked((int)0xFF010101));
            actor.Render(null!);
            Array.Fill(expected, (byte)1);
            byte Channel(int c) => (byte)(gray + System.Math.Round(System.Math.Max(0, c - 8 * dark) * (1 - fade)));
            if (visible)
            {
                var colors = actor is MandrillShot ? spark : body;
                var cut = MandrillArt.Frames[pose];
                var origin = game.WorldVectorToScreen(actor.PixelOrigin, false);
                bool right = actor.Direction == Direction.RIGHT;
                for (int y = 0; y < cut.Height; y++)
                for (int x = 0; x < cut.Width; x++)
                {
                    int sx = (int)origin.X + (right ? cut.HotspotX - 1 - x : x - cut.HotspotX);
                    int sy = (int)origin.Y + y - cut.HotspotY;
                    if ((uint)sx >= 256 || (uint)sy >= 224) continue;
                    int index = indices[(cut.Y + y) * stride + cut.X + x];
                    if (index == 0) continue;
                    var color = colors[index];
                    int dest = (sy * 256 + sx) * 3;
                    expected[dest] = Channel(color.R);
                    expected[dest + 1] = Channel(color.G);
                    expected[dest + 2] = Channel(color.B);
                }
            }
            Assert.True(raster.Scanout().AsSpan().SequenceEqual(expected),
                $"{actor.GetType().Name} pose {pose} gray {gray} fade {fade} dark {dark} at {actor.Origin} facing {actor.Direction}, visible {visible}");
            if (scene != null)
            {
                raster.StartActorPlane(unchecked((int)0xFF010101));
                game.World.RenderForeground(1);
                // The upper foreground covers the hands hanging from the ceiling.
                var foreground = raster.Scanout();
                int covered = 0;
                for (int i = 0; i < expected.Length; i += 3)
                {
                    if (expected[i] == 1) continue;
                    bool upper = foreground[i] != 1;
                    if (upper) covered++;
                    var sample = upper ? foreground : expected;
                    if (!sample.AsSpan(i, 3).SequenceEqual(scene.AsSpan(i, 3)))
                        Assert.Fail($"Mandrill pose {pose} at {i / 3 % 256},{i / 768}, dark {dark}, foreground {upper}");
                }
                if (pose == 13) Assert.InRange(covered, 1, 500);
                scene = null;
            }
        }

        public void Dispose() => pass.Dispose();
    }
}
