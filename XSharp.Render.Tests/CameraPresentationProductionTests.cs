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

public sealed class CameraPresentationProductionTests
{
    private sealed class HostTheoryAttribute : TheoryAttribute
    {
        public HostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")))
                Skip = "Provide the complete host; the regression runner discovers local assets.";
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
        public Vector PresentedPlayer { get; private set; }
        public Vector PresentedCamera { get; private set; }
        protected override GameKeys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        protected override void PrepareRender()
        {
            base.PrepareRender();
            if (!Observe) return;
            PresentedPlayer = Player.Origin; PresentedCamera = Camera.LeftTop;
        }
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
                var level = LevelDefinition.FromFile(Path.Combine(root, "Assets/Levels/X1/08.xlevel"));
                BaseEngine.Initialize(typeof(CameraProbeEngine), (object)init,
                    new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule() },
                    new LevelTestGameManager(level), engine =>
                    {
                        engine.ConsoleAutoConfig = false;
                        engine.RegisterAssetAssembly(Assembly.LoadFrom(Path.Combine(root, "XSharp.Assets.X1.dll")));
                        engine.PlayerProfile = PlayerProfile.X1Strict;
                        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
                    });
                var engine = (CameraProbeEngine)BaseEngine.Engine;
                try
                {
                    for (int i = 0; i < 420; i++) BaseEngine.RunSingleFrame();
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
                finally { BaseEngine.DisposeEngine(); }
            }
            catch (Exception error) { failure = error; }
            finally { Environment.CurrentDirectory = previousDirectory; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(120)), "Camera presentation host timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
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
