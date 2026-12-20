using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    public delegate void EntityValueEvent(EntityValueProbe source, [OutputValue] Entity value);

    public sealed class EntityValueProbe : LogicalEntity
    {
        [Output] public event EntityValueEvent OnEntity;
        public Entity Received
        {
            get; private set;
        }

        [field: XSharp.Serialization.NotSerializable]
        public EntityIOContext ReceivedContext
        {
            get; private set;
        }

        public string Text
        {
            get; private set;
        }

        [Input]
        public void Receive(Entity value, EntityIOContext context)
        {
            Received = value;
            ReceivedContext = context;
        }

        [Input]
        public void ReceiveText(EntityIOContext context, string value)
        {
            Text = value;
            ReceivedContext = context;
        }

        [Input]
        public void Emit(Entity value)
        {
            OnEntity?.Invoke(this, value);
        }

        [Input]
        public void Throw()
        {
            throw new InvalidOperationException("test fault");
        }
    }

    [Fact]
    public void ContextSurvivesRelayBranchCounterAndUpdatesCallerAtEveryEmission()
    {
        var activator = OutputEntity<LogicalTimer>("activator");
        var relay = OutputEntity<LogicalRelay>("relay");
        var branch = OutputEntity<LogicalBranch>("branch");
        var counter = OutputEntity<MathCounter>("counter");
        var sink = OutputEntity<EntityValueProbe>("sink");
        branch.SetValue(true);
        var io = engine.EntityOutputs;
        Guid final = Guid.NewGuid();
        io.Configure([
            new(Guid.NewGuid(), "relay", "OnTrigger", "branch", "Test"),
            new(Guid.NewGuid(), "branch", "OnTrue", "counter", "Add", "2"),
            new(final, "counter", "OutValue", "sink", "Receive", "!activator"),
            new(Guid.NewGuid(), "counter", "OutValue", "!activator", "Increment", "9")
        ]);
        io.Bind();
        io.FireTextInput(new EntityIOContext(activator, activator, activator), "relay", "Trigger");
        io.Drain();
        Assert.Equal(2, counter.Value);
        Assert.Equal(9, activator.TickCounter);
        Assert.Same(activator, sink.Received);
        Assert.Same(activator, sink.ReceivedContext.Activator);
        Assert.Same(counter, sink.ReceivedContext.Caller);
        Assert.Same(sink, sink.ReceivedContext.Self);
        Assert.Equal(final, sink.ReceivedContext.OutputId);
        Assert.Equal(default, io.CurrentContext);
    }

    [Fact]
    public void TargetSelfMeansEmitterButParameterSelfMeansReceiver()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var sink = OutputEntity<LogicalLineTo>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "source", "OnTimer", "sink", "SetStartEntity", "!self"),
            new(Guid.NewGuid(), "source", "OnTimer", "sink", "SetEndEntity", "!caller"),
            new(Guid.NewGuid(), "source", "OnTimer", "!self", "Increment", "3")
        ]);
        io.Bind();
        source.FireTimer();
        io.Drain();
        Assert.Same(sink, sink.StartEntity);
        Assert.Same(source, sink.EndEntity);
        Assert.Equal(3, source.TickCounter);
        Assert.Same(source, io.Selector.FindFirst("!CALLER", new(sink, null, source)));
        Assert.Same(sink, io.Selector.FindFirst("!self", new(sink, null, source)));
    }

    [Fact]
    public void EntityValuedOutputsPreserveIdentitySeparatelyFromActivatorAcrossDelayAndRestore()
    {
        var source = OutputEntity<EntityValueProbe>("source");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var activator = OutputEntity<LogicalTimer>("activator");
        var value = OutputEntity<LogicalBranch>("value");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnEntity", "sink", "Receive", Delay: 1)]);
        io.Bind();
        io.FireInput(new(activator, activator, activator), "source", "Emit", value);
        var snapshot = io.Capture();
        io.Restore(snapshot);
        OutputFrame(60);
        io.Drain();
        Assert.Same(value, sink.Received);
        Assert.Same(activator, sink.ReceivedContext.Activator);
        Assert.Same(source, sink.ReceivedContext.Caller);
        io.FireInput(new(activator, activator, activator), "source", "Emit", value);
        int index = value.Index;
        engine.Entities.Remove(value);
        var replacement = OutputEntity<LogicalBranch>("replacement");
        Assert.Equal(index, replacement.Index);
        OutputFrame(120);
        io.Bind();
        io.Drain();
        Assert.Null(sink.Received);
        Assert.Same(activator, sink.ReceivedContext.Activator);
    }

    [Fact]
    public void MissingTargetsAreTransientAndFutureNamesResolveAtDispatch()
    {
        ConsoleForTest();
        var relay = OutputEntity<LogicalRelay>("relay");
        relay.AllowFastRetrigger = true; // This case tests two emissions in one update, independently of relay throttling.
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "!activator", "Increment", "1"),
            new(Guid.NewGuid(), "relay", "OnTrigger", "late", "Increment", "2")]);
        io.Bind();
        relay.Trigger();
        io.Drain();
        Assert.Equal(0, io.IsolatedCount);
        var late = OutputEntity<LogicalTimer>("late");
        var activator = OutputEntity<LogicalTimer>("activator");
        io.FireTextInput(new EntityIOContext(activator, activator, activator), "relay", "Trigger");
        io.Drain();
        Assert.Equal(2, late.TickCounter);
        Assert.Equal(1, activator.TickCounter);
        Assert.Equal(0, io.IsolatedCount);
        io.EnqueueInput("later", "Increment", EntityIOValue.FromText("4"), 1, new(relay, activator, relay));
        var later = OutputEntity<LogicalTimer>("later");
        OutputFrame(60);
        io.Drain();
        Assert.Equal(4, later.TickCounter);
    }

    [Fact]
    public void ClassnameFallbackUsesAuthoredClassAndDoesNotOverrideTargetnames()
    {
        var timer = OutputEntity<LogicalTimer>("timer");
        var another = OutputEntity<LogicalTimer>("another");
        var io = engine.EntityOutputs;
        io.FireTextInput("logic_timer", "Increment", "2");
        Assert.Equal(2, timer.TickCounter);
        Assert.Equal(2, another.TickCounter);
        another.TargetName = "logic_timer";
        io.FireTextInput("logic_timer", "Increment", "3");
        Assert.Equal(2, timer.TickCounter);
        Assert.Equal(5, another.TickCounter);
        Assert.Same(timer, io.Selector.FindFirst("ti?er"));
    }

    [Fact]
    public void FireLimitsArePerSourceAndAreConsumedOnQueueingAndRestored()
    {
        var first = OutputEntity<LogicalTimer>("shared");
        var second = OutputEntity<LogicalTimer>("shared");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "shared", "OnTimer", "sink", "Increment", "1", 1, MaxFireCount: 2)]);
        io.Bind();
        first.FireTimer();
        first.FireTimer();
        first.FireTimer();
        second.FireTimer();
        Assert.Equal(3, io.PendingCount);
        io.Restore(io.Capture());
        first.FireTimer();
        second.FireTimer();
        second.FireTimer();
        Assert.Equal(4, io.PendingCount);
        OutputFrame(60);
        io.Drain();
        Assert.Equal(4, sink.TickCounter);
    }

    [Fact]
    public void ParameterOverrideDistinguishesLiteralEmptyNullAndProceduralEntityReference()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.AcceptInput(sink, "Receive", EntityIOValue.Null, new(source, source, source));
        Assert.Null(sink.Received);
        io.AcceptInput(sink, "Receive", EntityIOValue.FromText("!activator"), new(source, source, source));
        Assert.Same(source, sink.Received);
        io.AcceptInput(sink, "ReceiveText", EntityIOValue.FromText("!activator"), new(source, source, source));
        Assert.Equal("!activator", sink.Text);
        io.Configure([new(Guid.NewGuid(), "source", "OnTimer", "sink", "ReceiveText", "", OverrideParameter: true)]);
        io.Bind();
        source.FireTimer();
        io.Drain();
        Assert.Equal("", sink.Text);
        io.Configure([new(Guid.NewGuid(), "source", "OnTimer", "sink", "ReceiveText", null, OverrideParameter: true)]);
        io.Bind();
        source.FireTimer();
        io.Drain();
        Assert.Null(sink.Text);
    }

    [Fact]
    public void InputScopesRestoreAfterNestedInvocationAndExceptions()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var probe = OutputEntity<EntityValueProbe>("probe");
        var io = engine.EntityOutputs;
        var outer = new EntityIOContext(source, source, source);
        io.RunWithContext(outer, () =>
        {
            Assert.ThrowsAny<Exception>(() => io.AcceptInput(probe, "Throw", EntityIOValue.Void, new(probe, probe, source)));
            Assert.Equal(outer, io.CurrentContext);
        });
        Assert.Equal(default, io.CurrentContext);
    }

    [Fact]
    public void NewPackagedFireCountAndOverrideFieldsRemainBackwardCompatible()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"logic_relay","Properties":{"targetname":"relay"},"Outputs":[{"id":"71b638d9-318a-4718-86ec-6f5dc04f4300","output":"OnTrigger","target":"!self","input":"Disable","once":true,"maxFireCount":2,"overrideParameter":true,"parameter":""}]}"""));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var connection = Assert.Single(engine.EntityOutputs.Connections);
        Assert.Equal(2, connection.FireLimit);
        Assert.True(connection.HasParameterOverride);
    }

    [Fact]
    public void ScriptCanResolveInboundContextAndQueueInputWithOriginalActivator()
    {
        var activator = OutputEntity<LogicalTimer>("activator");
        var caller = OutputEntity<LogicalTimer>("caller");
        var script = ScriptEntity("""
            function Start()
                if engine.call('entity_exists', '!caller') and engine.call('entity_exists', '!activator') then
                    engine.call('schedule', 'Later', 1)
                end
            end
            function Later()
                engine.call('fire_input', '!activator', 'Increment', 5)
            end
            """);
        engine.EntityOutputs.AcceptInput(script, "CallScriptFunction", EntityIOValue.FromText("Start"), new(script, activator, caller));
        OutputFrame(1);
        TickScript(script);
        engine.EntityOutputs.Drain();
        Assert.Null(script.LastError);
        Assert.Equal(5, activator.TickCounter);
        Assert.Equal(0, caller.TickCounter);
    }
}
