using System.Reflection;
using Moq;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Diagnostics;
using Xunit;

namespace XSharp.Tests;

public sealed class LocalWarningLogTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;

    public LocalWarningLogTests() => engine.ConsoleAutoConfig = false;

    private void Drain() =>
        typeof(BaseEngine).GetMethod("DrainEngineLogs", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);

    [Fact]
    public void OnlyWarningsAndErrorsReachTheLocalFileAndAlsoRemainOnTheConsole()
    {
        using var writer = new LocalWarningLog(folder.FullName, 4096);
        writer.Attach(engine);
        engine.Log("routine");
        Drain();
        Assert.Empty(folder.GetFiles());
        engine.LogWarning("missing\r\npage", "stage\nloader");
        engine.LogError("ignored transfer", "graphics");
        Drain();
        var lines = File.ReadAllLines(Assert.Single(folder.GetFiles()).FullName);
        Assert.Equal(2, lines.Length);
        Assert.Contains($"[frame {engine.FrameCounter}] [Warning] [stage\\nloader] missing\\r\\npage", lines[0]);
        Assert.Contains("[Error] [graphics] ignored transfer", lines[1]);
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Error && l.Text.Contains("ignored transfer"));
    }

    [Fact]
    public void ModalErrorsReachTheFileAndConsoleOnceWithoutRunningAnotherFrame()
    {
        using var writer = new LocalWarningLog(folder.FullName, 4096);
        writer.Attach(engine);
        var events = new List<EngineLogEntry>();
        engine.Logged += events.Add;
        long frame = engine.FrameCounter;
        engine.LogWarning("pending warning");
        engine.LogModalError("Selected stage failed\nNested exception", "LevelSandbox");
        Assert.Equal(frame, engine.FrameCounter);
        Assert.Equal(new[] { EngineLogSeverity.Warning, EngineLogSeverity.Error }, events.Select(e => e.Severity));
        Assert.Equal("LevelSandbox", events[1].Source);
        Assert.Single(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Error && l.Text.Contains("Nested exception"));
        string[] rows = File.ReadAllLines(Assert.Single(folder.GetFiles()).FullName);
        Assert.Equal(2, rows.Length);
        Assert.Contains("[Error] [LevelSandbox] Selected stage failed\\nNested exception", rows[1]);
        Drain();
        Assert.Equal(2, events.Count);
    }

    [Fact]
    public void ThePreviousSegmentIsRetainedAndRotationStaysBounded()
    {
        using var writer = new LocalWarningLog(folder.FullName, 1);
        writer.Attach(engine);
        foreach (string message in new[] { "first", "middle", "last" }) engine.LogWarning(message);
        Drain();
        var current = Assert.Single(folder.GetFiles("*.log")).FullName;
        Assert.Equal(2, folder.GetFiles().Length);
        Assert.Contains("middle", File.ReadAllText(current + ".1"));
        Assert.Contains("last", File.ReadAllText(current));
    }

    [Fact]
    public void FailureToOpenTheDirectoryLeavesBothConsoleAndOtherListenersRunning()
    {
        string path = Path.Combine(folder.FullName, "occupied");
        File.WriteAllText(path, "keep");
        using var writer = new LocalWarningLog(path, 4096);
        writer.Attach(engine);
        var events = new List<EngineLogEntry>();
        engine.Logged += events.Add;
        engine.LogWarning("one");
        Drain();
        engine.LogWarning("two");
        Drain();
        Assert.Equal("keep", File.ReadAllText(path));
        Assert.Equal(2, events.Count);
        Assert.Single(engine.Console.Lines, l => l.Text.Contains("Local warning log unavailable"));
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning && l.Text.Contains("two"));
    }

    public void Dispose() => folder.Delete(recursive: true);
}
