using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Player Player, T Trigger) LoadVolume<T>(string name, object settings) where T : BaseTrigger
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        foreach (var type in new[] { typeof(T), typeof(LogicalTimer) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        var entities = fixture["entities/entities.json"].AsArray();
        var properties = JsonSerializer.SerializeToNode(settings)!.AsObject();
        var origin = new { x = 64, y = 64 };
        properties["origin"] = JsonSerializer.SerializeToNode(origin);
        properties["Hitbox"] = JsonSerializer.SerializeToNode(new { origin, mins = new { x = 0, y = 0 }, maxs = new { x = 64, y = 64 } });
        properties["targetname"] = "volume";
        entities.Add(JsonSerializer.SerializeToNode(new { ClassName = name, Properties = properties }));
        entities.Add(JsonSerializer.SerializeToNode(new { ClassName = "logic_timer", Properties = new { targetname = "exit", origin = new { x = 210, y = 110 }, Interval = 300 } }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var field = Assert.Single(engine.Entities.OfType<T>());
        FinishSpawn(field);
        FinishSpawn(Assert.Single(engine.Entities.OfType<LogicalTimer>()));
        return (player, field);
    }

    private static void StepVolume(BaseTrigger field, Entity actor, int x = 90)
    {
        actor.Origin = (x, 90);
        actor.UpdatePartition(true);
        field.PreThink();
        field.DoFrame();
    }

    [Fact]
    public void VolumeTriggerOnceFiresOnFirstContactEvenForSingleFrameAndForwardsTheActivator()
    {
        var (player, field) = LoadVolume<TriggerOnce>("trigger_once", new { });
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "volume", "OnTrigger", "exit", "Increment", "3")]);
        io.Bind();
        var hits = new List<Entity>();
        field.TriggerEvent += (_, target) => hits.Add(target);
        StepVolume(field, player);
        io.Drain();
        Assert.Same(player, Assert.Single(hits));
        Assert.Equal(3, engine.Entities.OfType<LogicalTimer>().Single().TickCounter);
        StepVolume(field, player, 200);
        StepVolume(field, player);
        StepVolume(field, player);
        Assert.Single(hits);
        Assert.True(field.Once);
        Assert.Equal(1u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerMultipleUsesSecondsAndDoesNotBypassWaitOnReentry()
    {
        var (player, field) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Wait = 0.05 });
        StepVolume(field, player);
        Assert.Equal(1u, field.Triggers);
        StepVolume(field, player, 200);
        StepVolume(field, player);
        Assert.Equal(1u, field.Triggers);
        StepVolume(field, player);
        Assert.Equal(2u, field.Triggers);
        for (int i = 0; i < 6; i++) StepVolume(field, player);
        Assert.Equal(4u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportResolvesForwardReferencesAndStopsMovement()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "exit" });
        player.Velocity = (3, 4);
        player.AddExternalVelocity((1, 2));
        StepVolume(field, player);
        Assert.Equal(new Vector(210, 110), player.Origin);
        Assert.Equal(player.Origin, player.LastOrigin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.ExternalVelocity);
        Assert.Equal(1u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerHurtRespectsGodMode()
    {
        var (player, field) = LoadVolume<TriggerHurt>("trigger_hurt", new { Damage = 4 });
        player.GodMode = true;
        StepVolume(field, player);
        Assert.Equal(32, player.Health);
    }

    [Fact]
    public void GateTruthKeepsIndependentInputs()
    {
        var gate = new LogicalGate();
        gate.SetValueB(true);
        Assert.True(gate.InValueB);
        Assert.False(gate.InValueA);
        gate.SetValueA(true);
        Assert.True(gate.Result);
    }

    [Fact]
    public void VolumeTriggerInputsControlContactsWithoutBypassingConsumption()
    {
        var (player, field) = LoadVolume<TriggerOnce>("trigger_once", new { StartDisabled = true });
        var io = engine.EntityOutputs;
        StepVolume(field, player);
        Assert.Equal(0u, field.Triggers);
        io.FireInput("volume", "Toggle");
        Assert.True(field.Enabled);
        io.FireInput("volume", "Disable");
        Assert.False(field.Enabled);
        io.FireInput("volume", "Enable");
        StepVolume(field, player);
        Assert.Equal(1u, field.Triggers);
        io.FireInput("volume", "Enable");
        StepVolume(field, player);
        Assert.Equal(1u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportRespectsDirectDestinationAndOnlyFiresAgainAfterExit()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport",
            new { Destination = new { x = 88, y = 99 }, PreserveVelocity = true });
        player.Velocity = (2, -1);
        StepVolume(field, player);
        Assert.Equal(new Vector(88, 99), player.Origin);
        Assert.Equal(new Vector(2, -1), player.Velocity);
        StepVolume(field, player);
        Assert.Equal(new Vector(90, 90), player.Origin);
        StepVolume(field, player, 190);
        StepVolume(field, player);
        Assert.Equal(2u, field.Triggers);
    }

    [Fact]
    public void VolumeTriggerTeleportDoesNotFireOrMoveOnUnresolvedDestination()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "!unknown" });
        StepVolume(field, player);
        Assert.Equal(new Vector(90, 90), player.Origin);
        Assert.Equal(0u, field.Triggers);
        StepVolume(field, player, 200);
        field.Target = "exit";
        StepVolume(field, player);
        Assert.Equal(new Vector(210, 110), player.Origin);
    }

    public sealed class VolumeDamageReceiver : Sprite
    {
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-3, -3), (3, 3));
    }

    [Fact]
    public void VolumeTriggerHurtAppliesDamageIndependentlyToAllowedOccupants()
    {
        var (player, field) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 3, DamageInterval = 0.05, Activators = "OtherSprites" });
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(VolumeDamageReceiver).AssemblyQualifiedName!] =
            new(typeof(VolumeDamageReceiver)) { Called = true };
        VolumeDamageReceiver Receiver(int x)
        {
            var sprite = engine.Entities.Create<VolumeDamageReceiver>().Target;
            sprite.Alive = true;
            sprite.Health = 12;
            sprite.Origin = (x, 92);
            sprite.UpdatePartition(true);
            return sprite;
        }
        var first = Receiver(90);
        var second = Receiver(170);
        StepVolume(field, player);
        Assert.Equal(9, first.Health);
        Assert.Equal(12, second.Health);
        second.Origin = (95, 90);
        StepVolume(field, player);
        Assert.Equal(9, second.Health);
        StepVolume(field, player);
        Assert.Equal(9, first.Health);
        StepVolume(field, player);
        Assert.Equal(6, first.Health);
        Assert.Equal(9, second.Health);
        Assert.Equal(32, player.Health);
        Assert.Equal(3u, field.Triggers);
    }

    [Fact]
    public void GateTruthCoversEveryModeAndBothOutputLevels()
    {
        var gate = new LogicalGate();
        bool? value = null;
        gate.OutValue += (_, sample) => value = sample;
        foreach (bool a in new[] { false, true })
        foreach (bool b in new[] { false, true })
        {
            gate.InValueA = a;
            gate.InValueB = b;
            foreach (var (mode, expected) in new[] {
                (LogicalGateMode.AND, a && b), (LogicalGateMode.OR, a || b), (LogicalGateMode.NOT, !a),
                (LogicalGateMode.NAND, !(a && b)), (LogicalGateMode.NOR, !(a || b)),
                (LogicalGateMode.XOR, a != b), (LogicalGateMode.XNOR, a == b) })
            {
                gate.Mode = mode;
                Assert.Equal(mode, gate.Mode);
                Assert.Equal(expected, gate.Result);
                value = null;
                gate.GetValue();
                Assert.Equal(expected, value);
            }
        }
    }

    [Fact]
    public void VolumeTriggerAndLogicalSchemasAreDiscoverableAndUnambiguous()
    {
        var assembly = typeof(BaseTrigger).Assembly;
        var schemas = EntitySchema.Classes([assembly]);
        var types = assembly.GetTypes().Where(t => !t.IsAbstract && typeof(Entity).IsAssignableFrom(t) &&
            (t.Namespace == typeof(BaseTrigger).Namespace || t.Namespace == typeof(LogicalEntity).Namespace));
        foreach (var type in types)
        {
            var schema = Assert.Single(schemas, s => s.Type == type);
            Assert.Single(schemas, s => s.ClassName.Equals(schema.ClassName, StringComparison.OrdinalIgnoreCase));
            Assert.Empty(schema.Inputs.GroupBy(i => i.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1));
            Assert.Empty(schema.Outputs.GroupBy(i => i.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1));
            if (typeof(IEnableDisable).IsAssignableFrom(type))
                foreach (var input in new[] { "Enable", "Disable", "Toggle" })
                    Assert.Contains(schema.Inputs, i => i.Name == input);
            if (typeof(ContactTrigger).IsAssignableFrom(type))
                Assert.Contains(schema.Outputs, o => o.Name == "OnTrigger");
        }
    }

    [Fact]
    public void GateTruthKeepsAuthoredValuesWhenDisabledAtLoad()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(LogicalGate).AssemblyQualifiedName!] = new(typeof(LogicalGate)) { Called = true };
        var gate = engine.Entities.Create<LogicalGate>(new { Enabled = false, InValueB = true, Mode = LogicalGateMode.OR }).Target;
        gate.Spawn();
        gate.NotifySpawn();
        gate.PostSpawn();
        Assert.False(gate.Enabled);
        Assert.True(gate.InValueB);
        Assert.True(gate.Result);
        gate.SetValueB(false);
        Assert.True(gate.Result);
    }

    [Fact]
    public void VolumeTriggerTeleportRearmsWhenDisabledAcrossAnExit()
    {
        var (player, field) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "exit" });
        StepVolume(field, player);
        field.Disable();
        StepVolume(field, player, 210);
        field.Enable();
        StepVolume(field, player);
        Assert.Equal(2u, field.Triggers);
    }

    [Fact]
    public void GateTruthDisabledSwitchAndBranchLoadValuesIndependentlyOfPropertyOrder()
    {
        foreach (var type in new[] { typeof(LogicalSwitch), typeof(LogicalBranch) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var branch = engine.Entities.Create<LogicalBranch>(new { Enabled = false, Value = true }).Target;
        var selector = engine.Entities.Create<LogicalSwitch>(new { Enabled = false, Value = 7 }).Target;
        foreach (var entity in new LogicalEntity[] { branch, selector })
        {
            entity.Spawn();
            entity.NotifySpawn();
            entity.PostSpawn();
            Assert.False(entity.Enabled);
        }
        branch.SetValue(false);
        selector.SetValue(1);
        Assert.True(branch.Value);
        Assert.Equal(7, selector.Value);
    }

    [Fact]
    public void GateTruthLoadingAuthoredPinsDoesNotEmitPartialResults()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(LogicalGate).AssemblyQualifiedName!] = new(typeof(LogicalGate)) { Called = true };
        var gate = engine.Entities.Create<LogicalGate>(new { InValueA = true, InValueB = true }).Target;
        var results = new List<bool>();
        gate.OnResultFalse += _ => results.Add(false);
        gate.OnResultTrue += _ => results.Add(true);
        gate.Spawn();
        gate.NotifySpawn();
        gate.PostSpawn();
        Assert.Empty(results);
        Assert.True(gate.Result);
        gate.SetMode(LogicalGateMode.NOT);
        gate.SetValueA(false);
        Assert.Equal(new[] { false, true }, results);
    }
}
