using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void ControllerStartupScriptDoesNotPublishDisabledUntilRuntime()
    {
        engine.PrecacheScript("startup", "function Think() end");
        var script = engine.AddLogicScript("startup");
        script.StartEnabled = false;
        int disabled = 0;
        script.OnDisabled += _ => disabled++;
        script.SpawnEvent += _ => Assert.False(script.Enabled);
        script.NotifySpawn();
        script.PostSpawn();
        Assert.False(script.Enabled);
        Assert.Equal(0, disabled);
        script.Enable();
        script.Disable();
        Assert.Equal(1, disabled);
    }

    [Fact]
    public void ControllerStartupDoesNotUndoARealEnableInSpawnCallback()
    {
        var timer = engine.Entities.Create<LogicalTimer>(new { Enabled = false }).Target;
        int enabled = 0;
        timer.OnEnabled += _ => enabled++;
        timer.SpawnEvent += _ => timer.Enable();
        timer.Spawn();
        timer.NotifySpawn();
        timer.PostSpawn();
        Assert.True(timer.Enabled);
        Assert.Equal(1, enabled);
    }

    [Theory]
    [InlineData("logic_timer", "\"Enabled\":false")]
    [InlineData("logic_timer", "\"StartDisabled\":true,\"Enabled\":true")]
    [InlineData("logic_branch", "\"Enabled\":false")]
    [InlineData("logic_relay", "\"Enabled\":true,\"StartDisabled\":true")]
    [InlineData("math_counter", "\"StartDisabled\":true")]
    public void ControllerStartupDoesNotPublishTransientEnableChanges(string type, string options)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse(
            $$"""{"ClassName":"{{type}}","Properties":{"targetname":"source",{{options}}} }"""));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            action(engine);

        var source = engine.Entities.OfType<LogicalEntity>().Single(e => e.TargetName == "source");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "source", "OnEnabled", "sink", "Increment", "1"),
            new(Guid.NewGuid(), "source", "OnDisabled", "sink", "Increment", "10")
        ]);
        io.Bind();
        bool? enabledAtSpawn = null;
        source.SpawnEvent += _ => enabledAtSpawn = source.Enabled;
        source.NotifySpawn();
        source.PostSpawn();
        io.Drain();
        Assert.False(source.Enabled);
        Assert.Equal(0, sink.TickCounter);
        if (source is not LogicalRelay) Assert.False(enabledAtSpawn);

        source.Enable();
        source.Enable();
        io.Drain();
        Assert.Equal(1, sink.TickCounter);
        source.Disable();
        source.Disable();
        io.Drain();
        Assert.Equal(11, sink.TickCounter);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void ControllerStartupPaletteHonorsStartEnabledBeforeSpawnOutput()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new { StartEnabled = false, Enabled = true }).Target;
        actor.Prepare(new PaletteAnimationData { Frames = [new() { Duration = 2, Colors = [1] }] });
        int disabled = 0;
        actor.OnDisabled += _ => disabled++;
        actor.SpawnEvent += _ => Assert.False(actor.Enabled);
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        Assert.False(actor.Enabled);
        Assert.Equal(0, disabled);
        actor.Enable();
        Assert.True(actor.Enabled);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ControllerStartupDisabledVolumeWaitsForExplicitEnable(bool enabled, bool startDisabled)
    {
        var (player, field) = LoadVolume<TriggerMultiple>("trigger_multiple",
            new { Enabled = enabled, StartDisabled = startDisabled });
        Assert.False(field.Enabled);
        StepVolume(field, player);
        Assert.Equal(0u, field.Triggers);
        field.Enable();
        StepVolume(field, player);
        Assert.Equal(1u, field.Triggers);
    }
}
