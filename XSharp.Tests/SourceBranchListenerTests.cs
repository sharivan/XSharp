using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("Toggle", false)]
    [InlineData("ToggleTest", true)]
    public void BranchToggleChangesItsValueInsteadOfDisablingIt(string input, bool fires)
    {
        var branch = OutputEntity<LogicalBranch>("branch");
        int count = 0; branch.OnTrue += _ => count++;
        engine.EntityOutputs.FireTextInput("branch", input);
        Assert.True(branch.Enabled); Assert.True(branch.Value);
        Assert.Equal(fires ? 1 : 0, count);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void BranchListenerReceivesQueuedChangesAndRetainsThemThroughRestore(bool restore)
    {
        var branch = OutputEntity<LogicalBranch>("branch");
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = branch;
        var initiator = OutputEntity<LogicalTimer>("initiator");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "listener", "OnAllTrue", "sink", "Receive", "!activator")]); io.Bind();
        io.FireTextInput(new EntityIOContext(branch, initiator, initiator), "branch", "SetValue", "true");
        Assert.Equal(1, io.PendingCount);
        if (restore)
        {
            string state = io.Capture(); int branchId = branch.Index, listenerId = listener.Index;
            using var bytes = new MemoryStream();
            using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
            io.Reset();
            using (var copy = new MemoryStream(bytes.ToArray()))
            using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
            io.Restore(state);
            branch = Assert.IsType<LogicalBranch>(engine.Entities[branchId]);
            listener = Assert.IsType<LogicalBranchListener>(engine.Entities[listenerId]);
            Assert.Same(branch, listener.Branch01);
        }
        var sink = OutputEntity<EntityValueProbe>("sink");
        Assert.Null(sink.Received);
        io.Drain();
        Assert.Same(branch, sink.Received); Assert.Same(listener, sink.ReceivedContext.Caller);
        Assert.Equal(default, io.CurrentContext);
        branch.SetValue(true); Assert.Equal(0, io.PendingCount);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void BranchListenerManualTestReadsValuesWithoutFiringBranchOutputs(bool empty)
    {
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var branch = OutputEntity<LogicalBranch>("branch");
        if (!empty) listener.Branch01 = branch;
        int branchOutputs = 0, allFalse = 0, mixed = 0;
        branch.OnFalse += _ => branchOutputs++;
        listener.OnAllFalse += _ => allFalse++; listener.OnMixed += _ => mixed++;
        listener.Test(); listener.Test();
        Assert.Equal(0, branchOutputs); Assert.Equal(empty ? 0 : 2, allFalse); Assert.Equal(empty ? 2 : 0, mixed);
    }

    [Fact]
    public void BranchListenerOnlyEmitsChangedAggregatesUntilManuallyTested()
    {
        var a = OutputEntity<LogicalBranch>("a"); var b = OutputEntity<LogicalBranch>("b");
        var c = OutputEntity<LogicalBranch>("c");
        var listener = OutputEntity<LogicalBranchListener>("listener");
        listener.Branch01 = a; listener.Branch02 = b; listener.Branch03 = c;
        var events = new List<string>();
        listener.OnMixed += _ => events.Add("mixed"); listener.OnAllTrue += _ => events.Add("true");
        a.SetValue(true); engine.EntityOutputs.Drain();
        b.SetValue(true); engine.EntityOutputs.Drain();
        listener.Test();
        c.SetValue(true); engine.EntityOutputs.Drain();
        Assert.Equal(new[] { "mixed", "mixed", "true" }, events);
    }

    [Fact]
    public void BranchListenerReadsDisabledBranchValueAndUsesManualInputActivator()
    {
        var branch = OutputEntity<LogicalBranch>("branch"); branch.SetValue(true); branch.Disable();
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = branch;
        var activator = OutputEntity<LogicalTimer>("activator"); var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "listener", "OnAllTrue", "sink", "Receive", "!activator")]); io.Bind();
        io.FireTextInput(new EntityIOContext(listener, activator, activator), "listener", "Test"); io.Drain();
        Assert.Same(activator, sink.Received); Assert.Same(listener, sink.ReceivedContext.Caller);
        Assert.False(branch.Enabled); Assert.True(branch.Value);
    }

    [Fact]
    public void BranchListenerSavedAggregateSuppressesRedundantAutomaticOutputs()
    {
        var a = OutputEntity<LogicalBranch>("a"); var b = OutputEntity<LogicalBranch>("b");
        var c = OutputEntity<LogicalBranch>("c"); var sink = OutputEntity<LogicalTimer>("sink");
        var listener = OutputEntity<LogicalBranchListener>("listener");
        listener.Branch01 = a; listener.Branch02 = b; listener.Branch03 = c;
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "listener", "OnMixed", "sink", "Increment", "1"),
            new(Guid.NewGuid(), "listener", "OnAllTrue", "sink", "Increment", "10")]); io.Bind();
        a.SetValue(true); io.Drain(); Assert.Equal(1, sink.TickCounter);
        int bId = b.Index, cId = c.Index, sinkId = sink.Index;
        string state = io.Capture(); using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        io.Reset();
        using (var copy = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(state);
        b = Assert.IsType<LogicalBranch>(engine.Entities[bId]); c = Assert.IsType<LogicalBranch>(engine.Entities[cId]);
        sink = Assert.IsType<LogicalTimer>(engine.Entities[sinkId]);
        b.SetValue(true); io.Drain(); Assert.Equal(1, sink.TickCounter);
        c.SetValue(true); io.Drain(); Assert.Equal(11, sink.TickCounter);
    }

    [Fact]
    public void BranchRemovalReevaluatesSurvivorsAndDoesNotFollowAReusedSlot()
    {
        var a = OutputEntity<LogicalBranch>("a"); var b = OutputEntity<LogicalBranch>("b");
        a.SetValue(true);
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = a; listener.Branch02 = b;
        int mixed = 0, allFalse = 0;
        listener.OnMixed += _ => mixed++; listener.OnAllFalse += _ => allFalse++;
        listener.Test(); Assert.Equal(1, mixed);
        int slot = a.Index; a.Kill(); engine.Entities.Remove(a);
        var replacement = OutputEntity<LogicalBranch>("replacement"); Assert.Equal(slot, replacement.Index);
        replacement.SetValue(true);
        engine.EntityOutputs.Drain(); Assert.Equal(1, allFalse); Assert.Equal(1, mixed);
        listener.Test(); Assert.Equal(2, allFalse);
    }

    [Fact]
    public void QueuedBranchNotificationDoesNotAttachToAReplacementListener()
    {
        var branch = OutputEntity<LogicalBranch>("branch");
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = branch;
        branch.SetValue(true); Assert.Equal(1, engine.EntityOutputs.PendingCount);
        int slot = listener.Index; listener.Kill(); engine.Entities.Remove(listener);
        var replacement = OutputEntity<LogicalBranchListener>("listener"); replacement.Branch01 = branch;
        Assert.Equal(slot, replacement.Index);
        int fired = 0; replacement.OnAllTrue += _ => fired++;
        engine.EntityOutputs.Drain(); Assert.Equal(0, fired);
        replacement.Test(); Assert.Equal(1, fired);
    }

    [Fact]
    public void BranchNotificationsReadFinalQueuedValuesAndIgnoreDuplicateReferences()
    {
        var branch = OutputEntity<LogicalBranch>("branch");
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = listener.Branch02 = branch;
        int trues = 0, falses = 0;
        listener.OnAllTrue += _ => trues++; listener.OnAllFalse += _ => falses++;
        branch.SetValue(true); branch.SetValue(false);
        engine.EntityOutputs.Drain(); Assert.Equal(1, falses); Assert.Equal(0, trues);
        listener.ToggleBranches(); Assert.True(branch.Value);
        engine.EntityOutputs.Drain(); Assert.Equal(1, trues);
    }

    [Fact]
    public void BranchNotificationsUseTheirLayoutQueueAndExcludeOtherLayouts()
    {
        PrepareMenuHost();
        var branch = OutputEntity<LogicalBranch>("branch");
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = branch;
        var other = OutputEntity<LogicalBranchListener>("other"); other.Branch01 = branch;
        var menu = engine.Stage.CreateLayout("branches"); menu.Attach(branch); menu.Attach(listener);
        int fired = 0, crossed = 0;
        listener.OnAllTrue += _ => fired++; other.OnAllTrue += _ => crossed++;
        engine.WithEntityOutputs(menu.Outputs, () => branch.SetValue(true));
        Assert.Equal(0, engine.EntityOutputs.PendingCount); Assert.Equal(1, menu.Outputs.PendingCount);
        engine.WithEntityOutputs(menu.Outputs, () => menu.Outputs.Drain());
        Assert.Equal(1, fired); Assert.Equal(0, crossed);
    }

    [Fact]
    public void DisabledBranchListenerDoesNotEmitUntilEnabledAndTested()
    {
        var branch = OutputEntity<LogicalBranch>("branch");
        var listener = OutputEntity<LogicalBranchListener>("listener"); listener.Branch01 = branch;
        int fired = 0; listener.OnAllTrue += _ => fired++;
        listener.Disable(); branch.SetValue(true); engine.EntityOutputs.Drain();
        listener.Test(); Assert.Equal(0, fired);
        listener.Enable(); listener.Test(); Assert.Equal(1, fired);
    }
}
