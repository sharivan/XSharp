using System.Dynamic;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using SharpDX.Direct3D9;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class Dx9SceneryTests
{
    private sealed class HostFactAttribute : FactAttribute
    {
        public HostFactAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")))
                Skip = "Provide a complete graphics host.";
        }
    }

    private sealed class Probe : DX9Engine
    {
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };

        internal void Verify()
        {
            var indices = new byte[512 * 256];
            for (int i = 0; i < indices.Length; i++)
                indices[i] = (byte)((i % 512) / 128);
            PrepareSceneryOverlay("probe", JsonSerializer.SerializeToElement(new { width = 512, height = 256, indices }));
            using var archive = ZipFile.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3-03.xlevel"));
            using var data = JsonDocument.Parse(archive.GetEntry("animations/scenery.json").Open());
            var scenery = data.RootElement.GetProperty("indices").GetBytesFromBase64();
            PrepareSceneryOverlay("stage", data.RootElement);
            using var buffalo = ZipFile.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3-02.xlevel"));
            using var snowData = JsonDocument.Parse(buffalo.GetEntry("animations/scenery.json").Open());
            var snow = snowData.RootElement.GetProperty("indices").GetBytesFromBase64();
            PrepareSceneryOverlay("snow", snowData.RootElement, snowfall: true);
            using var intro = ZipFile.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3-00.xlevel"));
            using var background = JsonDocument.Parse(intro.GetEntry("animations/scenery.json").Open());
            byte[] sky = background.RootElement.GetProperty("indices").GetBytesFromBase64();
            PrepareSceneryOverlay("intro", background.RootElement, true);
            var plane = new XSharp.Engine.Entities.Logical.ParallaxPlane
            {
                Image = "intro", CameraOffset = new(-1, -17), FadeFrames = 127
            };
            plane.Advance(0, default);
            DrawScale = 1;
            FadingControl.FadingLevel = default;
            using var target = CreateStageTexture();
            using var original = Device.GetRenderTarget(0);
            using var surface = ((DX9Texture)target).GetSurfaceLevel(0);
            var pixels = new int[target.Width * target.Height];
            int[] levels = [0, 24, 65, 106];
            try
            {
                Device.SetRenderTarget(0, surface);
                Device.BeginScene();
                try
                {
                    foreach (int offset in new[] { 127, 255, 383, 511, 65535 })
                    {
                        Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFFFA4020)), 1, 0);
                        var blend = Device.GetRenderState<Blend>(RenderState.DestinationBlend);
                        DrawSceneryOverlay("probe", offset, 3, 8, 13);
                        Assert.Equal(blend, Device.GetRenderState<Blend>(RenderState.DestinationBlend));
                        ReadSnesColorPixels(target, pixels);
                        for (int x = 0; x < 256; x++)
                        {
                            int shade = ((x + offset) % 512) / 128;
                            int delta = levels[shade];
                            int expected = (System.Math.Min(255, 250 + delta) << 16) | ((64 + delta) << 8) | (32 + delta);
                            Assert.Equal(expected, pixels[x] & 0xFFFFFF);
                        }
                    }
                    // Exercise the actual package and both palette transitions on the same texture.
                    foreach (int offset in new[] { 0, 256, 511 })
                    {
                        int peak = offset == 256 ? 13 : 7;
                        Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFF102030)), 1, 0);
                        DrawSceneryOverlay("stage", offset, peak, peak - 4, peak - 5);
                        ReadSnesColorPixels(target, pixels);
                        int[] shades = [0, peak, peak - 4, peak - 5];
                        for (int y = 0; y < 224; y++)
                        for (int x = 0; x < 256; x++)
                        {
                            int index = scenery[y * 512 + (x + offset) % 512];
                            int delta = shades[index] * 255 / 31;
                            Assert.Equal(0x102030 + delta * 0x010101, pixels[y * target.Width + x] & 0xFFFFFF);
                        }
                    }
                    // Half-add the Buffalo plane over the same scene, including BG3's black backdrop.
                    Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFF102030)), 1, 0);
                    DrawSnowOverlay("snow", 255, 65535, new(82, 180, 230, 128), new(41, 98, 172, 128), new(230, 230, 255, 128));
                    ReadSnesColorPixels(target, pixels);
                    int[] tones = [0, 0x52B4E6, 0x2962AC, 0xE6E6FF];
                    for (int y = 0; y < 224; y++)
                    for (int x = 0; x < 256; x++)
                    {
                        int tone = tones[snow[((y + 255) % 256) * 256 + (x + 255) % 256]];
                        int actual = pixels[y * target.Width + x];
                        for (int shift = 0; shift < 24; shift += 8)
                        {
                            int expected = (((tone >> shift) & 255) + ((0x102030 >> shift) & 255)) / 2;
                            Assert.InRange((actual >> shift) & 255, expected - 1, expected + 1);
                        }
                    }
                    // The background uses the currently bound map palette, including
                    // transparent zero, and wraps negative coordinates on both axes.
                    var previous = BackgroundPalette;
                    try
                    {
                        var colors = new XSharp.Graphics.Color[16];
                        for (int i = 1; i < colors.Length; i++)
                            colors[i] = new XSharp.Graphics.Color(i * 8, i * 4, i * 2, 255);
                        BackgroundPalette = PrecachePalette("intro-test", colors);
                        var backdrop = new XSharp.Engine.Entities.Logical.ParallaxPlane
                        {
                            Image = "intro", BackdropRgb = 0x301040, StartDelay = 140,
                            BackgroundFadeOutFrames = 124, FadeFrames = 127
                        };
                        for (int tick = 0; tick <= 140; tick++)
                        {
                            backdrop.Advance(0, default);
                            if (tick == 1)
                            {
                                FadingControl.FadingColor = XSharp.Graphics.Color.Black;
                                FadingControl.FadingLevel = new(0.5f, 0.5f, 0.5f, 0);
                                DrawParallaxPlane(backdrop);
                                ReadSnesColorPixels(target, pixels);
                                Assert.Equal(0x180820, pixels[0] & 0xFFFFFF);
                                FadingControl.FadingLevel = default;
                            }
                            if (tick is not (0 or 16 or 124 or 140)) continue;
                            Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFF123456)), 1, 0);
                            DrawParallaxPlane(backdrop);
                            ReadSnesColorPixels(target, pixels);
                            int expectedBackdrop = tick switch { 0 => 0x301040, 16 => 0x100021, _ => 0 };
                            for (int row = 0; row < 224; row++)
                            for (int col = 0; col < 256; col++)
                                Assert.Equal(expectedBackdrop, pixels[row * target.Width + col] & 0xFFFFFF);
                        }
                        Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFF102034)), 1, 0);
                        DrawParallaxPlane(plane);
                        ReadSnesColorPixels(target, pixels);
                        for (int x = 0; x < 256; x++)
                            Assert.Equal(sky[239 * 512 + (x + 511) % 512] == 0 ? 0x102034 : 0, pixels[x] & 0xFFFFFF);
                        for (int i = 1; i < 95; i++) plane.Advance(0, default);
                        Assert.Equal(8, plane.Darkness);
                        Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFF102034)), 1, 0);
                        DrawParallaxPlane(plane);
                        ReadSnesColorPixels(target, pixels);
                        for (int y = 0; y < 224; y++)
                        for (int x = 0; x < 256; x++)
                        {
                            int index = sky[((y + 239) % 256) * 512 + (x + 511) % 512];
                            // R = index * 8. G/B never reach 8 in five-bit space.
                            int red = System.Math.Max(0, index - 8);
                            int expected = index == 0 ? 0x102034 : ((red << 3) | (red >> 2)) << 16;
                            Assert.Equal(expected, pixels[y * target.Width + x] & 0xFFFFFF);
                        }
                        for (int i = 95; i < 127; i++) plane.Advance(0, default);
                        Device.Clear(ClearFlags.Target, new SharpDX.ColorBGRA(unchecked((int)0xFF102034)), 1, 0);
                        DrawParallaxPlane(plane);
                        ReadSnesColorPixels(target, pixels);
                        for (int y = 0; y < 224; y++)
                        for (int x = 0; x < 256; x++)
                        {
                            int index = sky[((y + 239) % 256) * 512 + (x + 511) % 512];
                            int expected = index == 0 ? 0x102034 : colors[index].ToBgra() & 0xFFFFFF;
                            Assert.Equal(expected, pixels[y * target.Width + x] & 0xFFFFFF);
                        }
                    }
                    finally { BackgroundPalette = previous; }
                }
                finally { Device.EndScene(); }
            }
            finally { Device.SetRenderTarget(0, original); }
        }
    }

    [HostFact]
    public void ScrollingSceneryWrapsBothPagesAndRestoresBlendState()
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            string previous = Environment.CurrentDirectory;
            try
            {
                string root = Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST");
                Environment.CurrentDirectory = root;
                using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
                dynamic init = new ExpandoObject();
                init.control = form;
                var level = LevelDefinition.FromFile(Path.Combine(root, "Assets/Levels/X1/08.xlevel"));
                BaseEngine.Initialize(typeof(Probe), (object)init,
                    new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule() },
                    new LevelTestGameManager(level), engine =>
                    {
                        engine.ConsoleAutoConfig = false;
                        engine.RegisterAssetAssembly(Assembly.LoadFrom(Path.Combine(root, "XSharp.Assets.X1.dll")));
                        engine.PlayerProfile = PlayerProfile.X1Strict;
                    });
                try { ((Probe)BaseEngine.Engine).Verify(); }
                finally { BaseEngine.DisposeEngine(); }
            }
            catch (Exception error) { failure = error; }
            finally { Environment.CurrentDirectory = previous; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(120)));
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
