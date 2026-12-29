using System.Reflection;
using Moq;
using XSharp.CommandConsole;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OstrichSceneryLoadTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(12)]
    public void X2OstrichSkySelectionCannotReopenTheStageAssetAfterLoading(int previous)
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.ConsoleAutoConfig = false;
        var warnings = new List<EngineLogEntry>();
        engine.Logged += warnings.Add;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        engine.SelectOstrichSky(previous);
        engine.SelectOstrichSky(11);
        engine.SelectOstrichSky(10);
        engine.SelectOstrichSky(11);
        Assert.True(engine.LevelAssetsPrecached);
        typeof(BaseEngine).GetMethod("DrainEngineLogs", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, null);
        var warning = Assert.Single(warnings);
        Assert.Equal(EngineLogSeverity.Warning, warning.Severity);
        Assert.Contains("StagScenery.bin", warning.Message);
        Assert.Contains(engine.Console.Lines, line => line.Kind == ConsoleLineKind.Warning &&
            line.Text.Contains(warning.Message));
    }
}
