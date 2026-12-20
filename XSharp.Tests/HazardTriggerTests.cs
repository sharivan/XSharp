using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void HazardHealingIsCappedAndRoutesOnlyThePlayerSignal()
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt", new { Damage = -3, DamageInterval = 0 });
        engine.HealthCapacity = 32;
        player.Health = 28;
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "volume", "OnHurtPlayer", "exit", "Increment", "1"),
            new(Guid.NewGuid(), "volume", "OnHurt", "exit", "Increment", "100")
        ]);
        io.Bind();
        StepVolume(hazard, player);
        Assert.Equal(31, player.Health);
        StepVolume(hazard, player);
        StepVolume(hazard, player);
        io.Drain();
        Assert.Equal(32, player.Health);
        Assert.Equal(2u, hazard.Triggers);
        Assert.Equal(2, Assert.Single(engine.Entities.OfType<LogicalTimer>()).TickCounter);
    }

    [Fact]
    public void HazardSetDamageRoutesNonPlayerPulsesAndKeepsCooldown()
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 2, DamageInterval = 0.05, Activators = "OtherSprites" });
        var target = HazardTarget(90);
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "volume", "OnHurtPlayer", "exit", "Increment", "100"),
            new(Guid.NewGuid(), "volume", "OnHurt", "exit", "Increment", "1")
        ]);
        io.Bind();
        StepVolume(hazard, player);
        Assert.Equal(30, target.Health);
        io.FireTextInput("volume", "SetDamage", "5");
        io.Drain();
        Assert.Equal(5, hazard.Damage);
        StepVolume(hazard, player);
        StepVolume(hazard, player);
        Assert.Equal(30, target.Health);
        StepVolume(hazard, player);
        io.Drain();
        Assert.Equal(25, target.Health);
        Assert.Equal(2, Assert.Single(engine.Entities.OfType<LogicalTimer>()).TickCounter);
    }

    private VolumeDamageReceiver HazardTarget(int x)
    {
        var target = CreateOccupant(x);
        target.Health = 32;
        return target;
    }

    [Fact]
    public void HazardSingleImpulseWaitsForAdmissionAndCannotBeRearmedByEnable()
    {
        var (player, field) = LoadVolume<TriggerPush>("trigger_push",
            new { Push = new { x = 3, y = -4 }, OnlyMoving = true, PushOnce = true });
        player.Velocity = default;
        StepVolume(field, player);
        Assert.True(field.Enabled);
        Assert.Equal(0u, field.Triggers);
        player.Velocity = (-1, 1);
        StepVolume(field, player);
        Assert.Equal(new Vector(2, -3), player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.ExternalVelocity);
        Assert.False(field.Enabled);
        field.Enable();
        StepVolume(field, player);
        StepVolume(field, player);
        Assert.Equal(new Vector(2, -3), player.Velocity);
        Assert.Equal(1u, field.Triggers);
    }

    [Fact]
    public void HazardDamageRampIsSharedBySimultaneousContactsAndHasAGracePeriod()
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 2, DamageInterval = 0, DamageModel = "DoubleForgiveness", DamageCap = 5, Activators = "OtherSprites" });
        var first = HazardTarget(90);
        var second = HazardTarget(95);
        void Step(int remaining)
        {
            StepVolume(hazard, player);
            Assert.Equal(remaining, first.Health);
            Assert.Equal(first.Health, second.Health);
        }
        Step(30);
        Step(26);
        Step(21);
        hazard.Disable();
        for (int i = 0; i < 179; i++) StepVolume(hazard, player);
        hazard.Enable();
        Step(16);
        hazard.Disable();
        for (int i = 0; i < 180; i++) StepVolume(hazard, player);
        hazard.Enable();
        Step(14);
    }

    [Fact]
    public void HazardPerSecondScalesEachPulseWithoutChangingExistingUnits()
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 3, DamagePerSecond = true, Activators = "OtherSprites" });
        var target = HazardTarget(90);
        StepVolume(hazard, player);
        Assert.Equal(30.5, target.Health.DoubleValue);
        for (int i = 0; i < 29; i++) StepVolume(hazard, player);
        Assert.Equal(30.5, target.Health.DoubleValue);
        StepVolume(hazard, player);
        Assert.Equal(29, target.Health);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void HazardPerSecondConservesFractionalPulses(int rate)
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = rate, DamageInterval = 0, DamagePerSecond = true, HealingLimit = 40, Activators = "OtherSprites" });
        var target = HazardTarget(90);
        for (int i = 0; i < 60; i++) StepVolume(hazard, player);
        Assert.Equal(32 - rate, target.Health);
    }

    [Fact]
    public void HazardHealingOtherSpritesRequiresAnExplicitLimitAndDoesNotRevive()
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = -7, DamageInterval = 0, Activators = "OtherSprites" });
        var target = CreateOccupant(90);
        StepVolume(hazard, player);
        Assert.Equal(12, target.Health);
        hazard.HealingLimit = 15;
        StepVolume(hazard, player);
        Assert.Equal(15, target.Health);
        StepVolume(hazard, player);
        target.Health = 0;
        StepVolume(hazard, player);
        Assert.Equal(0, target.Health);
        Assert.Equal(1u, hazard.Triggers);
    }

    [Fact]
    public void HazardIgnoresImmuneContactsAndRestartsProgressionOnSetDamage()
    {
        var (player, hazard) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 3, DamageInterval = 0, DamageModel = "DoubleForgiveness", Activators = "OtherSprites" });
        var target = CreateOccupant(90);
        int hits = 0;
        hazard.OnHurt += (_, actor) => { Assert.Same(target, actor); hits++; };
        target.Invincible = true;
        StepVolume(hazard, player);
        Assert.Equal(0, hits);
        target.Invincible = false;
        StepVolume(hazard, player);
        Assert.Equal(9, target.Health);
        hazard.SetDamage(2);
        StepVolume(hazard, player);
        Assert.Equal(7, target.Health);
        StepVolume(hazard, player);
        Assert.Equal(3, target.Health);
        Assert.Equal(3, hits);
    }
}

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void HazardRestorePreservesPendingOutputActivatorCooldownAndRamp()
    {
        var field = OutputEntity<TriggerHurt>("spikes");
        field.Activators = TriggerActivators.OtherSprites;
        field.Hitbox = new Box(64, 64, 64, 64);
        field.Damage = 2;
        field.DamageInterval = 0.05;
        field.DamageCap = 3;
        field.DamageModel = TriggerDamageModel.DoubleForgiveness;
        var target = OutputEntity<CommonEnemyIntegrationTests.VolumeDamageReceiver>("receiver");
        target.Health = 12;
        target.Origin = (90, 90);
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "spikes", "OnHurt", "sink", "Receive", "!activator")]);
        io.Bind();
        void Step()
        {
            target.UpdatePartition(true);
            field.PreThink();
            field.DoFrame();
        }
        Step();
        Assert.Equal(10, target.Health);
        int[] ids = [field.Index, target.Index, sink.Index];
        var queue = io.Capture();
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        io.Reset();
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(queue);
        field = Assert.IsType<TriggerHurt>(engine.Entities[ids[0]]);
        target = Assert.IsType<CommonEnemyIntegrationTests.VolumeDamageReceiver>(engine.Entities[ids[1]]);
        sink = Assert.IsType<EntityValueProbe>(engine.Entities[ids[2]]);
        io.Drain();
        Assert.Same(target, sink.Received);
        Assert.Same(field, sink.ReceivedContext.Caller);
        Assert.Same(target, sink.ReceivedContext.Activator);
        Step();
        Step();
        Assert.Equal(10, target.Health);
        Step();
        Assert.Equal(7, target.Health);
        Assert.Equal(2u, field.Triggers);
    }
}
