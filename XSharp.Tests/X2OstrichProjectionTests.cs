using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Read back the submitted L8 texture rectangles before masking and
    // color math. Neither the draw order nor the offsets come from a file.
    private byte[] ReadOstrichProjection(Action draw)
    {
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        draw();
        byte[] plane = new byte[256 * 224];
        int pixels = 0;
        foreach (var call in mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)))
        {
            var texture = Assert.IsAssignableFrom<ITexture>(call.Arguments[0]);
            Assert.Same(engine.BackgroundPalette, call.Arguments[1]);
            var target = Assert.IsType<Box>(call.Arguments[3]);
            Assert.Equal((texture.Width, texture.Height), (target.Width.Floor(), target.Height.Floor()));
            int x = (target.Left - engine.Camera.Left).Floor();
            int y = (target.Top - engine.Camera.Top).Floor();
            int first = System.Math.Max(0, -x);
            int width = System.Math.Min(texture.Width, 256 - x) - first;
            if (width <= 0) continue;
            var source = texture.LockRectangle();
            try
            {
                for (int line = System.Math.Max(0, -y); line < texture.Height && line + y < 224; line++)
                {
                    Marshal.Copy(IntPtr.Add(source.DataPointer, line * source.Pitch + first), plane,
                        (line + y) * 256 + x + first, width);
                    pixels += width;
                }
            }
            finally { texture.UnlockRectangle(); }
        }
        Assert.Equal(plane.Length, pixels);
        return plane;
    }

    [Fact]
    public void X2OstrichSkyProjectsEveryLineFromAscentThroughTheArenaTransfer()
    {
        PrepareEventSpawning();
        using var graphics = new StageGraphics(engine);
        Mock.Get(engine).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        LoadStageGraphics(OstrichArrival.Value, new LevelResourceState(11, 0, 6));
        Target();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(7808, 4992, false);
        var rocket = new OverdriveRocketControl();
        rocket.Initialize(new Vector(7424, 5040));
        var input = new OverdriveRocketControl.Input(7784, 4972, 7680, 1, OnLaunchPad: true);
        var render = typeof(BaseEngine).GetMethod("DrawOstrichScenery", BindingFlags.Instance | BindingFlags.NonPublic)!;
        using var stream = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int scroll = 0, samples = 0;
        for (int i = 0; i < 850 && samples < 560; i++)
        {
            var step = rocket.Advance(input);
            engine.AdvanceOstrichSky(step.BeginCountdown, step.BackgroundDeltaY);
            if (step.Transfer)
            {
                engine.Camera.SetOrigin(6176, 128, false);
                input = input with { PlayerX = 6088, PlayerY = 96, CameraLeft = 6048, OnLaunchPad = false };
            }
            if (step.BackgroundDeltaY == 0 || ++scroll <= 90) continue;
            stream.AppendData(ReadOstrichProjection(() => render.Invoke(engine, null)));
            samples++;
        }
        Assert.Equal(560, samples);
        Assert.Equal(OverdriveRocketControl.State.Falling, rocket.Mode);
        Assert.Equal("8B2845B4890618EF83B52D6548271153E61E2351554F2C4763FD9E495A93950B", Convert.ToHexString(stream.GetHashAndReset()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void X2OstrichArenaSubmitsTheSameIndexedViewportOnEachLoadSet(int selector)
    {
        PrepareEventSpawning();
        using var graphics = new StageGraphics(engine);
        Mock.Get(engine).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        var root = OstrichArrival.Value;
        var state = new LevelResourceState(selector, 0, 2);
        var loader = new JsonLevelLoader(root.ForResources(state), root);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", (ushort)7);
        Set("<CurrentResourceState>k__BackingField", state);
        loader.ApplyGraphics(engine);
        Assert.True(engine.HasOstrichBands, "Both resource paths must load the paired arena pages.");
        X2OstrichBands.PlaceNative(engine, root);
        var markers = engine.Entities.OfType<X2OstrichBands>().Where(e => !e.Road).OrderBy(e => e.Origin.Y.Floor()).ToArray();
        Assert.Equal(new[] { new Vector(6112, 384), new Vector(6112, 816) }, markers.Select(m => m.Origin));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(6048 + 128, (selector == 0 ? 792 : 111) + 128, false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.RestartScan();
        if (selector == 11)
        {
            // The shaft exposes the marker on the falling camera band.
            // A fresh population at the later Y omits the bottom strip.
            Assert.All(markers, e => Assert.False(e.Spawning || e.Alive));
            engine.Camera.SetOrigin(6048 + 128, 117 + 128, false);
            scanner.OnCameraUpdated();
        }
        engine.CompleteGameplaySpawns();
        var bands = Assert.Single(markers, e => e.Alive && !e.MarkedToRemove);
        Assert.Same(markers[selector == 0 ? 1 : 0], bands);
        TickRecoveryActor(bands);
        Assert.False(bands.ControlsBackground);
        TickRecoveryActor(bands);
        Assert.True(bands.ControlsBackground);
        Assert.Equal(6048, bands.CameraX);
        var image = ReadOstrichProjection(() => Assert.True(engine.DrawOstrichBands(0, bands), "The bands must reach the draw path."));
        Assert.Equal("76BC0044F7F4A328F6C0F951D2D5DB777DD00882623646A1E5FF220C75C77B42", Convert.ToHexString(SHA256.HashData(image)));
    }
}
