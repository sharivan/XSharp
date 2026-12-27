#nullable enable
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics.Snes;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class WaterCompositionTests
{
    private static readonly Pixel ActorColor = new(15, 190, 253);
    private static readonly Pixel HudColor = new(255, 255, 255);

    public sealed class CrossingActor : Sprite
    {
        protected override void OnSpawn()
        {
            base.OnSpawn();
            CheckCollisionWithWorld = CheckTouchingEntities = false;
            Static = true;
        }

        public override void Render(IRenderTarget target)
        {
            var engine = (BaseEngine)target;
            float x = (float)engine.StageSize.X / 2;
            engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(x - 8, 0, 16, (float)engine.StageSize.Y), ActorColor);
        }
    }

    public sealed class SubmergedHud : HUD
    {
        public override void Render(IRenderTarget target)
        {
            var engine = (BaseEngine)target;
            float x = (float)engine.StageSize.X / 2, y = 0.75f * (float)engine.StageSize.Y;
            engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(x - 4, y - 4, 8, 8), HudColor);
        }
    }

    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void LaunchOctopusOnlyChangesPixelsBelowTheTide(string driver)
        => CheckStage(driver, "X1", "01", PlayerProfile.X1Strict, (engine, probe) =>
        {
            engine.Camera.SetOrigin((256, 416), false);
            engine.Player.Origin = (256, 384);
            probe.IsolateWorld();
            long reads = (engine as SdlEngine)?.Device.RenderTargetReadbackCount ?? 0;
            BaseEngine.RunSingleFrame();
            if (engine is SdlEngine sdl) Assert.Equal(reads, sdl.Device.RenderTargetReadbackCount);
            int[] pixels = probe.ReadStage();
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            int Sample(int y) => pixels[y * width + width / 2];
            // The launch controller's Y=416 reference is between these probes.
            Assert.Equal(WorldColor.ToBgra(), Sample(height / 4));
            // Clearing the render target does not put a tile on the subscreen.
            Assert.Equal(new Pixel(41, 90, 173).ToBgra(), Sample(3 * height / 4)); // $5565

            engine.CallPrecacheAction<CrossingActor>();
            engine.CallPrecacheAction<SubmergedHud>();
            var actor = engine.Entities.Create<CrossingActor>(new { engine.Player.Origin, Layer = 1 }).Target;
            var hud = engine.Entities.Create<SubmergedHud>(new { engine.Player.Origin }).Target;
            actor.Spawn();
            hud.Spawn();
            probe.IsolateWorld(actors: true);
            BaseEngine.RunSingleFrame();
            BaseEngine.RunSingleFrame();
            pixels = probe.ReadStage();
            // The visible image starts on PPU line 1. The high-priority BG3
            // mask wins main even over a HUD object on the subscreen.
            int line = engine.CurrentWaterSurface!.Value - engine.WorldCameraLeftTop.Y.Floor() - 1;
            int edge = line * height / engine.Camera.Height.Floor();
            Assert.Equal(ActorColor.ToBgra(), Sample(edge - 1));
            Assert.Equal(new Pixel(24, 140, 214).ToBgra(), Sample(edge));
            Assert.Equal(new Pixel(148, 173, 214).ToBgra(), Sample(3 * height / 4)); // $7FFF -> $6AB2
        });

    public sealed class LaunchCoverage : HUD
    {
        public override void Render(IRenderTarget target)
        {
            var engine = (BaseEngine)target;
            float sx = (float)engine.StageSize.X / 256, sy = (float)engine.StageSize.Y / 224;
            void Draw(int x, int y, int width, int height, Pixel color) =>
                engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(x * sx, y * sy, width * sx, height * sy), color);

            // Controlled opaque operands, including one identical to the probe's clear color.
            Draw(120, 127, 1, 2, WorldColor);
            Draw(126, 127, 1, 2, new Pixel(0, 64, 240)); // $7900
            Draw(120, 153, 17, 1, HudColor);
        }
    }

    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void LaunchWaterDistinguishesBackdropFromCoveredDots(string driver)
        => CheckStage(driver, "X1", "01", PlayerProfile.X1Strict, (engine, probe) =>
        {
            // CP0. The Linux X1 layer controls recorded these operands on different
            // advances (1199 and 1209). This probe isolates them in a single draw.
            engine.Camera.SetOrigin((144, 415), false);
            engine.Player.Origin = (144, 415);
            probe.IsolateWorld();
            BaseEngine.RunSingleFrame();
            Assert.Equal(287, engine.WorldCameraLeftTop.Y.Floor());
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            int[] pixels = probe.ReadStage();
            int At(int x, int y) => pixels[((2 * y + 1) * height / 448) * width + (2 * x + 1) * width / 512];
            int water = new Pixel(41, 90, 173).ToBgra(); // $5565, expanded from five bits.
            int WaterDots()
            {
                int count = 0;
                for (int y = 152; y < 160; y++)
                for (int x = 0; x < 256; x++)
                    if (At(x, y) == water) count++;
                return count;
            }

            Assert.Equal(WorldColor.ToBgra(), At(126, 127));
            Assert.Equal(water, At(126, 128));
            Assert.Equal(2048, WaterDots());
            engine.CallPrecacheAction<LaunchCoverage>();
            var coverage = engine.Entities.Create<LaunchCoverage>(new { engine.Player.Origin }).Target;
            coverage.Spawn();
            BaseEngine.RunSingleFrame();
            BaseEngine.RunSingleFrame();
            pixels = probe.ReadStage();
            Assert.Equal(WorldColor.ToBgra(), At(120, 127));
            Assert.Equal(new Pixel(66, 148, 156).ToBgra(), At(120, 128));
            Assert.Equal(water, At(121, 128));
            Assert.Equal(new Pixel(0, 64, 240).ToBgra(), At(126, 127));
            Assert.Equal(new Pixel(16, 74, 206).ToBgra(), At(126, 128)); // $6522
            Assert.Equal(new Pixel(148, 173, 214).ToBgra(), At(128, 153)); // $6AB2
            Assert.Equal(2031, WaterDots());

            // Move the surface below the viewport. Neither wet pixels nor the
            // previous backdrop should leak into the newly dry image.
            engine.Camera.SetOrigin((144, 319), false);
            BaseEngine.RunSingleFrame();
            pixels = probe.ReadStage();
            Assert.Equal(WorldColor.ToBgra(), At(121, 223));
            Assert.Equal(HudColor.ToBgra(), At(128, 153));
        });

    [HostTheory]
    [InlineData("dx9", "X2")]
    [InlineData("direct3d11", "X2")]
    [InlineData("opengl", "X2")]
    [InlineData("dx9", "X3")]
    [InlineData("direct3d11", "X3")]
    [InlineData("opengl", "X3")]
    public void WaterUsesLivePaletteAndWindowBounds(string driver, string game)
    {
        bool x2 = game == "X2";
        CheckStage(driver, game, x2 ? "03" : "04", x2 ? PlayerProfile.X2 : PlayerProfile.X3, (engine, probe) =>
        {
            // X2 $02:E413 latches $0272 at X < $0180 while Y >= $0400.
            // X3 $06:DFF3 starts its first rectangle at X = $09C0.
            int left = x2 ? 256 : 2496, surface = x2 ? 626 : 960;
            probe.IsolateWorld();
            if (x2)
            {
                // The X2 latch needs a normal player update. Keep the player
                // on screen during it so the fall-below-camera rule stays out.
                engine.Camera.SetOrigin((left, 1088), false);
                engine.Player.NoClip = false;
                engine.Player.Origin = (left, 1088);
                BaseEngine.RunSingleFrame();
                engine.Player.NoClip = true;
            }
            else
            {
                // A direct warp shows no residual BG3. Visit type 2 $08
                // at (2688,640) before returning to the same view.
                engine.Player.Origin = (left, surface - 32);
                engine.Camera.SetOrigin((left, surface), false);
                BaseEngine.RunSingleFrame();
                Assert.Null(engine.CurrentWaterSurface);
                int w = (int)engine.StageSize.X, h = (int)engine.StageSize.Y;
                Assert.Equal(WorldColor.ToBgra(), probe.ReadStage()[3 * h / 4 * w + 3 * w / 4]);
                engine.Player.Origin = (2560, 640);
                engine.Camera.SetOrigin((2560, 640), false);
                BaseEngine.RunSingleFrame();
                Assert.Equal(surface, engine.CurrentX3WaterReference);
            }
            engine.Player.Origin = (left, surface - 32);
            engine.Camera.FocusOn = null!;
            engine.Camera.SetOrigin((left, surface), false);
            BaseEngine.RunSingleFrame();
            BaseEngine.RunSingleFrame(); // X2 and X3 present the previous scroll with the current palette.
            Assert.Equal(surface, engine.CurrentWaterSurface);

            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            int[] pixels = probe.ReadStage();
            int line = surface - engine.WorldCameraLeftTop.Y.Floor() - (x2 ? 1 : 0);
            int Sample(int x, int row)
            {
                int y = (2 * (line + row) + 1) * height / (2 * engine.Camera.Height.Floor());
                Assert.InRange(x, 0, width - 1);
                Assert.InRange(y, 0, height - 1);
                return pixels[y * width + x];
            }

            var palette = new Pixel[15];
            engine.ForegroundPalette.CopyColors(palette);
            int x = 3 * width / 4;
            Assert.Equal(WorldColor.ToBgra(), Sample(x, -1));

            // The four shared tiles are already present in the Press Disposer
            // strip. Sample the packed 2bpp planes independently of the engine.
            var package = Assembly.LoadFrom(Path.GetFullPath("XSharp.Assets.X3.dll"));
            using var stream = package.GetManifestResourceStream("Objects/X3/PressFlood.bin");
            Assert.NotNull(stream);
            byte[] strip = new byte[2176];
            stream.ReadExactly(strip);
            int patternLeft = engine.WorldCameraLeftTop.X.Floor();
            int SurfacePixel(int pixel, int row)
            {
                int worldX = patternLeft +
                    (2 * pixel + 1) * engine.Camera.Width.Floor() / (2 * width);
                if (!x2 && worldX < left) return WorldColor.ToBgra();
                // The X3 HDMA rectangle clips row zero. Its first enabled
                // line already samples texture row one, including at equality.
                if (!x2 && ++row == 8) return new SnesWaterColor(palette[14]).Apply(WorldColor).ToBgra();
                int offset = 64 + (worldX >> 3 & 3) * 16 + row * 2;
                int mask = 128 >> (worldX & 7);
                int slot = 8 + ((strip[offset] & mask) == 0 ? 0 : 1)
                    + ((strip[offset + 1] & mask) == 0 ? 0 : 2);
                return new SnesWaterColor(palette[slot]).Apply(WorldColor).ToBgra();
            }
            void CompareSurface(int? submergedColor = null)
            {
                int contrasting = 0;
                for (int row = 0; row < 8; row++)
                for (int pixel = 0; pixel < width; pixel++)
                {
                    int surfaceColor = SurfacePixel(pixel, row);
                    if (surfaceColor != WorldColor.ToBgra() && surfaceColor != submergedColor)
                        contrasting++;
                    int expected = x2 && submergedColor.HasValue ? submergedColor.Value : surfaceColor;
                    int actual = Sample(pixel, row);
                    if (actual != expected)
                        Assert.Fail($"{game} {driver} camera {engine.WorldCameraLeftTop}, " +
                            $"surface x={pixel} row={row}: expected {expected:X8}, got {actual:X8}.");
                }
                Assert.True(contrasting > 0, "No visible surface pixels distinguish the two water bands.");
            }
            CompareSurface();

            int wet = new SnesWaterColor(palette[x2 ? 13 : 14]).Apply(WorldColor).ToBgra();
            Assert.NotEqual(WorldColor.ToBgra(), wet);
            Assert.Equal(wet, Sample(x, 8));
            if (x2) Assert.Equal(wet, Sample(width / 4, 8));
            else
            {
                int boundary = (left - engine.WorldCameraLeftTop.X.Floor()) * width / engine.Camera.Width.Floor();
                Assert.Equal(WorldColor.ToBgra(), Sample(boundary - 1, 8));
                Assert.Equal(wet, Sample(boundary, 8));
            }

            // A sub-tile move must change the horizontal phase even when
            // the camera and the window boundary move by different amounts.
            int before = engine.WorldCameraLeftTop.X.Floor();
            engine.Camera.SetOrigin((left + 13, surface), false);
            long reads = (engine as SdlEngine)?.Device.RenderTargetReadbackCount ?? 0;
            BaseEngine.RunSingleFrame();
            if (engine is SdlEngine sdl) Assert.Equal(reads, sdl.Device.RenderTargetReadbackCount);
            Assert.Equal(before + 13, engine.WorldCameraLeftTop.X.Floor());
            pixels = probe.ReadStage();
            engine.ForegroundPalette.CopyColors(palette);
            // Both games still use the old HOFS for this image. X3 also
            // keeps the window boundary that was submitted with it.
            CompareSurface();
            BaseEngine.RunSingleFrame();
            pixels = probe.ReadStage();
            engine.ForegroundPalette.CopyColors(palette);
            patternLeft = before + 13;
            CompareSurface();

            // At equality X2 skips the entire edge. X3 shows rows 1..7.
            // The same geometric water reference stays in force.
            // Camera.Center is offset from Origin by (Width - Height)/2.
            engine.Camera.SetOrigin((left, surface + engine.Camera.Width.Floor() / 2), false);
            BaseEngine.RunSingleFrame();
            pixels = probe.ReadStage();
            engine.ForegroundPalette.CopyColors(palette);
            CompareSurface();
            BaseEngine.RunSingleFrame();
            patternLeft = engine.WorldCameraLeftTop.X.Floor();
            pixels = probe.ReadStage();
            Assert.Equal(surface, engine.CurrentWaterSurface);
            line = surface - engine.WorldCameraLeftTop.Y.Floor();
            Assert.Equal(0, line);
            engine.ForegroundPalette.CopyColors(palette);
            wet = new SnesWaterColor(palette[x2 ? 13 : 14]).Apply(WorldColor).ToBgra();
            CompareSurface(wet);

            if (x2)
            {
                // Sea Canthller 5967..5969. Reproduce the register deltas
                // against this stable waterline, independently of world Y.
                // The HP meter overlaps x=9 on these rows. Only this uniform
                // backdrop check hides it. X2WaterReferenceTests covers HUD.
                engine.HP.Visible = false;
                int center = engine.Camera.Width.Floor() / 2;
                engine.Camera.SetOrigin((left, surface - 87 + center), false);
                BaseEngine.RunSingleFrame();
                foreach (var (delta, firstWet) in new[] { (92, 86), (96, 91), (100, 95) })
                {
                    engine.Camera.SetOrigin((left, surface - delta + center), false);
                    BaseEngine.RunSingleFrame();
                    Assert.Equal(surface - delta, engine.WorldCameraLeftTop.Y.Floor());
                    Assert.Equal(surface, engine.CurrentWaterSurface);
                    pixels = probe.ReadStage();
                    engine.ForegroundPalette.CopyColors(palette);
                    line = firstWet;
                    Assert.Equal(WorldColor.ToBgra(), Sample(x, -1));
                    CompareSurface();

                    if (delta == 92)
                    {
                        // The displayed pair still selects 86 while the pending
                        // pair selects 91. Save, consume it and restore. Drawing
                        // the restored image twice must leave both pairs intact.
                        long frame = engine.FrameCounter;
                        using var state = new MemoryStream();
                        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
                            engine.Serialize(writer);
                        BaseEngine.RunSingleFrame();
                        state.Position = 0;
                        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
                            engine.Deserialize(reader);
                        engine.Stage.Gameplay!.UpdatesEnabled = false;
                        for (int draw = 0; draw < 2; draw++)
                        {
                            BaseEngine.RunSingleFrame();
                            Assert.Equal(frame, engine.FrameCounter);
                            pixels = probe.ReadStage();
                            engine.ForegroundPalette.CopyColors(palette);
                            CompareSurface();
                        }
                        engine.Stage.Gameplay.UpdatesEnabled = true;
                    }
                }
            }
        });
    }
}
