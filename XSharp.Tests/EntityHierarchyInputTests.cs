using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void HierarchyInputsAreAvailableOnLogicalEntitiesTriggersAndSprites()
    {
        foreach (var type in new[] { typeof(LogicalRelay), typeof(TriggerMultiple), typeof(LayoutSpriteProbe) })
        {
            var schema = EntitySchema.Describe("probe", type);
            foreach (string name in new[] { "SetParent", "ClearParent", "KillHierarchy" })
                Assert.Single(schema.Inputs, input => input.Name == name);
        }
    }

    [Fact]
    public void HierarchyInputsPreserveWorldOffsetDuringReparentAndDetach()
    {
        var io = engine.EntityOutputs;
        var first = OutputEntity<LogicalTimer>("platform");
        var second = OutputEntity<LogicalTimer>("lift");
        var area = OutputEntity<TriggerMultiple>("passenger");
        first.Origin = (50, 100);
        second.Origin = (200, 160);
        area.Origin = (78, 124);
        io.FireTextInput("passenger", "SetParent", "platform");
        Assert.Same(first, area.Parent);
        Assert.Equal(new Vector(78, 124), area.Origin);
        first.Origin += new Vector(10, -6);
        Assert.Equal(new Vector(88, 118), area.Origin);
        io.FireInput("passenger", "SetParent", second);
        Assert.False(first.Contains(area));
        Assert.True(second.Contains(area));
        second.Origin += new Vector(3, 4);
        Assert.Equal(new Vector(91, 122), area.Origin);
        io.FireInput("passenger", "ClearParent");
        second.Origin += new Vector(30, 60);
        Assert.Null(area.Parent);
        Assert.Empty(second.Childs);
        Assert.Equal(new Vector(91, 122), area.Origin);
    }

    [Fact]
    public void HierarchyOutputsResolveActivatorAndCallerAtDelivery()
    {
        var io = engine.EntityOutputs;
        var source = OutputEntity<LogicalTimer>("source");
        var actor = OutputEntity<LayoutActorProbe>("actor");
        var target = OutputEntity<LogicalTimer>("target");
        source.AddOutput("OnUser1 target:SetParent:!activator:0.1:1");
        source.AddOutput("OnUser2 target:SetParent:!caller:0:1");
        io.FireInput(new(source, actor, source), "source", "FireUser1");
        io.Drain();
        Assert.Null(target.Parent);
        OutputFrame(6);
        io.Drain();
        Assert.Same(actor, target.Parent);
        io.FireInput(new(source, actor, source), "source", "FireUser2");
        io.Drain();
        Assert.Same(source, target.Parent);
    }

    [Fact]
    public void HierarchyInputsRejectSelfAndIndirectCyclesAndRetryMissingParents()
    {
        ConsoleForTest();
        var io = engine.EntityOutputs;
        var root = OutputEntity<LogicalTimer>("root");
        var child = OutputEntity<LogicalTimer>("child");
        var leaf = OutputEntity<LogicalTimer>("leaf");
        child.Parent = root;
        leaf.Parent = child;
        Assert.Throws<ArgumentException>(() => root.Parent = root);
        Assert.Throws<ArgumentException>(() => root.Parent = leaf);
        for (int i = 0; i < 3; i++)
        {
            io.FireTextInput("child", "SetParent", "!self");
            io.FireTextInput("root", "SetParent", "leaf");
            io.FireTextInput("child", "SetParent", "future");
        }
        Assert.Same(root, child.Parent);
        Assert.Null(root.Parent);
        DrainLogs();
        Assert.Equal(3, engine.Console.Lines.Count(line => line.Text.Contains("SetParent")));
        var future = OutputEntity<LogicalTimer>("future");
        io.FireTextInput("child", "SetParent", "future");
        Assert.Same(future, child.Parent);
        Assert.Empty(root.Childs);
    }

    [Theory]
    [InlineData("ClearParent")]
    [InlineData("SetParent")]
    public void HierarchyInputsSupersedeUnresolvedParentPlacement(string input)
    {
        var io = engine.EntityOutputs;
        var child = OutputEntity<LogicalTimer>("child");
        using var data = JsonDocument.Parse("""{"parentname":"late"}""");
        child.ApplyLevelProperties(EntitySchema.ReadProperties(EntitySchema.Describe("logic_timer", typeof(LogicalTimer)), data.RootElement));
        io.Bind();
        var other = OutputEntity<LogicalTimer>("other");
        io.FireTextInput("child", input, "other");
        OutputEntity<LogicalTimer>("late");
        io.Bind();
        Assert.Same(input == "SetParent" ? other : null, child.Parent);
    }

    [Fact]
    public void HierarchyInputsOverrideAuthoredParentDuringSpawnAndKeepInvalidAssignmentsHarmless()
    {
        var io = engine.EntityOutputs;
        var first = OutputEntity<LogicalTimer>("first");
        var second = OutputEntity<LogicalTimer>("second");
        LogicalTimer child = engine.Entities.Create<LogicalTimer>(new { TargetName = "child", Parent = first });
        child.SpawnEvent += _ => io.FireTextInput("child", "SetParent", "second");
        child.Spawn();
        child.NotifySpawn();
        child.PostSpawn();
        Assert.Same(second, child.Parent);
        Assert.False(io.AddOutput(child, "parentname missing"));
        Assert.Same(second, child.Parent);
        Assert.True(io.AddOutput(child, "parentname first"));
        Assert.Same(first, child.Parent);
    }

    [Fact]
    public void HierarchyInputsKillDescendantsBeforeOwnerEvenWhenDeathCallbacksDetachSiblings()
    {
        var root = OutputEntity<LogicalTimer>("root");
        var first = OutputEntity<LogicalTimer>("first");
        var leaf = OutputEntity<LogicalTimer>("leaf");
        var last = OutputEntity<LogicalTimer>("last");
        var unrelated = OutputEntity<LogicalTimer>("unrelated");
        first.Parent = last.Parent = root;
        leaf.Parent = first;
        var order = new List<string>();
        foreach (var entity in new[] { root, first, leaf, last, unrelated })
            entity.DeathEvent += e => order.Add(e.TargetName);
        leaf.DeathEvent += _ => last.Parent = null;
        engine.EntityOutputs.FireInput("root", "KillHierarchy");
        Assert.Equal(new[] { "leaf", "first", "last", "root" }, order);
        Assert.False(unrelated.MarkedToRemove);
    }

    [Fact]
    public void HierarchyInputsOrdinaryKillOnlyDetachesChildrenAtCleanup()
    {
        var root = OutputEntity<LogicalTimer>("root");
        var child = OutputEntity<TriggerOnce>("child");
        child.Parent = root;
        engine.EntityOutputs.FireInput("root", "Kill");
        Assert.True(root.MarkedToRemove);
        root.Cleanup();
        Assert.Null(child.Parent);
        Assert.False(child.MarkedToRemove);
    }

    [Fact]
    public void HierarchyInputsLayoutDepartureReleasesLinksCreatedByExitCallbacks()
    {
        PrepareMenuHost();
        var parent = OutputEntity<LogicalTimer>("platform");
        var sensor = OutputEntity<Trigger>("sensor");
        var actor = OutputEntity<LayoutActorProbe>("actor");
        sensor.StartTouch(new(sensor, actor, actor));
        Assert.True(sensor.IsTouching(actor));
        sensor.OnEndTouchAll += (_, _) => sensor.SetParent(parent);
        engine.Stage.CreateLayout("demo").Attach(sensor);
        Assert.False(sensor.IsTouching(actor));
        Assert.Null(sensor.Parent);
        Assert.Empty(parent.Childs);
    }

    [Fact]
    public void HierarchyInputsPlacementDoesNotBindAcrossLayouts()
    {
        PrepareMenuHost();
        var parent = OutputEntity<LogicalTimer>("platform");
        var child = OutputEntity<LogicalTimer>("child");
        engine.Stage.CreateLayout("demo").Attach(parent);
        engine.EntityOutputs.LinkProperty(child, "Parent", "platform");
        engine.EntityOutputs.Bind();
        Assert.Null(child.Parent);
        Assert.Empty(parent.Childs);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HierarchyInputsSeparateLayoutsAndAllowReparentingOnArrival(bool transferParent)
    {
        PrepareMenuHost();
        var root = OutputEntity<LogicalTimer>("root");
        var child = OutputEntity<LogicalTimer>("child");
        child.Parent = root;
        var menu = engine.Stage.CreateLayout("demo");
        menu.Attach(transferParent ? root : child);
        Assert.Null(child.Parent);
        Assert.Empty(root.Childs);
        menu.Attach(transferParent ? child : root);
        menu.Outputs.FireTextInput("child", "SetParent", "root");
        Assert.Same(root, child.Parent);
        menu.Attach(child, "hud", 5);
        Assert.Same(root, child.Parent);
        menu.Detach(child);
        Assert.Null(child.Parent);
        engine.EntityOutputs.FireInput("child", "SetParent", root);
        Assert.Null(child.Parent);
        menu.Outputs.FireInput("root", "KillHierarchy");
        Assert.True(root.MarkedToRemove);
        Assert.False(child.MarkedToRemove);
    }
}
