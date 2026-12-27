#nullable enable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class X2WaterReferenceTests
{
    // Supply the two measured lower operands without depending on actor or HUD art.
    private static Pixel Expand(int word) => new((word & 31) * 8, (word >> 5 & 31) * 8, (word >> 10 & 31) * 8);

    private static void DrawControl(IRenderTarget target, int x, int width, int word)
    {
        var engine = (BaseEngine)target;
        float sx = (float)engine.StageSize.X / 256, sy = (float)engine.StageSize.Y / 224;
        engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(x * sx, 80 * sy, width * sx, 24 * sy), Expand(word));
    }

    public sealed class WorldControl : Sprite
    {
        protected override void OnSpawn()
        {
            base.OnSpawn();
            CheckCollisionWithWorld = CheckTouchingEntities = false;
            Static = true;
        }

        public override void Render(IRenderTarget target) => DrawControl(target, 96, 32, 0x7E00);
    }

    public sealed class HudControl : HUD
    {
        public override void Render(IRenderTarget target) => DrawControl(target, 8, 8, 0x7FFF);
    }

    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SeaCanthllerWaterUsesTheDisplayedRowAndTheCurrentRgb5Palette(string driver)
        => CheckStage(driver, "X2", "03", PlayerProfile.X2, (engine, probe) =>
        {
            // Latch the first water band, then hold the displayed offsets from
            // docs/parity/cloud-reviews/linux-x2-water.json, sample 5968.
            probe.IsolateWorld(actors: true);
            engine.Camera.SetOrigin((256, 1088), false);
            engine.Player.Origin = (256, 1088);
            engine.Player.NoClip = false;
            BaseEngine.RunSingleFrame();
            engine.Player.NoClip = true;
            engine.Camera.FocusOn = null!;
            engine.Camera.SetOrigin((256, 534 + 128), false);
            engine.Player.Origin = (304, 594);
            engine.CallPrecacheAction<WorldControl>();
            engine.CallPrecacheAction<HudControl>();
            engine.Entities.Create<WorldControl>(new { engine.Player.Origin, Layer = 1 }).Target.Spawn();
            engine.Entities.Create<HudControl>(new { engine.Player.Origin, Layer = 1, Priority = 0 }).Target.Spawn();
            BaseEngine.RunSingleFrame();
            BaseEngine.RunSingleFrame();
            Assert.Equal(626, engine.CurrentWaterSurface);
            Assert.Equal(0, engine.WorldCameraLeftTop.X.Floor() & 31);
            Assert.Equal(-92, engine.WorldCameraLeftTop.Y.Floor() - 626);

            // Keep the camera and the palette controller stationary. The next
            // presentation must still read the updated CGRAM equivalents.
            engine.Stage.Gameplay!.UpdatesEnabled = false;
            long tick = engine.FrameCounter;
            engine.ForegroundPalette.SetColors(9, [Expand(0x3482), Expand(0x1840), Expand(0x2882)]);
            engine.ForegroundPalette.SetColors(13, [Expand(0x1840)]);
            BaseEngine.RunSingleFrame();
            int[] pixels = probe.ReadStage();
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            int Sample(int x, int y)
            {
                int px = (2 * x + 1) * width / 512, py = (2 * y + 1) * height / 448;
                int bgra = pixels[py * width + px];
                return (bgra >> 19 & 31) | (bgra >> 11 & 31) << 5 | (bgra >> 3 & 31) << 10;
            }

            Assert.Equal(0x7E00, Sample(105, 90));
            Assert.Equal(0x4920, Sample(105, 91));
            Assert.Equal(0x7FFF, Sample(10, 87));
            // At 5967 the white HUD pixel is one row inside the surface.
            // The same texel is at y=92 here because the camera stays fixed.
            Assert.Equal(0x4A0F, Sample(10, 92));

            // One full 32x8 period under a constant OBJ color. These RGB5
            // results come from half-addition of $7E00 with slots 9, 10, 11.
            int[] edge = Enumerable.Range(91, 8)
                .SelectMany(y => Enumerable.Range(96, 32).Select(x => Sample(x, y))).ToArray();
            Assert.Equal(38, edge.Count(c => c == 0x5941));
            Assert.Equal(187, edge.Count(c => c == 0x4920));
            Assert.Equal(31, edge.Count(c => c == 0x5141));

            // Synthetic control. Equal edge colors may collapse to one band
            // but the next row still uses the separate slot 13.
            Pixel flat = Expand(0x3482);
            engine.ForegroundPalette.SetColors(9, [flat, flat, flat]);
            BaseEngine.RunSingleFrame();
            pixels = probe.ReadStage();
            Assert.Equal(tick, engine.FrameCounter);
            for (int x = 96; x < 128; x++)
            {
                Assert.Equal(0x7E00, Sample(x, 90));
                for (int y = 91; y < 99; y++)
                    Assert.Equal(0x5941, Sample(x, y));
                Assert.Equal(0x4920, Sample(x, 99));
            }
        });
}
