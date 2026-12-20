using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void SourceLogicCasePublishesAllCaseSlotsToMapsAndTheEditor()
    {
        var schema = Assert.Single(EntitySchema.Classes(), entry => entry.ClassName == "logic_case");
        for (int i = 1; i <= 16; i++)
        {
            Assert.Contains(schema.Properties, p => p.Name == $"Case{i:00}" && p.PropertyType == typeof(string));
            Assert.Contains(schema.Outputs, output => output.Name == $"OnCase{i:00}");
        }
        Assert.Contains(schema.Outputs, output => output.Name == "OnDefault");
        foreach (string name in new[] { "InValue", "PickRandom", "PickRandomShuffle" })
            Assert.Contains(schema.Inputs, input => input.Name == name);
    }

    [Fact]
    public void SourceLogicCaseLegacyRandomAdvancesOnceAndCanReachTrigger16()
    {
        var random = OutputEntity<LogicalRandom>("legacy");
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x010C));
        int hits = 0;
        random.OnTrigger16 += _ => hits++;
        int steps = 0;
        random.Random.Advanced += (_, _) => steps++;
        random.Once = true;
        Assert.Equal(16u, random.Trigger());
        Assert.Equal(1, hits);
        Assert.Equal(0u, random.Trigger());
        Assert.Equal(1, steps);
    }

    private LogicalCase SpawnRouter()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        return OutputEntity<LogicalCase>("router");
    }

    [Fact]
    public void SourceLogicCaseMatchesFirstLabelWithoutTrimmingAndPassesUnmatchedTextAndContext()
    {
        var router = SpawnRouter();
        router.Case01 = "Door";
        router.Case02 = "door";
        router.Case16 = "Exit";
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "router", "OnCase01", "sink", "ReceiveText", "first"),
            new(Guid.NewGuid(), "router", "OnCase02", "sink", "ReceiveText", "duplicate"),
            new(Guid.NewGuid(), "router", "OnCase16", "sink", "ReceiveText", "last"),
            new(Guid.NewGuid(), "router", "OnDefault", "sink", "ReceiveText")
        ]);
        io.Bind();
        void Send(string value)
        {
            io.FireTextInput(new EntityIOContext(sink, sink, sink), "router", "InValue", value);
            io.Drain();
            Assert.Same(sink, sink.ReceivedContext.Activator);
            Assert.Same(router, sink.ReceivedContext.Caller);
        }
        Send("DOOR");
        Assert.Equal("first", sink.Text);
        Send("exit");
        Assert.Equal("last", sink.Text);
        Send(" Door ");
        Assert.Equal(" Door ", sink.Text);
        router.Disable();
        Send("Exit");
        Assert.Equal(" Door ", sink.Text);
    }

    [Fact]
    public void SourceLogicCaseShuffleUsesEachConnectedSlotOnceAndAvoidsRepeatsAcrossRounds()
    {
        var router = SpawnRouter();
        var hits = new List<int>();
        router.OnCase01 += _ => hits.Add(1);
        router.OnCase04 += _ => hits.Add(4);
        router.OnCase16 += _ => hits.Add(16);
        router.Case02 = "not wired";
        for (int i = 0; i < 60; i++)
            router.PickRandomShuffle();
        Assert.Equal(60, hits.Count);
        foreach (int[] round in hits.Chunk(3))
            Assert.Equal(new[] { 1, 4, 16 }, round.Order());
        for (int i = 3; i < hits.Count; i += 3)
            Assert.NotEqual(hits[i - 1], hits[i]);
    }

    [Fact]
    public void SourceLogicCaseSkipsEmptyAndExhaustedConnectionsAndPicksNewRuntimeOutputs()
    {
        var router = SpawnRouter();
        var sink = OutputEntity<MathCounter>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "router", "OnCase16", "sink", "Increment", "1", 0, true)]);
        io.Bind();
        io.FireTextInput("router", "PickRandom");
        io.Drain();
        Assert.Equal(1, sink.Value);
        ushort seed = router.Random.Value;
        router.PickRandom();
        router.PickRandomShuffle();
        Assert.Equal(seed, router.Random.Value);
        Assert.True(io.AddOutput(router, "OnCase09 sink:Add:2:0:-1"));
        router.Disable();
        router.PickRandom();
        router.PickRandomShuffle();
        Assert.Equal(seed, router.Random.Value);
        router.Enable();
        for (int i = 0; i < 5; i++)
        {
            router.PickRandomShuffle();
            router.PickRandom();
            io.Drain();
        }
        Assert.Equal(21, sink.Value);
    }

    [Fact]
    public void SourceLogicCaseLoadsLabelsFromPackagedMapAndHandlesNumericOutputs()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""
            {"ClassName":"logic_case","Properties":{"targetname":"router","Case16":"42"}}
            """));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var router = Assert.Single(engine.Entities.OfType<LogicalCase>());
        router.NotifySpawn();
        router.PostSpawn();
        Assert.Equal("42", router.Case16);
        var sender = OutputEntity<MathCounter>("sender");
        var sink = OutputEntity<MathCounter>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "sender", "OutValue", "router", "InValue"),
            new(Guid.NewGuid(), "router", "OnCase16", "sink", "Increment"),
            new(Guid.NewGuid(), "router", "OnDefault", "sink", "SetValue")
        ]);
        io.Bind();
        sender.SetValue(42);
        io.Drain();
        Assert.Equal(1, sink.Value);
        sender.SetValue(17);
        io.Drain();
        Assert.Equal(17, sink.Value);
    }

    [Fact]
    public void SourceLogicCasePreservesUnmatchedEntityIdentityAcrossDelayedDefault()
    {
        var router = SpawnRouter();
        var sender = OutputEntity<EntityValueProbe>("sender");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var original = OutputEntity<LogicalBranch>("old_name");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "sender", "OnEntity", "router", "InValue"),
            new(Guid.NewGuid(), "router", "OnDefault", "sink", "Receive", Delay: .5)
        ]);
        io.Bind();
        OutputFrame(0);
        sender.Emit(original);
        io.Drain();
        Assert.Equal(1, io.PendingCount);
        original.TargetName = "changed";
        OutputEntity<LogicalBranch>("old_name");
        OutputFrame(30);
        io.Drain();
        Assert.Same(original, sink.Received);
        Assert.Same(router, sink.ReceivedContext.Caller);
    }
}
