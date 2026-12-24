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
    public void TriggerInputSimulatesTheCallerAndTracksFirstAndLastContacts()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "AllSprites" });
        var other = CreateOccupant(190);
        var io = engine.EntityOutputs;
        var events = new List<(string Kind, Entity Actor)>();
        area.StartTouchEvent += (_, actor) => events.Add(("start", actor));
        area.OnStartTouchAll += (_, actor) => events.Add(("first", actor));
        area.EndTouchEvent += (_, actor) => events.Add(("end", actor));
        area.OnEndTouchAll += (_, actor) => events.Add(("last", actor));
        area.Occupied += (_, actor) => events.Add(("occupied", actor));
        area.Vacant += (_, actor) => events.Add(("empty", actor));
        void Send(Entity caller, string input) => io.FireTextInput(new EntityIOContext(area, player, caller), "volume", input);
        Send(other, "StartTouch");
        Send(other, "StartTouch");
        Assert.True(area.IsTouching(other));
        Assert.False(area.IsTouching(player));
        Assert.Single(area.TouchingEntities);
        StepVolume(area, player, 200);
        Send(player, "TouchTest");
        Send(player, "StartTouch");
        Send(other, "EndTouch");
        Send(other, "EndTouch");
        Send(player, "EndTouch");
        Send(player, "TouchTest");
        Assert.Equal(new (string, Entity)[]
        {
            ("start", other), ("first", other), ("start", other), ("occupied", area),
            ("start", player), ("end", other), ("end", player), ("last", player), ("empty", area)
        }, events);
        Assert.Equal(0u, area.Triggers);
    }

    [Fact]
    public void TriggerOccupancyDoesNotRepeatTheFirstEntryAfterReplacementInsideStartTouch()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "AllSprites" });
        var events = new List<string>();
        area.OnStartTouchAll += (_, actor) => events.Add("first");
        area.OnEndTouchAll += (_, actor) => events.Add("last");
        void Reenter(Entity volume, Entity actor)
        {
            area.StartTouchEvent -= Reenter;
            area.EndTouch(new(area, area, actor));
            area.StartTouch(new(area, area, actor));
        }
        area.StartTouchEvent += Reenter;
        area.StartTouch(new(area, area, player));
        Assert.True(area.IsTouching(player));
        Assert.Equal(new[] { "last", "first" }, events);
        area.EndTouch(new(area, area, player));
        Assert.Equal(new[] { "last", "first", "last" }, events);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TriggerOccupancyOnlyReportsTheFinalExitWhenAnEndTouchCallbackAdmitsAnotherActor(bool exitInsideCallback)
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "AllSprites" });
        var other = CreateOccupant(190);
        var light = Assert.Single(engine.Entities.OfType<LogicalTimer>());
        light.Disable();
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "volume", "OnStartTouchAll", "exit", "Enable"),
            new(Guid.NewGuid(), "volume", "OnEndTouchAll", "exit", "Disable")
        ]);
        io.Bind();
        var lastDepartures = new List<Entity>();
        area.OnEndTouchAll += (_, actor) => lastDepartures.Add(actor);
        area.EndTouchEvent += (_, actor) =>
        {
            if (actor != player) return;
            area.StartTouch(new(area, area, other));
            if (exitInsideCallback) area.EndTouch(new(area, area, other));
        };

        area.StartTouch(new(area, area, player));
        io.Drain();
        Assert.True(light.Enabled);
        area.EndTouch(new(area, area, player));
        io.Drain();
        if (!exitInsideCallback)
        {
            Assert.Same(other, Assert.Single(area.TouchingEntities));
            Assert.True(light.Enabled);
            Assert.Empty(lastDepartures);
            area.EndTouch(new(area, area, other));
            io.Drain();
        }

        Assert.Empty(area.TouchingEntities);
        Assert.Empty(area.SimulatedContacts);
        Assert.False(light.Enabled);
        Assert.Same(other, Assert.Single(lastDepartures));
        Assert.Equal(0, io.PendingCount);
    }

    [Fact]
    public void TriggerInputDoesNotTeleportRemotelyAndRealOverlapTakesOverOnce()
    {
        var (player, area) = LoadVolume<TriggerTeleport>("trigger_teleport", new { Target = "exit" });
        int entries = 0, exits = 0;
        area.OnStartTouchAll += (_, _) => entries++;
        area.OnEndTouchAll += (_, _) => exits++;
        var io = engine.EntityOutputs;
        io.FireInput(new EntityIOContext(area, player, player), "volume", "StartTouch");
        StepVolume(area, player, 200);
        Assert.Equal(1, entries);
        Assert.Equal(200, player.Origin.X);
        Assert.Equal(0u, area.Triggers);
        StepVolume(area, player);
        Assert.Equal(210, player.Origin.X);
        Assert.Equal(1u, area.Triggers);
        Assert.Equal(1, entries);
        StepVolume(area, player, 210);
        Assert.Equal(1, exits);
        Assert.Empty(area.TouchingEntities);
    }

    [Fact]
    public void TriggerInputHonorsActorFlagsDisableAndRemovalBeforeSlotReuse()
    {
        var (player, area) = LoadVolume<TriggerOnce>("trigger_once", new { Activators = "OtherSprites" });
        var actor = CreateOccupant(192);
        int slot = actor.Index;
        int departures = 0;
        area.OnEndTouchAll += (_, _) => departures++;
        void Begin(Entity? caller) => engine.EntityOutputs.FireTextInput(new EntityIOContext(area, actor, caller), "volume", "StartTouch");
        Begin(null);
        Begin(player);
        Begin(area);
        Assert.Empty(area.TouchingEntities);
        Begin(actor);
        Assert.True(area.IsTouching(actor));
        area.Disable();
        Begin(actor);
        Assert.Empty(area.TouchingEntities);
        area.Enable();
        Begin(actor);
        actor.Kill();
        FinishRemoval(actor);
        Assert.Equal(1, departures);
        var replacement = CreateOccupant(93);
        Assert.Equal(slot, replacement.Index);
        Assert.False(area.IsTouching(replacement));
        StepVolume(area, player, 200);
        Assert.Equal(1u, area.Triggers);
        Assert.False(area.Enabled);
    }

    [Fact]
    public void TriggerInputSimulatedSplitterDoesNotObserveASideUntilPhysicalEntry()
    {
        var (player, area) = LoadVolume<SplitterTrigger>("trigger_splitter", new { });
        area.Origin = (100, 90);
        area.Hitbox = new XSharp.Math.Fixed.Geometry.Box(65, 55, 70, 70);
        area.UpdatePartition(true);
        int entries = 0, crossings = 0;
        area.OnStartTouchAll += (_, _) => entries++;
        area.OnForward += (_, _) => crossings++;
        area.StartTouch(new(area, area, player));
        StepVolume(area, player, 200);
        Assert.Null(area.LastObservedSide(player));
        Assert.Equal(1, entries);
        StepVolume(area, player, 95);
        Assert.Equal(SplitterTriggerDirection.BACKWARD, area.LastObservedSide(player));
        StepVolume(area, player, 105);
        Assert.Equal(1, entries);
        Assert.Equal(1, crossings);
        area.DisableAndEndTouch();
        Assert.Null(area.LastObservedSide(player));
    }

    [Fact]
    public void TriggerInputCannotBypassNamedFiltersOrApplyDamageAtADistance()
    {
        var (player, area) = LoadVolume<TriggerHurt>("trigger_hurt", new { Damage = 4, Activators = "OtherSprites" });
        var actor = CreateOccupant(200);
        actor.TargetName = "target";
        var filter = SpawnTestController<FilterActivatorName>();
        filter.TargetName = "guard";
        filter.FilterName = "other";
        area.FilterName = "guard";
        var context = new EntityIOContext(area, player, actor);
        area.StartTouch(context);
        Assert.Empty(area.TouchingEntities);
        filter.FilterName = "target";
        area.StartTouch(context);
        Assert.True(area.IsTouching(actor));
        StepVolume(area, actor, 200);
        Assert.Equal(12, actor.Health);
        StepVolume(area, actor);
        Assert.Equal(8, actor.Health);
    }

    [Fact]
    public void TriggerInputDisableAndEndTouchReleasesAllOccupantsBeforeDisabling()
    {
        var (player, area) = LoadVolume<TriggerMultiple>("trigger_multiple", new { Activators = "AllSprites" });
        var other = CreateOccupant(95);
        StepVolume(area, player);
        Assert.Equal(2, area.TouchingEntities.Count());
        var exits = new List<Entity>();
        int last = 0;
        area.EndTouchEvent += (_, actor) =>
        {
            Assert.True(area.Enabled);
            exits.Add(actor);
            area.StartTouch(new(area, area, actor));
            area.DisableAndEndTouch();
        };
        area.OnEndTouchAll += (_, _) => last++;
        engine.EntityOutputs.FireInput("volume", "DisableAndEndTouch");
        Assert.False(area.Enabled);
        Assert.Empty(area.TouchingEntities);
        Assert.Equal(2, exits.Count);
        Assert.Contains(player, exits);
        Assert.Contains(other, exits);
        Assert.Equal(1, last);
        area.Enable();
        StepVolume(area, player);
        area.Disable();
        Assert.Equal(2, exits.Count);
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
