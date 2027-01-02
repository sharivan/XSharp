#nullable enable
using System.Dynamic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;
using GameKeys = XSharp.Engine.Keys;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

internal static class StageRenderProbe
{
    internal sealed class HostTheoryAttribute : TheoryAttribute
    {
        public HostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")))
                Skip = "Requires the complete graphics host prepared by Test-Regressions.ps1.";
        }
    }

    internal static readonly Pixel WorldColor = new(95, 201, 141);
    internal interface IProbe
    {
        void IsolateWorld(bool actors = false);
        int[] ReadStage();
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
        public void IsolateWorld(bool actors = false)
        {
            drawBackground = drawDownLayer = drawUpLayer = false;
            drawSprites = actors;
        }
        protected override void Clear(Pixel color) =>
            base.Clear(!drawBackground && GetRenderTarget(0) == stageTexture.RenderTarget ? WorldColor : color);
        public int[] ReadStage()
        {
            int[] result = new int[stageTexture.Width * stageTexture.Height];
            ReadSnesColorPixels(stageTexture, result);
            return result;
        }
    }

    internal sealed class DxProbe : DX9Engine, IProbe
    {
        internal bool ForceReadback { get; set; }
        internal int Presents { get; private set; }
        internal long PresentTicks { get; private set; }

        protected override void Present()
        {
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            base.Present();
            PresentTicks += System.Diagnostics.Stopwatch.GetTimestamp() - start;
            Presents++;
        }
        internal int FlashDraws { get; private set; }
        internal int PassReads { get; private set; }
        protected override bool SupportsSnesFixedWhite => !ForceReadback && base.SupportsSnesFixedWhite;
        protected override void DrawSnesFixedWhite(XSharp.Graphics.ITexture texture, byte level)
        {
            FlashDraws++;
            base.DrawSnesFixedWhite(texture, level);
        }
        internal int AlarmDraws { get; private set; }
        protected override bool SupportsSnesForegroundAddition => !ForceReadback && base.SupportsSnesForegroundAddition;
        protected override bool SupportsSnesFixedRed => !ForceReadback && base.SupportsSnesFixedRed;
        protected override void DrawSnesFixedRed(XSharp.Graphics.ITexture texture, byte level)
        {
            AlarmDraws++;
            base.DrawSnesFixedRed(texture, level);
        }
        protected override void ReadSnesColorPixels(XSharp.Graphics.ITexture texture, int[] pixels)
        {
            PassReads++;
            base.ReadSnesColorPixels(texture, pixels);
        }
        protected override GameKeys ReadFrameInput(out bool nextFrame) { nextFrame = true; return GameKeys.NONE; }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        public void IsolateWorld(bool actors = false)
        {
            drawBackground = drawDownLayer = drawUpLayer = false;
            drawSprites = actors;
        }
        protected override void Clear(Pixel color) =>
            base.Clear(!drawBackground && GetRenderTarget(0) == stageTexture.RenderTarget ? WorldColor : color);
        public int[] ReadStage()
        {
            int[] result = new int[stageTexture.Width * stageTexture.Height];
            ReadSnesColorPixels(stageTexture, result);
            return result;
        }
    }

    internal static void CheckStage(string driver, string game, string stage, PlayerProfile profile,
        Action<BaseEngine, IProbe> check, bool fullScene = false, StageVariant variant = StageVariant.Automatic)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            string previous = Environment.CurrentDirectory;
            try
            {
                string root = Path.GetFullPath(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!);
                Environment.CurrentDirectory = root;
                using var form = new Form
                {
                    ClientSize = fullScene ? new System.Drawing.Size(1024, 896) : new System.Drawing.Size(768, 672),
                    ShowInTaskbar = false
                };
                dynamic init = new ExpandoObject();
                init.control = form;
                init.rendererDriver = driver;
                var level = LevelDefinition.FromFile(Path.Combine(root, "Assets/Levels", game, stage + ".xlevel"), variant);
                BaseEngine.Initialize(driver == "dx9" ? typeof(DxProbe) : typeof(SdlProbe), (object)init,
                    XSharp.LevelSandbox.SandboxContent.CreateModules(),
                    new LevelTestGameManager(level), engine =>
                    {
                        engine.ConsoleAutoConfig = false;
                        foreach (string package in new[] { "X1", "X2", "X3" })
                            engine.RegisterAssetAssembly(Assembly.LoadFrom(Path.Combine(root, $"XSharp.Assets.{package}.dll")));
                        engine.PlayerProfile = profile;
                    });
                try
                {
                    var engine = BaseEngine.Engine;
                    for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
                    if (!fullScene)
                    {
                        engine.Player.GodMode = engine.Player.NoClip = true;
                        engine.NoCameraConstraints = true;
                        engine.Camera.FocusOn = null!;
                    }
                    check(engine, (IProbe)engine);
                }
                finally { BaseEngine.DisposeEngine(); }
            }
            catch (Exception ex) { failure = ex; }
            finally { Environment.CurrentDirectory = previous; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(fullScene ? 300 : 120)), "The stage composition host timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
