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

public sealed class X3WaterReferenceTests
{
    // 21134b24, docs/parity/cloud-reviews/linux-x3-water.json, X3 USA,
    // BSNESv115+. Use the measured lower colors independently of the
    // animations and of the stage assets rendered behind them.
    private static Pixel Rgb(int word) => new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3);

    private static void Square(IRenderTarget target, int x, int y, int width, int height, int word)
    {
        var engine = (BaseEngine)target;
        float sx = (float)engine.StageSize.X / 256, sy = (float)engine.StageSize.Y / 224;
        engine.FillRectangle(new XSharp.Math.Geometry.RectangleF(x * sx, y * sy, width * sx, height * sy), Rgb(word));
    }

    public sealed class WorldControl : Sprite
    {
        protected override void OnSpawn()
        {
            base.OnSpawn();
            CheckCollisionWithWorld = CheckTouchingEntities = false;
            Static = true;
        }

        public override void Render(IRenderTarget target)
        {
            Square(target, 112, 124, 16, 16, 0x0C63);
            Square(target, 128, 124, 8, 16, 0x5963);
        }
    }

    public sealed class MeterControl : HUD
    {
        public override void Render(IRenderTarget target) => Square(target, 8, 88, 8, 8, 0x0C63);
    }

    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void ToxicSeahorseWaterComposesThePreviousScrollWithThePresentedPalette(string driver)
        => CheckStage(driver, "X3", "04", PlayerProfile.X3, (engine, probe) =>
        {
            probe.IsolateWorld(actors: true);
            engine.Player.Origin = (2560, 640);
            engine.Camera.SetOrigin((2560, 640), false);
            BaseEngine.RunSingleFrame();
            Assert.Equal(960, engine.CurrentX3WaterReference);
            engine.Camera.FocusOn = null!;
            engine.Player.Origin = (2752, 942);
            engine.CallPrecacheAction<WorldControl>();
            engine.CallPrecacheAction<MeterControl>();
            engine.Entities.Create<WorldControl>(new { engine.Player.Origin, Layer = 1 }).Target.Spawn();
            engine.Entities.Create<MeterControl>(new { engine.Player.Origin, Layer = 1, Priority = 0 }).Target.Spawn();

            int[] pixels = [];
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            int Sample(int x, int y)
            {
                int c = pixels[((2 * y + 1) * height / 448) * width + (2 * x + 1) * width / 512];
                return (c >> 19 & 31) | (c >> 11 & 31) << 5 | (c >> 3 & 31) << 10;
            }

            void Step(int top)
            {
                engine.Camera.SetOrigin((2560 + 128, top + 128), false);
                BaseEngine.RunSingleFrame();
                Assert.Equal(2560, engine.WorldCameraLeftTop.X.Floor());
                Assert.Equal(top, engine.WorldCameraLeftTop.Y.Floor());
            }

            void Present(int y, int slot9, int slot11)
            {
                Step(y);
                var game = engine.Stage.Gameplay!;
                game.UpdatesEnabled = false;
                long tick = engine.FrameCounter;
                try
                {
                    engine.ForegroundPalette.SetColors(9, [Rgb(slot9), Rgb(0x1840), Rgb(slot11)]);
                    engine.ForegroundPalette.SetColors(14, [Rgb(0x1840)]);
                    BaseEngine.RunSingleFrame();
                    pixels = probe.ReadStage();
                    Assert.Equal(tick, engine.FrameCounter);
                }
                finally { game.UpdatesEnabled = true; }
            }

            // Frame 1424. Row 132 is outside the mask, row 134 selects slot 9.
            Step(827);
            Present(828, 0x2882, 0x3482);
            Assert.Equal(0x5963, Sample(128, 132));
            Assert.Equal(0x1862, Sample(119, 134));

            // Frame 1428. The stage uses entry 14 for the body and 10 here.
            Step(831);
            Present(832, 0x28C2, 0x1840);
            Assert.Equal(0x0C63, Sample(115, 127));
            Assert.Equal(0x1041, Sample(122, 130));

            // Frames 1466 and 1467. The same HUD pixel crosses the edge
            // exactly one update later even with repeated presentations.
            Step(869);
            Present(870, 0x1840, 0x28C2);
            Assert.Equal(0x0C63, Sample(9, 90));
            Assert.Equal(0x1041, Sample(9, 91));
            Present(871, 0x1840, 0x28C2);
            Assert.Equal(0x1041, Sample(9, 90));
        });
}
