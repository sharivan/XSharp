using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(-7.5f, "OnLessThan")]
    [InlineData(2.25f, "OnEqualTo")]
    [InlineData(42, "OnGreaterThan")]
    public void SourceComparisonRoutesTheSampleToTheCorrectOutputsInOrder(float input, string expected)
    {
        var compare = OutputEntity<LogicalCompare>("compare");
        var sink = OutputEntity<MathCounter>("sink");
        var different = OutputEntity<MathCounter>("different");
        var events = new List<(string Name, float Value)>();
        sink.OutValue += (_, value) => events.Add((expected, value));
        different.OutValue += (_, value) => events.Add(("OnNotEqualTo", value));
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "compare", expected, "sink", "SetValue"),
            new(Guid.NewGuid(), "compare", "OnNotEqualTo", "different", "SetValue")
        ]);
        io.Bind();
        sink.MinValue = different.MinValue = -100;
        compare.SetCompareValue(2.25f);
        compare.SetValue(input);
        Assert.Empty(events);
        Assert.Equal(0, io.PendingCount);
        compare.Compare();
        io.Drain();
        if (expected == "OnEqualTo")
            Assert.Equal(new[] { (expected, input) }, events);
        else
            Assert.Equal(new[] { ("OnNotEqualTo", input), (expected, input) }, events);
    }

    [Fact]
    public void SourceComparisonSupportsIntegerMultiCompareInTheMapSchema()
    {
        var schema = Assert.Single(EntitySchema.Classes(), c => c.ClassName == "logic_multicompare");
        Assert.Contains(schema.Properties, p => p.Name == "IntegerValue");
        Assert.Contains(schema.Properties, p => p.Name == "ShouldCompareToValue");
        Assert.Contains(schema.Inputs, i => i.Name == "InputValue");
        Assert.Contains(schema.Inputs, i => i.Name == "CompareValues");
        Assert.Contains(schema.Outputs, o => o.Name == "OnEqual");
        Assert.Contains(schema.Outputs, o => o.Name == "OnNotEqual");
    }

    [Fact]
    public void SourceComparisonRetainsOriginalSampleAcrossCallbacksAndDelayedCaseRouting()
    {
        OutputFrame(0);
        var compare = OutputEntity<LogicalCompare>("compare");
        var router = OutputEntity<LogicalCase>("router");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        router.Case01 = "12.5";
        var callbacks = new List<string>();
        compare.OnNotEqualTo += c => { callbacks.Add("different"); c.SetValue(-99); };
        compare.OnGreaterThan += _ => callbacks.Add("greater");
        io.Configure([
            new(Guid.NewGuid(), "compare", "OnGreaterThan", "router", "InValue", Delay: .5),
            new(Guid.NewGuid(), "router", "OnCase01", "sink", "ReceiveText", "matched")
        ]);
        io.Bind();
        io.FireTextInput(new(sink, sink, sink), "compare", "SetValueCompare", "12.5");
        Assert.Equal(new[] { "different", "greater" }, callbacks);
        Assert.Equal(-99, compare.Value);
        OutputFrame(29);
        io.Drain();
        Assert.Null(sink.Text);
        OutputFrame(30);
        io.Drain();
        Assert.Equal("matched", sink.Text);
        Assert.Same(sink, sink.ReceivedContext.Activator);
        Assert.Same(router, sink.ReceivedContext.Caller);
    }

    [Fact]
    public void SourceComparisonRuntimeInitialValueChangesTheLiveSampleWithoutFiring()
    {
        var compare = OutputEntity<LogicalCompare>("compare");
        int calls = 0;
        compare.OnEqualTo += _ => calls++;
        Assert.True(engine.EntityOutputs.AddOutput(compare, "InitialValue 9"));
        Assert.True(engine.EntityOutputs.AddOutput(compare, "CompareValue 9"));
        Assert.Equal(0, calls);
        Assert.Equal(0, compare.Compare());
        Assert.Equal(1, calls);
        compare.Disable();
        Assert.Equal(-2, compare.SetValueCompare(-1));
        compare.Enable();
        Assert.Equal(9, compare.Value);
    }

    [Fact]
    public void SourceComparisonMultiAggregatesConnectionsAndPreservesTheFirstActivator()
    {
        var a = OutputEntity<MathCounter>("a");
        var b = OutputEntity<MathCounter>("b");
        var multi = OutputEntity<LogicalMultiCompare>("multi");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        int equal = 0, different = 0;
        multi.OnEqual += _ => equal++;
        multi.OnNotEqual += _ => different++;
        io.Configure([
            new(Guid.NewGuid(), "a", "OutValue", "multi", "InputValue"),
            new(Guid.NewGuid(), "b", "OutValue", "multi", "InputValue"),
            new(Guid.NewGuid(), "multi", "OnEqual", "sink", "ReceiveText", "equal"),
            new(Guid.NewGuid(), "multi", "OnNotEqual", "sink", "ReceiveText", "different")
        ]);
        io.Bind();
        io.FireTextInput(new(a, a, a), "a", "SetValue", "4.1");
        io.FireTextInput(new(b, b, b), "b", "SetValue", "5.9");
        io.FireTextInput(new(b, b, b), "b", "SetValue", "4.9");
        Assert.Equal((0, 0), (equal, different));
        io.Drain();
        Assert.Equal((1, 0), (equal, different));
        Assert.Equal("equal", sink.Text);
        Assert.Same(a, sink.ReceivedContext.Activator);
        Assert.Same(multi, sink.ReceivedContext.Caller);
        io.FireTextInput(new(b, b, b), "b", "SetValue", "3");
        io.Drain();
        Assert.Equal((1, 1), (equal, different));
        Assert.Equal("different", sink.Text);
        Assert.Same(b, sink.ReceivedContext.Activator);
        a.SetValue(3);
        io.Drain();
        Assert.Equal((2, 1), (equal, different));
        multi.ShouldCompareToValue = true;
        multi.IntegerValue = 7;
        multi.CompareValues();
        Assert.Equal((2, 2), (equal, different));
        multi.IntegerValue = 3;
        multi.CompareValues();
        Assert.Equal((3, 2), (equal, different));
    }

    [Fact]
    public void SourceComparisonMultiKeysByOutputNotByCallerAndRecoversFromCancellation()
    {
        var multi = OutputEntity<LogicalMultiCompare>("multi");
        var sender = OutputEntity<LogicalBranch>("sender");
        var io = engine.EntityOutputs;
        var context = new EntityIOContext(sender, sender, sender, Guid.NewGuid());
        int equal = 0, different = 0;
        multi.OnEqual += _ => equal++;
        multi.OnNotEqual += _ => different++;
        multi.CompareValues();
        Assert.Equal(1, equal);
        io.FireTextInput(context, "multi", "InputValue", "5");
        Assert.Equal(1, io.CancelEvents(multi));
        io.FireTextInput(context, "multi", "InputValue", "  -2 remainder");
        io.FireTextInput(context with { OutputId = Guid.NewGuid() }, "multi", "InputValue", "-3");
        Assert.Equal(1, io.PendingCount);
        io.Drain();
        Assert.Equal(1, different);
        io.AcceptInput(multi, "InputValue", EntityIOValue.FromJson("-3.75"), context);
        io.Drain();
        Assert.Equal(2, equal);
        io.AcceptInput(multi, "InputValue", EntityIOValue.FromJson("true"), context);
        io.AcceptInput(multi, "InputValue", EntityIOValue.FromJson("4294967296"), context);
        io.FireTextInput(context, "multi", "InputValue");
        Assert.Equal(0, io.PendingCount);
        multi.Disable();
        io.FireTextInput(context, "multi", "InputValue", "1");
        multi.Enable();
        multi.CompareValues();
        Assert.Equal((3, 1), (equal, different));
        Assert.Equal(0, io.IsolatedCount);
    }

    [Fact]
    public void SourceComparisonMapLoadsDisabledThresholdsAndSourceIntegerKeysInAnyOrder()
    {
        var fixture = LevelPackageTests.Fixture();
        var entities = fixture["entities/entities.json"].AsArray();
        entities.Add(System.Text.Json.Nodes.JsonNode.Parse("""
            {"ClassName":"logic_compare","Properties":{"targetname":"left","Enabled":false,"CompareValue":7,"InitialValue":7}}
            """));
        entities.Add(System.Text.Json.Nodes.JsonNode.Parse("""
            {"ClassName":"logic_multicompare","Properties":{"targetname":"multi","IntegerValue":7,"ShouldComparetoValue":1}}
            """));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var left = Assert.Single(engine.Entities.OfType<LogicalCompare>());
        var multi = Assert.Single(engine.Entities.OfType<LogicalMultiCompare>());
        left.NotifySpawn();
        left.PostSpawn();
        multi.NotifySpawn();
        multi.PostSpawn();
        Assert.False(left.Enabled);
        left.Enable();
        Assert.Equal(7, left.CompareValue);
        Assert.Equal(0, left.Compare());
        Assert.Equal(7, multi.IntegerValue);
        Assert.True(multi.ShouldCompareToValue);
    }
}
