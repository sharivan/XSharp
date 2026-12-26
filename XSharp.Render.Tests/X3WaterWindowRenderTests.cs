#nullable enable
using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class X3WaterWindowRenderTests
{
    private static int Word(Pixel c) => (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10;

    // Half-add independently in each native five-bit channel.
    private static int Wet(int word)
    {
        int dry = Word(WorldColor);
        int Half(int shift) => (((dry >> shift & 31) + (word >> shift & 31)) >> 1) << shift;
        return Half(0) | Half(5) | Half(10);
    }

    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void DopplerIIAdmitsBothWaterWindowsAcrossTheDryRoom(string driver)
        => CheckStage(driver, "X3", "11", PlayerProfile.X3, (engine, probe) =>
        {
            Assert.Equal(11, (int)engine.CurrentStage);
            probe.IsolateWorld();
            engine.HP.Visible = false;
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            int dry = Word(WorldColor);
            int[] pixels = [];
            long tick = engine.FrameCounter;

            void Check(int x, int y, int expected)
            {
                int c = pixels[((2 * y + 1) * height / 448) * width + (2 * x + 1) * width / 512];
                int actual = (c >> 19 & 31) | (c >> 11 & 31) << 5 | (c >> 3 & 31) << 10;
                Assert.True(expected == actual, $"{driver} camera {engine.WorldCameraLeftTop}, " +
                    $"pixel ({x},{y}) expected {expected:X4}, got {actual:X4}.");
            }

            void Present()
            {
                BaseEngine.RunSingleFrame();
                Assert.Equal(tick, engine.FrameCounter);
                pixels = probe.ReadStage();
            }

            // Exercise the package event stream with controlled camera visits.
            // The host presents a frozen scene, without simulating a route through the rooms.
            void Visit(int left, int top, int? playerX = null)
            {
                engine.LatchWaterDisplay();
                engine.Camera.SetOrigin((left + 128, top + 128), false);
                engine.Player.Origin = (playerX ?? left + 128, top + 128);
                engine.AdvanceX3WaterGate();
                engine.SubmitWaterScroll();
                Present();
                Assert.Equal(left, engine.WorldCameraLeftTop.X.Floor());
                Assert.Equal(top, engine.WorldCameraLeftTop.Y.Floor());
            }

            void Palette(int first, int rest, int body)
            {
                var palette = new Pixel[15];
                engine.ForegroundPalette.CopyColors(palette);
                Assert.Equal(first, Word(palette[9]));
                Assert.Equal(rest, Word(palette[10]));
                Assert.Equal(rest, Word(palette[11]));
                Assert.Equal(body, Word(palette[14]));
            }

            void Dry()
            {
                Assert.Equal(0, engine.Player.X3WaterMarker);
                Assert.Null(engine.CurrentWaterSurface);
                Check(0, 32, dry);
                Check(127, 160, dry);
                Check(128, 160, dry);
            }

            void Window(int left, int surface, int right, int bottom, int body)
            {
                Assert.Equal(surface, engine.CurrentWaterSurface);
                Assert.Equal(bottom, engine.CurrentWaterBottom);
                int wet = Wet(body);
                int x = left - 128, y = surface - 128;
                Visit(x, y);
                // Previous offscreen table held WH0/WH1 = (0,0).
                Check(0, 160, wet);
                Check(1, 160, dry);
                Check(128, 160, dry);
                Visit(x, y);
                Check(0, 32, wet);
                Check(1, 32, dry);
                Check(0, 160, dry);
                Check(127, 160, dry);
                Check(128, 160, wet);
                Check(128, 127, dry);
                // $3E:FD80 row 1 has slots 10 and 9 at phases 8 and 21.
                Check(136, 128, Wet(0x2840));
                Check(149, 128, Wet(0x38C2));

                Visit(x + 13, y + 8);
                Present(); // A second draw cannot advance WH or BG3 scroll.
                Check(115, 160, dry);
                Check(136, 120, dry);
                Check(149, 128, Wet(0x38C2));
                Visit(x + 13, y + 8);
                Check(114, 160, dry);
                Check(115, 160, wet);
                Check(136, 119, dry);
                Check(136, 120, Wet(0x38C2));

                Visit(right - 128, bottom - 224, right - 2);
                Visit(right - 128, bottom - 224, right - 2);
                Check(127, 222, wet);
                Check(128, 222, dry);
                Check(127, 223, dry);
                Check(0, 223, wet);
            }

            var game = engine.Stage.Gameplay!;
            game.UpdatesEnabled = false;
            try
            {
                // events/native.json, type 2 $08/1 at (1664,1920).
                Visit(1407, 1792);
                Dry();
                Palette(0x28C2, 0x1840, 0x1840);
                Visit(1408, 1792);
                Assert.Equal(1, engine.Player.X3WaterMarker);
                Palette(0x38C2, 0x2840, 0x2840);
                Check(0, 32, dry); // No previous table on admission.
                Window(1536, 2096, 2560, 2560, 0x2840);

                // Tag slot 14 on the current image. Releasing the gate must
                // keep the green marker until the second setup turns it into $23E0.
                engine.ForegroundPalette.SetColors(14, [new Pixel(0, 248, 0)]);
                Present();
                Check(127, 222, Wet(0x03E0));
                Check(128, 222, dry);
                Visit(2432, 2336, 2559);
                Dry();
                Visit(3072, 1792);
                Dry();
                Palette(0x38C2, 0x2840, 0x03E0);

                // Type 2 $08/2 at (4256,384). The physical comparison
                // switches at camera X=$1000, independently of the window.
                Visit(3999, 256);
                Dry();
                Visit(4000, 256);
                Assert.Equal(2, engine.Player.X3WaterMarker);
                Assert.Equal(512, engine.CurrentWaterSurface);
                Assert.Equal(2096, engine.CurrentX3WaterReference);
                Palette(0x38C2, 0x2840, 0x23E0);
                Check(0, 32, dry);
                Visit(4095, 256);
                Assert.Equal(2096, engine.CurrentX3WaterReference);
                Visit(4096, 256);
                Assert.Equal(512, engine.CurrentX3WaterReference);
                Window(4352, 512, 4864, 768, 0x23E0);
                Visit(4736, 544, 4863);
                Dry();
            }
            finally { game.UpdatesEnabled = true; }
        });
}
