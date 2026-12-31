using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class CrawfishTraceTests
{
    [Fact]
    public void PercentilesUseSortedFrameTimesAndCountMissedBudgets()
    {
        long second = System.Diagnostics.Stopwatch.Frequency;
        var frames = Enumerable.Range(1, 100).Reverse().Select(n =>
            new CrawfishExplosionTrace.Frame(n, n, null, 0, n * second / 1000, default)).ToArray();
        Assert.Equal("100 frames, median 50.000 ms, p95 95.000 ms, p99 99.000 ms, max 100.000 ms, 84 above 16.67 ms",
            CrawfishExplosionTrace.Summary(frames));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TraceCoversEveryExplosionFrameAndTheWholeCameraTransfer(bool readback)
    {
        using var stage = new PackagedStage(false, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = PlayerProfile.X2 };
        stage.LoadX3(6, 0, levelTest: true);
        for (int i = 0; i < 300; i++) stage.Tick();
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        int reads = 0, draws = 0, presents = 0;
        using var capture = new SnesPassCapture(game, 256, 224);
        capture.Read = (_, _) => reads++;
        var mock = Mock.Get(game).Protected();
        mock.Setup("Present").Callback(() => presents++);
        mock.SetupGet<bool>("SupportsSnesFixedWhite").Returns(!readback);
        mock.Setup("DrawSnesFixedWhite", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<byte>())
            .Callback<ITexture, byte>((_, _) => draws++);
        var frames = CrawfishExplosionTrace.Measure(game, () => stage.TickAndRender(Keys.NONE),
            () => new(presents, 0, draws, reads));
        CrawfishExplosionTrace.CheckPasses(frames, readback);
        Assert.Equal(470, frames.Length);

        var csv = new StringWriter(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
        CrawfishExplosionTrace.Write(csv, frames);
        string[] lines = csv.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(471, lines.Length);
        Assert.All(lines, row => Assert.Equal(10, row.Split(',').Length));
        Assert.Contains(",baseline,,5376,", lines[1]);
        Assert.Contains(",brighten,0,5376,", lines[77]);
        Assert.Contains(",transfer,31,5378,", lines[218]);
        Assert.Contains(",complete,,5632,", lines[^1]);
    }
}
