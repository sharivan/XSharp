#nullable enable
using System.Dynamic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using GameKeys = XSharp.Engine.Keys;

namespace XSharp.Render.Tests;

public sealed class ForegroundCompositionTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private sealed class HostTheoryAttribute : TheoryAttribute
    {
        public HostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")))
                Skip = "Provide the complete host; the regression runner discovers local assets.";
        }
    }
    private sealed class Sample
    {
        public List<int[]> Layers = [];
        public int[] Result = [];
        public int Scale, Width;
    }
    private interface IProbe { Sample? Capture { get; set; } }
    private sealed class DxProbe : DX9Engine, IProbe
    {
        protected override GameKeys ReadFrameInput(out bool nextFrame) { nextFrame = true; return GameKeys.NONE; }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        public Sample? Capture { get; set; }
        protected override void ReadSnesColorPixels(XSharp.Graphics.ITexture texture, int[] pixels)
        {
            base.ReadSnesColorPixels(texture, pixels);
            Capture?.Layers.Add((int[])pixels.Clone());
        }
        protected override void DrawSnesComposedTexture(XSharp.Graphics.ITexture texture)
        {
            base.DrawSnesComposedTexture(texture);
            if (Capture != null)
            {
                Capture.Result = new int[stageTexture.Width * stageTexture.Height];
                Capture.Width = texture.Width;
                Capture.Scale = stageTexture.Width / texture.Width;
                base.ReadSnesColorPixels(stageTexture, Capture.Result);
            }
        }
    }

    private sealed class SdlProbe : SdlEngine, IProbe
    {
        private string driver = "direct3d11";
        protected override string RendererDriver => driver;
        protected override void Initialize(dynamic initializers)
        {
            driver = initializers.rendererDriver;
            base.Initialize((object)initializers);
        }
        protected override GameKeys ReadFrameInput(out bool nextFrame) { nextFrame = true; return GameKeys.NONE; }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        public Sample? Capture { get; set; }
        protected override void ReadSnesColorPixels(XSharp.Graphics.ITexture texture, int[] pixels)
        {
            base.ReadSnesColorPixels(texture, pixels);
            Capture?.Layers.Add((int[])pixels.Clone());
        }
        protected override void DrawSnesComposedTexture(XSharp.Graphics.ITexture texture)
        {
            base.DrawSnesComposedTexture(texture);
            if (Capture != null)
            {
                Capture.Result = new int[stageTexture.Width * stageTexture.Height];
                Capture.Width = texture.Width;
                Capture.Scale = stageTexture.Width / texture.Width;
                base.ReadSnesColorPixels(stageTexture, Capture.Result);
            }
        }
    }

    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void ForegroundCompositionMatchesCapturedLayers(string driver)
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
                var level = LevelDefinition.FromFile(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1-02.xlevel"));
                BaseEngine.Initialize(driver == "dx9" ? typeof(DxProbe) : typeof(SdlProbe), (object)init,
                    new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule() },
                    new LevelTestGameManager(level), engine =>
                    {
                        engine.ConsoleAutoConfig = false;
                        engine.RegisterAssetAssembly(Assembly.LoadFrom(Path.Combine(root, "XSharp.Assets.X1.dll")));
                        engine.PlayerProfile = PlayerProfile.X1Strict;
                        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
                    });
                try
                {
                    var engine = BaseEngine.Engine;
                    for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
                    engine.Player.GodMode = engine.Player.NoClip = true;
                    engine.Camera.FocusOn = null!;
                    engine.NoCameraConstraints = true;
                    engine.Camera.SetOrigin((5504, 384), false);
                    engine.Player.Origin = (5504, 448);
                    var blend = engine.Entities.OfType<XSharp.Engine.Entities.Logical.ForegroundBlend>().Single();
                    foreach (bool active in new[] { false, true })
                    {
                        blend.Active = active;
                        for (int i = 0; i < 12; i++) BaseEngine.RunSingleFrame();
                        var watch = System.Diagnostics.Stopwatch.StartNew();
                        for (int i = 0; i < 50; i++) BaseEngine.RunSingleFrame();
                        output.WriteLine($"{driver} {engine.StageSize} active={active} {watch.Elapsed.TotalMilliseconds / 50:F2} ms/frame");
                        Assert.Equal(active, blend.Active);
                    }
                    // Force a full resolution pass, then return to the smaller target.
                    // SDL requires an exact-sized readback buffer in both directions.
                    engine.Camera.Width = 320;
                    BaseEngine.RunSingleFrame();
                    engine.Camera.Width = 256;
                    var sample = new Sample();
                    ((IProbe)engine).Capture = sample;
                    BaseEngine.RunSingleFrame();
                    Assert.Equal(2, sample.Layers.Count);
                    Assert.Equal(256, sample.Width);
                    Assert.Equal(4, sample.Scale);
                    var actors = sample.Layers[0];
                    var tiles = sample.Layers[1];
                    int overlap = 0;
                    for (int i = 0; i < actors.Length; i++)
                    {
                        if ((uint)actors[i] >> 24 != 255 || (uint)tiles[i] >> 24 != 255 || actors[i] == tiles[i]) continue;
                        overlap++;
                        for (int shift = 0; shift < 24; shift += 8)
                        {
                            int mean = (((actors[i] >> shift) & 255) / 8 + ((tiles[i] >> shift) & 255) / 8) / 2;
                            for (int dy = 0; dy < sample.Scale; dy++)
                            for (int dx = 0; dx < sample.Scale; dx++)
                            {
                                int at = (i / sample.Width * sample.Scale + dy) * sample.Width * sample.Scale
                                    + i % sample.Width * sample.Scale + dx;
                                Assert.Equal(mean * 8 + mean / 4, (sample.Result[at] >> shift) & 255);
                            }
                        }
                    }
                    output.WriteLine($"Overlapping pixels: {overlap}");
                    Assert.True(overlap > 0, $"No opaque overlap at {engine.Player.Origin}.");
                }
                finally { BaseEngine.DisposeEngine(); }
            }
            catch (Exception error) { failure = error; }
            finally { Environment.CurrentDirectory = previousDirectory; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(120)), "Foreground composition host timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

}
