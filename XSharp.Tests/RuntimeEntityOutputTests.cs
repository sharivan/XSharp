using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)]
    public void BaseUserOutputChannelsPreserveTheirActivatorAndEmitter(int channel)
    {
        var source = OutputEntity<MathCounter>("source");
        var activator = OutputEntity<LogicalBranch>("activator");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnUser" + channel, "sink", "Receive", "!activator")]);
        io.Bind();
        io.FireTextInput(new EntityIOContext(activator, activator, activator), "source", "FireUser" + channel, "ignored input parameter");
        io.Drain();
        Assert.Same(activator, sink.Received);
        Assert.Same(activator, sink.ReceivedContext.Activator);
        Assert.Same(source, sink.ReceivedContext.Caller);
        Assert.Same(sink, sink.ReceivedContext.Self);
        Assert.Equal(default, io.CurrentContext);
    }

    [Fact]
    public void ChainedUserOutputsUpdateCallerWithoutReplacingTheOriginalActivator()
    {
        var first = OutputEntity<LogicalTimer>("first");
        var second = OutputEntity<MathCounter>("second");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "first", "OnUser1", "second", "FireUser2"),
            new(Guid.NewGuid(), "second", "OnUser2", "sink", "Receive", "!activator")]); io.Bind();
        io.FireTextInput(new EntityIOContext(sink, sink, sink), "first", "FireUser1"); io.Drain();
        Assert.Same(sink, sink.ReceivedContext.Activator);
        Assert.Same(second, sink.ReceivedContext.Caller);
    }

    [Fact]
    public void RuntimeConnectionsBelongToOneOwnerEvenWithSharedNamesAndRenaming()
    {
        var first = OutputEntity<LogicalTimer>("shared");
        var second = OutputEntity<LogicalTimer>("shared");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "shared", "OnUser1", "sink", "Increment", "10")]); io.Bind();
        Assert.True(io.AddOutput(first, "OnUser1 sink:Increment:1:0:-1"));
        first.FireUser1(); second.FireUser1(); io.Drain(); Assert.Equal(21, sink.TickCounter);
        Assert.True(io.AddOutput(first, "targetname renamed")); io.Bind();
        first.FireUser1(); io.Drain(); Assert.Equal(22, sink.TickCounter);
        second.FireUser1(); io.Drain(); Assert.Equal(32, sink.TickCounter);
    }

    [Fact]
    public void OutputQueuePreservesDueTimeAndFifoAcrossRestoreAndNestedDispatch()
    {
        var io = engine.EntityOutputs;
        var counter = OutputEntity<MathCounter>("counter");
        var values = new List<int>();
        void Send(int value, double delay) =>
            io.EnqueueInput("counter", "SetValue", EntityIOValue.FromText(value.ToString()), delay);
        counter.OutValue += (_, value) =>
        {
            values.Add((int)value);
            if (values.Count == 1)
                Send(4, 0);
        };
        Send(5, 1);
        Send(1, 0.25);
        Send(2, 0.5);
        Send(3, 0.5);
        io.Restore(io.Capture());
        OutputFrame(30);
        io.Drain();
        Assert.Equal(new[] { 1, 2, 3, 4 }, values);
        Assert.Equal(1, io.PendingCount);
        OutputFrame(60);
        io.Drain();
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, values);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OutputQueueRejectsAmbiguousOrExhaustedSequenceBeforeReplacingLiveEvents(bool exhausted)
    {
        var io = engine.EntityOutputs;
        var sink = OutputEntity<LogicalTimer>("sink");
        io.EnqueueInput("sink", "Increment", EntityIOValue.FromText("1"), 0);
        io.EnqueueInput("sink", "Increment", EntityIOValue.FromText("2"), 0);
        var invalid = JsonNode.Parse(io.Capture())!;
        if (exhausted)
            invalid["Order"] = long.MaxValue;
        else
            invalid["Pending"]![1]!["Order"] = invalid["Pending"]![0]!["Order"]!.GetValue<long>();
        Assert.Throws<InvalidDataException>(() => io.Restore(invalid.ToJsonString()));
        io.Drain();
        Assert.Equal(3, sink.TickCounter);
    }

    [Fact]
    public void IoSnapshotRejectsConflictingAuthoredTargetsWithoutRedirectingQueuedCalls()
    {
        var io = engine.EntityOutputs;
        var first = OutputEntity<LogicalTimer>("shared");
        var second = OutputEntity<LogicalTimer>("shared");
        var id = Guid.NewGuid();
        io.RegisterEntity(id, first);
        io.RegisterEntity(Guid.NewGuid(), second);
        io.EnqueueInput("@" + id.ToString("N"), "Increment", EntityIOValue.FromText("3"), 0);
        var invalid = JsonNode.Parse(io.Capture())!;
        invalid["Authored"]![1]!["Id"] = id;
        Assert.Throws<InvalidDataException>(() => io.Restore(invalid.ToJsonString()));
        io.Drain();
        Assert.Equal(3, first.TickCounter);
        Assert.Equal(0, second.TickCounter);
    }

    [Theory]
    [InlineData(true, "!self", true)]
    [InlineData(false, "!self", true)]
    [InlineData(false, "", true)]
    [InlineData(true, "!caller", false)]
    public void LegacyQueuedEntityReferenceUsesOriginalCallerOnlyForOldDeliveries(bool useOverride, string selector, bool hasCaller)
    {
        var io = engine.EntityOutputs;
        var source = OutputEntity<LogicalTimer>("source");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var activator = OutputEntity<LogicalBranch>("activator");
        // Reproduce the untyped Pending.Value and connection records from 91a457a6.
        const string callerToken = "00000000000000000000000000000001";
        const string activatorToken = "00000000000000000000000000000002";
        var id = Guid.NewGuid();
        var saved = System.Text.Json.JsonSerializer.Serialize(new
        {
            Connections = new[] { new { Id = id, Source = "source", Output = "OnTimer", Target = "sink",
                Input = "Receive", Parameter = useOverride ? selector : "", Delay = 0.5, Once = false } },
            Pending = new[] { new { Frame = 30, Order = 0, Connection = id, Caller = hasCaller ? callerToken : null,
                Activator = activatorToken, Value = useOverride ? null : System.Text.Json.JsonSerializer.Serialize(selector) } },
            Consumed = Array.Empty<Guid>(),
            Identities = new[] { new { source.Index, Token = callerToken }, new { activator.Index, Token = activatorToken } },
            Order = 1
        });
        io.Restore(saved);
        io.Restore(io.Capture());
        OutputFrame(29);
        io.Drain();
        Assert.Null(sink.Received);
        OutputFrame(30);
        io.Drain();
        Entity expected = selector.Length == 0 ? activator : hasCaller ? source : sink;
        Assert.Same(expected, sink.Received);
        Assert.Same(sink, sink.ReceivedContext.Self);
        Assert.Same(activator, sink.ReceivedContext.Activator);
        Assert.Same(hasCaller ? source : null, sink.ReceivedContext.Caller);

        io.EnqueueInput("sink", "Receive", EntityIOValue.FromText("!self"), 0, new(source, activator, source));
        io.Drain();
        Assert.Same(sink, sink.Received);
    }

    [Fact]
    public void IoSnapshotReplacesTheEntireIdentityIndex()
    {
        var io = engine.EntityOutputs;
        var first = OutputEntity<LogicalTimer>("first");
        var second = OutputEntity<LogicalTimer>("second");
        var original = io.CaptureEntityIdentity(first);
        var saved = io.Capture();
        var later = io.CaptureEntityIdentity(second);
        io.Restore(saved);
        Assert.Same(first, io.RestoreEntityIdentity(original));
        Assert.Null(io.RestoreEntityIdentity(later));
        io.Reset();
        Assert.Null(io.RestoreEntityIdentity(original));
    }

    [Fact]
    public void RuntimeActionPrependsAndDoesNotRewriteAlreadyQueuedActions()
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnUser1", "sink", "ReceiveText", "authored")]); io.Bind();
        source.FireUser1();
        Assert.True(io.AddOutput(source, "OnUser1 sink:ReceiveText:first:0:1"));
        Assert.True(io.AddOutput(source, "OnUser1 sink:ReceiveText:second:0:1"));
        Assert.Equal(1, io.PendingCount); io.Drain(); Assert.Equal("authored", sink.Text);
        var order = new List<string>();
        io.Configure([]);
        var counter = OutputEntity<MathCounter>("counter"); counter.OutValue += (_, value) => order.Add(value.ToString());
        Assert.True(io.AddOutput(source, "OnUser1 counter:SetValue:1:0:-1"));
        Assert.True(io.AddOutput(source, "OnUser1 counter:SetValue:2:0:-1"));
        Assert.True(io.AddOutput(source, "OnUser1 counter:SetValue:3:0:-1"));
        source.FireUser1(); io.Drain(); Assert.Equal(new[] { "3", "2", "1" }, order);
    }

    [Fact]
    public void ExhaustedRuntimeActionsRetireAfterDeliveryAndCancellation()
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "OnUser1 sink:Increment:1:0:1"));
        source.FireUser1(); io.Drain(); io.Bind(); Assert.Empty(io.Connections);
        Assert.Equal(1, sink.TickCounter);
        Assert.True(io.AddOutput(source, "OnUser1 sink:Increment:4:1:1"));
        source.FireUser1(); Assert.Equal(1, io.CancelEvents(source)); io.Bind();
        Assert.Empty(io.Connections); Assert.Equal(1, sink.TickCounter);
    }

    [Theory]
    [InlineData(":")] [InlineData(",")]
    public void RuntimeParserSupportsSourceDelimitersDefaultsAndUnlimitedZero(string delimiter)
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "OnUser1 " + string.Join(delimiter, "sink", "Increment", "2", "", "0")));
        var connection = Assert.Single(io.Connections); Assert.Equal(-1, connection.FireLimit); Assert.Equal(0, connection.Delay);
        source.FireUser1(); source.FireUser1(); io.Drain(); Assert.Equal(4, sink.TickCounter);
        Assert.True(io.AddOutput(source, "OnUser2 sink"));
        Assert.Contains(io.Connections, c => c.Output == "OnUser2" && c.Input == "Use");
    }

    [Fact]
    public void RuntimeEscapedFieldsKeepPunctuationThroughDelayedDeliveryAndRestore()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var sink = OutputEntity<PointConsole>("sink");
        const string message = "room: west, slot: 2";
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "OnUser1 " + string.Join((char)27, "sink", "SetMessage", message, "0.5", "1")));
        source.FireUser1();
        io.Restore(io.Capture());
        OutputFrame(30);
        io.Drain();
        Assert.Equal(message, sink.Message);
    }

    [Fact]
    public void RuntimeConnectionsAndFiniteCountsSurviveBinaryEntityAndIoSave()
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "OnUser1 sink:Increment:4:0.5:2"));
        source.FireUser1(); source.FireUser1(); source.FireUser1(); Assert.Equal(2, io.PendingCount);
        string saved = io.Capture(); int sourceId = source.Index, sinkId = sink.Index;
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        io.Reset();
        using (var copy = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(saved);
        var restored = Assert.IsType<LogicalTimer>(engine.Entities[sourceId]); restored.FireUser1(); Assert.Equal(2, io.PendingCount);
        OutputFrame(30); io.Drain(); Assert.Equal(8, Assert.IsType<LogicalTimer>(engine.Entities[sinkId]).TickCounter);
    }

    [Fact]
    public void RetiredRuntimeOwnerDoesNotBindAReplacementButItsQueuedActionStillRuns()
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "OnUser1 sink:Increment:4:0.5:-1"));
        source.FireUser1(); int slot = source.Index; engine.Entities.Remove(source);
        var replacement = OutputEntity<LogicalTimer>("source"); Assert.Equal(slot, replacement.Index);
        io.Bind(); replacement.FireUser1(); Assert.Equal(1, io.PendingCount);
        string saved = io.Capture(); io.Restore(saved);
        OutputFrame(30); io.Drain(); Assert.Equal(4, sink.TickCounter);
        io.Bind(); Assert.Empty(io.Connections);
    }

    [Theory]
    [InlineData("OnUser1 sink:Increment:1:NaN:1")]
    [InlineData("OnUser1 sink:Increment:1:-1:1")]
    [InlineData("OnUser1 sink:Increment:1:0:-2")]
    [InlineData("NoSuchOutput sink:Increment:1:0:1")]
    [InlineData("Index 9")]
    [InlineData("TickCounter 9")]
    public void BadAddOutputWarnsOnceWithoutDisablingLaterValidRequests(string definition)
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        for (int i = 0; i < 4; i++) io.FireTextInput("source", "AddOutput", definition);
        Assert.Equal(0, io.IsolatedCount); Assert.Empty(io.Connections);
        var snapshot = JsonNode.Parse(io.Capture())!; Assert.Single(snapshot["Warnings"]!.AsArray());
        io.FireTextInput("source", "AddOutput", "OnUser1 sink:Increment:1:0:1");
        source.FireUser1(); io.Drain(); Assert.Equal(1, sink.TickCounter);
    }

    [Theory]
    [InlineData("OnUser1 sink:MissingInput::0:1")]
    [InlineData("OnUser1 absent:Increment:1:0:1")]
    public void RecreatingAnInvalidRuntimeActionDoesNotFloodDiagnosticsAcrossRestore(string action)
    {
        var source = OutputEntity<LogicalTimer>("source"); OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        for (int i = 0; i < 4; i++)
        {
            Assert.True(io.AddOutput(source, action));
            source.FireUser1(); io.Drain(); io.Bind();
            Assert.Empty(io.Connections);
            Assert.Equal(0, io.IsolatedCount);
        }
        Assert.Single(JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray());
        io.Restore(io.Capture());
        Assert.True(io.AddOutput(source, action)); source.FireUser1(); io.Drain();
        Assert.Single(JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void IsolatedRuntimeActionsRetireWithoutLosingHealthySiblingsAcrossRestore(int limit)
    {
        var source = OutputEntity<LogicalTimer>("source");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "OnUser1 sink:Increment:3:0:-1"));
        var healthy = Assert.Single(io.Connections);
        var invalid = new string('a', 2048) + "*";

        for (int pass = 1; pass <= 2; pass++)
        {
            Assert.True(io.AddOutput(source, $"OnUser1 {invalid}:Increment:9:0:{limit}"));
            source.FireUser1();
            io.Drain();
            Assert.Equal(3 * pass, sink.TickCounter);
            Assert.Equal(0, io.PendingCount);

            if (pass == 1)
                io.Restore(io.Capture());
            else
                io.Bind();

            Assert.Equal(healthy.Id, Assert.Single(io.Connections).Id);
            Assert.Equal(0, io.IsolatedCount);
            Assert.Single(JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray());
        }

        source.FireUser1();
        io.Drain();
        Assert.Equal(9, sink.TickCounter);
    }

    [Fact]
    public void AddOutputKeyValuesUseDeclaredPropertiesAndNativeTwoDimensionalPosition()
    {
        var source = OutputEntity<LogicalTimer>("source"); var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(source, "Interval 17")); Assert.Equal(17, source.Interval);
        Assert.True(io.AddOutput(source, "Origin 32 48 0")); Assert.Equal(32, (double)source.Origin.X); Assert.Equal(48, (double)source.Origin.Y);
        Assert.False(io.AddOutput(source, "Origin 32 48 9")); Assert.Equal(48, (double)source.Origin.Y);
        Assert.False(io.AddOutput(source, "GetType arbitrary"));
        Assert.True(io.AddOutput(source, "targetname new:name")); Assert.Equal("new:name", source.TargetName);
        var line = OutputEntity<LogicalLineTo>("line");
        io.RunWithContext(new EntityIOContext(line, source, source), () => Assert.True(io.AddOutput(line, "StartEntity !activator")));
        Assert.Same(source, line.StartEntity);
        var placement = engine.Entities.Create<LogicalTimer>(new { Interval = 23 }).Target;
        Assert.True(io.AddOutput(placement, "Interval 17"));
        placement.ResetFromInitParams(); Assert.Equal(23, placement.Interval);
    }

    [Fact]
    public void AddOutputTimerSettingsSurviveSaveButExpireOnProximityRespawn()
    {
        PrepareMenuHost();
        var timer = engine.Entities.Create<LogicalTimer>(new { UpDown = false, Interval = 23 }).Target;
        timer.Place();
        timer.Spawn();
        timer.NotifySpawn();
        timer.PostSpawn();
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(timer, "UpDown 1"));
        Assert.True(io.AddOutput(timer, "Interval 17"));
        int index = timer.Index;
        string saved = io.Capture();
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes))
        {
            writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }

        io.Reset();
        using (var stream = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(stream))
        {
            Assert.True(reader.ReadSnapshotHeader());
            engine.Entities.Deserialize(reader);
            reader.Resolve();
        }
        io.Restore(saved);
        timer = Assert.IsType<LogicalTimer>(engine.Entities[index]);
        Assert.Equal(17, timer.Interval);
        Assert.True(timer.UpDown);
        var pulses = new List<string>();
        timer.OnTimerLow += _ => pulses.Add("low");
        timer.OnTimer += _ => pulses.Add("normal");
        timer.FireTimer();
        Assert.Equal(new[] { "low" }, pulses);

        timer.Kill();
        typeof(BaseEngine).GetMethod("RemoveEntity", System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance)!.Invoke(engine, [timer, false]);
        Assert.Same(timer, engine.Entities[index]);
        timer.Spawn();
        timer.NotifySpawn();
        timer.PostSpawn();
        Assert.Equal(23, timer.Interval);
        Assert.False(timer.UpDown);
        timer.FireTimer();
        Assert.Equal(new[] { "low", "normal" }, pulses);
    }

    [Fact]
    public void RuntimeOwnershipIsOptionalForLegacySnapshotsAndValidatedBeforeRestore()
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnUser1", "sink", "Increment", "1")]); io.Bind();
        var legacy = JsonNode.Parse(io.Capture())!.AsObject(); legacy.Remove("RuntimeOwners");
        io.Restore(legacy.ToJsonString()); source.FireUser1(); io.Drain(); Assert.Equal(1, sink.TickCounter);
        var invalid = JsonNode.Parse(io.Capture())!.AsObject();
        invalid["RuntimeOwners"] = new JsonArray(new JsonObject { ["Connection"] = Guid.NewGuid().ToString(), ["Owner"] = Guid.NewGuid().ToString("N") });
        Assert.Throws<InvalidDataException>(() => io.Restore(invalid.ToJsonString()));
        Assert.Single(io.Connections); source.FireUser1(); io.Drain(); Assert.Equal(2, sink.TickCounter);
    }

    [Fact]
    public void RuntimeOutputsUseTheActiveLayoutsIoScopeRatherThanTheGameplayQueue()
    {
        var source = OutputEntity<LogicalTimer>("source"); var sink = OutputEntity<LogicalTimer>("sink");
        var gameplay = engine.EntityOutputs;
        var menu = new EntityOutputSystem(engine, () => 25, entity => ReferenceEquals(entity, source) || ReferenceEquals(entity, sink));
        engine.WithEntityOutputs(menu, () => source.AddOutput("OnUser1 sink:Increment:3:0:1"));
        engine.WithEntityOutputs(menu, source.FireUser1);
        Assert.Equal(1, menu.PendingCount); Assert.Equal(0, gameplay.PendingCount);
        Assert.Empty(gameplay.Connections); menu.Drain(); Assert.Equal(3, sink.TickCounter);
        Assert.Same(gameplay, engine.EntityOutputs);
    }

    public sealed class IgnoredCustomEventTimer : LogicalTimer
    {
        [XSharp.Serialization.NotSerializable]
        public event EntityEvent IgnoredCustom { add { } remove { } }
    }

    [Fact]
    public void ExplicitlyIgnoredCustomEventsDoNotRequireAnAutomaticBackingField()
    {
        var source = OutputEntity<IgnoredCustomEventTimer>("source");
        int slot = source.Index;
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        using var copy = new MemoryStream(bytes.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        engine.Entities.Deserialize(reader); reader.Resolve();
        Assert.IsType<IgnoredCustomEventTimer>(engine.Entities[slot]);
    }

    private sealed class UnserializedUserOutputListener
    {
        public void Handle(Entity source, Entity activator) { }
    }

    [Fact]
    public void UserOutputListenersDoNotAddDataToTheBinaryEntityStream()
    {
        var source = OutputEntity<LogicalTimer>("source");
        byte[] Save()
        {
            using var bytes = new MemoryStream();
            using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
            return bytes.ToArray();
        }
        byte[] before = Save();
        source.OnUser1 += new UnserializedUserOutputListener().Handle;
        Assert.Equal(before, Save());
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void SourceTimerUsesItselfAsActivatorEvenWhenTriggeredByAnotherEntity(bool forwarded)
    {
        var timer = OutputEntity<LogicalTimer>("timer"); var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "timer", "OnTimer", "sink", "Receive", "!activator")]); io.Bind();
        if (forwarded) io.FireTextInput(new EntityIOContext(sink, sink, sink), "timer", "FireTimer");
        else timer.FireTimer();
        io.Drain(); Assert.Same(timer, sink.Received); Assert.Same(timer, sink.ReceivedContext.Activator);
        Assert.Same(timer, sink.ReceivedContext.Caller); Assert.Equal(default, io.CurrentContext);
    }
}
