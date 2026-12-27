using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class Dx9StageBackdropTests
{
    [HostTheory]
    [InlineData("dx9")]
    public void StormEagleBackdropReplacesThePreviousPlayerOnDx9(string driver)
        => CheckStage(driver, "X1", "05", PlayerProfile.X1Strict, (engine, probe) =>
        {
            // The first checkpoint's only background row is far below this view.
            engine.Camera.SetOrigin((128, 128), false);
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            var sky = new Pixel(88, 176, 248); // $85:DC40, CGRAM[0] = $7ECB.
            var custom = new Pixel(17, 45, 91);
            for (int frame = 0; frame < 4; frame++)
            {
                engine.World.BackgroundLayout.Visible = frame != 1;
                if (frame == 3) engine.BackgroundColor = custom;
                int x = frame % 2 == 0 ? 80 : 176;
                engine.Player.Origin = (x, 128);
                BaseEngine.RunSingleFrame();
                int[] pixels = probe.ReadStage();
                int expected = (frame switch { 1 => Pixel.Black, 3 => custom, _ => sky }).ToBgra();
                Assert.True(pixels.Count(pixel => pixel == expected) > pixels.Length / 2,
                    $"DX9 frame {frame}: missing stage backdrop {expected:X8}.");

                // Neither sample contains the HUD. X must move between them,
                // and the entire vacated region must return to the new backdrop.
                bool HasInk(int center)
                {
                    for (int row = 96 * height / 224; row < 160 * height / 224; row++)
                    for (int col = (center - 24) * width / 256; col < (center + 24) * width / 256; col++)
                        if (pixels[row * width + col] != expected) return true;
                    return false;
                }
                Assert.True(HasInk(x), $"DX9 frame {frame}: X is missing at {x}.");
                Assert.False(HasInk(256 - x), $"DX9 frame {frame}: stale pixels at {256 - x}.");
            }
        });
}
