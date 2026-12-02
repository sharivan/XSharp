using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Scripting;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private void DrainLogs()
    {
        typeof(BaseEngine).GetMethod("DrainEngineLogs", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
    }

    [Fact]
    public void EngineLogsSurviveBeforeConsoleCreationAndMarshalConcurrentMessagesWithSeverity()
    {
        engine.ConsoleAutoConfig = false;
        var events = new List<EngineLogEntry>();
        engine.Logged += events.Add;
        engine.Log("before opening", "host");
        Parallel.For(0, 48, i => engine.Log("worker " + i, "loader"));
        engine.LogWarning("warning test");
        engine.LogError("recoverable test");
        Assert.Null(typeof(BaseEngine).GetField("developerConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine));
        DrainLogs();
        Assert.Equal(51, events.Count);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("before opening") && l.Kind == ConsoleLineKind.Text);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("warning test") && l.Kind == ConsoleLineKind.Warning);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("recoverable test") && l.Kind == ConsoleLineKind.Error);
        DrainLogs();
        Assert.Equal(51, events.Count);
    }

    [Fact]
    public void ScriptLoggingAndScriptFaultsReachTheConsoleWithoutStoppingOtherScopes()
    {
        ConsoleForTest();
        var script = ScriptEntity("function Emit() engine.call('log', 'script info'); engine.call('log_warning', 'script warn'); engine.call('log_error', 'script error'); return 7 end");
        Assert.Equal(7, script.CallFunction("Emit").AsNumber());
        Assert.Null(script.LastError);
        var broken = ScriptEntity("function Think() engine.call('unknown_log_api') end");
        TickScript(broken);
        DrainLogs();
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning && l.Text.Contains("script warn"));
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Error && l.Text.Contains("script error"));
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Error && l.Text.Contains("unknown_log_api"));
        Assert.False(broken.Enabled);
        Assert.True(script.Enabled);
    }

    [Fact]
    public void RebuildingAScriptSnapshotDoesNotDuplicateLoggedHostEffects()
    {
        ConsoleForTest();
        var scope = ScriptEntity("function Value() return 1 end");
        using var session = new ScriptSession(engine.Scripts.Languages.Get("lua"), engine.Scripts.CreateApi(scope));
        session.Execute("engine.call('log_warning', 'logged exactly once')", "test/logging.lua");
        using var restored = ScriptSession.Restore(session.CaptureSnapshot(), engine.Scripts.Languages, engine.Scripts.CreateApi(scope));
        DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Text.Contains("logged exactly once"));
    }

    [Fact]
    public void PointConsoleCanReceiveEntityOutputsAndLoadFromAPackagedLevel()
    {
        ConsoleForTest();
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"point_console","Properties":{"targetname":"stage_log","message":"encounter started","severity":"Warning"}}"""));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var sink = engine.Entities.OfType<PointConsole>().Single();
        sink.NotifySpawn();
        sink.PostSpawn();
        var timer = new LogicalTimer();
        timer.OnTimer += _ => sink.Print();
        int emitted = 0;
        sink.OnLogged += _ => emitted++;
        timer.FireTimer();
        sink.Disable();
        timer.FireTimer();
        DrainLogs();
        Assert.Equal(1, emitted);
        Assert.Single(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning && l.Text.Contains("[stage_log] encounter started"));
        fixture["entities/entities.json"][0]!["Properties"]!["severity"] = "Bogus";
        using var invalid = LevelPackageTests.Archive(fixture);
        Assert.Throws<System.IO.InvalidDataException>(() => LevelPackage.Read(invalid).ValidateForRuntime());
    }

    public sealed class FullPoolSpawner : LogicalEntity
    {
        internal bool Attempted;
        internal bool ContinuedAfterFailure;
        protected override void OnFrame()
        {
            Attempted = true;
            Engine.Entities.Create<LogicalTimer>();
            ContinuedAfterFailure = true;
        }
    }

    [Fact]
    public void FullEntityPoolRejectsAllocationsWithWarningsAndKeepsControllerCallbacksNonfatal()
    {
        ConsoleForTest();
        while (engine.Entities.Count < Consts.MAX_ENTITIES)
            engine.Entities.Create<LogicalTimer>();
        Assert.False(engine.Entities.TryCreate<LogicalTimer>(out var missing));
        Assert.Null(missing);
        Assert.Throws<EntityCapacityException>(() => engine.Entities.Create<LogicalTimer>());
        var spawner = new FullPoolSpawner();
        spawner.DoFrame();
        Assert.True(spawner.Attempted);
        Assert.False(spawner.ContinuedAfterFailure);
        DrainLogs();
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning && l.Text.Contains("entity list is full"));
        Assert.Equal(Consts.MAX_ENTITIES, engine.Entities.Count);
        engine.Entities.Remove(engine.Entities.OfType<LogicalTimer>().First());
        Assert.True(engine.Entities.TryCreate<LogicalTimer>(out var created));
        Assert.NotNull(created);
        Assert.Equal(Consts.MAX_ENTITIES, engine.Entities.Count);
    }

    [Fact]
    public void DiagnosticFloodsAreBoundedAndReportedWithoutBlockingConsoleCommands()
    {
        ConsoleForTest();
        for (int i = 0; i < 5000; i++)
            engine.Log("flood " + i);
        DrainLogs();
        Assert.Equal(4096, engine.Console.Lines.Count);
        Assert.Contains(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning && l.Text.Contains("904 messages"));
        Execute(engine.Console, "echo responsive");
        Assert.Equal("responsive", engine.Console.Lines[^1].Text);
    }
}
