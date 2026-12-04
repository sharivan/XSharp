using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Math.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0f, 0f)] [InlineData(3f, -4f)] [InlineData(1.25f, -2.5f)]
    public void VectorIoStateRoundTripsBothComponentsWithoutARenderer(float x, float y)
    {
        using var bytes = new MemoryStream();
        using (var writer = new XSharp.Serialization.BinarySerializer(bytes)) writer.WriteObject(new Vector2(x, y));
        using var copy = new MemoryStream(bytes.ToArray());
        using var reader = new XSharp.Serialization.BinarySerializer(copy);
        var restored = Assert.IsType<Vector2>(reader.ReadObject()); reader.Resolve();
        Assert.Equal(BitConverter.SingleToInt32Bits(x), BitConverter.SingleToInt32Bits(restored.X));
        Assert.Equal(BitConverter.SingleToInt32Bits(y), BitConverter.SingleToInt32Bits(restored.Y));
    }

    private static void TickLine(LogicalLineTo line) => typeof(LogicalLineTo)
        .GetMethod("OnPostThink", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(line, null);

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void LineVectorPointsFromSourceToDestinationAndDetectsEqualDistanceTurns(bool equalDistance)
    {
        var start = OutputEntity<LogicalTimer>("start"); var end = OutputEntity<LogicalTimer>("end");
        end.Origin = (3, 4);
        var line = engine.Entities.Create<LogicalLineTo>(new { StartEntity = start, EndEntity = end }).Target;
        line.Spawn(); line.NotifySpawn(); line.PostSpawn();
        int vectors = 0, distances = 0; Vector2 observed = default;
        line.OnChangeVector += (_, value) => { vectors++; observed = value; };
        line.OnChangeDistance += (_, _) => distances++;
        end.Origin = equalDistance ? (-3, 4) : (6, 8);
        OutputFrame(1); TickLine(line);
        Assert.Equal(1, vectors); Assert.Equal(equalDistance ? 0 : 1, distances);
        Assert.Equal(equalDistance ? -3 : 6, observed.X); Assert.Equal(equalDistance ? 4 : 8, observed.Y);
    }

    [Fact]
    public void NativeLineOutputRepeatsWithSelfActivatorAndTypedVectorPayload()
    {
        var end = OutputEntity<LogicalTimer>("end"); end.Origin = (6, 8);
        var line = OutputEntity<LogicalLineTo>("line"); line.EndEntity = end;
        var sink = OutputEntity<LineVectorProbe>("sink"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "line", "Line", "sink", "Receive")]); io.Bind();
        for (int i = 1; i <= 3; i++) { OutputFrame(i); TickLine(line); io.Drain(); }
        Assert.Equal(3, sink.Count); Assert.Equal(6, sink.Value.X); Assert.Equal(8, sink.Value.Y);
        Assert.Same(line, sink.Context.Activator); Assert.Same(line, sink.Context.Caller);
    }

    [Fact]
    public void SourceLineClassNameCanBeLoadedFromALevelAlongsideTheExistingClassName()
    {
        var fixture = LevelPackageTests.Fixture();
        foreach (string name in new[] { "logic_lineto", "logic_line_to" })
            fixture["entities/entities.json"].AsArray().Add(new JsonObject { ["ClassName"] = name, ["Properties"] = new JsonObject() });
        using var archive = LevelPackageTests.Archive(fixture); var package = LevelPackage.Read(archive);
        package.ValidateForRuntime(); foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        Assert.Equal(2, engine.Entities.OfType<LogicalLineTo>().Count());
    }

    [Fact]
    public void LineNullSourceUsesItsOwnOriginAndSamplesOnlyOncePerFrame()
    {
        var end = OutputEntity<LogicalTimer>("end"); end.Origin = (16, 28);
        var line = OutputEntity<LogicalLineTo>("line"); line.Origin = (10, 20); line.EndEntity = end;
        Vector2 observed = default; int count = 0;
        line.Line += (_, value) => { count++; observed = value; };
        OutputFrame(1); TickLine(line); TickLine(line);
        Assert.Equal(1, count); Assert.Equal(6, observed.X); Assert.Equal(8, observed.Y);
        line.Disable(); OutputFrame(2); TickLine(line); Assert.Equal(1, count);
        line.Enable(); OutputFrame(3); TickLine(line); Assert.Equal(2, count);
    }

    [Fact]
    public void LostLineHandleEmitsZeroAndSleepsWithoutFollowingAReusedSlot()
    {
        var end = OutputEntity<LogicalTimer>("end"); end.Origin = (6, 8);
        var line = OutputEntity<LogicalLineTo>("line"); line.EndEntity = end;
        var values = new List<Vector2>(); line.Line += (_, value) => values.Add(value);
        OutputFrame(1); TickLine(line);
        int slot = end.Index; end.Kill(); engine.Entities.Remove(end);
        var replacement = OutputEntity<LogicalTimer>("end"); replacement.Origin = (12, 16);
        Assert.Equal(slot, replacement.Index);
        OutputFrame(2); TickLine(line); Assert.Equal(2, values.Count); Assert.Equal(Vector2.Zero, values[^1]);
        OutputFrame(601); TickLine(line); Assert.Equal(2, values.Count);
        OutputFrame(602); TickLine(line); Assert.Equal(3, values.Count); Assert.Equal(Vector2.Zero, values[^1]);
        line.SetEndEntity(replacement); OutputFrame(603); TickLine(line);
        Assert.Equal(4, values.Count); Assert.Equal(12, values[^1].X); Assert.Equal(16, values[^1].Y);
    }

    [Fact]
    public void LineOutputsOwnTheirContextInsteadOfInheritingAnUnrelatedInput()
    {
        var line = OutputEntity<LogicalLineTo>("line"); var other = OutputEntity<LogicalTimer>("other");
        var sink = OutputEntity<LineVectorProbe>("sink"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "line", "Line", "sink", "Receive")]); io.Bind();
        var outer = new EntityIOContext(other, other, other);
        io.RunWithContext(outer, () => { OutputFrame(1); TickLine(line); Assert.Equal(outer, io.CurrentContext); }); io.Drain();
        Assert.Equal(1, sink.Count); Assert.Equal(Vector2.Zero, sink.Value);
        Assert.Same(line, sink.Context.Activator); Assert.Same(line, sink.Context.Caller);
        Assert.Equal(default, io.CurrentContext);
    }

    [Fact]
    public void LineCadenceAndChangeCachesContinueThroughBinaryEntityAndIoRestore()
    {
        var end = OutputEntity<LogicalTimer>("end"); end.Origin = (6, 8);
        var line = OutputEntity<LogicalLineTo>("line"); line.EndEntity = end;
        OutputFrame(1); TickLine(line);
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "line", "Line", "sink", "Receive")]); io.Bind();
        int id = line.Index; string state = io.Capture(); using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        io.Reset();
        using (var copy = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(state); line = Assert.IsType<LogicalLineTo>(engine.Entities[id]);
        var sink = OutputEntity<LineVectorProbe>("sink"); int changes = 0;
        line.OnChangeDistance += (_, _) => changes++; line.OnChangeVector += (_, _) => changes++;
        TickLine(line); io.Drain(); Assert.Equal(0, sink.Count);
        OutputFrame(2); TickLine(line); io.Drain();
        Assert.Equal(1, sink.Count); Assert.Equal(0, changes);
        Assert.Equal(6, sink.Value.X); Assert.Equal(8, sink.Value.Y);
    }

    [Fact]
    public void LineDoesNotSubtractPositionsFromDifferentLayouts()
    {
        PrepareMenuHost();
        var end = OutputEntity<LogicalTimer>("end"); end.Origin = (6, 8);
        var line = OutputEntity<LogicalLineTo>("line"); line.EndEntity = end;
        engine.Stage.CreateLayout("other").Attach(end);
        Vector2 observed = new(99, 99); line.Line += (_, value) => observed = value;
        OutputFrame(1); TickLine(line); Assert.Equal(Vector2.Zero, observed);
    }

    [Fact]
    public void LostLineRetryDeadlineRebasesWhenMovedToALayoutClock()
    {
        PrepareMenuHost();
        var end = OutputEntity<LogicalTimer>("end");
        var line = OutputEntity<LogicalLineTo>("line"); line.EndEntity = end;
        int samples = 0; line.Line += (_, _) => samples++;
        end.Kill(); OutputFrame(100); TickLine(line); Assert.Equal(1, samples);
        var menu = engine.Stage.CreateLayout("line-clock"); menu.Attach(line);
        typeof(XSharp.Engine.Stages.MenuLayout).GetProperty("Frame")!.SetValue(menu, 599L);
        engine.WithEntityOutputs(menu.Outputs, () => TickLine(line)); Assert.Equal(1, samples);
        typeof(XSharp.Engine.Stages.MenuLayout).GetProperty("Frame")!.SetValue(menu, 600L);
        engine.WithEntityOutputs(menu.Outputs, () => TickLine(line)); Assert.Equal(2, samples);
    }
}

public sealed class LineVectorProbe : LogicalEntity
{
    public int Count { get; private set; }
    public Vector2 Value { get; private set; }
    public EntityIOContext Context { get; private set; }
    [Input] public void Receive(Vector2 value) { Count++; Value = value; Context = Engine.EntityOutputs.CurrentContext; }
}
