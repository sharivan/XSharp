using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void MapLifecycleClassesCanBeAuthoredInLevelPackages()
    {
        var fixture = LevelPackageTests.Fixture();
        var list = fixture["entities/entities.json"].AsArray();
        list.Add(JsonNode.Parse("""{"ClassName":"env_global","Properties":{"GlobalState":"power","InitializeOnSpawn":true,"InitialState":1,"Counter":7}}"""));
        list.Add(JsonNode.Parse("""{"ClassName":"logic_auto","Properties":{"GlobalState":"power","FireOnce":true}}"""));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var gate = Assert.Single(engine.Entities.OfType<EnvironmentGlobal>());
        var auto = Assert.Single(engine.Entities.OfType<LogicalAuto>());
        gate.NotifySpawn(); gate.PostSpawn();
        auto.NotifySpawn(); auto.PostSpawn();
        Assert.Equal(new GlobalEntry(GlobalStatus.On, 7), engine.LevelOutputs.GetGlobal("power"));
        Assert.True(auto.FireOnce);
        Assert.Equal("power", auto.GlobalState);
        MapLifecycleTick(auto, 12);
        Assert.True(auto.MarkedToRemove);
    }

    private void MapLifecycleTick(LogicalAuto auto, long frame)
    {
        OutputFrame(frame);
        auto.PreThink(); auto.DoFrame(); auto.PostThink();
        engine.EntityOutputs.Drain();
    }

    [Theory]
    [InlineData(null, MapLoadReason.NewGame)]
    [InlineData("a", MapLoadReason.NewGame)]
    [InlineData("b", MapLoadReason.Transition)]
    public void MapLifecycleDispatchesReasonBeforeGenericWithNullActivator(string? previous, MapLoadReason reason)
    {
        if (previous != null) engine.BeginMapIO(previous);
        engine.BeginMapIO("a");
        var auto = OutputEntity<LogicalAuto>("auto");
        var sink = OutputEntity<MathCounter>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "auto", "OnNewGame", "sink", "SetValue", "1"),
            new(Guid.NewGuid(), "auto", "OnMapTransition", "sink", "SetValue", "2"),
            new(Guid.NewGuid(), "auto", "OnMapSpawn", "sink", "Add", "4")
        ]);
        io.Bind();
        var seen = new List<(float Value, EntityIOContext Context)>();
        sink.OutValue += (_, value) => seen.Add((value, io.CurrentContext));
        MapLifecycleTick(auto, 11);
        Assert.Empty(seen);
        io.RunWithContext(new(sink, sink, sink), () => MapLifecycleTick(auto, 12));
        MapLifecycleTick(auto, 13);
        float expected = reason == MapLoadReason.NewGame ? 1 : 2;
        Assert.Equal(new[] { expected, expected + 4 }, seen.Select(e => e.Value));
        Assert.All(seen, e =>
        {
            Assert.Same(auto, e.Context.Caller);
            Assert.Null(e.Context.Activator);
            Assert.Same(sink, e.Context.Self);
        });
        Assert.Equal(default, io.CurrentContext);
    }

    [Fact]
    public void MapLifecycleChecksGlobalAtDeadlineAndOnlyConsumesFireOnceWhenFired()
    {
        var auto = OutputEntity<LogicalAuto>("auto");
        auto.FireOnce = true;
        auto.GlobalState = "power";
        var gate = MapLifecycleGate("power");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "auto", "OnMapSpawn", "sink", "Increment", "1", Delay: 0.1)]);
        io.Bind();
        MapLifecycleTick(auto, 12);
        Assert.False(auto.MarkedToRemove);
        gate.TurnOn();
        MapLifecycleTick(auto, 13);
        Assert.Equal(0, io.PendingCount);
        auto.Activate(MapLoadReason.NewGame);
        gate.Remove(); gate.Toggle();
        MapLifecycleTick(auto, 25);
        Assert.False(auto.MarkedToRemove);
        auto.Activate(MapLoadReason.NewGame);
        gate.TurnOn();
        MapLifecycleTick(auto, 37);
        Assert.True(auto.MarkedToRemove);
        Assert.Equal(1, io.PendingCount);
        OutputFrame(42); io.Drain(); Assert.Equal(0, sink.TickCounter);
        OutputFrame(43); io.Drain(); Assert.Equal(1, sink.TickCounter);
    }

    private EnvironmentGlobal MapLifecycleGate(string name, bool init = false, GlobalStatus state = GlobalStatus.Off, int counter = 0)
    {
        var gate = engine.Entities.Create<EnvironmentGlobal>(new
        {
            TargetName = "gate", GlobalState = name, InitializeOnSpawn = init, InitialState = state, Counter = counter
        }).Target;
        gate.Spawn(); gate.NotifySpawn(); gate.PostSpawn();
        return gate;
    }

    [Fact]
    public void MapLifecycleGlobalSurvivesMapChangesAndInitializesCounterIndependently()
    {
        var io = engine.EntityOutputs;
        var gate = MapLifecycleGate("state", counter: 5);
        Assert.False(io.Globals.ContainsKey("state"));
        gate.Toggle();
        gate.AddToCounter(-2);
        gate.TurnOff();
        io.Reset();
        io.Configure([]);
        var other = MapLifecycleGate("state", true, GlobalStatus.On);
        Assert.Equal(new GlobalEntry(GlobalStatus.Off, -2), io.GetGlobal("state"));
        other.TurnOn();
        MapLifecycleGate("state", true, GlobalStatus.Dead, 8);
        Assert.Equal(new GlobalEntry(GlobalStatus.On, 8), io.GetGlobal("state"));
        gate.Remove();
        other.Toggle();
        other.AddToCounter(2);
        Assert.Equal(new GlobalEntry(GlobalStatus.Dead, 10), io.GetGlobal("state"));
        Assert.False(other.MarkedToRemove);
        Assert.True(MapLifecycleGate(" ").MarkedToRemove);
    }

    [Fact]
    public void MapLifecycleGlobalCounterForwardsNumberAndActivatorAndRestoresWithoutConnections()
    {
        var gate = MapLifecycleGate("score");
        var sink = OutputEntity<MathCounter>("sink");
        var io = engine.EntityOutputs;
        var legacy = JsonNode.Parse(io.Capture()).AsObject();
        legacy.Remove("Globals");
        gate.GetCounter();
        Assert.Equal(new GlobalEntry(GlobalStatus.On, 0), io.GetGlobal("score"));
        gate.SetCounter(19);
        var snapshot = io.Capture();
        Assert.True(io.HasState);
        gate.TurnOff();
        io.Restore(snapshot);
        Assert.Equal(new GlobalEntry(GlobalStatus.On, 19), io.GetGlobal("score"));
        io.Configure([new(Guid.NewGuid(), "gate", "Counter", "sink", "SetValue")]);
        io.Bind();
        EntityIOContext ctx = default;
        sink.OutValue += (_, _) => ctx = io.CurrentContext;
        io.FireTextInput(new EntityIOContext(sink, sink, sink), "gate", "AddToCounter", "4");
        io.FireTextInput(new EntityIOContext(sink, sink, sink), "gate", "GetCounter");
        io.Drain();
        Assert.Equal(23, sink.Value);
        Assert.Same(sink, ctx.Activator);
        Assert.Same(gate, ctx.Caller);
        io.Restore(legacy.ToJsonString());
        Assert.Empty(io.Globals);
    }

    [Theory]
    [InlineData(MapRound.NewMap, "new-map")]
    [InlineData(MapRound.NewRound, "round")]
    [InlineData(MapRound.None, "")]
    public void MapLifecycleBackgroundAndRoundsRespectLayoutClockRebase(MapRound round, string suffix)
    {
        var auto = OutputEntity<LogicalAuto>("auto");
        List<string> seen = [];
        auto.OnBackgroundMap += _ => seen.Add("background");
        auto.OnMapSpawn += _ => seen.Add("map");
        auto.OnMultiNewMap += _ => seen.Add("new-map");
        auto.OnMultiNewRound += _ => seen.Add("round");
        auto.Activate(MapLoadReason.Background, round);
        auto.OnLayoutClockChanged(5, 100);
        MapLifecycleTick(auto, 106);
        Assert.Empty(seen);
        MapLifecycleTick(auto, 107);
        Assert.Equal(suffix == "" ? "background,map" : "background,map," + suffix, string.Join(",", seen));
    }

    [Fact]
    public void MapLifecycleRestoresPendingActivationExactlyButUserLoadRearmsLiveEmitters()
    {
        var auto = OutputEntity<LogicalAuto>("auto");
        int index = auto.Index;
        OutputFrame(6);
        using var memory = new MemoryStream();
        using (var writer = new EngineBinarySerializer(memory)) engine.Entities.Serialize(writer);
        using (var copy = new MemoryStream(memory.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        auto = Assert.IsType<LogicalAuto>(engine.Entities[index]);
        List<string> seen = [];
        auto.OnNewGame += _ => seen.Add("new");
        auto.OnLoadGame += _ => seen.Add("load");
        auto.OnMapSpawn += _ => seen.Add("map");
        MapLifecycleTick(auto, 11);
        Assert.Empty(seen);
        MapLifecycleTick(auto, 12);
        Assert.Equal("new,map", string.Join(",", seen));
        engine.NotifyUserStateLoaded();
        MapLifecycleTick(auto, 23);
        Assert.Equal(2, seen.Count);
        MapLifecycleTick(auto, 24);
        MapLifecycleTick(auto, 25);
        Assert.Equal("new,map,load,map", string.Join(",", seen));
    }

    [Fact]
    public void MapLifecycleSnapshotRestoresLoadReasonAndRejectsMalformedGlobalsBeforeReplacingCurrentState()
    {
        engine.BeginMapIO("a");
        engine.BeginMapIO("b");
        MapLifecycleGate("power", true, GlobalStatus.On, 8);
        var io = engine.LevelOutputs;
        string state = io.Capture();
        engine.BeginMapIO("b");
        Assert.Equal(MapLoadReason.NewGame, engine.CurrentMapLoadReason);
        io.Restore(state);
        Assert.Equal(MapLoadReason.Transition, engine.CurrentMapLoadReason);
        var invalid = JsonNode.Parse(state)!;
        invalid["Globals"]!["power"]!["State"] = 99;
        Assert.Throws<InvalidDataException>(() => io.Restore(invalid.ToJsonString()));
        Assert.Equal(new GlobalEntry(GlobalStatus.On, 8), io.GetGlobal("power"));
    }
}
