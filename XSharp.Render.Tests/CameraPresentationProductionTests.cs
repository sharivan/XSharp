#nullable enable
using System.Dynamic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine.Parity;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using Pixel = XSharp.Graphics.Color;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using GameKeys = XSharp.Engine.Keys;

namespace XSharp.Render.Tests;

public sealed class CameraPresentationProductionTests
{
    private class HostTheoryAttribute : TheoryAttribute
    {
        public HostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")))
                Skip = "Provide the complete host; the regression runner discovers local assets.";
        }
    }
    private sealed class OpeningTheoryAttribute : HostTheoryAttribute
    {
        public OpeningTheoryAttribute()
        {
            if (!File.Exists(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_CAPTURES") ?? "",
                    "0", "source.bk2")))
                Skip = "Requires the Intro opening movie.";
        }
    }

    [OpeningTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroMovieImportsBeforeReadyAndPresentsTheBannerOnTheFollowingUpdate(string driver)
    {
        string source = Path.GetFullPath(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_CAPTURES")!,
            "0", "source.bk2"));
        RunHost(driver, "00", engine =>
        {
            var movie = XSharp.Engine.Demos.Bk2MovieFile.Read(source);
            engine.Demo.StartPartialPlayback(movie);
            Assert.False(engine.Demo.PlayerDispatched);
            Assert.Equal(233, engine.Demo.Opening?.Remaining);
            var draws = engine.SpriteDraws = [];
            var ready = engine.GetSpriteSheetByName("Ready").GetFrameSequence("X1");
            var textures = Enumerable.Range(0, ready.Count).Select(i => ready[i].Texture).ToArray();
            Assert.Equal(12, textures.Length);
            var seen = new HashSet<int>();
            var ramp = engine.GetPaletteByName("Ready.X1");
            Assert.Equal(new Pixel(82, 165, 247), ramp.GetColor(3));
            var pixels = new List<byte>();
            int[]? empty = null;
            bool indexed = false;
            engine.InspectColors = (_, palette) => indexed |= ReferenceEquals(ramp, palette);
            for (int i = 1; i <= 234; ++i)
            {
                draws.Clear();
                indexed = false;
                BaseEngine.RunSingleFrame();
                Assert.Equal(i, engine.Demo.Position);
                Assert.Equal(i == 234, engine.Demo.PlayerDispatched);
                if (i == 103)
                    empty = engine.BannerPixels();
                if (i >= 104)
                {
                    int[] current = engine.BannerPixels();
                    for (int k = 0; k < current.Length; k++)
                    {
                        int rgb = current[k] == empty![k] ? 0 : current[k];
                        pixels.Add((byte)((rgb >> 19) & 31));
                        pixels.Add((byte)((rgb >> 11) & 31));
                        pixels.Add((byte)((rgb >> 3) & 31));
                    }
                }
                int expected = i switch
                {
                    >= 105 and < 127 => (i - 105) / 2,
                    >= 127 and < 137 => 11,
                    >= 137 and < 233 when (i - 137) % 16 >= 8 => 11,
                    233 => 11,
                    _ => -1
                };
                var submitted = draws.Where(d => textures.Contains(d.Texture)).ToArray();
                Assert.Equal(expected >= 0, indexed);
                if (expected < 0)
                {
                    Assert.Empty(submitted);
                    continue;
                }
                var draw = Assert.Single(submitted);
                Assert.Same(textures[expected], draw.Texture);
                Assert.Equal(engine.Camera.LeftTop + (108, 107), draw.Position);
                seen.Add(expected);
            }
            Assert.Equal(12, seen.Count);
            // The independent normal-speed capture is checked in test_x1_intro_opening_pixels.py.
            Assert.Equal("02E81C394F5AE1A1463155B48330DC20F76AD387F531E38C265796BBE8615164",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels.ToArray())));
            Assert.Equal(PlayerState.SPAWN, engine.Player.State);
            engine.Demo.StopPlayback();
        });
    }

    [OpeningTheory]
    [InlineData("direct3d11")]
    public void StoppingDuringTheMapFillRestoresTheSpawnCameraAndClearsForcedBlank(string driver)
    {
        string source = Path.GetFullPath(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_CAPTURES")!,
            "0", "source.bk2"));
        RunHost(driver, "00", engine =>
        {
            engine.Demo.StartPartialPlayback(XSharp.Engine.Demos.Bk2MovieFile.Read(source));
            var view = engine.Camera.LeftTop;
            for (int i = 0; i < 43; ++i)
                BaseEngine.RunSingleFrame();
            Assert.Equal(view - (0, 192), engine.Camera.LeftTop);
            Assert.Equal(0, engine.GameplayBrightness);
            engine.Demo.StopPlayback();
            Assert.Null(engine.Demo.Opening);
            Assert.Equal(view, engine.Camera.LeftTop);
            Assert.Equal(15, engine.GameplayBrightness);
            Assert.Equal(PlayerState.SPAWN, engine.Player.State);
        });
    }

    private sealed class RotorTheoryAttribute : HostTheoryAttribute
    {
        public RotorTheoryAttribute()
        {
            if (typeof(BeeBlader).Assembly.GetManifestResourceInfo("XSharp.Bosses.X1.Assets.Enemies.BeeBladerRotor.json") == null)
                Skip = "The local Bee Blader rotor atlas is not embedded in this build.";
        }
    }
    private sealed class CameraProbeEngine : SdlEngine
    {
        private string driver = "direct3d11";
        protected override string RendererDriver => driver;
        protected override void Initialize(dynamic initializers)
        {
            driver = initializers.rendererDriver;
            base.Initialize((object)initializers);
        }
        public GameKeys Input { get; set; }
        public bool Observe { get; set; }
        public List<XSharp.Math.Geometry.RectangleF>? Panels { get; set; }
        public override void FillRectangle(XSharp.Math.Geometry.RectangleF rect, Pixel color, FadingControl? fading = null)
        {
            if (color == Pixel.Black)
                Panels?.Add(rect);
            base.FillRectangle(rect, color, fading);
        }
        private int[]? readback;
        // Read the actual back-end draw, isolated from the scrolling stage.
        public byte[] GripPixels(RoadAttackerPassenger armor, IntroStunShot shot, int cell,
            IntroRescueShot? blast = null, X1SmallExplosionEffect? burst = null)
            => ReadActorPixels(() =>
            {
                foreach (var sprite in GetSprites(Player.Layer))
                {
                    if (sprite == Player)
                        Player.CurrentAnimation.Render(this, GetSpriteSheetByName(IntroPortraitArt.PlayerSheet).GetFrame(cell));
                    else if (sprite == armor || sprite == shot || sprite == blast)
                        sprite.Render(this);
                }
                burst?.Render(this);
            });

        public byte[] ReadActorPixels(Action draw)
        {
            var previous = GetRenderTarget(0);
            try
            {
                SetRenderTarget(0, stageTexture.RenderTarget);
                Clear(new Pixel(255, 0, 255));
                draw();
                readback ??= new int[stageTexture.Width * stageTexture.Height];
                ReadSnesColorPixels(stageTexture, readback);
            }
            finally { SetRenderTarget(0, previous); }
            int scale = stageTexture.Width / 256;
            var bytes = new List<byte>();
            for (int y = 0; y < 224; ++y)
            for (int x = 0; x < 256; ++x)
            {
                int pixel = readback[(y * scale + scale / 2) * stageTexture.Width + x * scale + scale / 2];
                if ((pixel & 0xFFFFFF) == 0xFF00FF) continue;
                bytes.Add((byte)x);
                bytes.Add((byte)y);
                bytes.Add((byte)(pixel >> 19 & 31));
                bytes.Add((byte)(pixel >> 11 & 31));
                bytes.Add((byte)(pixel >> 3 & 31));
            }
            return bytes.ToArray();
        }

        public int[] BannerPixels()
        {
            readback ??= new int[stageTexture.Width * stageTexture.Height];
            ReadSnesColorPixels(stageTexture, readback);
            int scale = stageTexture.Width / 256;
            var banner = new int[39 * 13];
            for (int row = 0; row < 13; row++)
                for (int col = 0; col < 39; col++)
                    banner[row * 39 + col] = readback[((107 + row) * scale + scale / 2) * stageTexture.Width
                        + (108 + col) * scale + scale / 2] & 0xFFFFFF;
            return banner;
        }

        public Action<FadingControl, Palette>? InspectColors { get; set; }
        private bool letterbox;
        private int[]? letterboxedWindow;

        public (int[] Stage, int[] Window) ReadLetterboxedFrame()
        {
            // Simulate stale swap-chain contents even on drivers that discard them.
            Device.Clear(new Pixel(253, 1, 251));
            letterboxedWindow = null;
            letterbox = true;
            try { BaseEngine.RunSingleFrame(); }
            finally { letterbox = false; }
            Assert.NotNull(letterboxedWindow);
            var stage = new int[stageTexture.Width * stageTexture.Height];
            ReadSnesColorPixels(stageTexture, stage);
            return (stage, letterboxedWindow);
        }

        public override void DrawTexture(Box box, XSharp.Graphics.ITexture texture, Palette? palette = null, bool linear = false)
        {
            if (!letterbox || texture != stageTexture)
            {
                base.DrawTexture(box, texture, palette, linear);
                return;
            }
            // Leave a strip above and below the stage. Read before Present, while
            // the back buffer is still defined and contains no host overlays.
            base.DrawTexture((0, StageSize.Y / 4, StageSize.X, StageSize.Y / 2), texture, palette, linear);
            letterboxedWindow = Device.ReadPixels(Control.ClientSize.Width, Control.ClientSize.Height);
        }

        public Vector PresentedPlayer { get; private set; }
        public Vector PresentedCamera { get; private set; }
        protected override GameKeys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        public List<(Vector Position, int Size)> RoadCells { get; } = [];
        public List<(XSharp.Graphics.ITexture Texture, FadingControl Owner, Vector Position)>? SpriteDraws { get; set; }
        public override void RenderSprite(XSharp.Graphics.ITexture texture, XSharp.Engine.Graphics.Palette palette,
            FadingControl fading, Box box, XSharp.Math.Geometry.Matrix transform, int repeatX = 1, int repeatY = 1)
        {
            base.RenderSprite(texture, palette, fading, box, transform, repeatX, repeatY);
            SpriteDraws?.Add((texture, fading, box.LeftTop));
            InspectColors?.Invoke(fading, palette);
        }
        public override bool TryRenderRegion(XSharp.Graphics.ITexture texture, XSharp.Engine.Graphics.Palette palette,
            FadingControl fading, Box source, Vector position, XSharp.Math.Geometry.Matrix transform)
        {
            bool drawn = base.TryRenderRegion(texture, palette, fading, source, position, transform);
            if (Observe && drawn && texture == ForegroundTilemap)
                RoadCells.Add((position, source.Width.Floor()));
            return drawn;
        }
        protected override void PrepareRender()
        {
            base.PrepareRender();
            if (!Observe) return;
            PresentedPlayer = Player.Origin; PresentedCamera = Camera.LeftTop;
        }
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void StormEagleBackdropClearsExposedStageAndWindowPixelsOnEveryFrame(string driver)
    {
        RunHost(driver, "05", engine =>
        {
            engine.Player.GodMode = engine.Player.NoClip = true;
            engine.Camera.FocusOn = null!;
            engine.NoCameraConstraints = true;
            // The first checkpoint follows the airport floor at Y=1536. At
            // the top of the level that background is outside the viewport.
            engine.Camera.SetOrigin((128, 128), false);
            engine.Player.Origin = (128, 128);
            engine.BeginPillarImpactShake();
            bool sawShake = false;
            for (int i = 0; i < 4; ++i)
            {
                if (i == 2) engine.World.BackgroundLayout.Visible = false;
                if (i == 3) engine.FadingControl.Start(Pixel.White, 2, FadingFlags.COLORS);
                engine.Player.Origin += (8, 0);
                if (i > 0) engine.BackgroundColor = i % 2 == 0 ? Pixel.Black : new Pixel(17, 45, 91);
                var (stage, window) = engine.ReadLetterboxedFrame();
                sawShake |= engine.WorldCameraLeftTop != engine.Camera.LeftTop;
                // $85:DC40 holds CGRAM[0] = $7ECB. The window bars use the
                // host color, independent of the sky in the airport itself.
                var backdropColor = i == 0 ? new Pixel(88, 176, 248) : engine.BackgroundColor;
                int expected = backdropColor.ToBgra();
                int rgb = engine.BackgroundColor.ToBgra() & 0xFFFFFF;
                int edge = window.Length / 4;
                int backdrop = stage.Count(pixel => pixel == expected);
                int outside = window.Take(edge).Concat(window.TakeLast(edge)).Count(pixel => (pixel & 0xFFFFFF) != rgb);
                int presented = FadingControl.Apply(backdropColor, engine.FadingControl).ToBgra() & 0xFFFFFF;
                int inside = window.Skip(edge).Take(2 * edge).Count(pixel => (pixel & 0xFFFFFF) == presented);
                Assert.True(backdrop > stage.Length / 2 && outside == 0 && inside > edge,
                    $"{driver} frame {i}, expected {expected:X8}. Stage backdrop pixels {backdrop}/{stage.Length}, " +
                    $"unused strip mismatches {outside}, presented backdrop pixels {inside}/{edge * 2}.");
                Assert.True(inside < 2 * edge, "The player and HUD should remain visible.");
                Assert.DoesNotContain(window, pixel => (pixel & 0xFFFFFF) == 0xFD01FB);
            }
            Assert.True(sawShake);
        });
    }

    [HostTheory]
    [InlineData("direct3d11", "walk")]
    [InlineData("direct3d11", "dash")]
    [InlineData("direct3d11", "jump")]
    [InlineData("opengl", "walk")]
    [InlineData("opengl", "dash")]
    [InlineData("opengl", "jump")]
    public void StrictPenguinPresentsThePlayerAndCameraFromTheSameCompletedUpdate(string driver, string motion)
    {
        RunHost(driver, "08", engine => CheckPlayerCamera(engine, driver, motion));
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void CollapsingRoadDrawsMovingSlabAndChipsFromTheForeground(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            engine.Player.GodMode = true;
            engine.NoCameraConstraints = true;
            engine.Player.Origin = (3984, 320);
            engine.Camera.SetOrigin((3984, 384), false);
            engine.Camera.FocusOn = engine.Player;
            engine.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
            engine.Observe = true;
            var positions = new HashSet<Vector>();
            var layout = engine.World.ForegroundLayout;
            var support = new Vector(3984, 386);
            Assert.Equal(0x3B, (int)layout.GetMapFrom(support).CollisionData);
            bool sawChips = false;
            for (int i = 0; i < 78; i++)
            {
                engine.RoadCells.Clear();
                BaseEngine.RunSingleFrame();
                sawChips |= engine.RoadCells.Any(cell => cell.Size == 8);
                var slab = engine.RoadCells.Where(cell => cell.Size == 16).ToArray();
                if (slab.Length == 0)
                    continue;
                Assert.Equal(8, slab.Length);
                Assert.Equal(8, slab.Distinct().Count());
                Assert.Equal(slab[0].Position + (16, 48), slab[^1].Position);
                positions.Add(slab[0].Position);
            }
            Assert.Equal(0, (int)layout.GetMapFrom(support).CollisionData);
            Assert.Equal(0x3B, (int)layout.GetMapFrom(support - (32, 0)).CollisionData);
            Assert.True(sawChips, $"No debris drawn using {driver}, player at {engine.Player.Origin}");
            Assert.True(positions.Count > 8, $"No falling slab drawn using {driver}, player at {engine.Player.Origin}");
        });
    }

    private static void CheckSubtraction(Palette source, Palette displayed, int level)
    {
        if (level == 0)
        {
            Assert.Same(source, displayed);
            return;
        }
        Assert.NotSame(source, displayed);
        var original = new Pixel[source.Capacity];
        var actual = new Pixel[source.Capacity];
        source.CopyColors(original);
        displayed.CopyColors(actual);
        Assert.Contains(original, pixel => pixel.A != 0);
        for (int i = 0; i < original.Length; i++)
        {
            var pixel = original[i];
            if (pixel.A == 0)
                Assert.Equal(0, actual[i].A);
            else
            {
                uint rgb = XSharp.Graphics.Snes.SnesTileRenderer.SubtractFixedColor((uint)pixel.ToBgra(),
                    level, level, level >> 1);
                Assert.Equal((rgb & 0xFFFFFF) | ((uint)pixel.A << 24), (uint)actual[i].ToBgra());
            }
        }
    }

    [HostTheory]
    [InlineData("direct3d11")]
    public void X1HighwayLightRestoreRebindsThePendingMarkerAndRenderedPalette(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var host = (IDemoStateHost)engine;
            var original = engine.Entities.OfType<HighwayLight>().Single();
            original.RestoreIntro(new byte[8192], new X1StageOpening(164));
            int marker = original.CameraEventSlotAddress;
            Assert.InRange(marker, 0x1928, 0x1D07);
            var snapshot = host.CaptureDemoState();
            engine.EndHighwayOpening();
            Assert.InRange((int)original.CameraEventSlotAddress, 0x1D08, 0x1E07);

            host.RestoreDemoState(snapshot);
            var restored = engine.Entities.OfType<HighwayLight>().Single();
            Assert.NotSame(original, restored);
            Assert.Equal(marker, (int)restored.CameraEventSlotAddress);
            engine.EndHighwayOpening();
            Assert.InRange((int)restored.CameraEventSlotAddress, 0x1D08, 0x1E07);

            // Leave the old controller unlit and walk into the first shaded area.
            engine.Player.GodMode = true;
            engine.Input = GameKeys.RIGHT;
            bool sawShade = false;
            engine.InspectColors = (owner, _) =>
            {
                if (owner != engine.Player.FadingControl || restored.Control.Level == 0 || sawShade)
                    return;
                CheckSubtraction(engine.ForegroundPalette, engine.World.ForegroundLayout.Palette, restored.Control.Level);
                sawShade = true;
            };
            for (int i = 0; i < 280 && !sawShade; i++)
                BaseEngine.RunSingleFrame();
            Assert.True(sawShade);
        }, useOriginalObjectSlots: true);
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void HighwayLightAffectsOnlyForegroundAndHighObjectBanks(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var light = engine.Entities.OfType<HighwayLight>().Single();
            var seen = new HashSet<int>();
            engine.Player.GodMode = true;
            engine.Input = GameKeys.RIGHT;
            engine.InspectColors = (owner, palette) =>
            {
                if (owner != engine.Player.FadingControl)
                    return;
                int level = light.Control.Level;
                if (!seen.Add(level))
                    return;
                Assert.Same(engine.Player.Palette, palette);
                Assert.Same(engine.BackgroundPalette, engine.World.BackgroundLayout.Palette);
                CheckSubtraction(engine.ForegroundPalette, engine.World.ForegroundLayout.Palette, level);
            };
            for (int i = 0; i < 280 && seen.Count < 8; i++)
                BaseEngine.RunSingleFrame();
            Assert.Equal(Enumerable.Range(0, 8), seen.Order());
            Assert.Same(engine.ForegroundPalette, engine.World.ForegroundLayout.Palette);
        });
    }

    [RotorTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroDrawsAllFourRotorImagesAboveBeeBladerAtTheirNativePivots(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            engine.Player.GodMode = true;
            engine.Player.Origin = (2528, 351);
            engine.Player.Velocity = Vector.NULL_VECTOR;
            engine.Camera.SetOrigin(engine.Player.Origin);
            engine.Camera.FocusOn = engine.Player;
            engine.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
            engine.Input = GameKeys.RIGHT;
            bool checkedLighting = false;
            engine.InspectColors = (owner, palette) =>
            {
                if (checkedLighting)
                    return;
                var body = engine.Entities.OfType<BeeBlader>().FirstOrDefault(s => s.FadingControl == owner);
                if (body == null)
                    return;
                var light = engine.Entities.OfType<HighwayLight>().Single();
                Assert.Equal(7, light.Control.Level);
                CheckSubtraction(body.Palette.UnshadedSource!, palette, 7);
                checkedLighting = true;
            };
            bool heardRotor = false;
            engine.NativeSoundRequested += request =>
                heardRotor |= request is { Game: OriginalGame.X1, Command: 0x1C, Source: "BeeBladerRotor" };
            Vector[] pivots = [(74, 52), (52, 51), (20, 49), (36, 51)];
            var images = new HashSet<int>();
            var draws = engine.SpriteDraws = [];
            bool checkedEdge = false;
            for (int i = 0; i < 300 && (images.Count < 4 || !heardRotor || !checkedEdge); i++)
            {
                draws.Clear();
                BaseEngine.RunSingleFrame();
                var ship = engine.Entities.OfType<BeeBlader>().SingleOrDefault(s => s.Alive && s.Visible);
                if (ship == null)
                    continue;
                var rotor = engine.Entities.OfType<Sprite>().SingleOrDefault(s => s.Alive && s.Visible &&
                    s.GetType().FullName == "XSharp.Bosses.X1.BeeBladerRotor");
                if (rotor == null)
                    continue;
                int bodyDraw = draws.FindIndex(d => d.Owner == ship.FadingControl);
                int rotorDraw = draws.FindIndex(d => d.Owner == rotor.FadingControl);
                Assert.True(bodyDraw >= 0 && rotorDraw > bodyDraw, $"{driver}/{i}: body {bodyDraw}, rotor {rotorDraw}");
                int image = rotor.CurrentAnimation.CurrentFrame;
                Assert.InRange(image, 0, 3);
                Assert.Same(rotor.SpriteSheet.GetFrameSequence("Original")[image].Texture, draws[rotorDraw].Texture);
                Assert.Equal(ship.PixelOrigin - pivots[image], draws[rotorDraw].Position);
                images.Add(image);
                if (!checkedEdge && ship.CurrentAnimation.CurrentFrame == 0)
                {
                    CheckBeeBladerRightEdge(engine, ship);
                    checkedEdge = true;
                }
            }
            Assert.Equal(4, images.Count);
            Assert.True(checkedLighting);
            Assert.True(heardRotor, $"{driver}: missing Bee Blader rotor sound request.");
            Assert.True(checkedEdge, $"{driver}: never observed Bee Blader body image zero.");
        });
    }

    [RotorTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void HighwayDebrisDrawsTheDeckAndWreckPosesWhenInView(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            engine.Player.GodMode = true;
            var center = engine.WorldCameraLeftTop.RoundToFloor() + (128, 112);
            var draws = engine.SpriteDraws = [];
            Assert.True(engine.EmitX1SmallEffect(0x24, center, 5, 0x2C));
            Assert.True(engine.EmitX1SmallEffect(0x25, center, 1, 0x28));
            var seen = new HashSet<int>();
            for (int i = 0; i < 4; ++i)
            {
                draws.Clear();
                BaseEngine.RunSingleFrame();
                foreach (var part in engine.Entities.OfType<Sprite>().Where(e =>
                             e.Alive && e.Visible && e.GetType().Name == "HighwayImpactDebris"))
                {
                    Assert.NotNull(part.CurrentAnimation);
                    var image = part.CurrentAnimation.CurrentFrame;
                    Assert.Contains(image, new[] { 1, 5 });
                    Assert.EndsWith(image == 1 ? ".BeeBladerDeck" : ".BeeBladerRotor", part.SpriteSheetName);
                    var submission = Assert.Single(draws, d => d.Owner == part.FadingControl);
                    Assert.Same(part.SpriteSheet.GetFrameSequence("Original")[image].Texture, submission.Texture);
                    seen.Add(image);
                }
            }
            Assert.Equal(2, seen.Count);
        });
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroPortraitsUseCameraCoordinatesAndSubmitTheSelectedTexture(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var draws = engine.SpriteDraws = [];
            var seen = new HashSet<int>();
            foreach (var (speaker, cue, left, top) in new[]
            {
                (IntroSpeaker.Captor, (byte)1, 176, 72),
                (IntroSpeaker.Player, (byte)1, 48, 88),
                (IntroSpeaker.Ally, (byte)4, 176, 88)
            })
            {
                var portrait = engine.Entities.Create<IntroDialoguePortrait>().Target;
                portrait.Begin(speaker, new SnesObjectSlot(0, 0x40, 0xF0));
                draws.Clear();
                BaseEngine.RunSingleFrame();
                Assert.DoesNotContain(draws, d => d.Owner == portrait.FadingControl);
                for (int i = 0; i < 80; ++i)
                {
                    portrait.Advance(cue, false, true);
                    draws.Clear();
                    BaseEngine.RunSingleFrame();
                    int image = portrait.Control.Image;
                    var draw = Assert.Single(draws, d => d.Owner == portrait.FadingControl);
                    Assert.Same(portrait.SpriteSheet.GetFrameSequence("Original")[image].Texture, draw.Texture);
                    Assert.Equal(IntroPortraitArt.PaletteFor(image), portrait.PaletteName);
                    Assert.Equal(engine.Camera.LeftTop.RoundToFloor() + (left, top), draw.Position);
                    seen.Add(image);
                }
                portrait.Kill();
                BaseEngine.RunSingleFrame();
            }
            Assert.Equal(Enumerable.Range(0, 9), seen.Order());

            // The window is a primitive, while portraits are HUD sprites.
            // Both use the same uniform scale even in a wider camera.
            engine.Camera.Size = (320, 240);
            var panel = engine.Entities.Create<XSharp.Engine.Entities.HUD.Dialogue>().Target;
            panel.Text = RoadAttackerCarrier.Warning;
            panel.StartSilent = false;
            panel.UseCameraCoordinates = panel.Borderless = true;
            panel.PanelBounds = new Box(72, 40, 176, 80);
            panel.Spawn();
            var actor = engine.Entities.Create<IntroDialoguePortrait>().Target;
            actor.Begin(IntroSpeaker.Captor, default);
            BaseEngine.RunSingleFrame();
            actor.Advance(1, false, true);
            draws.Clear();
            var panels = engine.Panels = [];
            BaseEngine.RunSingleFrame();
            float scale = (float)engine.DrawScale;
            Assert.Contains(new XSharp.Math.Geometry.RectangleF(72 * scale, 40 * scale, 176 * scale, 80 * scale), panels);
            var right = Assert.Single(draws, d => d.Owner == actor.FadingControl);
            Assert.Equal(engine.Camera.LeftTop.RoundToFloor() + (208, 80), right.Position);
        });
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroGripComposesPlayerArmorAndShockInSlotOrder(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var player = engine.Player;
            var (armor, shot) = AttachShock(engine);
            player.Direction = Direction.RIGHT;
            player.PaletteName = IntroPortraitArt.PlayerSheet;
            var camera = engine.Camera.LeftTop.RoundToFloor();
            var variants = new Dictionary<(int Pose, int Cell, int Shock, int X, int Y), byte[]>();
            // First latched display for each distinct combination in clip 6.
            // The shock samples the player before the new grip position.
            void Check(int pose, int cell, int shock, int sx, int sy, int count, string digest)
            {
                armor.Sync(new RoadAttackerArrival(camera + (168, 158)) { Image = pose, ImageTime = 2 });
                player.Origin = camera + (pose == 33 ? (123, 167) : (127, 161));
                shot.Origin = camera + (sx, sy);
                shot.CurrentAnimation.CurrentFrame = shock - 55;
                var actual = engine.GripPixels(armor, shot, cell);
                Assert.Equal(count * 5, actual.Length);
                Assert.Equal(digest, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(actual)));
                variants.Add((pose, cell, shock, sx, sy), actual);
            }
            Check(33, 0, 57, 128, 175, 2979, "81CDD62F696E94D4055564987F259962E08000BB42437832981CDECA561CD54D");
            Check(33, 4, 57, 123, 167, 3076, "507B846BE386A5A47965AB29E56920AA1A82987CEC97A0CA5856A176EE1B7D08");
            Check(33, 4, 55, 123, 167, 3090, "32E0EFB68C4F94D44C30EA8DCECC5D70D18F74100433258585879C3590E67B3D");
            Check(33, 4, 56, 123, 167, 3088, "B37335EFAEEDA15C0B4B4DF42D939A414F137F690B7DBB99E98161385B1D34CB");
            Check(32, 4, 57, 123, 167, 3198, "6553054EACAE122FEC9F111CAA46440EAFC00C72D646803F151D53093B9A04F3");
            Check(32, 4, 57, 127, 161, 3177, "8B0092E2570B4953AC67CE235E621C74212C1DC83F77B9D747D38B94F5E263F2");
            Check(32, 4, 55, 127, 161, 3191, "58054E431EB03B6A5962BA669907FD9D292F24C93FCF1B7CFA8368799419206C");
            Check(32, 4, 56, 127, 161, 3189, "42FA868EFE3B059D7ADDBF55B7D2A1D3FD26277DD2C9498587F488DDBB073D9C");
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } root)
                CompareGripDisplays(Path.Combine(root, "6", "normal"), variants);
        });
    }

    private static (RoadAttackerPassenger, IntroStunShot) AttachShock(CameraProbeEngine engine)
    {
        var player = engine.Player;
        var armor = engine.Entities.Create<RoadAttackerPassenger>().Target;
        armor.Origin = player.Origin + (64, 0);
        armor.Spawn();
        BaseEngine.RunSingleFrame();
        armor.BeginCombat(new RoadAttackerArrival(armor.Origin));
        var shot = engine.Entities.Create<IntroStunShot>().Target;
        shot.Owner = engine.Entities.GetReferenceTo(armor);
        shot.Origin = player.Origin;
        shot.Spawn();
        for (int i = 0; i < 4 && !shot.Attached; ++i)
            BaseEngine.RunSingleFrame();
        Assert.True(shot.Attached);
        return (armor, shot);
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroReleaseRendersAllThreeRecoilPosesAndRestoresTheKneelingPalette(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
            carrier.Spawn();
            var (armor, shock) = AttachShock(engine);
            var player = engine.Player;
            player.Direction = Direction.RIGHT;
            carrier.BeginRescue(armor);
            var control = Assert.IsType<IntroPlayerControl>(carrier.GetRescueControl(player));
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } video)
                CompareStunDisplays(engine, control, shock, Path.Combine(video, "6", "normal"));
            else
                control.AdvanceCapture(false);
            control.AdvanceCapture(true);
            control.Request(IntroPlayerControl.Phase.Grip);
            control.AdvanceCapture(true);
            control.Request(IntroPlayerControl.Phase.Stun);
            Assert.Equal(IntroPortraitArt.PlayerSheet, engine.GetPlayerPaletteEffect(player));

            var camera = engine.Camera.LeftTop.RoundToFloor();
            void Check(int display, int x, int y, string digest)
            {
                player.Origin = camera + (x, y);
                var pixels = engine.ReadActorPixels(() =>
                    Assert.True(engine.RenderPlayerPoseEffect(player, player.CurrentAnimation, engine)));
                if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } root)
                    CompareActorPixels(Path.Combine(root, "6", "normal"), display, pixels);
                Assert.Equal(digest, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels)));
            }

            for (int tick = 0; tick < 30; tick++)
            {
                control.AdvanceCapture(false);
                bool flash = tick is 6 or 7 or 10 or 11 or 14 or 15;
                Assert.Equal(flash ? 53 : tick is < 4 or 29 ? 51 : 52, control.Image);
                Assert.Equal(flash ? "flashingPalette" : IntroPortraitArt.PlayerSheet, engine.GetPlayerPaletteEffect(player));
                if (tick == 15) Check(1580, 119, 161, "63B0AD559446371BB0B39CF69691354FE54CC002E59358D91C52449564E53BDC");
                if (tick == 21) Check(1586, 116, 175, "1506B68514D869B6136F5F8AB309882B5D22BA29FA121B444CA6B07E68912D3D");
                if (tick == 29) Check(1594, 111, 175, "0E2B4392A6DE2D530D559AC76042D275596808A10D5695EF269BDEBDBDE9E176");
            }
            control.AdvanceCapture(true);
            Assert.Equal((0x66, 0), (control.Assembly, control.Image));
            Assert.Equal(IntroPortraitArt.PlayerSheet, engine.GetPlayerPaletteEffect(player));

            // Sandbox equipment must still resolve the layered gameplay frames.
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
            control.Request(IntroPlayerControl.Phase.Stun);
            for (int tick = 0; tick <= 6; tick++)
            {
                control.AdvanceCapture(false);
                var pose = carrier.GetPlayerPose(player)!.Value;
                var frame = player.SpriteSheet.GetFrameSequence("TakingDamage")[tick < 4 ? 0 : tick < 6 ? 4 : 6];
                Assert.True(pose.UseEquipment);
                Assert.Equal(frame.Index, pose.Base);
                Assert.True(engine.TryGetPlayerArmorLayers(frame, engine.PlayerArmorEquipment, out var layers));
                Assert.NotNull(layers.Legs);
            }
        });
    }

    private static void CompareStunDisplays(CameraProbeEngine engine, IntroPlayerControl control,
        IntroStunShot shock, string folder)
    {
        // Supply only positions and electricity cells. The controller chooses
        // the player's pose and palette on each of the 30 capture updates.
        var scene = File.ReadAllBytes(Path.Combine(folder, "scene.bin"));
        var camera = engine.Camera.LeftTop.RoundToFloor();
        var player = engine.Player;
        using var frames = new MemoryStream();
        for (int display = 783; display <= 812; ++display)
        {
            int start = (display - 1) * 8192;
            int Word(int address) => BitConverter.ToUInt16(scene, start + address);
            Vector Position(int slot) => camera + (Word(slot + 5) - Word(0x1E4D), Word(slot + 8) - Word(0x1E50));
            control.AdvanceCapture(false);
            Assert.Equal(scene[start + 0xBBF] & 127, control.Image);
            player.Origin = Position(0xBA8);
            shock.Origin = Position(0x1428);
            shock.CurrentAnimation.CurrentFrame = (scene[start + 0x143F] & 127) - 55;
            var pixels = engine.ReadActorPixels(() =>
            {
                foreach (var actor in engine.GetSprites(player.Layer))
                {
                    if (actor == player)
                        Assert.True(engine.RenderPlayerPoseEffect(player, player.CurrentAnimation, engine));
                    else if (actor == shock)
                        shock.Render(engine);
                }
            });
            CompareActorPixels(folder, display, pixels);
            frames.Write(pixels);
        }
        Assert.Equal("41A95172E63232301DEE22560D239551F221022F2A806728CCD50066A1EFEC61",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(frames.ToArray())));
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroRescueBlastCrossesTheShockAndFlashesTheArmor(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var player = engine.Player;
            var (armor, shock) = AttachShock(engine);
            var blast = engine.Entities.Create<IntroRescueShot>().Target;
            blast.Spawn();
            BaseEngine.RunSingleFrame();

            // Rebase the recorded encounter on the test camera. Only the
            // blast and hit use the rescue clock. Hold X and the grip pose.
            player.Direction = Direction.RIGHT;
            player.PaletteName = IntroPortraitArt.PlayerSheet;
            var camera = engine.Camera.LeftTop.RoundToFloor();
            armor.BeginCombat(new RoadAttackerArrival((7371, 414)) { Image = 32, ImageTime = 6 });
            var combat = armor.Combat;
            combat.Phase = 26;
            combat.Image = 32;
            var rescue = new IntroRescueMotion(combat, (7330, 417), 7203, Vector.NULL_VECTOR);
            player.Origin = shock.Origin = camera + (127, 161);
            engine.SpawnX1ImpactExplosion(camera + (149, 146));
            var burst = Assert.Single(engine.Entities.OfType<X1SmallExplosionEffect>().Where(b => b.Spawning));
            engine.AdvanceAfterCameraControllers(false);
            engine.CompleteEntityPostThink(burst);
            using var result = new MemoryStream();
            for (int tick = 1; tick <= 244; tick++)
            {
                rescue.Advance(combat, _ => 0);
                if (tick < 233) continue;
                armor.SyncEscape(rescue);
                armor.Origin -= new Vector(7203, 256) - camera;
                blast.Sync(rescue);
                blast.Origin -= new Vector(7203, 256) - camera;
                shock.CurrentAnimation.CurrentFrame = (tick - 233) / 2 % 3;
                Assert.Equal(tick == 244, rescue.HitThisUpdate);
                var pixels = engine.GripPixels(armor, shock, 4, blast, rescue.HitThisUpdate ? burst : null);
                result.Write(pixels);
                if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } video)
                    CompareActorPixels(Path.Combine(video, "6", "normal"), tick + 1304, pixels);
                if (tick == 243)
                    Assert.Equal("2F8442D9AF8D82D6B58CFE351D7440ED251105BA0914DB7A8C245589D11B0644",
                        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(result.ToArray())));
            }
            // Clip 6, normal-speed displays 1537..1548 in RGB555.
            Assert.Equal(200010, result.Length);
            Assert.Equal("FB68A15664DAF9780EC71AFBA718B7317AB65632F60816B797B6636620C1B446",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(result.ToArray())));
        }, useOriginalObjectSlots: true);
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroArmorFlashUsesThePassengerColorsThroughTheRightEdge(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var (armor, _) = AttachShock(engine);
            var camera = engine.Camera.LeftTop.RoundToFloor();
            RoadAttackerCarrier.EmitArmorFlash(armor);
            var flash = Assert.Single(engine.Entities.OfType<IntroArmorFlash>());
            engine.AdvanceAfterCameraControllers(false);
            engine.CompleteEntityPostThink(flash);
            Assert.False(flash.Visible);
            // Clip 6, displays 1549 and 1566..1584. The intervening
            // music upload holds the preceding submitted frame.
            // Each probe projects the supplied pose at the recorded position.
            // The normal-speed movie has a clear background on display 1571.
            // Comparing the whole column also catches missing pixels.
            using var edge = new MemoryStream();
            string? videoRoot = Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO");
            string? folder = string.IsNullOrEmpty(videoRoot) ? null : Path.Combine(videoRoot, "6", "normal");
            using var backdrop = folder == null ? null : new System.Drawing.Bitmap(Path.Combine(folder, "native-1571.png"));
            void CheckEdge(int display, bool includeFlash, int repeats = 1)
            {
                var pixels = engine.ReadActorPixels(() =>
                {
                    armor.Render(engine);
                    if (includeFlash)
                        flash.Render(engine);
                });
                var column = new List<byte>();
                for (int j = 0; j < pixels.Length; j += 5)
                    if (pixels[j] == 255 && pixels[j + 1] is >= 118 and <= 190)
                        column.AddRange(pixels.AsSpan(j, 5));
                for (int hold = 0; hold < repeats; ++hold)
                {
                    edge.Write(column.ToArray());
                    if (folder == null) continue;
                    using var frame = new System.Drawing.Bitmap(Path.Combine(folder, $"native-{display + hold}.png"));
                    var expected = new List<byte>();
                    for (int y = 118; y <= 190; ++y)
                    {
                        var c = frame.GetPixel(255, y);
                        if (c == backdrop!.GetPixel(255, y)) continue;
                        expected.AddRange([255, (byte)y, (byte)(c.R >> 3), (byte)(c.G >> 3), (byte)(c.B >> 3)]);
                    }
                    Assert.True(expected.SequenceEqual(column), $"Disarmed armor at the right edge on display {display + hold}.");
                }
            }
            int[] offsets = [174, 181, 187, 193, 199, 204, 210, 215, 219, 224,
                228, 232, 236, 239, 243, 246, 248, 251, 253, 255];
            using var composed = new MemoryStream();
            using var frames = new MemoryStream();
            for (int i = 0; i < offsets.Length; ++i)
            {
                // $83:D80D samples the old armor position. Supply the two
                // drift decisions and retained subpixels from slots $1988/$19C8.
                foreach (var puff in engine.Entities.OfType<X1ExpandingSmoke>())
                    puff.PreThink();
                if (i is 1 or 9)
                {
                    var smoke = engine.Entities.Create<X1BossSmoke>().Target;
                    smoke.DriftRight = i == 9;
                    smoke.Origin = armor.Origin + (17, -11) + (i == 1
                        ? new Vector(0.6875, 0.54296875) : new Vector(0.625, 0.26171875));
                    smoke.Spawn();
                }
                if (i is 1 or 5 or 9 or 13)
                {
                    var dust = engine.Entities.Create<XSharp.Objects.X1.RideArmorDust>().Target;
                    dust.Origin = armor.Origin + (0, 32);
                    dust.Spawn();
                }
                engine.AdvanceEntityControllers(false);
                foreach (var puff in engine.Entities.OfType<X1ExpandingSmoke>())
                    engine.CompleteEntityPostThink(puff);
                armor.Sync(new RoadAttackerArrival(camera + (offsets[i], 158))
                    { Image = i < 6 ? 40 : i < 13 ? 34 : 27, ImageTime = 1 });
                flash.PreThink();
                engine.AdvanceAfterCameraControllers(false);
                engine.CompleteEntityPostThink(flash);
                Assert.True(flash.Visible);
                Assert.Equal(armor.Origin, flash.Origin.RoundToFloor());
                int display = i == 0 ? 1549 : 1565 + i;
                if (display >= 1579)
                    CheckEdge(display, true);
                if (display is >= 1569 and <= 1578)
                {
                    var actor = engine.ReadActorPixels(() =>
                    {
                        for (int layer = 0; layer <= 1; layer++)
                            foreach (var sprite in engine.GetSprites(layer))
                                if (sprite == armor || sprite == flash || sprite is X1ExpandingSmoke)
                                    sprite.Render(engine);
                    });
                    if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } video)
                        CompareActorPixels(Path.Combine(video, "6", "normal"), display, actor);
                    composed.Write(actor);
                }
                // Use one unobscured sample of the initial cell and
                // the complete second pass (including the terminal hold).
                if (display is > 1549 and < 1574)
                    continue;
                var pixels = engine.ReadActorPixels(() => flash.Render(engine));
                if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } root)
                    CompareActorPixels(Path.Combine(root, "6", "normal"), display, pixels);
                frames.Write(pixels);
            }
            // The camera holds the same pose at x=262 on displays 1590..1675.
            // Compare each display in that hold and every distinct pan position.
            int[] pan = [257, 258, 260, 261, 261, 262, 260, 258, 256, 254, 252, 250, 248, 246];
            for (int i = 0; i < pan.Length; i++)
            {
                armor.Sync(new RoadAttackerArrival(camera + (pan[i], 158)) { Image = 27, ImageTime = 1 });
                CheckEdge(i < 6 ? 1585 + i : 1676 + i - 6, false, i == 5 ? 86 : 1);
            }
            Assert.Equal("0951E27E07A0AE46A9F68C5FA9E848187519424C4AFA8A68DB685699EDE6BBD4",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(edge.ToArray())));
            Assert.Equal(121010, composed.Length);
            Assert.Equal("FB2EE577599C6C66AD81763B68CDD25FCE5E5C061E6765F55348379E58133AEE",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(composed.ToArray())));
            Assert.Equal(3780, frames.Length);
            Assert.Equal("B12BD50C012B44C2940C2AEFDE5BD8397F49C87EC559636EAE55CD7CA06DF208",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(frames.ToArray())));
        });
    }

    [HostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IntroRescueBurstDisplaysEveryImageFromItsFirstLateUpdate(string driver)
    {
        RunHost(driver, "00", engine =>
        {
            var camera = engine.Camera.LeftTop.RoundToFloor();
            engine.Camera.SetOrigin(engine.Camera.Origin + (0, 256 - camera.Y), false);
            camera = engine.Camera.LeftTop.RoundToFloor();
            var origin = camera + (149, 146);
            var arm = engine.Entities.Create<IntroArmorFragment>().Target;
            arm.NativeSlot = 0;
            arm.Origin = camera + new Vector(168.5, 158.34375);
            engine.RetainX1SmallEffectPosition(arm, 0);
            arm.Spawn();
            engine.SpawnX1ImpactExplosion(origin);
            var burst = Assert.Single(engine.Entities.OfType<X1SmallExplosionEffect>().Where(b => b.Spawning));
            Assert.True(burst.InitializeInCurrentUpdate && burst.UpdateAfterCamera);
            using var pixels = new MemoryStream();
            for (int age = 0; age < 22; age++)
            {
                if (age > 0)
                {
                    arm.PreThink();
                    burst.PreThink();
                }
                engine.AdvanceAfterCameraControllers(false);
                engine.CompleteEntityPostThink(burst);
                engine.CompleteEntityPostThink(arm);
                Assert.Equal(age % 2 == 1, arm.Visible);
                if (age == 1)
                {
                    Assert.Equal(camera + (167, 155), arm.Origin.RoundToFloor());
                    var combined = engine.ReadActorPixels(() =>
                    {
                        for (int layer = 0; layer <= 1; layer++)
                            foreach (var sprite in engine.GetSprites(layer))
                                if (sprite == arm || sprite == burst)
                                    sprite.Render(engine);
                    });
                    if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } root)
                        CompareActorPixels(Path.Combine(root, "6", "normal"), 1549, combined);
                    Assert.Equal("82118BE69E80813A8FCCFC3837526786A183F15DEB3EE331730919F86DE9AC26",
                        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(combined)));
                }
                Assert.Equal(age, burst.FrameCounter);
                Assert.Equal(origin.RoundToFloor(), burst.Origin.RoundToFloor());
                var image = engine.ReadActorPixels(() => burst.Render(engine));
                pixels.Write(image);
                if (Environment.GetEnvironmentVariable("XSHARP_TEST_X1_INTRO_VIDEO") is { Length: > 0 } video)
                    CompareBurstDisplay(video, age, image);
            }
            // Unoccluded sheet pixels at the $08 assembly anchors, $AF:A85D durations.
            Assert.Equal(48200, pixels.Length);
            Assert.Equal("027BCCCC8E59D612D875FDDF6779769F2F69ABA79A54F507EA775EBF54645687",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels.ToArray())));
        }, useOriginalObjectSlots: true);
    }

    // Each display latches the previous update. Stop just before the rescue
    // shot enters the silhouette. This checks composition, not input playback.
    private static void CompareGripDisplays(string folder, Dictionary<(int, int, int, int, int), byte[]> variants)
    {
        var scene = File.ReadAllBytes(Path.Combine(folder, "scene.bin"));
        Assert.Equal("7C79004BA3A4BF712CAA5E0E7AA2AFF28DA40F618EACAE27368AA1E003D4DE7F",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(scene)));
        for (int display = 977; display <= 1536; display++)
        {
            int start = (display - 1) * 8192;
            int Image(int slot) => scene[start + slot + 23] & 127;
            int Word(int address) => BitConverter.ToUInt16(scene, start + address);
            (int, int) Position(int slot) => (Word(slot + 5) - Word(0x1E4D), Word(slot + 8) - Word(0x1E50));
            int pose = Image(0xEA8);
            Assert.Equal((168, 158), Position(0xEA8));
            Assert.Equal(pose == 33 ? (123, 167) : (127, 161), Position(0xBA8));
            var (x, y) = Position(0x1428);
            var pixels = variants[(pose, Image(0xBA8), Image(0x1428), x, y)];
            CompareActorPixels(folder, display, pixels);
        }
    }

    private static void CompareBurstDisplay(string root, int age, byte[] pixels)
    {
        // One unobstructed display per distinct cell in the two Bee Blader clips.
        (int clip, int display, int slot, int cell) = age switch
        {
            0 => (0, 634, 0x1968, 5),
            1 => (0, 635, 0x1968, 6),
            6 => (0, 640, 0x1968, 7),
            9 => (1, 602, 0x1948, 8),
            12 => (0, 646, 0x1968, 9),
            15 => (1, 614, 0x19A8, 10),
            18 => (0, 652, 0x1968, 11),
            20 => (0, 654, 0x1968, 13),
            _ => default
        };
        if (display == 0) return;
        string folder = Path.Combine(root, clip.ToString(), "normal");
        using var file = File.OpenRead(Path.Combine(folder, "scene.bin"));
        file.Position = (display - 1) * 8192;
        var state = new byte[8192];
        file.ReadExactly(state);
        Assert.Equal(8, state[slot + 22]);
        Assert.Equal(cell, state[slot + 23] & 127);
        int Word(int address) => BitConverter.ToUInt16(state, address);
        CompareActorPixels(folder, display, pixels, Word(slot + 5) - Word(0x1E4D) - 149,
            Word(slot + 8) - Word(0x1E50) - 146);
    }

    private static void CompareActorPixels(string folder, int display, byte[] pixels, int dx = 0, int dy = 0)
    {
        using var bitmap = new System.Drawing.Bitmap(Path.Combine(folder, $"native-{display}.png"));
        for (int i = 0; i < pixels.Length; i += 5)
        {
            int x = pixels[i] + dx, y = pixels[i + 1] + dy;
            var color = bitmap.GetPixel(x, y);
            if (color.R >> 3 != pixels[i + 2] || color.G >> 3 != pixels[i + 3] || color.B >> 3 != pixels[i + 4])
                Assert.Fail($"Display {display} in {folder} differs at ({x}, {y}).");
        }
    }

    private static void CheckBeeBladerRightEdge(CameraProbeEngine engine, BeeBlader ship)
    {
        var pose = ship.CurrentAnimation;
        var offset = pose.Offset;
        var draws = engine.SpriteDraws!;
        var camera = engine.Camera.LeftTop.RoundToFloor();
        try
        {
            // Second encounter, update 344. $80:D76A rejects the two 16x16
            // pieces at X=255, while the piece at (254,27) remains submitted.
            draws.Clear();
            pose.Offset = camera + (243, -5) - ship.PixelOrigin;
            pose.Render(engine);
            Assert.Equal(13, draws.Count);
            Assert.All(draws, draw => Assert.True(draw.Position.X - camera.X < 255));
            Assert.Contains(draws, draw => draw.Position == camera + (254, 27) && draw.Texture.Width == 16);
            Assert.Contains(draws, draw => draw.Position == camera + (239, -5));
            Assert.Contains(draws, draw => draw.Position == camera + (239, 11));

            // One pixel further inside, the same pose uses the single atlas frame.
            draws.Clear();
            pose.Offset = camera + (242, -5) - ship.PixelOrigin;
            pose.Render(engine);
            Assert.Same(ship.SpriteSheet.GetFrameSequence("Original")[0].Texture, Assert.Single(draws).Texture);
        }
        finally
        {
            pose.Offset = offset;
            draws.Clear();
        }
    }

    private static void RunHost(string driver, string stage, Action<CameraProbeEngine> check, bool useOriginalObjectSlots = false)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            string previousDirectory = Environment.CurrentDirectory;
            try
            {
                string root = Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
                Environment.CurrentDirectory = root;
                using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
                dynamic init = new ExpandoObject(); init.control = form; init.rendererDriver = driver;
                var level = LevelDefinition.FromFile(Path.Combine(root, $"Assets/Levels/X1/{stage}.xlevel"));
                BaseEngine.Initialize(typeof(CameraProbeEngine), (object)init,
                    new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule() },
                    new LevelTestGameManager(level), engine =>
                    {
                        engine.ConsoleAutoConfig = false;
                        engine.UseOriginalObjectSlots = useOriginalObjectSlots;
                        engine.RegisterAssetAssembly(Assembly.LoadFrom(Path.Combine(root, "XSharp.Assets.X1.dll")));
                        engine.PlayerProfile = PlayerProfile.X1Strict;
                        if (stage == "08")
                            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
                    });
                var engine = (CameraProbeEngine)BaseEngine.Engine;
                try
                {
                    for (int i = 0; i < 420; i++) BaseEngine.RunSingleFrame();
                    check(engine);
                }
                finally { BaseEngine.DisposeEngine(); }
            }
            catch (Exception error) { failure = error; }
            finally { Environment.CurrentDirectory = previousDirectory; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(120)), "Camera presentation host timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static void CheckPlayerCamera(CameraProbeEngine engine, string driver, string motion)
    {
        engine.Player.GodMode = true; engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin(engine.Player.Origin, false); engine.Camera.FocusOn = engine.Player;
        engine.Observe = true;
        for (int i = 0; i < 80; i++)
        {
            engine.Input = GameKeys.RIGHT | (motion == "dash" ? GameKeys.DASH :
                motion == "jump" && i >= 12 && i < 36 ? GameKeys.JUMP : GameKeys.NONE);
            BaseEngine.RunSingleFrame();
            Assert.Equal(engine.Player.Origin, engine.PresentedPlayer);
            Assert.True(engine.Camera.LeftTop == engine.PresentedCamera,
                $"{driver}/{motion}/{i}: drawn camera {engine.PresentedCamera}, completed camera {engine.Camera.LeftTop}, player {engine.Player.Origin}.");
            Assert.Equal(128, engine.PresentedPlayer.X.Floor() - engine.PresentedCamera.X.Floor());
        }
    }

    [Fact]
    public void RetainedNativePenguinWindowKeepsTheHorizontalPlayerAnchorAt128()
    {
        var source = new DirectoryInfo(AppContext.BaseDirectory);
        while (source != null && !File.Exists(Path.Combine(source.FullName, "AGENTS.md"))) source = source.Parent;
        Assert.NotNull(source);
        var rows = File.ReadLines(Path.Combine(source!.FullName, "docs/parity/x1-camera-presentation/camera-presentation.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => int.Parse(row[1]) is >= 40 and <= 68).ToArray();
        Assert.Equal(87, rows.Length);
        Assert.Equal(new[] { "dash", "jump", "walk" }, rows.Select(row => row[0]).Distinct().Order());
        foreach (var row in rows) Assert.Equal(128, int.Parse(row[4]) / 256 - int.Parse(row[10]));
    }
}
