using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private static void RespawnController(LogicalEntity controller)
    {
        controller.Respawnable = true;
        controller.Kill();
        controller.Cleanup();
        controller.Spawn();
        controller.NotifySpawn();
        controller.PostSpawn();
    }

    [Fact]
    public void LogicalControllerLifetimeRestartsOnceAndFrameTimerBeforeSpawnCallbacks()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        var once = OutputEntity<LogicalRandom>("once");
        once.Once = true;
        Assert.NotEqual(0u, once.Trigger());
        once.Disable();
        once.Enable();
        Assert.Equal(0u, once.Trigger());
        uint draw = 0;
        once.SpawnEvent += _ => draw = once.Trigger();
        RespawnController(once);
        Assert.NotEqual(0u, draw);
        Assert.Equal(0u, once.Trigger());

        var timer = OutputEntity<LogicalTimer>("timer");
        timer.Interval = 4;
        TickLogicTimer(timer, 3);
        Assert.Equal(3, timer.TickCounter);
        timer.SpawnEvent += _ => Assert.Equal(0, timer.TickCounter);
        RespawnController(timer);
        TickLogicTimer(timer, 4);
        Assert.Equal(4, timer.TickCounter);
        TickLogicTimer(timer, 1);
        Assert.Equal(0, timer.TickCounter);
    }

    [Fact]
    public void LogicalControllerLifetimeKeepsFirstTimerPulseAndRandomPeriodFromSpawn()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        var timer = OutputEntity<IgnoredCustomEventTimer>("timer");
        timer.UpDown = timer.UseRandomTime = true;
        timer.LowerRandomBound = 0.1;
        timer.UpperRandomBound = 0.3;
        int draws = 0, lows = 0, highs = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        timer.OnTimerLow += _ => lows++;
        timer.OnTimerHigh += _ => highs++;
        timer.SpawnEvent += _ => timer.FireTimer();
        RespawnController(timer);
        Assert.Equal((1, 1, 0), (draws, lows, highs));
        TickLogicTimer(timer, timer.ScheduledFrames);
        Assert.Equal((2, 1, 1), (draws, lows, highs));
    }

    [Fact]
    public void LogicalControllerLifetimeKeepsShuffleDrawMadeInsideSpawn()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        var router = OutputEntity<LogicalCase>("case");
        var draws = new List<int>();
        router.OnCase01 += _ => draws.Add(1);
        router.OnCase02 += _ => draws.Add(2);
        router.SpawnEvent += _ => router.PickRandomShuffle();
        for (int i = 0; i < 16; i++)
        {
            RespawnController(router);
            router.PickRandomShuffle();
            Assert.NotEqual(draws[^2], draws[^1]);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LogicalControllerLifetimeRearmCannotUnlockAnotherTrigger(bool respawn)
    {
        var relay = OutputEntity<LogicalRelay>("relay");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 0.1)]);
        io.Bind();
        relay.Trigger();
        OutputFrame(2);
        if (respawn) RespawnController(relay);
        else relay.EnableRefire();
        relay.Trigger();
        OutputFrame(7);
        io.Drain();
        Assert.Equal(1, sink.TickCounter);
        Assert.True(relay.WaitingForRefire);
        OutputFrame(9);
        io.Drain();
        Assert.Equal(2, sink.TickCounter);
        Assert.False(relay.WaitingForRefire);
    }

    [Fact]
    public void LogicalControllerLifetimeOnlyDiscardsPrivateCallsAcrossQueueRestore()
    {
        var relay = OutputEntity<LogicalRelay>("relay");
        var io = engine.EntityOutputs;
        io.Configure([]);
        io.Bind();
        relay.Trigger();
        io.EnqueueInput("!self", "EnableRefire", EntityIOValue.Void, 0, new(relay, relay, relay));
        var snapshot = io.Capture();
        io.Reset();
        io.Restore(snapshot);
        Assert.Equal(2, io.PendingCount);
        RespawnController(relay);
        Assert.Equal(1, io.PendingCount);
        relay.Trigger();
        io.Drain();
        Assert.False(relay.WaitingForRefire);
    }

    [Fact]
    public void LogicalControllerLifetimeRelayCannotRearmAfterRestoreInsideOnTrigger()
    {
        OutputFrame(900);
        var relay = OutputEntity<LogicalRelay>("relay");
        var clock = OutputEntity<LogicalTimer>("clock");
        var sink = OutputEntity<MathCounter>("sink");
        int relayId = relay.Index, sinkId = sink.Index;
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "clock", "OnTimer", "sink", "Add", "7", 0.1, true)]);
        io.Bind();
        clock.FireTimer();
        var saved = io.Capture();
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes))
            engine.Entities.Serialize(writer);

        // Replace both the factory contents and the queue before the old Trigger returns.
        io.Reset();
        relay.OnTrigger += (_, _) =>
        {
            using var copy = new MemoryStream(bytes.ToArray());
            using var reader = new EngineBinarySerializer(copy);
            engine.Entities.Deserialize(reader);
            reader.Resolve();
            io.Restore(saved);
        };
        io.EnqueueInput("sink", "Add", EntityIOValue.FromText("3"), 0);
        io.EnqueueInput("relay", "Trigger", EntityIOValue.Void, 0);
        io.EnqueueInput("sink", "Add", EntityIOValue.FromText("17"), 0);
        io.Drain();

        var restoredRelay = Assert.IsType<LogicalRelay>(engine.Entities[relayId]);
        var restoredSink = Assert.IsType<MathCounter>(engine.Entities[sinkId]);
        Assert.NotSame(relay, restoredRelay);
        Assert.False(restoredRelay.WaitingForRefire);
        Assert.Equal(3f, sink.Value);
        Assert.Equal(0f, restoredSink.Value);

        // Saving again immediately must preserve only the original delayed output.
        io.Restore(io.Capture());
        Assert.Equal(1, io.PendingCount);
        OutputFrame(905);
        io.Drain();
        Assert.Equal(0f, restoredSink.Value);
        OutputFrame(906);
        io.Drain();
        Assert.Equal(7f, restoredSink.Value);
        Assert.Equal(0, io.PendingCount);
    }

    [Fact]
    public void LogicalControllerLifetimeDiscardedMenuCannotDeliverToItsRestoredNamesake()
    {
        PrepareMenuHost();
        var menu = engine.Stage.CreateLayout("controls");
        var relay = menu.Add<LogicalRelay>(new { TargetName = "restore" });
        var sink = menu.Add<MathCounter>(new { TargetName = "sink" });
        menu.Active = true;
        menu.Advance(Keys.NONE);
        int sinkId = sink.Index;
        menu.Outputs.EnqueueInput("sink", "Add", EntityIOValue.FromText("5"), 2.0 / Consts.TICKRATE);
        var stage = engine.Stage.Capture();
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes))
            engine.Entities.Serialize(writer);

        // The first input replaces the layout while its old queue is draining.
        relay.OnTrigger += (_, _) =>
        {
            engine.Stage.Clear();
            using var copy = new MemoryStream(bytes.ToArray());
            using var reader = new EngineBinarySerializer(copy);
            engine.Entities.Deserialize(reader);
            reader.Resolve();
            engine.Stage.Restore(stage);
        };
        menu.Outputs.EnqueueInput("restore", "Trigger", EntityIOValue.Void, 0);
        menu.Outputs.EnqueueInput("sink", "Add", EntityIOValue.FromText("7"), 0);
        menu.Outputs.Drain();

        var restored = engine.Stage.GetMenuLayout("controls");
        var counter = Assert.IsType<MathCounter>(engine.Entities[sinkId]);
        Assert.NotSame(menu, restored);
        Assert.NotSame(sink, counter);
        Assert.Equal(0f, counter.Value);
        Assert.Equal(0, menu.Outputs.PendingCount);
        Assert.Equal(1, restored.Outputs.PendingCount);
        restored.Advance(Keys.NONE);
        Assert.Equal(0f, counter.Value);
        restored.Advance(Keys.NONE);
        Assert.Equal(5f, counter.Value);
        Assert.Equal(0, restored.Outputs.PendingCount);
    }

    [Fact]
    public void LogicalControllerLifetimeDiscardsStaleComparisonsAndBranchNotifications()
    {
        var multi = OutputEntity<LogicalMultiCompare>("multi");
        var branch = OutputEntity<LogicalBranch>("branch");
        var listener = OutputEntity<LogicalBranchListener>("listener");
        var io = engine.EntityOutputs;
        io.Configure([]);
        io.Bind();
        listener.Branch01 = branch;
        branch.SetValue(true);
        io.FireTextInput(new(branch, branch, branch, Guid.NewGuid()), "multi", "InputValue", "5");
        Assert.Equal(2, io.PendingCount);
        RespawnController(multi);
        Assert.Equal(1, io.PendingCount);
        RespawnController(listener);
        Assert.Equal(0, io.PendingCount);
    }

    [Fact]
    public void LogicalControllerLifetimeRearmFollowsItsOwnerWhileMapOutputsStayOnTheMapClock()
    {
        PrepareMenuHost();
        var relay = OutputEntity<LogicalRelay>("relay");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Increment", "1", 0.1)]);
        io.Bind();
        // OutputEntity already completed the spawn callbacks outside the game loop.
        engine.spawnedEntities.Remove(relay);
        OutputFrame(900);
        relay.Trigger();
        OutputFrame(902);
        var menu = engine.Stage.CreateLayout("controls");
        menu.Active = true;
        menu.Attach(relay);
        Assert.Equal(1, io.PendingCount);
        Assert.Equal(1, menu.Outputs.PendingCount);
        for (int i = 0; i < 4; i++) menu.Advance(Keys.NONE);
        Assert.True(relay.WaitingForRefire);
        menu.Advance(Keys.NONE);
        Assert.False(relay.WaitingForRefire);
        Assert.Equal(0, sink.TickCounter);
        OutputFrame(906);
        io.Drain();
        Assert.Equal(1, sink.TickCounter);

        menu.Outputs.FireTextInput("relay", "Trigger", "");
        Assert.True(relay.WaitingForRefire);
        menu.Detach(relay);
        Assert.Equal(0, menu.Outputs.PendingCount);
        io.Drain();
        Assert.True(relay.WaitingForRefire);
        OutputFrame(907);
        io.Drain();
        Assert.False(relay.WaitingForRefire);
    }

    [Fact]
    public void LogicalControllerLifetimeCancelPendingAfterTransferVisitsInactiveMenuQueues()
    {
        PrepareMenuHost();
        var relay = OutputEntity<LogicalRelay>("relay");
        var sink = OutputEntity<MathCounter>("sink");
        var first = engine.Stage.CreateLayout("first");
        var second = engine.Stage.CreateLayout("second");
        first.Attach(relay);
        first.Attach(sink);
        var io = first.Outputs;
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Add", "1", 0.1)]);
        io.Bind();
        io.FireTextInput("relay", "Trigger");
        Assert.Equal(2, io.PendingCount);

        first.Active = false;
        second.Attach(relay);
        io.Bind();
        Assert.Equal(1, io.PendingCount);
        Assert.Equal(1, second.Outputs.PendingCount);
        second.Outputs.FireTextInput("relay", "CancelPending");
        Assert.False(relay.WaitingForRefire);
        Assert.Equal(0, io.PendingCount);
        Assert.Equal(0, second.Outputs.PendingCount);
        first.Active = true;
        for (int i = 0; i < 8; i++) first.Advance(Keys.NONE);
        Assert.Equal(0f, sink.Value);
    }

    [Fact]
    public void LogicalControllerLifetimeCancelPendingAfterTransferPreservesTheOtherRelayWithTheSameName()
    {
        PrepareMenuHost();
        var moved = OutputEntity<LogicalRelay>("relay");
        var other = OutputEntity<LogicalRelay>("relay");
        var sink = OutputEntity<MathCounter>("sink");
        var io = engine.LevelOutputs;
        var callers = new List<Entity>();
        sink.OutValue += (_, _) => callers.Add(io.CurrentContext.Caller);
        io.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Add", "1", 0.1)]);
        io.Bind();
        engine.spawnedEntities.Remove(moved);
        OutputFrame(900);
        moved.Trigger();
        other.Trigger();
        Assert.Equal(4, io.PendingCount);

        OutputFrame(902);
        var menu = engine.Stage.CreateLayout("controls");
        menu.Active = true;
        menu.Attach(moved);
        io.Bind();
        // Both public actions stay on the gameplay clock. Only the moved relay's rearm follows it.
        Assert.Equal(3, io.PendingCount);
        Assert.Equal(1, menu.Outputs.PendingCount);
        menu.Outputs.FireTextInput("relay", "CancelPending");
        Assert.False(moved.WaitingForRefire);
        Assert.True(other.WaitingForRefire);
        Assert.Equal(0, menu.Outputs.PendingCount);
        Assert.Equal(2, io.PendingCount);

        OutputFrame(906);
        io.Drain();
        Assert.Equal(1f, sink.Value);
        Assert.Same(other, Assert.Single(callers));
        Assert.True(other.WaitingForRefire);
        OutputFrame(907);
        io.Drain();
        Assert.False(other.WaitingForRefire);
        Assert.Equal(0, io.PendingCount);
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(0.1, 6, false)]
    [InlineData(0.1, 6, true)]
    public void LogicalControllerLifetimeRearmFollowsRelayMovedInsideOnTrigger(double delay, int deliveryTicks, bool once)
    {
        PrepareMenuHost();
        OutputFrame(900);
        var origin = engine.Stage.CreateLayout("origin");
        var destination = engine.Stage.CreateLayout("destination");
        origin.Active = destination.Active = true;
        var relay = origin.Add<LogicalRelay>(new { TargetName = "relay" });
        var original = origin.Add<MathCounter>(new { TargetName = "sink" });
        var other = destination.Add<MathCounter>(new { TargetName = "sink" });
        origin.Outputs.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Add", "3", delay, once)]);
        destination.Outputs.Configure([new(Guid.NewGuid(), "relay", "OnTrigger", "sink", "Add", "5")]);
        origin.Advance(Keys.NONE);
        destination.Advance(Keys.NONE);
        destination.Advance(Keys.NONE);

        // Transfer after the original action is queued but before Trigger schedules its rearm.
        void Move(LogicalRelay sender, Entity activator)
        {
            sender.OnTrigger -= Move;
            destination.Attach(sender);
        }
        relay.OnTrigger += Move;
        origin.Outputs.FireTextInput("relay", "Trigger");
        Assert.Same(destination, engine.EntityLayout(relay));
        Assert.True(relay.WaitingForRefire);
        Assert.Equal(1, origin.Outputs.PendingCount);
        Assert.Equal(1, destination.Outputs.PendingCount);
        origin.Outputs.Bind();
        origin.Outputs.Drain();

        // Once-only actions are exhausted when queued and no longer delay refire.
        int remainingDelay = once ? 0 : deliveryTicks;
        for (int tick = 0; tick < remainingDelay; tick++)
        {
            destination.Advance(Keys.NONE);
            Assert.True(relay.WaitingForRefire);
        }
        destination.Advance(Keys.NONE);
        Assert.False(relay.WaitingForRefire);
        Assert.Equal(0f, other.Value);
        Assert.Equal(deliveryTicks == 0 ? 3f : 0f, original.Value);
        for (int tick = 1; tick <= deliveryTicks; tick++)
        {
            origin.Advance(Keys.NONE);
            Assert.Equal(tick == deliveryTicks ? 3f : 0f, original.Value);
        }

        destination.Outputs.FireTextInput("relay", "Trigger");
        destination.Outputs.Drain();
        Assert.Equal(5f, other.Value);
        Assert.Equal(3f, original.Value);
        destination.Advance(Keys.NONE);
        Assert.False(relay.WaitingForRefire);
        Assert.Equal(0, origin.Outputs.PendingCount);
        Assert.Equal(0, destination.Outputs.PendingCount);
        Assert.Equal(0, engine.EntityOutputs.PendingCount);
    }

    [Fact]
    public void LogicalControllerLifetimeFullQueueCannotJamARelay()
    {
        var relay = OutputEntity<LogicalRelay>("relay");
        var io = engine.EntityOutputs;
        for (int i = 0; i < 4096; i++)
            io.EnqueueInput("!self", "Disable", EntityIOValue.Void, 1, new(relay, relay, relay));
        relay.Trigger();
        Assert.False(relay.WaitingForRefire);
        Assert.Equal(4096, io.CancelEvents(relay));
        relay.Trigger();
        Assert.True(relay.WaitingForRefire);
    }
}
