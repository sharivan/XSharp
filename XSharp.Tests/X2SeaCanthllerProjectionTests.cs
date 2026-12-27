using System.Reflection;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Graphics.Snes;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SeaCanthllerSearchlight SeaCanthllerAcquire(bool left, int screenX, int screenY, byte clock)
    {
        var body = SeaCanthllerAtFirstGate();
        var encounter = body.ActiveEncounter!;
        var part = engine.Entities.OfType<SeaCanthllerPart>().Single(p => p.Part == 1);
        var light = engine.Entities.Create<SeaCanthllerSearchlight>().Target;
        light.Part = engine.Entities.GetReferenceTo(part);
        light.Spawn();
        engine.CompleteGameplaySpawns();
        engine.StageSize = (256, 224);
        engine.Camera.LeftTop = (300, 300);
        part.Origin = (400, 400);
        engine.Player.Origin = (323, 379);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.AlignLogicClock(clock);
        for (int visit = 0; visit <= (left ? 191 : 0); visit++)
            light.Advance(part, encounter);
        Assert.Equal(2, light.SweepPhase);
        encounter.Route.Attack = 0;
        engine.Player.Origin = (left ? 323 : 523, 463);
        engine.Camera.LeftTop = (400 - screenX, 400 - screenY);
        light.Advance(part, encounter);
        return light;
    }

    [Theory]
    [MemberData(nameof(SeaCanthllerSearchlightTests.SweepEdges), MemberType = typeof(SeaCanthllerSearchlightTests))]
    public void SeaCanthllerLinkedLightUsesThePartCenterOnBothApproaches(bool left, int screenX, int screenY, bool inside)
    {
        var light = SeaCanthllerAcquire(left, screenX, screenY, 3);
        Assert.Equal(inside ? 4 : 2, light.SweepPhase);
        Assert.Equal(inside ? 64 : 0, light.Part.Target.Body.Target.ActiveEncounter!.Route.Attack);
        Assert.True(light.Visible);
        var window = light.SubmittedWindow;
        Assert.Equal((400 - screenX, 400 - screenY, 423, 424), (window.Left, window.Top, window.X, window.Y));
        Assert.False(window.Narrow || window.MaskObjects);
        Assert.Equal(left ? 32 : 223, window.Heading);
        Assert.Equal(inside ? 0x03FF : 0, window.FixedColor);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SeaCanthllerRayUsesTheSubmittedCameraAndOneColorDrawOnBothApproaches(bool left)
    {
        var light = SeaCanthllerAcquire(left, 100, 100, 2);
        Assert.Equal(4, light.SweepPhase);
        var part = light.Part.Target;
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        light.Advance(part, part.Body.Target.ActiveEncounter!);
        Assert.Equal(1, draws);
        var window = light.SubmittedWindow;
        Assert.True(window.Narrow && window.MaskObjects);
        Assert.Equal(left ? 222 : 34, window.Heading);

        // The camera pass can move between $03:9321 and presentation.
        // A device-free renderer should preserve the submitted screen rows.
        var mock = Mock.Get(engine);
        engine.Camera.LeftTop = (308, 307);
        mock.Invocations.Clear();
        light.Render(engine);
        var runs = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.DrawLine)).ToArray();
        Assert.NotEmpty(runs);
        Assert.Equal(125f, Assert.IsType<Vector2>(runs[0].Arguments[0]).Y);
        var colors = runs.Select(c => Assert.IsType<Color>(c.Arguments[3])).Distinct().ToArray();
        Assert.Single(colors);
        Assert.Equal(255, colors[0].A);
        Assert.Equal(window.LaserColor(Color.Black), colors[0]);
        Assert.Equal(1, draws);
    }

    [Fact]
    public void SeaCanthllerActiveLightIsSelectedByTheWorldPassOnlyWhileVisible()
    {
        var light = SeaCanthllerAcquire(false, 100, 100, 2);
        var stage = new Mock<ITexture>();
        stage.SetupGet(t => t.Width).Returns(256);
        stage.SetupGet(t => t.Height).Returns(224);
        Set("stageTexture", stage.Object);
        Set("snesPass", new Mock<ITexture>().Object);
        void Prepare(bool giga) => typeof(BaseEngine)
            .GetMethod("PrepareSearchlight", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, [giga]);

        Prepare(false);
        Assert.True(engine.ComposesSearchlight(light));
        Assert.InRange(Get<int>("searchlightCount"), 1, 224);
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        light.Render(engine);
        Assert.DoesNotContain(mock.Invocations, c => c.Method.Name is nameof(BaseEngine.DrawLine) or nameof(BaseEngine.FillRectangle));
        Prepare(true);
        Assert.False(engine.ComposesSearchlight(light));
        light.Stop();
        Prepare(false);
        Assert.False(engine.ComposesSearchlight(light));
        Assert.Equal(0, Get<int>("searchlightCount"));
    }

    [Theory]
    [InlineData(0, 0x7C00)]
    [InlineData(1, 0x03E0)]
    [InlineData(7, 0x7FFF)]
    [InlineData(8, 0x0060)]
    [InlineData(85, 0x77BD)]
    public void SeaCanthllerNarrowColorUsesTheLowSampleAndAllThreeRegisterWrites(ushort seed, int expected)
    {
        var light = SeaCanthllerAcquire(false, 100, 100, 3);
        var part = light.Part.Target;
        engine.RNG.UpdateSeed(seed);
        light.Advance(part, part.Body.Target.ActiveEncounter!);
        var window = light.SubmittedWindow;
        Assert.True(window.Narrow);
        Assert.False(window.MaskObjects);
        using var stream = typeof(SeaCanthller).Assembly.GetManifestResourceStream("Objects/X2/SeaCanthllerLight.bin");
        if (stream == null)
        {
            Assert.Equal(0x03FF, window.FixedColor);
            return;
        }
        Assert.Equal(512, stream.Length);
        Assert.Equal(expected, window.FixedColor);
        Assert.Equal(Color.FromBgra(SnesTileRenderer.Color((ushort)expected)), window.LaserColor(Color.Black));
        Assert.Equal(Color.White, window.LaserColor(Color.White));
        Assert.Equal(window.LaserColor(Color.Black), (window with { MaskObjects = true }).LaserColor(Color.White));
    }

    [Theory]
    [InlineData(false, 256, 224)]
    [InlineData(true, 256, 224)]
    [InlineData(false, 768, 672)]
    [InlineData(true, 640, 480)]
    public void SeaCanthllerWaterWindowUsesNativeMaskedPixelCenters(bool narrow, int width, int height)
    {
        var window = narrow ? new X2SearchlightWindow(272, 1135, 359, 1224, 222, true, true, 0)
            : new X2SearchlightWindow(300, 300, 423, 424, 128, false, false, 0);
        Span<byte> pages = stackalloc byte[2 * Cx4Window.PageSize];
        window.Generate(pages);
        Span<System.Drawing.Rectangle> spans = stackalloc System.Drawing.Rectangle[224];
        int count = BaseEngine.ProjectSearchlight(window, spans, 256, 224, width, height);
        Assert.InRange(count, 1, 223);
        var visible = new bool[height, width];
        foreach (var span in spans[..count])
            for (int y = span.Top; y < span.Bottom; y++)
                for (int x = span.Left; x < span.Right; x++)
                {
                    Assert.False(visible[y, x]);
                    visible[y, x] = true;
                }
        for (int y = 0; y < height; y++)
        {
            int row = (2 * y + 1) * 224 / (2 * height);
            for (int x = 0; x < width; x++)
            {
                int col = (2 * x + 1) * 256 / (2 * width);
                bool inside = col >= pages[row] && col <= pages[row + Cx4Window.PageSize];
                Assert.Equal(inside, visible[y, x]);
            }
        }
    }
}
