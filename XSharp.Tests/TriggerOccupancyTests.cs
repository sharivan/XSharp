using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private VolumeDamageReceiver CreateOccupant(int x)
    {
        var type = typeof(VolumeDamageReceiver);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var occupant = engine.Entities.Create<VolumeDamageReceiver>().Target;
        occupant.Alive = true;
        occupant.Health = 12;
        occupant.Origin = (x, 92);
        occupant.UpdatePartition(true);
        return occupant;
    }

    [Fact]
    public void TriggerOccupancyReportsOnlyFirstEntryAndFinalExitIndependentlyOfRefire()
    {
        var (player, volume) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Wait = 30, Activators = "AllSprites" });
        var other = CreateOccupant(180);
        var crossings = new List<(string Event, Entity Actor)>();
        volume.StartTouchEvent += (_, actor) => crossings.Add(("entry", actor));
        volume.OnStartTouchAll += (_, actor) => crossings.Add(("first", actor));
        volume.EndTouchEvent += (_, actor) => crossings.Add(("exit", actor));
        volume.OnEndTouchAll += (_, actor) => crossings.Add(("last", actor));
        var counter = engine.Entities.OfType<LogicalTimer>().Single();
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "volume", "OnStartTouch", "exit", "Increment", "1"),
            new(Guid.NewGuid(), "volume", "OnStartTouchAll", "exit", "Increment", "10"),
            new(Guid.NewGuid(), "volume", "OnEndTouch", "exit", "Increment", "100"),
            new(Guid.NewGuid(), "volume", "OnEndTouchAll", "exit", "Increment", "1000")
        ]);
        io.Bind();
        void Check(int x, int expected)
        {
            StepVolume(volume, player, x);
            io.Drain();
            Assert.Equal(expected, counter.TickCounter);
        }
        Check(90, 11);
        other.Origin = (95, 90);
        Check(90, 12);
        Check(90, 12);
        Check(190, 112);
        other.Origin = (190, 90);
        Check(190, 1212);
        Assert.Equal(new (string, Entity)[]
        {
            ("entry", player), ("first", player), ("entry", other),
            ("exit", player), ("exit", other), ("last", other)
        }, crossings);
        Check(90, 1223);
        Assert.Equal(1u, volume.Triggers);
    }

    [Fact]
    public void TriggerOccupancyRemovalEndsContactBeforeIndexReuseAndResetsDamageClock()
    {
        var (player, volume) = LoadVolume<TriggerHurt>("trigger_hurt",
            new { Damage = 2, DamageInterval = 10, Activators = "OtherSprites" });
        var actor = CreateOccupant(92);
        int index = actor.Index;
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "volume", "OnEndTouchAll", "exit", "Increment", "1")]);
        io.Bind();
        StepVolume(volume, player);
        Assert.Equal(10, actor.Health);
        actor.Kill();
        FinishRemoval(actor);
        io.Drain();
        Assert.Equal(1, engine.Entities.OfType<LogicalTimer>().Single().TickCounter);
        var replacement = CreateOccupant(93);
        Assert.Equal(index, replacement.Index);
        Assert.False(volume.IsTouching(replacement));
        StepVolume(volume, player);
        Assert.Equal(10, replacement.Health);
    }

    [Fact]
    public void TriggerOccupancyCleanupAfterAnOrdinaryExitDoesNotSendAnotherSignal()
    {
        var (player, volume) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "OtherSprites" });
        var actor = CreateOccupant(92);
        int last = 0;
        volume.OnEndTouchAll += (_, _) => last++;
        StepVolume(volume, player);
        actor.Origin = (195, 90);
        StepVolume(volume, player);
        Assert.Equal(1, last);
        actor.Kill();
        FinishRemoval(actor);
        Assert.Equal(1, last);
    }

    [Fact]
    public void TriggerOccupancyTestUsesLastContactPassAndNeverPulsesWhileDisabled()
    {
        var (player, volume) = LoadVolume<TriggerMultiple>("trigger_multiple", new { });
        var io = engine.EntityOutputs;
        var counter = engine.Entities.OfType<LogicalTimer>().Single();
        io.Configure([
            new(Guid.NewGuid(), "volume", "OnTouching", "exit", "Increment", "1"),
            new(Guid.NewGuid(), "volume", "OnNotTouching", "exit", "Increment", "10")
        ]);
        io.Bind();
        void Query(int expected)
        {
            io.FireInput("volume", "TouchTest");
            io.Drain();
            Assert.Equal(expected, counter.TickCounter);
        }
        Query(10);
        StepVolume(volume, player);
        StepVolume(volume, player);
        Query(11);
        volume.Disable();
        Query(11);
        volume.Enable();
        Query(21);
        StepVolume(volume, player);
        Query(22);
        StepVolume(volume, player, 190);
        Query(32);
    }
}

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void TriggerOccupancyQueryUsesTheTriggerAsActivatorAndCallerAfterRestore()
    {
        var field = OutputEntity<TriggerMultiple>("area");
        var other = OutputEntity<LogicalTimer>("actor");
        field.touchingEntities.Add(other);
        int index = field.Index;
        using var state = new MemoryStream();
        using (var writer = new EngineBinarySerializer(state)) engine.Entities.Serialize(writer);
        using var copy = new MemoryStream(state.ToArray());
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        var restored = Assert.IsType<TriggerMultiple>(engine.Entities[index]);
        var sink = OutputEntity<EntityValueProbe>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "area", "OnTouching", "sink", "Receive", "!activator")]);
        io.Bind();
        io.FireTextInput(new EntityIOContext(sink, sink, sink), "area", "TouchTest");
        io.Drain();
        Assert.Same(restored, sink.Received);
        Assert.Same(restored, sink.ReceivedContext.Caller);
        Assert.Same(restored, sink.ReceivedContext.Activator);
    }
}
