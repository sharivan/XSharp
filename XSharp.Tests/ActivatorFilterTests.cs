using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private void LoadFilterMap(string definitions)
    {
        var fixture = LevelPackageTests.Fixture();
        foreach (var definition in JsonNode.Parse(definitions)!.AsArray())
            fixture["entities/entities.json"].AsArray().Add(definition!.DeepClone());
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        foreach (var entity in engine.Entities.Where(e => e.Spawning).ToArray())
        {
            entity.NotifySpawn();
            entity.PostSpawn();
        }
    }

    [Fact]
    public void ActivatorFilterBaseChecksLiveActorsAndSupportsANegatedGate()
    {
        LoadFilterMap("""
            [
              {"ClassName":"filter_base","Properties":{"targetname":"gate","Negated":true}},
              {"ClassName":"filter_multi","Properties":{"Filter01":"gate","FilterType":0}}
            ]
            """);
        var gate = Assert.Single(engine.Entities.Where(e => e.TargetName == "gate").Cast<ActivatorFilter>());
        var group = Assert.Single(engine.Entities.OfType<FilterMulti>());
        var actor = OutputEntity<LogicalTimer>("actor");
        Assert.False(group.Passes(actor));
        gate.Negated = false;
        Assert.True(group.Passes(actor));
        gate.Disable();
        Assert.False(group.Passes(actor));
        gate.Enable();
        actor.Kill();
        Assert.False(group.Passes(actor));
    }

    [Fact]
    public void ActivatorFilterRejectsOversizedChainsButAllowsSharedDescendants()
    {
        var actor = OutputEntity<LogicalTimer>("clock");
        var nodes = Enumerable.Range(0, 33).Select(i => OutputEntity<FilterMulti>($"node{i}")).ToArray();
        for (int i = 0; i < nodes.Length - 1; i++) nodes[i].Filter05 = nodes[i + 1].TargetName;
        Assert.False(nodes[0].Passes(actor));
        Assert.True(nodes[1].Passes(actor));
        nodes[0].Filter05 = "node31";
        nodes[0].Filter02 = "node32";
        Assert.True(nodes[0].Passes(actor));
        for (int i = 0; i < 5; i++)
            nodes[i].Filter01 = nodes[i].Filter02 = nodes[i].Filter03 = nodes[i].Filter04 =
                nodes[i].Filter05 = nodes[i + 1].TargetName;
        nodes[5].Filter05 = null;
        Assert.False(nodes[0].Passes(actor));
    }

    [Theory]
    [InlineData(FilterCombination.And, true)]
    [InlineData(FilterCombination.Or, false)]
    public void ActivatorFilterEmptyGroupsSkipMissingAndNonFilterReferences(FilterCombination mode, bool expected)
    {
        var group = OutputEntity<FilterMulti>("group");
        var actor = OutputEntity<LogicalTimer>("clock");
        group.FilterType = mode;
        group.Filter01 = "clock";
        group.Filter04 = "absent";
        for (int i = 0; i < 3; i++) Assert.Equal(expected, group.Passes(actor));
        Assert.Equal(2, JsonNode.Parse(engine.EntityOutputs.Capture())!["Warnings"]!.AsArray().Count);
    }

    [Fact]
    public void ActivatorFilterChecksBeforeEntryAndPreservesOnceUntilAnEligibleContact()
    {
        LoadFilterMap("""
            [
              {"ClassName":"trigger_once","Properties":{"origin":{"x":90,"y":90},"FilterName":"permit","Activators":"OtherSprites"}},
              {"ClassName":"filter_activator_name","Properties":{"targetname":"permit","filtername":"unit_?3"}}
            ]
            """);
        var volume = Assert.Single(engine.Entities.OfType<TriggerOnce>());
        var actor = OutputEntity<CommonEnemyIntegrationTests.VolumeDamageReceiver>("unit_42");
        actor.Origin = (90, 90);
        actor.UpdatePartition(true);
        int entries = 0;
        volume.OnStartTouchAll += (_, _) => entries++;
        void Step() { volume.PreThink(); volume.DoFrame(); }
        Step();
        Assert.Equal(0, entries);
        Assert.True(volume.Enabled);
        Assert.False(volume.IsTouching(actor));
        actor.TargetName = "UNIT_43";
        Step();
        Assert.Equal(1, entries);
        Assert.Equal(1u, volume.Triggers);
        Assert.False(volume.Enabled);
    }

    [Theory]
    [InlineData("And", false, "unit_a", "pass")]
    [InlineData("And", false, "other", "fail")]
    [InlineData("Or", false, "other", "pass")]
    [InlineData("And", true, "unit_a", "fail")]
    [InlineData("Or", true, "other", "fail")]
    public void ActivatorFilterMapCombinesNamedFiltersAndForwardsContext(string mode, bool negate, string name, string expected)
    {
        LoadFilterMap($$$"""
            [
              {"ClassName":"filter_multi","Properties":{"targetname":"permit","Filter01":"by_name","Filter05":"by_type","FilterType":"{{{mode}}}","Negated":{{{(negate ? "true" : "false")}}} }},
              {"ClassName":"filter_activator_name","Properties":{"targetname":"by_name","FilterName":"unit_*"}},
              {"ClassName":"filter_activator_class","Properties":{"targetname":"by_type","FilterClass":"logic_tim?r"}}
            ]
            """);
        var io = engine.EntityOutputs;
        var sender = OutputEntity<LogicalRelay>("requester");
        var actor = OutputEntity<LogicalTimer>(name);
        var sink = OutputEntity<EntityValueProbe>("sink");
        io.Configure([
            new(Guid.NewGuid(), "permit", "OnPass", "sink", "ReceiveText", "pass"),
            new(Guid.NewGuid(), "permit", "OnFail", "sink", "ReceiveText", "fail")
        ]);
        io.Bind();
        io.FireInput(new EntityIOContext(sender, actor, sender), "permit", "TestActivator");
        io.Drain();
        Assert.Equal(expected, sink.Text);
        Assert.Same(actor, sink.ReceivedContext.Activator);
        Assert.Equal("permit", sink.ReceivedContext.Caller.TargetName);
    }

    [Fact]
    public void ActivatorFilterUsesTheEditorClassEvenWhenTheRuntimeAdapterHasAnotherName()
    {
        LoadFilterMap("""
            [
              {"ClassName":"logic_timer","EditorClassName":"level_clock","Properties":{"targetname":"clock"}},
              {"ClassName":"filter_activator_class","Properties":{"FilterClass":"level_clock"}}
            ]
            """);
        var actor = Assert.Single(engine.Entities.OfType<LogicalTimer>());
        var filter = Assert.Single(engine.Entities.OfType<FilterActivatorClass>());
        Assert.True(filter.Passes(actor));
        filter.FilterClass = "logic_timer";
        Assert.False(filter.Passes(actor));
        Assert.Same(actor, engine.EntityOutputs.Selector.FindFirst("level_clock", classFallback: true));
    }

    [Fact]
    public void ActivatorFilterInvalidGraphsRejectWithoutRepeatedWarningsAndCanRecover()
    {
        var first = OutputEntity<FilterMulti>("one");
        var second = OutputEntity<FilterMulti>("two");
        var actor = OutputEntity<LogicalTimer>("timer");
        var io = engine.EntityOutputs;
        first.Filter01 = "two";
        first.Negated = true;
        second.Filter04 = "one";
        for (int i = 0; i < 10; i++) Assert.False(first.Passes(actor));
        Assert.Single(JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray());
        second.Filter04 = "missing";
        for (int i = 0; i < 10; i++) Assert.False(first.Passes(actor));
        Assert.Equal(2, JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray().Count);
        var match = OutputEntity<FilterActivatorName>("missing");
        match.FilterName = "other";
        Assert.True(first.Passes(actor));
        match.Disable();
        Assert.False(first.Passes(actor));
        match.Enable();
        match.FilterName = "timer";
        Assert.False(first.Passes(actor));
        match.TargetName = "retired";
        var replacement = OutputEntity<FilterActivatorName>("missing");
        replacement.FilterName = "other";
        Assert.True(first.Passes(actor));
        replacement.Kill();
        Assert.False(first.Passes(actor));
    }

    [Fact]
    public void ActivatorFilterRestoresCachedLinksAndContactStateWithoutAnotherEntry()
    {
        var field = OutputEntity<TriggerMultiple>("area");
        field.Activators = TriggerActivators.OtherSprites;
        field.Hitbox = new XSharp.Math.Fixed.Geometry.Box(64, 64, 64, 64);
        field.FilterName = "both";
        var actor = OutputEntity<CommonEnemyIntegrationTests.VolumeDamageReceiver>("unit_04");
        actor.Origin = (90, 90);
        var both = OutputEntity<FilterMulti>("both");
        both.Filter02 = "name";
        both.Filter03 = "type";
        var named = OutputEntity<FilterActivatorName>("name");
        named.FilterName = "unit_*";
        var typed = OutputEntity<FilterActivatorClass>("type");
        typed.FilterClass = "enemy_test";
        actor.MapClassName = "enemy_test";
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "area", "OnStartTouch", "sink", "Increment", "1"),
            new(Guid.NewGuid(), "area", "OnEndTouch", "sink", "Increment", "10"),
            new(Guid.NewGuid(), "both", "OnPass", "sink", "Increment", "100")
        ]);
        io.Bind();
        void Step(long expected)
        {
            actor.UpdatePartition(true);
            field.PreThink();
            field.DoFrame();
            io.Drain();
            Assert.Equal(expected, sink.TickCounter);
        }
        Step(1);
        var queue = io.Capture();
        int[] indices = [field.Index, actor.Index, sink.Index, named.Index];
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        io.Reset();
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(queue);
        field = Assert.IsType<TriggerMultiple>(engine.Entities[indices[0]]);
        actor = Assert.IsType<CommonEnemyIntegrationTests.VolumeDamageReceiver>(engine.Entities[indices[1]]);
        sink = Assert.IsType<LogicalTimer>(engine.Entities[indices[2]]);
        named = Assert.IsType<FilterActivatorName>(engine.Entities[indices[3]]);
        Step(1);
        named.Negated = true;
        Step(11);
        Step(11);
        named.Negated = false;
        Step(12);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void ActivatorFilterMissingBindingPreservesTheTriggerActorMaskAndWarnsOnce()
    {
        var (player, volume) = LoadVolume<TriggerMultiple>("trigger_multiple",
            new { FilterName = "missing", Wait = 0 });
        var other = CreateOccupant(91);
        StepVolume(volume, player);
        StepVolume(volume, player);
        Assert.Equal(2u, volume.Triggers);
        Assert.False(volume.IsTouching(other));
        Assert.Single(JsonNode.Parse(engine.EntityOutputs.Capture())!["Warnings"]!.AsArray());
    }

    [Fact]
    public void ActivatorFilterAppliesToAxisCheckpointsOutsideTheirTouchBox()
    {
        var trigger = PrepareCheckpointTrigger(1, 0);
        var filter = SpawnTestController<FilterActivatorName>();
        filter.TargetName = "deny";
        filter.FilterName = "!player";
        filter.Negated = true;
        trigger.FilterName = "deny";
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(trigger);
        engine.Player.Origin = (101, 240);
        trigger.PreThink();
        trigger.DoFrame();
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.False(trigger.Triggered);
        filter.Negated = false;
        trigger.PreThink();
        trigger.DoFrame();
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.True(trigger.Triggered);
    }

    [Fact]
    public void ActivatorFilterPlayerNameGatesPushBeforeMotionAndDoesNotConsumeAnImpulse()
    {
        var (player, volume) = LoadVolume<TriggerPush>("trigger_push",
            new { FilterName = "guard", PushOnce = true, Push = new { x = -2, y = 0 } });
        var filter = SpawnTestController<FilterActivatorName>();
        filter.TargetName = "guard";
        filter.FilterName = "!player";
        filter.Negated = true;
        StepVolume(volume, player);
        Assert.Equal(0u, volume.Triggers);
        Assert.True(volume.Enabled);
        filter.Negated = false;
        StepVolume(volume, player);
        Assert.Equal(1u, volume.Triggers);
        Assert.False(volume.Enabled);
        Assert.Equal(-2, player.Velocity.X);
    }
}
