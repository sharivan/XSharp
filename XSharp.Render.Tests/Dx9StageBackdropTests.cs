using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class Dx9StageBackdropTests
{
    public sealed class WhiteSource : XSharp.Engine.Entities.Entity, IX3StageFlash
    {
        public byte? FixedWhite { get; set; }
        protected override XSharp.Math.Fixed.Geometry.Box GetHitbox() => default;
    }

    [HostTheory]
    [InlineData("dx9")]
    public void CrawfishFixedWhiteMatchesSoftwareWithoutPassReadback(string driver)
        => CheckStage(driver, "X3", "06", PlayerProfile.X3, (engine, probe) =>
        {
            var dx = Assert.IsType<DxProbe>(probe);
            var source = engine.Entities.Create<WhiteSource>(new { engine.Player.Origin }).Target;
            source.Spawn();
            BaseEngine.RunSingleFrame();
            CheckFixedColor(engine, dx, [0, 1, 9, 16, 30, 31],
                value => source.FixedWhite = value, () => dx.FlashDraws);
        });

    public sealed class RedSource : XSharp.Engine.Entities.Entity, IX2SpotlightColor
    {
        public byte? AlarmRed { get; set; }
        public override int ControllerPriority => int.MaxValue;
        protected override XSharp.Math.Fixed.Geometry.Box GetHitbox() => default;
    }

    [HostTheory]
    [InlineData("dx9")]
    public void CentipedeFixedRedMatchesSoftwareWithoutPassReadback(string driver)
        => CheckStage(driver, "X2", "05", PlayerProfile.X2, (engine, probe) =>
        {
            var dx = Assert.IsType<DxProbe>(probe);
            var source = engine.Entities.Create<RedSource>(new { engine.Player.Origin }).Target;
            source.Spawn();
            BaseEngine.RunSingleFrame();
            CheckFixedColor(engine, dx, [1, 2, 9, 16, 30, 31],
                value => source.AlarmRed = value, () => dx.AlarmDraws);
        }, fullScene: true);

    private static void CheckFixedColor(BaseEngine engine, DxProbe dx, byte[] levels,
        Action<byte> setLevel, Func<int> countDraws)
    {
        var presentation = typeof(BaseEngine).GetField("presentationOnly",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        long tick = engine.FrameCounter;
        presentation.SetValue(engine, true);
        try
        {
            foreach (byte level in levels)
            {
                setLevel(level);
                dx.ForceReadback = true;
                int reads = dx.PassReads;
                BaseEngine.RunSingleFrame();
                Assert.True(dx.PassReads > reads);
                int[] expected = dx.ReadStage();

                dx.ForceReadback = false;
                reads = dx.PassReads;
                int draws = countDraws();
                BaseEngine.RunSingleFrame();
                Assert.Equal(tick, engine.FrameCounter);
                Assert.Equal(reads, dx.PassReads);
                Assert.True(countDraws() > draws);
                Assert.True(expected.AsSpan().SequenceEqual(dx.ReadStage()), $"fixed color {level}");
            }
        }
        finally
        {
            dx.ForceReadback = false;
            presentation.SetValue(engine, false);
        }
    }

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
