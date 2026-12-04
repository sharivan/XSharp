using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, 1)] [InlineData(0.1, 7)] [InlineData(0.11, 7)]
    public void SourceRelayBlocksRefireUntilItsLastRemainingOutputPlusTheSourceMargin(double delay, int readyFrame)
    {
        var relay = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", delay)]); io.Bind();
        relay.Trigger(); relay.Trigger();
        Assert.True(relay.WaitingForRefire);
        Assert.Equal(2, io.PendingCount); // One output and its private EnableRefire input.
        OutputFrame(readyFrame - 1); io.Drain(); relay.Trigger();
        Assert.True(relay.WaitingForRefire);
        OutputFrame(readyFrame); io.Drain();
        Assert.False(relay.WaitingForRefire); Assert.Equal(1, sink.TickCounter);
        relay.Trigger(); OutputFrame(readyFrame * 2); io.Drain();
        Assert.Equal(2, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayFastRetriggerAndDisabledInputsRemainIndependent()
    {
        var relay = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1")]); io.Bind();
        relay.AllowFastRetrigger = true;
        relay.Trigger(); relay.Trigger(); io.Drain();
        Assert.Equal(2, sink.TickCounter); Assert.False(relay.WaitingForRefire);
        relay.Disable(); relay.Trigger(); io.Drain(); Assert.Equal(2, sink.TickCounter);
        relay.Enable(); relay.Trigger(); io.Drain(); Assert.Equal(3, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayCancelPendingUsesCallerLifetimeEvenWhenTargetnamesAreShared()
    {
        var first = OutputEntity<LogicalRelay>("relay"); var second = OutputEntity<LogicalRelay>("relay");
        var sink = OutputEntity<LogicalTimer>("sink"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 0.5)]); io.Bind();
        first.Trigger(); second.Trigger(); Assert.Equal(4, io.PendingCount);
        first.CancelPending(); Assert.Equal(2, io.PendingCount);
        Assert.False(first.WaitingForRefire); Assert.True(second.WaitingForRefire);
        string saved = io.Capture(); io.Restore(saved);
        OutputFrame(31); io.Drain(); Assert.Equal(1, sink.TickCounter);
        Assert.False(second.WaitingForRefire);
        first.Trigger(); OutputFrame(62); io.Drain(); Assert.Equal(2, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayCancellationDoesNotReplenishFiniteActionsOrRetainTheirRearmDelay()
    {
        var relay = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 1, true)]); io.Bind();
        Assert.Equal(1, io.GetMaxOutputDelay(relay, "OnTrigger"));
        relay.Trigger(); Assert.Equal(0, io.GetMaxOutputDelay(relay, "OnTrigger"));
        Assert.False(io.HasOutputConnections(relay, "OnTrigger"));
        OutputFrame(1); io.Drain(); Assert.False(relay.WaitingForRefire);
        relay.CancelPending(); relay.Trigger();
        OutputFrame(120); io.Drain(); Assert.Equal(0, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayOneShotRetiresAfterQueueingItsOutputWithoutDiscardingTheAction()
    {
        var relay = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 0.25)]); io.Bind();
        relay.RemoveAfterTrigger = true; relay.Trigger();
        Assert.True(relay.MarkedToRemove); Assert.False(relay.WaitingForRefire); Assert.Equal(1, io.PendingCount);
        OutputFrame(15); io.Drain(); Assert.Equal(1, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayOnSpawnIsDeferredAndCarriesSelfAsActivatorEvenWhenDisabled()
    {
        var sink = OutputEntity<EntityValueProbe>("sink"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnSpawn", "sink", "Receive", "!activator")]);
        var relay = engine.Entities.Create<LogicalRelay>(new { TargetName = "relay", StartDisabled = true }).Target;
        int notifications = 0; relay.SpawnEvent += _ => notifications++;
        io.Bind(); relay.Spawn(); relay.NotifySpawn(); relay.PostSpawn();
        Assert.False(relay.Enabled); Assert.Equal(0, io.PendingCount);
        io.Drain(); Assert.Null(sink.Received);
        OutputFrame(1); relay.PreThink(); relay.DoFrame(); relay.PostThink(); io.Drain();
        Assert.Same(relay, sink.Received); Assert.Same(relay, sink.ReceivedContext.Activator);
        Assert.Same(relay, sink.ReceivedContext.Caller);
        Assert.Equal(1, notifications);
        OutputFrame(2); relay.PreThink(); relay.DoFrame(); relay.PostThink();
        Assert.Equal(0, io.PendingCount);
        Assert.Equal(1, notifications);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void SourceRelaySpawnRemovalRequiresAnActualSpawnConnection(bool connected)
    {
        var sink = OutputEntity<LogicalTimer>("sink"); var io = engine.EntityOutputs;
        io.Configure(connected ? [new(Guid.NewGuid(), "relay", "OnSpawn", "sink", "Increment", "1")] : []);
        var relay = engine.Entities.Create<LogicalRelay>(new { TargetName = "relay", RemoveAfterTrigger = true }).Target;
        io.Bind(); relay.Spawn(); relay.NotifySpawn(); relay.PostSpawn();
        OutputFrame(1); relay.PreThink(); relay.DoFrame(); relay.PostThink(); io.Drain();
        Assert.Equal(connected, relay.MarkedToRemove);
        Assert.Equal(connected ? 1 : 0, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayBusyStateAndPendingContextSurviveBinaryEntityAndIoRestore()
    {
        var activator = OutputEntity<LogicalTimer>("activator");
        var relay = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<MathCounter>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Add", "1", Delay: 0.5)]); io.Bind();
        io.FireTextInput(new EntityIOContext(activator, activator, activator), "relay", "Trigger");
        string savedIo = io.Capture(); int relayId = relay.Index, sinkId = sink.Index, activatorId = activator.Index;
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        io.Reset();
        using (var copy = new MemoryStream(state.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(savedIo);
        var restored = Assert.IsType<LogicalRelay>(engine.Entities[relayId]);
        var recipient = Assert.IsType<MathCounter>(engine.Entities[sinkId]);
        EntityIOContext received = default;
        // A counter forwards its input context; a Source timer intentionally uses itself.
        recipient.OutValue += (_, _) => received = io.CurrentContext;
        Assert.True(restored.WaitingForRefire);
        OutputFrame(30); io.Drain();
        Assert.Same(engine.Entities[activatorId], received.Activator);
        Assert.Same(recipient, received.Self);
        Assert.Same(restored, received.Caller); Assert.True(restored.WaitingForRefire);
        OutputFrame(31); io.Drain(); Assert.False(restored.WaitingForRefire);
    }

    [Fact]
    public void SourceRelayCancelEventsCannotCancelAReplacementThatReusesItsSlot()
    {
        var first = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 1)]); io.Bind();
        first.Trigger(); int index = first.Index; engine.Entities.Remove(first);
        var replacement = OutputEntity<LogicalRelay>("relay"); Assert.Equal(index, replacement.Index);
        io.Bind(); replacement.Trigger();
        Assert.Equal(0, io.CancelEvents(first));
        Assert.Equal(2, io.CancelEvents(replacement));
        OutputFrame(61); io.Drain(); Assert.Equal(1, sink.TickCounter);
    }

    [Fact]
    public void SourceRelayRearmCanFollowTheLongestAllowedAuthoredDelay()
    {
        var relay = OutputEntity<LogicalRelay>("relay"); var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 86400)]); io.Bind();
        relay.Trigger(); OutputFrame(86400 * 60); io.Drain();
        Assert.Equal(1, sink.TickCounter); Assert.True(relay.WaitingForRefire);
        OutputFrame(86400 * 60 + 1); io.Drain(); Assert.False(relay.WaitingForRefire);
    }
}
