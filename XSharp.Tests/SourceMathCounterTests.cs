using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private MathCounter SpawnCounter(float min, float max, float initial)
    {
        var counter = engine.Entities.Create<MathCounter>(new
        {
            MinValue = min, MaxValue = max, InitialValue = initial
        }).Target;
        counter.TargetName = "counter";
        counter.Spawn();
        counter.NotifySpawn();
        counter.PostSpawn();
        return counter;
    }

    [Fact]
    public void SourceCounterSwapsReversedBoundsAndSupportsAnUnboundedZeroPair()
    {
        var counter = SpawnCounter(10, -2, 24);
        Assert.Equal((-2f, 10f, 10f), (counter.MinValue, counter.MaxValue, counter.Value));
        counter.MinValue = counter.MaxValue = 0;
        int hits = 0;
        counter.OnHitMax += _ => hits++;
        counter.OnHitMin += _ => hits++;
        Assert.Equal(-500, counter.SetValueNoFire(-500));
        Assert.Equal(200, counter.Add(700));
        Assert.Equal(0, hits);
    }

    [Fact]
    public void SourceCounterPublishesEachUpdateButOnlyFiresOnFirstContactWithEachLimit()
    {
        var counter = SpawnCounter(0, 3, 0);
        var events = new List<string>();
        counter.OnHitMax += _ => events.Add("max");
        counter.OnHitMin += _ => events.Add("min");
        counter.OutValue += (_, value) => events.Add(value.ToString());
        counter.Subtract(1);
        counter.SetValue(0);
        counter.Add(4);
        counter.Increment();
        counter.SetValueNoFire(1);
        counter.Add(2);
        counter.Decrement();
        counter.Increment();
        Assert.Equal(new[] { "min", "0", "0", "max", "3", "3", "3", "2", "max", "3" }, events);
    }

    [Fact]
    public void SourceCounterLimitInputsApplyWhileDisabledAndCheckTheRawValueBeforeClamping()
    {
        var counter = SpawnCounter(0, 8, 5);
        var events = new List<string>();
        counter.OnHitMax += _ => events.Add("max");
        counter.OnHitMin += _ => events.Add("min");
        counter.OutValue += (_, value) => events.Add(value.ToString());
        counter.Disable();
        counter.Add(1);
        counter.SetValueNoFire(4);
        Assert.Equal(5, counter.Value);
        engine.EntityOutputs.FireTextInput("counter", "SetHitMin", "9");
        Assert.Equal((9f, 9f, 9f), (counter.MinValue, counter.MaxValue, counter.Value));
        engine.EntityOutputs.FireTextInput("counter", "SetHitMax", "3");
        Assert.Equal((3f, 3f, 3f), (counter.MinValue, counter.MaxValue, counter.Value));
        engine.EntityOutputs.FireTextInput("counter", "SetHitMin", "3");
        Assert.Equal(new[] { "min", "9", "max", "3", "min", "3" }, events);
    }

    [Fact]
    public void SourceCounterDivideByZeroKeepsAndReemitsValueWithoutPoisoningTheQueue()
    {
        ConsoleForTest();
        var counter = SpawnCounter(-10, 10, 5);
        var events = new List<float>();
        counter.OutValue += (_, value) => events.Add(value);
        counter.Divide(0);
        counter.Divide(-0f);
        counter.Multiply(float.MaxValue);
        counter.Divide(2);
        Assert.Equal(new[] { 5f, 5f, 2.5f }, events);
        DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Text.Contains("zero"));
        Assert.Single(engine.Console.Lines, l => l.Text.Contains("nonfinite"));
    }

    [Fact]
    public void SourceCounterDelayedQueryReturnsToOriginalCallerEvenAfterSaveAndKeepsLegacyOutput()
    {
        var counter = SpawnCounter(0, 10, 6);
        var requester = OutputEntity<MathCounter>("requester");
        var cause = OutputEntity<LogicalTimer>("cause");
        var probe = OutputEntity<EntityValueProbe>("probe");
        var legacy = OutputEntity<EntityValueProbe>("legacy");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "counter", "OnGetValue", "!caller", "SetValue", Delay: 0.5, Once: true),
            new(Guid.NewGuid(), "counter", "OnGetValue", "probe", "Receive", "!activator", 0.5),
            new(Guid.NewGuid(), "counter", "OutGetValue", "legacy", "Receive", "!caller", 0.5)]);
        io.Bind();
        counter.Disable();
        io.FireTextInput(new EntityIOContext(requester, cause, requester), "counter", "GetValue");
        Assert.Equal(3, io.PendingCount);
        io.Restore(io.Capture());
        counter.Enable();
        counter.SetValueNoFire(8);
        OutputFrame(30);
        io.Drain();
        Assert.Equal(6, requester.Value);
        Assert.Same(cause, probe.Received);
        Assert.Same(requester, probe.ReceivedContext.Caller);
        Assert.Same(counter, legacy.Received);
        io.FireTextInput(new EntityIOContext(cause, cause, cause), "counter", "GetValue");
        Assert.Equal(2, io.PendingCount);
        Assert.Equal(1, io.CancelEvents(cause));
        Assert.Equal(1, io.CancelEvents(counter));
    }

    [Fact]
    public void SourceCounterHitLatchSurvivesBinaryRestoreAndRearmsOnTheNextSpawn()
    {
        var counter = SpawnCounter(0, 2, 0);
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "counter", "OnHitMax", "sink", "Increment", "1")]);
        io.Bind();
        counter.SetValue(2);
        counter.SetValueNoFire(0);
        string queue = io.Capture();
        int index = counter.Index, target = sink.Index;
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        io.Reset();
        using (var reader = new EngineBinarySerializer(new MemoryStream(bytes.ToArray())))
        {
            engine.Entities.Deserialize(reader);
            reader.Resolve();
        }
        io.Restore(queue);
        var restored = Assert.IsType<MathCounter>(engine.Entities[index]);
        var recipient = Assert.IsType<LogicalTimer>(engine.Entities[target]);
        restored.SetValue(2);
        io.Drain();
        Assert.Equal(1, recipient.TickCounter);
        restored.Spawn();
        restored.NotifySpawn();
        restored.PostSpawn();
        restored.SetValue(2);
        io.Drain();
        Assert.Equal(2, recipient.TickCounter);
    }

    [Fact]
    public void SourceCounterPackageReadsSourceKeysWithoutDuplicatingTheEditorProperties()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""
            {"ClassName":"math_counter","Properties":{"targetname":"score","startvalue":6.5,"max":12,"min":3,"StartDisabled":true}}
            """));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var counter = Assert.Single(engine.Entities.OfType<MathCounter>());
        counter.NotifySpawn();
        counter.PostSpawn();
        Assert.False(counter.Enabled);
        Assert.Equal((3f, 12f, 6.5f), (counter.MinValue, counter.MaxValue, counter.GetValue()));
        Assert.Equal(6.5f, counter.Increment());
        counter.Enable();
        Assert.True(engine.EntityOutputs.AddOutput(counter, "max 7"));
        Assert.Equal(7, counter.Increment());
        var schema = EntitySchema.Describe("math_counter", typeof(MathCounter));
        Assert.Contains(schema.Properties, p => p.Name == "InitialValue");
        Assert.DoesNotContain(schema.Properties, p => p.Name == "startvalue");
        Assert.Contains(schema.Outputs, o => o.Name == "OnGetValue");
        Assert.Contains(schema.Inputs, i => i.Name == "SetHitMin");
    }

    [Fact]
    public void SourceCounterSpawnRestoresAuthoredInitialValueWithoutNotifyingWiredInputs()
    {
        var counter = SpawnCounter(-2, 7, 3);
        counter.InitialValue = 6;
        counter.SetValue(4);
        int emitted = 0;
        counter.OutValue += (_, _) => emitted++;
        counter.Spawn();
        counter.NotifySpawn();
        counter.PostSpawn();
        Assert.Equal(3, counter.Value);
        Assert.Equal(0, emitted);
    }

    [Fact]
    public void SourceCounterRepliesNeverRetargetAReusedRequesterSlot()
    {
        var counter = SpawnCounter(0, 10, 6);
        var requester = OutputEntity<MathCounter>("requester");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(counter, "OnGetValue !caller:SetValue::0.5:-1"));
        io.FireTextInput(new EntityIOContext(requester, requester, requester), "counter", "GetValue");
        Assert.Equal(1, io.PendingCount);
        int index = requester.Index;
        engine.Entities.Remove(requester);
        var replacement = OutputEntity<MathCounter>("requester");
        Assert.Equal(index, replacement.Index);
        io.Bind();
        io.Restore(io.Capture());
        OutputFrame(30);
        io.Drain();
        Assert.Equal(0, replacement.Value);
        io.FireTextInput(new EntityIOContext(replacement, replacement, replacement), "counter", "GetValue");
        OutputFrame(60);
        io.Drain();
        Assert.Equal(6, replacement.Value);
    }
}
