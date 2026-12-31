using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class CentipedeAlarmTraceTests
{
    [Theory]
    [InlineData(StageVariant.Original, false)]
    [InlineData(StageVariant.Original, true)]
    [InlineData(StageVariant.X2Final, false)]
    [InlineData(StageVariant.X2Final, true)]
    public void CsvRetainsTheIdleBaselineTheSweepAndEveryAlarmLevel(StageVariant route, bool readback)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(5, 0, levelTest: true, variant: route);
        for (int i = 0; i < 300; i++) stage.Tick();
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        int reads = 0, draws = 0, presents = 0;
        using var capture = new SnesPassCapture(game, 256, 224);
        capture.Read = (_, _) => reads++;
        var mock = Mock.Get(game).Protected();
        mock.Setup("Present").Callback(() => presents++);
        mock.SetupGet<bool>("SupportsSnesFixedRed").Returns(!readback);
        mock.Setup("DrawSnesFixedRed", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<byte>())
            .Callback<ITexture, byte>((_, _) => draws++);
        var frames = CentipedeAlarmTrace.Measure(game, route, () => stage.TickAndRender(Keys.NONE),
            () => new(presents, 0, draws, reads));
        CentipedeAlarmTrace.CheckPasses(frames, readback);
        Assert.Equal(96, frames.Length);
        Assert.Equal(readback ? 93 : 0, reads);
        Assert.Equal(readback ? 0 : 93, draws);
        var csv = new StringWriter(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
        CentipedeAlarmTrace.Write(csv, frames);
        string[] lines = csv.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(97, lines.Length);
        Assert.All(lines, line => Assert.Equal(10, line.Split(',').Length));
        Assert.Equal("visit,frame,phase,red,camera_x,frame_ms,present_ms,presents,alarm_draws,pass_reads", lines[0]);
        Assert.Contains(",baseline,,", lines[60]);
        Assert.Contains(",sweep,,704,", lines[61]);
        Assert.Contains(",contact,0,704,", lines[63]);
        Assert.Contains(",alarm,1,704,", lines[65]);
        Assert.Contains(",alarm,31,704,", lines[95]);
        Assert.Contains(",wrap,0,704,", lines[96]);
    }
}
