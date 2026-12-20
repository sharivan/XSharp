using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private void BindBranches(LogicalBranchListener listener, string properties)
    {
        using var json = JsonDocument.Parse(properties);
        listener.ApplyLevelProperties(EntitySchema.ReadProperties(
            EntitySchema.Describe("logic_branch_listener", typeof(LogicalBranchListener)), json.RootElement));
        engine.EntityOutputs.Bind();
    }

    [Theory]
    [InlineData("switch")]
    [InlineData("sw*tch")]
    [InlineData("swi?ch")]
    [InlineData("logic_branch")]
    public void BranchGroupReadsEveryMatchOnceAndOnlyEmitsOnTransition(string selector)
    {
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var a = OutputEntity<LogicalBranch>("switch");
        var b = OutputEntity<LogicalBranch>("switch");
        BindBranches(listener, JsonSerializer.Serialize(new { Branch16 = selector, Branch01 = "#" + a.Index }));
        var io = engine.EntityOutputs;
        int mixed = 0, trues = 0, falses = 0;
        listener.OnMixed += _ => mixed++;
        listener.OnAllTrue += _ => trues++;
        listener.OnAllFalse += _ => falses++;
        a.SetValue(true);
        io.Drain();
        Assert.Equal((1, 0, 0), (mixed, trues, falses));
        b.SetValue(true);
        io.Drain();
        Assert.Equal((1, 1, 0), (mixed, trues, falses));
        listener.ToggleBranches();
        io.Drain();
        Assert.False(a.Value);
        Assert.False(b.Value);
        Assert.Equal((1, 1, 1), (mixed, trues, falses));
    }

    [Fact]
    public void BranchGroupIgnoresUnrelatedClassesAndKeepsItsOriginalMembers()
    {
        var listener = OutputEntity<LogicalBranchListener>("listener");
        OutputEntity<LogicalTimer>("door");
        var a = OutputEntity<LogicalBranch>("door");
        var b = OutputEntity<LogicalBranch>("door");
        BindBranches(listener, """{"Branch01":"door"}""");
        Assert.Same(a, listener.Branch01);
        a.TargetName = "renamed";
        var later = OutputEntity<LogicalBranch>("door");
        engine.EntityOutputs.Bind();
        listener.SetValue(true);
        Assert.True(a.Value);
        Assert.True(b.Value);
        Assert.False(later.Value);
        listener.Branch01 = later;
        listener.ToggleBranches();
        Assert.True(a.Value);
        Assert.True(b.Value);
        Assert.True(later.Value);
    }

    [Fact]
    public void BranchGroupRestoreRetainsOtherMembersAfterFirstSlotIsReused()
    {
        var io = engine.EntityOutputs;
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var a = OutputEntity<LogicalBranch>("gate_a");
        var b = OutputEntity<LogicalBranch>("gate_b");
        var c = OutputEntity<LogicalBranch>("gate_c");
        BindBranches(listener, """{"Branch02":"gate_*"}""");
        int slot = a.Index;
        a.Kill();
        engine.Entities.Remove(a);
        var replacement = OutputEntity<LogicalBranch>("gate_new");
        Assert.Equal(slot, replacement.Index);
        b.TargetName = "different";
        b.SetValue(true);
        Assert.Equal(2, io.PendingCount);
        int[] ids = [listener.Index, b.Index, c.Index];
        string state = io.Capture();
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        io.Reset();
        using var copy = new MemoryStream(bytes.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(state);
        listener = Assert.IsType<LogicalBranchListener>(engine.Entities[ids[0]]);
        b = Assert.IsType<LogicalBranch>(engine.Entities[ids[1]]);
        c = Assert.IsType<LogicalBranch>(engine.Entities[ids[2]]);
        replacement = Assert.IsType<LogicalBranch>(engine.Entities[slot]);
        int mixed = 0, trues = 0;
        listener.OnMixed += _ => mixed++;
        listener.OnAllTrue += _ => trues++;
        io.Drain();
        Assert.Equal(1, mixed);
        c.SetValue(true);
        io.Drain();
        Assert.Equal(1, trues);
        listener.ToggleBranches();
        Assert.False(b.Value);
        Assert.False(c.Value);
        Assert.False(replacement.Value);
    }

    [Fact]
    public void BranchGroupRuntimeRetargetingReplacesOnlyOneSlot()
    {
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var a = OutputEntity<LogicalBranch>("left_a");
        var b = OutputEntity<LogicalBranch>("left_b");
        var c = OutputEntity<LogicalBranch>("right_a");
        var d = OutputEntity<LogicalBranch>("right_b");
        BindBranches(listener, """{"Branch01":"left_*","Branch02":"left_a"}""");
        var io = engine.EntityOutputs;
        Assert.True(io.AddOutput(listener, "Branch01 right_*"));
        listener.SetValue(true);
        Assert.True(a.Value);
        Assert.False(b.Value);
        Assert.True(c.Value);
        Assert.True(d.Value);
        Assert.True(io.AddOutput(listener, "Branch01 right_a"));
        listener.ToggleBranches();
        Assert.False(a.Value);
        Assert.False(c.Value);
        Assert.True(d.Value);
    }

    [Fact]
    public void BranchGroupRetargetMissKeepsExistingBindingsAndWarnsOnce()
    {
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var a = OutputEntity<LogicalBranch>("gate_a");
        var b = OutputEntity<LogicalBranch>("gate_b");
        BindBranches(listener, """{"Branch01":"gate_*"}""");
        var io = engine.EntityOutputs;
        Assert.False(io.AddOutput(listener, "Branch01 missing"));
        Assert.False(io.AddOutput(listener, "Branch01 missing"));
        using var state = JsonDocument.Parse(io.Capture());
        Assert.Equal(1, state.RootElement.GetProperty("Warnings").GetArrayLength());
        listener.SetValue(true);
        Assert.True(a.Value);
        Assert.True(b.Value);
    }

    [Fact]
    public void BranchGroupResolvesDelayedMembersAndIsolatesMenuLayouts()
    {
        PrepareMenuHost();
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var menuOnly = OutputEntity<LogicalBranch>("flag");
        var menu = engine.Stage.CreateLayout("branch_group");
        menu.Attach(menuOnly);
        BindBranches(listener, """{"Branch01":"flag"}""");
        Assert.Null(listener.Branch01);
        var left = OutputEntity<LogicalBranch>("flag");
        var right = OutputEntity<LogicalBranch>("flag");
        engine.EntityOutputs.Bind();
        listener.ToggleBranches();
        Assert.True(left.Value);
        Assert.True(right.Value);
        Assert.False(menuOnly.Value);
        menu.Attach(right);
        listener.ToggleBranches();
        Assert.False(left.Value);
        Assert.True(right.Value);
    }

    [Fact]
    public void BranchGroupRuntimeOverrideExpiresOnRespawn()
    {
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var a = OutputEntity<LogicalBranch>("left_a");
        var b = OutputEntity<LogicalBranch>("left_b");
        var c = OutputEntity<LogicalBranch>("right_a");
        var d = OutputEntity<LogicalBranch>("right_b");
        BindBranches(listener, """{"Branch01":"left_*"}""");
        Assert.True(engine.EntityOutputs.AddOutput(listener, "Branch01 right_*"));
        listener.Kill();
        listener.Spawn();
        listener.NotifySpawn();
        listener.PostSpawn();
        listener.ToggleBranches();
        Assert.True(a.Value);
        Assert.True(b.Value);
        Assert.False(c.Value);
        Assert.False(d.Value);
    }
}
