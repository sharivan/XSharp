using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)] [InlineData(false, true)]
    [InlineData(true, false)] [InlineData(true, true)]
    public void ScriptErrorAndDisableOutputsKeepTheInputOrScheduledActivator(bool scheduled, bool restore)
    {
        var activator = OutputEntity<LogicalTimer>("activator"); var caller = OutputEntity<LogicalTimer>("caller");
        var script = ScriptEntity("""
            function FailLater() engine.call('missing_operation') end
            function Start() engine.schedule('FailLater',1) end
            """);
        script.TargetName = "script";
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "script", "OnScriptError", "error", "Receive", "!activator"),
            new(Guid.NewGuid(), "script", "OnDisabled", "disabled", "Receive", "!activator")]); io.Bind();
        if (scheduled) io.FireTextInput(new EntityIOContext(script, activator, caller), "script", "CallScriptFunction", "Start");
        if (restore)
        {
            string state = io.Capture(); int scriptId = script.Index, activatorId = activator.Index, callerId = caller.Index;
            using var bytes = new MemoryStream();
            using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
            io.Reset();
            using (var copy = new MemoryStream(bytes.ToArray()))
            using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
            io.Restore(state);
            script = Assert.IsType<LogicScript>(engine.Entities[scriptId]);
            activator = Assert.IsType<LogicalTimer>(engine.Entities[activatorId]);
            caller = Assert.IsType<LogicalTimer>(engine.Entities[callerId]);
        }
        var error = OutputEntity<EntityValueProbe>("error"); var disabled = OutputEntity<EntityValueProbe>("disabled");
        int reported = 0; EntityIOContext observed = default;
        script.OnScriptError += _ => { reported++; observed = io.CurrentContext; };
        if (scheduled) { OutputFrame(1); TickScript(script); }
        else io.FireTextInput(new EntityIOContext(script, activator, caller), "script", "CallScriptFunction", "FailLater");
        io.Drain();
        Assert.False(script.Enabled); Assert.NotNull(script.LastError); Assert.Equal(1, reported);
        Assert.Same(activator, error.Received); Assert.Same(activator, disabled.Received);
        Assert.Same(activator, error.ReceivedContext.Activator); Assert.Same(script, error.ReceivedContext.Caller);
        Assert.Same(activator, observed.Activator); Assert.Same(caller, observed.Caller); Assert.Same(script, observed.Self);
        Assert.Equal(default, io.CurrentContext);
        TickScript(script); TickScript(script); io.Drain(); Assert.Equal(1, reported); Assert.Equal(0, io.PendingCount);
    }

    [Fact]
    public void AutonomousThinkFailureDoesNotInheritThePriorSuccessfulScheduledCall()
    {
        var activator = OutputEntity<LogicalTimer>("activator"); var sink = OutputEntity<EntityValueProbe>("sink");
        var script = ScriptEntity("""
            function Start() engine.schedule('Done',1) end
            function Done() end
            function Think() engine.call('missing_operation') end
            """); script.TargetName = "script";
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "script", "OnScriptError", "sink", "Receive", "!activator")]); io.Bind();
        io.FireTextInput(new EntityIOContext(script, activator, activator), "script", "CallScriptFunction", "Start");
        OutputFrame(1); TickScript(script); io.Drain();
        Assert.NotNull(script.LastError); Assert.Null(sink.Received);
        Assert.Same(script, sink.ReceivedContext.Caller); Assert.Null(sink.ReceivedContext.Activator);
        Assert.Equal(default, io.CurrentContext);
    }
}
