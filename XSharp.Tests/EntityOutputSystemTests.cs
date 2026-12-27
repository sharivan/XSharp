using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private T OutputEntity<T>(string name) where T : Entity, new()
    {
        T value = (T) engine.Entities.Create(typeof(T), null!).Target;
        value.TargetName = name;
        value.Spawn();
        value.NotifySpawn();
        value.PostSpawn();
        return value;
    }
    [Fact]
    public void EntitySchemaSharesReadOnlyMembersWithoutLeakingClassAliases()
    {
        var first = EntitySchema.Describe("logic_timer", typeof(LogicalTimer));
        var alias = EntitySchema.Describe("other_timer", typeof(LogicalTimer));
        Assert.Equal("logic_timer", first.ClassName);
        Assert.Equal("other_timer", alias.ClassName);
        Assert.Same(first.Properties, alias.Properties);
        Assert.Same(first.Inputs, alias.Inputs);
        Assert.Same(first.Outputs, alias.Outputs);
        Assert.Throws<NotSupportedException>(() => ((IList<System.Reflection.PropertyInfo>)first.Properties).Clear());
        Assert.Contains(alias.Properties, p => p.Name == nameof(LogicalTimer.Interval));
        Assert.Contains(alias.Inputs, i => i.Name == "Increment");
        Assert.Contains(alias.Outputs, o => o.Name == "OnTimer");
    }

    [Theory]
    [InlineData("output", "clock")]
    [InlineData("queue", "clo*")]
    [InlineData("manual", "c?ock")]
    [InlineData("text", "CLOCK")]
    public void OutputDispatchObservesRenamesOfLaterRecipients(string channel, string selector)
    {
        var io = engine.EntityOutputs;
        var source = OutputEntity<LogicalTimer>("source");
        var earlier = OutputEntity<LogicalTimer>("outside");
        var first = OutputEntity<LogicalTimer>("clock");
        var leaving = OutputEntity<LogicalTimer>("clock");
        var joining = OutputEntity<LogicalTimer>("outside");
        var last = OutputEntity<LogicalTimer>("clock");
        var calls = new List<LogicalTimer>();
        foreach (var timer in new[] { earlier, first, leaving, joining, last })
            timer.OnTimer += _ => calls.Add(timer);
        first.OnTimer += _ =>
        {
            earlier.TargetName = "clock";
            leaving.TargetName = "outside";
            joining.TargetName = "Clock";
        };
        switch (channel)
        {
            case "output":
                io.Configure([new(Guid.NewGuid(), "source", "OnUser1", selector, "FireTimer")]);
                io.Bind();
                source.FireUser1();
                break;
            case "queue": io.EnqueueInput(selector, "FireTimer", EntityIOValue.Void, 0); break;
            case "text": io.FireTextInput(selector, "FireTimer"); break;
            case "manual": io.FireInput(selector, "FireTimer"); break;
        }
        io.Drain();
        Assert.Equal(new[] { first, joining, last }, calls);
    }

    [Fact]
    public void OutputDispatchRetainsTheNamePassWhenItsLastMatchDisappears()
    {
        var first = OutputEntity<LogicalTimer>("logic_timer");
        var other = OutputEntity<LogicalTimer>("outside");
        int count = 0;
        first.OnTimer += _ => { first.TargetName = null!; count++; };
        other.OnTimer += _ => count++;
        var io = engine.EntityOutputs;
        io.EnqueueInput("logic_timer", "FireTimer", EntityIOValue.Void, 0);
        io.Drain();
        Assert.Equal(1, count);
        io.EnqueueInput("logic_timer", "FireTimer", EntityIOValue.Void, 0);
        io.Drain();
        Assert.Equal(3, count);
    }

    [Fact]
    public void OutputDispatchIsolatesSelectorFailureAndContinuesQueuedWork()
    {
        ConsoleForTest();
        var timer = OutputEntity<LogicalTimer>("clock");
        bool fail = true;
        var io = new EntityOutputSystem(engine, () => 0, entity =>
        {
            if (fail && ReferenceEquals(entity, timer))
            {
                fail = false;
                throw new InvalidDataException("Unavailable scope");
            }
            return true;
        });
        io.EnqueueInput("clock", "Increment", EntityIOValue.FromText("1"), 0);
        io.EnqueueInput("clock", "Increment", EntityIOValue.FromText("5"), 0);
        io.Drain();
        Assert.Equal(5, timer.TickCounter);
        Assert.Equal(0, io.PendingCount);
        Assert.Single(JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray());
    }

    [Fact]
    public void OutputDispatchSkipsRecycledEntitiesAndFinishesInFactoryOrder()
    {
        var first = OutputEntity<LogicalTimer>("clock");
        var removed = OutputEntity<LogicalTimer>("clock");
        var last = OutputEntity<LogicalTimer>("clock");
        int index = first.Index;
        LogicalTimer? replacement = null;
        first.OnTimer += _ =>
        {
            engine.Entities.Remove(first);
            engine.Entities.Remove(removed);
            replacement = OutputEntity<LogicalTimer>("clock");
            replacement.OnTimer += _ => replacement.Increment(1);
        };
        last.OnTimer += _ => last.Increment(1);
        var io = engine.EntityOutputs;
        io.FireTextInput("clock", "FireTimer");
        Assert.NotNull(replacement);
        Assert.Equal(index, replacement.Index);
        Assert.Equal(0, replacement.TickCounter);
        Assert.Equal(1, last.TickCounter);
    }

    [Fact]
    public void OutputWildcardTargetsSkipUnnamedEntitiesWhenAnyNameMatches()
    {
        var named = OutputEntity<LogicalTimer>("clock");
        var unnamed = OutputEntity<LogicalTimer>(null!);
        var empty = OutputEntity<LogicalTimer>("");
        var io = new EntityOutputSystem(engine, () => 0, entity =>
            ReferenceEquals(entity, named) || ReferenceEquals(entity, unnamed) || ReferenceEquals(entity, empty));

        io.EnqueueInput("*", "Increment", EntityIOValue.FromText("1"), 0);
        io.Drain();
        io.FireTextInput("*", "Increment", "2");

        Assert.Equal(3, named.TickCounter);
        Assert.Equal(0, unnamed.TickCounter);
        Assert.Equal(0, empty.TickCounter);
        Assert.Same(named, Assert.Single(io.Selector.FindAll("*")));
    }

    [Fact]
    public void OutputWildcardFallsBackToClassesOnlyWhenNoNamesMatchInScope()
    {
        var outside = OutputEntity<LogicalTimer>("outside");
        var unnamed = OutputEntity<LogicalTimer>(null!);
        var empty = OutputEntity<LogicalTimer>("");
        var io = new EntityOutputSystem(engine, () => 0, entity =>
            ReferenceEquals(entity, unnamed) || ReferenceEquals(entity, empty));

        Assert.Empty(io.Selector.FindAll("*"));
        io.EnqueueInput("*", "Increment", EntityIOValue.FromText("1"), 0);
        io.Drain();

        Assert.Equal(1, unnamed.TickCounter);
        Assert.Equal(1, empty.TickCounter);
        Assert.Equal(0, outside.TickCounter);
    }

    [Fact]
    public void OutputWildcardSourcesLoseAndRegainMembershipWithTargetName()
    {
        var io = engine.EntityOutputs;
        var source = OutputEntity<LogicalTimer>("source");
        var recipient = OutputEntity<LogicalTimer>("result");
        io.Configure([new(Guid.NewGuid(), "*", "OnUser1", "result", "Increment", "1")]);
        io.Bind();
        source.FireUser1();
        io.Drain();
        Assert.Equal(1, recipient.TickCounter);

        source.TargetName = "";
        io.Bind();
        source.FireUser1();
        Assert.Equal(0, io.PendingCount);
        Assert.False(io.HasOutputConnections(source, "OnUser1"));

        source.TargetName = null!;
        io.Bind();
        io.EmitOutput(source, "OnUser1", null);
        Assert.Equal(0, io.PendingCount);

        source.TargetName = "again";
        io.Bind();
        io.Bind();
        source.FireUser1();
        io.Drain();
        Assert.Equal(2, recipient.TickCounter);
    }

    [Theory]
    [InlineData("clock")]
    [InlineData("cl?c*")]
    public void BindingGroupRechecksMembershipWithoutDuplicateHandlers(string selector)
    {
        var io = engine.EntityOutputs;
        var clocks = Enumerable.Range(0, 32).Select(_ => OutputEntity<LogicalTimer>("CLOCK")).ToArray();
        var recipient = OutputEntity<LogicalTimer>("result");
        io.Configure([new(Guid.NewGuid(), selector, "OnTimer", "result", "Increment", "1")]);
        io.Bind();
        clocks[0].TargetName = "away";
        var added = OutputEntity<LogicalTimer>("clock");
        io.Bind();
        io.Bind();
        clocks[0].FireTimer();
        Assert.Equal(0, io.PendingCount);
        foreach (var clock in clocks.Skip(1)) clock.FireTimer();
        added.FireTimer();
        io.Drain();
        Assert.Equal(clocks.Length, recipient.TickCounter);
        clocks[0].TargetName = "cLoCk";
        added.TargetName = "away";
        io.Bind();
        added.FireTimer();
        Assert.Equal(0, io.PendingCount);
        clocks[0].FireTimer();
        io.Drain();
        Assert.Equal(clocks.Length + 1, recipient.TickCounter);
    }

    [Theory]
    [InlineData("source")]
    [InlineData("s?ur*")]
    public void RejoiningOverlappingSourceGroupsPreservesActionOrderAcrossRestore(string firstSelector)
    {
        var io = engine.EntityOutputs;
        var source = OutputEntity<LogicalTimer>("source");
        var counter = OutputEntity<MathCounter>("counter");
        var values = new List<float>();
        counter.OutValue += (_, value) => values.Add(value);
        io.Configure([
            new(Guid.NewGuid(), firstSelector, "OnUser1", "counter", "SetValue", "1"),
            new(Guid.NewGuid(), "s*", "OnUser1", "counter", "SetValue", "2")
        ]);
        io.Bind();

        float[] Deliver(Action emit)
        {
            values.Clear();
            emit();
            io.Drain();
            return values.ToArray();
        }

        var expected = new[] { 1f, 2f };
        Assert.Equal(expected, Deliver(source.FireUser1));
        source.TargetName = "second";
        io.Bind();
        Assert.Equal(new[] { 2f }, Deliver(source.FireUser1));

        source.TargetName = "source";
        io.Bind();
        io.Bind();
        var rebound = Deliver(source.FireUser1);
        float reboundValue = counter.Value;
        Assert.Equal(expected, Deliver(() => io.EmitOutput(source, "OnUser1", null)));
        io.Restore(io.Capture());
        Assert.Equal(expected, Deliver(source.FireUser1));
        Assert.Equal(2f, counter.Value);
        Assert.Equal(expected, rebound);
        Assert.Equal(2f, reboundValue);
    }

    public sealed class FailingOutputDetachProbe : LogicalEntity
    {
        private EntityEvent handlers;
        public Action OnDetach { get; set; }

        [Output]
        public event EntityEvent Pulse
        {
            add => handlers += value;
            remove
            {
                var callback = OnDetach;
                OnDetach = null;
                callback?.Invoke();
                throw new InvalidOperationException("Cannot remove this handler.");
            }
        }

        public void Fire() => handlers?.Invoke(this);
    }

    [Fact]
    public void FailedOutputDetachCannotDuplicateReboundOrRestoredActions()
    {
        var io = engine.EntityOutputs;
        var source = OutputEntity<FailingOutputDetachProbe>("second");
        var counter = OutputEntity<MathCounter>("counter");
        var values = new List<float>();
        counter.OutValue += (_, value) => values.Add(value);
        io.Configure([
            new(Guid.NewGuid(), "source", "Pulse", "counter", "SetValue", "1"),
            new(Guid.NewGuid(), "s*", "Pulse", "counter", "SetValue", "2")
        ]);
        io.Bind();
        source.OnDetach = io.Bind;
        source.TargetName = "source";
        io.Bind();
        source.Fire();
        io.Drain();
        Assert.Equal(new[] { 1f, 2f }, values);

        io.Restore(io.Capture());
        values.Clear();
        source.Fire();
        io.Drain();
        Assert.Equal(new[] { 1f, 2f }, values);
        source.TargetName = "second";
        io.Bind();
        values.Clear();
        source.Fire();
        io.Drain();
        Assert.Equal(new[] { 2f }, values);
        Assert.Single(JsonNode.Parse(io.Capture())!["Warnings"]!.AsArray());
    }

    [Theory]
    [InlineData("clock")]
    [InlineData("clo*k")]
    public void StableSourceGroupsStayWithinBindingAllocationBudget(string selector)
    {
        var io = engine.EntityOutputs;
        for (int i = 0; i < 80; i++)
            OutputEntity<LogicalTimer>("clock");
        OutputEntity<LogicalTimer>("result");
        io.Configure([new(Guid.NewGuid(), selector, "OnTimer", "result", "Increment", "1")]);
        for (int i = 0; i < 10; i++) io.Bind();

        // Allow the per-pass index, but catch per-member rescans and rebuilding
        // a non-backtracking regular expression on every frame.
        const int passes = 100;
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < passes; i++) io.Bind();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.InRange(bytes, 0L, passes * 8192L);
    }

    private void OutputFrame(long frame)
    {
        typeof(BaseEngine).GetProperty("FrameCounter")!.SetValue(engine, frame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RecipientReplacementKeepsAlreadyEmittedActionsAndFireLimits(bool byIndex)
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var old = OutputEntity<LogicalRelay>("recipient");
        var io = engine.EntityOutputs;
        var id = Guid.NewGuid();
        string target = byIndex ? "#" + old.Index : "recipient";
        io.Configure([new(id, "source", "OnTimer", target, "Increment", "3", 0.5, MaxFireCount: 2)]);
        io.Bind();
        source.FireTimer();
        OutputFrame(10);
        source.FireTimer();
        OutputFrame(30);
        io.Drain();
        Assert.Equal(1, io.PendingCount);
        io.Restore(io.Capture());
        int slot = old.Index;
        if (byIndex) engine.Entities.Remove(old);
        else old.TargetName = "former_recipient";
        var replacement = OutputEntity<LogicalTimer>("recipient");
        if (byIndex) Assert.Equal(slot, replacement.Index);
        io.Bind();
        OutputFrame(40);
        io.Drain();
        Assert.Equal(3, replacement.TickCounter);
        source.FireTimer();
        Assert.Equal(0, io.PendingCount);
        DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Text.Contains(id.ToString()) && l.Text.Contains("LogicalRelay"));
    }

    [Fact]
    public void RecipientGroupCanShrinkAndGrowWithoutSilencingItsConnection()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        OutputEntity<LogicalRelay>("recipient");
        var timer = OutputEntity<LogicalTimer>("recipient");
        var io = engine.EntityOutputs;
        var id = Guid.NewGuid();
        io.Configure([new(id, "source", "OnTimer", "recipient", "Increment", "2")]);
        io.Bind();
        source.FireTimer();
        io.Drain();
        timer.TargetName = "away";
        source.FireTimer();
        io.Drain();
        io.Restore(io.Capture());
        timer.TargetName = "recipient";
        source.FireTimer();
        io.Drain();
        Assert.Equal(4, timer.TickCounter);
        DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Text.Contains(id.ToString()) && l.Text.Contains("LogicalRelay"));
    }

    [Fact]
    public void RecipientCanReceiveValidValuesAfterInvalidQueueAndConsoleArguments()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var timer = OutputEntity<LogicalTimer>("recipient");
        var io = engine.EntityOutputs;
        var id = Guid.NewGuid();
        io.Configure([new(id, "source", "OnTimer", "recipient", "Increment")]);
        io.Bind();
        io.EmitOutput(source, "OnTimer", source, "bad");
        io.EmitOutput(source, "OnTimer", source, 3);
        io.Drain();
        Assert.Equal(3, timer.TickCounter);
        io.FireTextInput("recipient", "Increment", "bad");
        io.Restore(io.Capture());
        io.FireTextInput("recipient", "Increment", "4");
        Assert.Equal(7, timer.TickCounter);
    }

    [Fact]
    public void RecipientKeepsFiniteActionsWhenAnEmitterSuppliesAnInvalidValue()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var timer = OutputEntity<LogicalTimer>("recipient");
        var io = engine.EntityOutputs;
        var id = Guid.NewGuid();
        io.Configure([new(id, "source", "OnTimer", "recipient", "Increment", Delay: 0.5, MaxFireCount: 2)]);
        io.Bind();
        io.EmitOutput(source, "OnTimer", source, 2);
        io.EmitOutput(source, "OnTimer", source, float.NaN);
        io.Restore(io.Capture());
        io.EmitOutput(source, "OnTimer", source, new object());
        io.EmitOutput(source, "OnTimer", source, 4);
        io.EmitOutput(source, "OnTimer", source, 8);
        Assert.Equal(2, io.PendingCount);
        OutputFrame(30);
        io.Drain();
        Assert.Equal(6, timer.TickCounter);
        DrainLogs();
        Assert.Single(engine.Console.Lines, line => line.Text.Contains(id.ToString()));
    }

    public sealed class RecipientProbe : LogicalEntity
    {
        public LogicalTimer Timer { get; private set; }
        public bool Ready { get; set; }
        public int Calls { get; private set; }

        [Input] public void Assign(LogicalTimer value) => Timer = value;

        [Input] public void Run(int value)
        {
            if (!Ready) throw new InvalidOperationException("not ready");
            Calls += value;
        }
    }

    [Fact]
    public void RecipientFixedArgumentsCanResolveNewActivatorsAndRetryStatefulHandlers()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<RecipientProbe>("recipient");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnTimer", "recipient", "Assign", "!activator"),
            new(Guid.NewGuid(), "source", "OnTimer", "recipient", "Run", "5")]);
        io.Bind();
        io.EmitOutput(source, "OnTimer", target);
        io.Drain();
        Assert.Null(target.Timer);
        Assert.Equal(0, target.Calls);
        target.Ready = true;
        io.EmitOutput(source, "OnTimer", source);
        io.Drain();
        Assert.Same(source, target.Timer);
        Assert.Equal(5, target.Calls);
    }

    [Fact]
    public void RecipientManualCallsResolveCompatibleClassesAfterANameChange()
    {
        ConsoleForTest();
        var first = OutputEntity<LogicalRelay>("recipient");
        var io = engine.EntityOutputs;
        int calls = 0;
        TimerEvent handler = _ => calls++;
        io.FireInput("recipient", "Increment", 3);
        io.RegisterOutput("recipient", "OnTimer", handler);
        io.Restore(io.Capture());
        first.TargetName = "old";
        var timer = OutputEntity<LogicalTimer>("recipient");
        io.FireInput("recipient", "Increment", 3);
        io.RegisterOutput("recipient", "OnTimer", handler);
        Assert.Equal(3, timer.TickCounter);
        timer.FireTimer();
        Assert.Equal(1, calls);
    }

    [Theory]
    [InlineData("group", true)]
    [InlineData("group", false)]
    [InlineData("gr*up", false)]
    [InlineData("gro?p", true)]
    public void OutputGroupSkipsOnlyIncompatibleEmittersAndPreservesEachFireLimit(string selector, bool invalidFirst)
    {
        ConsoleForTest();
        if (invalidFirst) OutputEntity<LogicalRelay>("group");
        var first = OutputEntity<LogicalTimer>("group");
        if (!invalidFirst) OutputEntity<LogicalRelay>("group");
        var second = OutputEntity<LogicalTimer>("group");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        var id = Guid.NewGuid();
        io.Configure([new(id, selector, "OnTimer", "sink", "Increment", "3", 0.5, Once: true)]);
        io.Bind();
        first.FireTimer();
        Assert.Equal(1, io.PendingCount);
        Assert.False(io.HasOutputConnections(first, "OnTimer"));
        Assert.True(io.HasOutputConnections(second, "OnTimer"));
        io.Restore(io.Capture());
        io.Bind();
        first.FireTimer();
        second.FireTimer();
        second.FireTimer();
        Assert.Equal(2, io.PendingCount);
        OutputFrame(30);
        io.Drain();
        Assert.Equal(6, sink.TickCounter);
        DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Text.Contains(id.ToString()) && l.Text.Contains("LogicalRelay"));
    }

    [Fact]
    public void OutputGroupKeepsQueuedActionsWhenOnlyAnIncompatibleReplacementRemains()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("group");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "group", "OnTimer", "sink", "Increment", "2", 0.5)]);
        io.Bind();
        source.FireTimer();
        source.TargetName = "departed";
        OutputEntity<LogicalRelay>("group");
        io.Bind();
        io.Restore(io.Capture());
        var replacement = OutputEntity<LogicalTimer>("group");
        io.Bind();
        source.FireTimer();
        replacement.FireTimer();
        OutputFrame(30);
        io.Drain();
        Assert.Equal(4, sink.TickCounter);
    }

    [Fact]
    public void OutputGroupInvalidWildcardCannotInterruptOtherBindingsOrExplicitQueries()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        var invalid = new string('a', 2048) + "*";
        io.Configure([new(Guid.NewGuid(), invalid, "OnTimer", "sink", "Increment", "8"),
            new(Guid.NewGuid(), "source", "OnTimer", "sink", "Increment", "2")]);
        io.Bind();
        io.Bind();
        Assert.True(io.HasOutputConnections(source, "OnTimer"));
        io.EmitOutput(source, "OnTimer", source);
        source.FireTimer();
        io.Drain();
        Assert.Equal(4, sink.TickCounter);
        Assert.Equal(1, io.IsolatedCount);
    }

    [Fact]
    public void GenericPackagedEntitiesUseTypedWritablePropertiesAndKeepThemAcrossSpawn()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"logic_timer","Properties":{"targetname":"tick","Interval":23,"Enabled":false,"Origin":{"x":64,"y":48}}}"""));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var timer = engine.Entities.OfType<LogicalTimer>().Single();
        timer.NotifySpawn();
        timer.PostSpawn();
        Assert.Equal(23, timer.Interval);
        Assert.False(timer.Enabled);
        Assert.Equal(64, (double) timer.Origin.X);
        fixture["entities/entities.json"][0]!["Properties"]!["Index"] = 123;
        using var invalid = LevelPackageTests.Archive(fixture);
        Assert.Throws<System.IO.InvalidDataException>(() => LevelPackage.Read(invalid).ValidateForRuntime());
    }
    [Fact]
    public void OutputsCarryValuesAndCanOverrideThemForDeclaredInputs()
    {
        var source = OutputEntity<MathCounter>("source");
        var target = OutputEntity<MathCounter>("target");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "source", "OutValue", "target", "SetValue")]);
        engine.EntityOutputs.Bind();
        source.SetValue(5.25f);
        engine.EntityOutputs.Drain();
        Assert.Equal(5.25f, target.Value);
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "source", "OutValue", "target", "SetValue", "12.5")]);
        engine.EntityOutputs.Bind();
        source.SetValue(6);
        engine.EntityOutputs.Drain();
        Assert.Equal(12.5f, target.Value);
    }
    [Fact]
    public void DelayedOnceOutputsRestorePendingWorkWithoutRebindingTwice()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<LogicalTimer>("target");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "source", "OnTimer", "target", "Increment", "4", 0.5, true)]);
        engine.EntityOutputs.Bind();
        source.FireTimer();
        string snapshot = engine.EntityOutputs.Capture();
        Assert.Equal(1, engine.EntityOutputs.PendingCount);
        OutputFrame(29);
        engine.EntityOutputs.Drain();
        Assert.Equal(0, target.TickCounter);
        OutputFrame(30);
        engine.EntityOutputs.Drain();
        Assert.Equal(4, target.TickCounter);
        target.Reset();
        engine.EntityOutputs.Restore(snapshot);
        engine.EntityOutputs.Bind();
        source.FireTimer();
        Assert.Equal(1, engine.EntityOutputs.PendingCount);
        engine.EntityOutputs.Drain();
        Assert.Equal(4, target.TickCounter);
        Assert.Equal(0, engine.EntityOutputs.PendingCount);
    }
    [Fact]
    public void GeneratedEventBridgesAreExcludedFromEntitySerializationAndRebuiltFromIoState()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<LogicalTimer>("target");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "source", "OnTimer", "target", "Increment", "2")]);
        engine.EntityOutputs.Bind();
        source.FireTimer();
        string io = engine.EntityOutputs.Capture();
        int sourceId = source.Index, targetId = target.Index;
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes))
            engine.Entities.Serialize(writer);
        engine.EntityOutputs.Reset();
        using (var copy = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(copy))
        {
            engine.Entities.Deserialize(reader);
            reader.Resolve();
        }
        engine.EntityOutputs.Restore(io);
        engine.EntityOutputs.Drain();
        var restored = Assert.IsType<LogicalTimer>(engine.Entities[targetId]);
        Assert.Equal(2, restored.TickCounter);
        Assert.IsType<LogicalTimer>(engine.Entities[sourceId]).FireTimer();
        engine.EntityOutputs.Drain();
        Assert.Equal(4, restored.TickCounter);
    }
    [Fact]
    public void IndependentBurstSurvivesBudgetAndSaveWithOnceCountAndOrderIntact()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<MathCounter>("target");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnTimer", "target", "SetValue", "12", 0, true)]);
        io.Bind();
        for (int i = 0; i < 256; i++)
            io.EnqueueInput("target", "SetValue", EntityIOValue.FromText("5"), 0);
        source.FireTimer();
        io.EnqueueInput("target", "Add", EntityIOValue.FromText("3"), 0);
        io.Drain();
        Assert.Equal(5, target.Value);
        Assert.Equal(2, io.PendingCount);
        Assert.Equal(0, io.IsolatedCount);
        io.Drain();
        Assert.Equal(2, io.PendingCount);
        var saved = io.Capture();
        OutputFrame(engine.FrameCounter + 1);
        io.Restore(saved);
        source.FireTimer();
        Assert.Equal(2, io.PendingCount);
        io.Drain();
        Assert.Equal(15, target.Value);
        Assert.Equal(0, io.PendingCount);
    }

    [Fact]
    public void RepeatedIndependentOutputDoesNotBecomeACycleAtTheBudgetBoundary()
    {
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<LogicalTimer>("target");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnTimer", "target", "Increment", "1")]);
        io.Bind();
        for (int i = 0; i < 300; i++) source.FireTimer();
        io.Drain();
        Assert.Equal(256, target.TickCounter);
        Assert.Equal(44, io.PendingCount);
        OutputFrame(engine.FrameCounter + 1);
        io.Drain();
        Assert.Equal(300, target.TickCounter);
        Assert.Equal(0, io.IsolatedCount);
    }

    [Fact]
    public void SelfLoopCannotDiscardItsIndependentDirectSibling()
    {
        ConsoleForTest();
        var source = OutputEntity<PointConsole>("source");
        var target = OutputEntity<LogicalTimer>("target");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnLogged", "source", "Log", "cycle")]);
        io.Bind();
        source.OnLogged += _ => io.EnqueueInput("target", "Increment", EntityIOValue.FromText("1"), 0);
        source.Log("start");
        io.Drain();
        Assert.Equal(1, io.IsolatedCount);
        Assert.Equal(128, target.TickCounter);
        Assert.Equal(1, io.PendingCount);
        OutputFrame(engine.FrameCounter + 1);
        io.Drain();
        Assert.Equal(129, target.TickCounter);
        Assert.Equal(0, io.PendingCount);
    }

    [Fact]
    public void UnknownExplicitOutputsAreIsolatedOnceAndValidOutputsStillRun()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<LogicalTimer>("target");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnTimer", "target", "Increment", "3")]);
        io.Bind();
        io.EmitOutput(source, "MissingSignal", source);
        Assert.False(io.HasOutputConnections(source, "MissingSignal"));
        Assert.Equal(0, io.GetMaxOutputDelay(source, "MissingSignal"));
        io.Restore(io.Capture());
        io.EmitOutput(source, "MissingSignal", source);
        io.EmitOutput(source, "OnTimer", source);
        io.Drain();
        Assert.Equal(3, target.TickCounter);
        DrainLogs();
        Assert.Single(engine.Console.Lines, line => line.Text.Contains("MissingSignal"));
    }

    [Fact]
    public void OutputCyclesAreBoundedAndUndeclaredClrCallsAreRejectedWithoutStoppingTheWorld()
    {
        ConsoleForTest();
        var source = OutputEntity<PointConsole>("source");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "source", "OnLogged", "source", "Log", "cycle")]);
        engine.EntityOutputs.Bind();
        source.Log("start");
        engine.EntityOutputs.Drain();
        Assert.Equal(0, engine.EntityOutputs.PendingCount);
        Assert.Equal(1, engine.EntityOutputs.IsolatedCount);
        DrainLogs();
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("possible output cycle"));
        Assert.Throws<System.IO.InvalidDataException>(() => EntityOutputSystem.Invoke(source, "GetType"));
        engine.EntityOutputs.Reset();
        Assert.Equal(0, engine.EntityOutputs.PendingCount);
    }
    [Fact]
    public void EditorGuidConnectionsResolveUnnamedTargetsInPackagedLevels()
    {
        Guid sourceId = Guid.NewGuid(), targetId = Guid.NewGuid();
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "logic_timer",
            ["EditorId"] = sourceId.ToString(),
            ["Properties"] = new JsonObject { ["Interval"] = 10 },
            ["Outputs"] = new JsonArray(new JsonObject { ["id"] = Guid.NewGuid().ToString(), ["output"] = "OnTimer", ["target"] = targetId.ToString(), ["input"] = "Increment", ["parameter"] = "7" })
        });
        fixture["entities/entities.json"].AsArray().Add(new JsonObject { ["ClassName"] = "logic_timer", ["EditorId"] = targetId.ToString(), ["Properties"] = new JsonObject() });
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var timers = engine.Entities.OfType<LogicalTimer>().ToArray();
        foreach (var t in timers)
        {
            t.NotifySpawn();
            t.PostSpawn();
        }
        timers[0].FireTimer();
        engine.EntityOutputs.Drain();
        Assert.Equal(7, timers[1].TickCounter);
        Assert.Equal("_editor_" + sourceId.ToString("N"), timers[0].TargetName);
    }
    [Fact]
    public void DelayedCallerDoesNotResolveToANewEntityThatReusedItsSlot()
    {
        var source = OutputEntity<LogicalTimer>("old");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "old", "OnTimer", "!caller", "Increment", "9", 1)]);
        engine.EntityOutputs.Bind();
        source.FireTimer();
        int index = source.Index;
        engine.Entities.Remove(source);
        var replacement = OutputEntity<LogicalTimer>("new");
        Assert.Equal(index, replacement.Index);
        OutputFrame(60);
        engine.EntityOutputs.Bind();
        engine.EntityOutputs.Drain();
        Assert.Equal(0, replacement.TickCounter);
    }
    [Fact]
    public void AuthoredSourcesWithTheSameTargetNameKeepTheirOwnOutputConnections()
    {
        var first = OutputEntity<LogicalTimer>("shared");
        var second = OutputEntity<LogicalTimer>("shared");
        var target = OutputEntity<LogicalTimer>("target");
        Guid one = Guid.NewGuid(), two = Guid.NewGuid();
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "@" + one.ToString("N"), "OnTimer", "target", "Increment", "2"), new(Guid.NewGuid(), "@" + two.ToString("N"), "OnTimer", "target", "Increment", "3")]);
        engine.EntityOutputs.RegisterEntity(one, first);
        engine.EntityOutputs.RegisterEntity(two, second);
        engine.EntityOutputs.Bind();
        first.FireTimer();
        engine.EntityOutputs.Drain();
        Assert.Equal(2, target.TickCounter);
        second.FireTimer();
        engine.EntityOutputs.Drain();
        Assert.Equal(5, target.TickCounter);
    }
    [Fact]
    public void NullableEntityStringsAndCommonLifecycleIoAreAvailableToAuthoring()
    {
        var schema = EntitySchema.Describe("point_console", typeof(PointConsole));
        using var json = JsonDocument.Parse("{\"Message\":null}");
        var logger = OutputEntity<PointConsole>("source");
        logger.ApplyLevelProperties(EntitySchema.ReadProperties(schema, json.RootElement));
        Assert.Null(logger.Message);
        Assert.Contains(schema.Outputs, o => o.Name == "OnSpawn");
        Assert.Contains(schema.Outputs, o => o.Name == "OnKilled");
        Assert.Contains(schema.Inputs, i => i.Name == "Enable");
        Assert.Contains(schema.Inputs, i => i.Name == "Kill");
    }
    [Fact]
    public void NonfiniteOutputPayloadIsDiagnosedInsteadOfEscapingTheEmitter()
    {
        ConsoleForTest();
        var source = OutputEntity<MathCounter>("source");
        var target = OutputEntity<MathCounter>("target");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "source", "OutValue", "target", "SetValue")]);
        engine.EntityOutputs.Bind();
        source.SetValue(float.NaN);
        DrainLogs();
        Assert.Equal(0, engine.EntityOutputs.PendingCount);
        Assert.Equal(0, target.Value);
        Assert.Contains(engine.Console.Lines, line => line.Text.Contains("nonfinite"));
    }
    [Fact]
    public void InheritedInputAndOutputMetadataRemainResolvableAfterSaveLoad()
    {
        using var bytes = new MemoryStream();
        using (var writer = new BinarySerializer(bytes))
        {
            writer.WriteMethodInfo(typeof(LogicalTimer).GetMethod("Enable")!, false, false);
            writer.WriteEventInfo(typeof(LogicalTimer).GetEvent("SpawnEvent")!, false);
        }
        using var copy = new MemoryStream(bytes.ToArray());
        using var reader = new BinarySerializer(copy);
        Assert.Equal(typeof(LogicalTimer).GetMethod("Enable"), reader.ReadMethodInfo(typeof(LogicalTimer)));
        Assert.Equal(typeof(LogicalTimer).GetEvent("SpawnEvent"), reader.ReadEventInfo(typeof(LogicalTimer)));
    }
    [Fact]
    public void PackagedEntityPropertiesResolveForwardGuidAndTypedReferencesWithoutOutputs()
    {
        Guid lineId = Guid.NewGuid(), branchId = Guid.NewGuid();
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "logic_line_to",
            ["EditorId"] = lineId.ToString(),
            ["Properties"] = new JsonObject { ["StartEntity"] = branchId.ToString(), ["EndEntity"] = "end" }
        });
        fixture["entities/entities.json"].AsArray().Add(new JsonObject { ["ClassName"] = "logic_branch_listener", ["Properties"] = new JsonObject { ["Branch01"] = branchId.ToString() } });
        fixture["entities/entities.json"].AsArray().Add(new JsonObject { ["ClassName"] = "logic_branch", ["EditorId"] = branchId.ToString(), ["Properties"] = new JsonObject { ["targetname"] = "end" } });
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        var line = engine.Entities.OfType<LogicalLineTo>().Single();
        var branch = engine.Entities.OfType<LogicalBranch>().Single();
        Assert.Same(branch, line.StartEntity);
        Assert.Same(branch, line.EndEntity);
        Assert.Same(branch, engine.Entities.OfType<LogicalBranchListener>().Single().Branch01);
        EntityOutputSystem.Invoke(line, "SetStartEntity", "\"!activator\"", line, branch);
        Assert.Same(branch, line.StartEntity);
        EntityOutputSystem.Invoke(line, "SetStartEntity", "null");
        Assert.Null(line.StartEntity);
        using var value = JsonDocument.Parse("{\"x\":2.5,\"y\":-3}");
        var vector = Assert.IsType<XSharp.Math.Geometry.Vector2>(EntitySchema.ConvertValue(value.RootElement, typeof(XSharp.Math.Geometry.Vector2)));
        Assert.Equal(2.5f, vector.X);
        Assert.Equal(-3, vector.Y);
    }
    [Fact]
    public void UnresolvedPropertyLinksSurviveSnapshotsAndRejectWrongEntityClasses()
    {
        var owner = OutputEntity<LogicalLineTo>("line");
        using var properties = JsonDocument.Parse("{\"StartEntity\":\"future\"}");
        owner.ApplyLevelProperties(EntitySchema.ReadProperties(EntitySchema.Describe("line", typeof(LogicalLineTo)), properties.RootElement));
        string state = engine.EntityOutputs.Capture();
        engine.EntityOutputs.Restore(state);
        Assert.Null(owner.StartEntity);
        var future = OutputEntity<LogicalTimer>("future");
        engine.EntityOutputs.Bind();
        Assert.Same(future, owner.StartEntity);
        Assert.Throws<System.IO.InvalidDataException>(() => engine.EntityOutputs.ResolveReference(new("future", typeof(LogicalBranch))));
        var bad = JsonNode.Parse(state)!;
        bad["Pending"] = new JsonArray(new JsonObject { ["Frame"] = 0, ["Order"] = 0, ["Connection"] = Guid.NewGuid().ToString() });
        Assert.Throws<System.IO.InvalidDataException>(() => engine.EntityOutputs.Restore(bad.ToJsonString()));
    }
    [Fact]
    public void OriginalPlacementsCanExplicitlySelectTheirContentGameWithoutChangingTheLevelGame()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"original_object","Properties":{"game":"X3","id":123,"subid":7,"origin":{"x":12,"y":34}}}"""));
        ushort observed = 0;
        engine.Content.Register(XSharp.Engine.Content.OriginalGame.X3, 123, (_, subtype, origin) => { observed = subtype; return null!; });
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        Assert.Equal((ushort) 7, observed);
        Assert.Contains(engine.Content.RegisteredObjects, p => p.Game == XSharp.Engine.Content.OriginalGame.X3 && p.EventId == 123 && p.Subtype == null);
    }
    [Theory]
    [InlineData("target", "MissingInput", "1")]
    [InlineData("target", "Increment", "invalid number")]
    [InlineData("", "Increment", "1")]
    [InlineData("target", "", "1")]
    [InlineData("!not_a_selector", "Increment", "1")]
    public void BrokenOutputRoutesWarnOnceAndDoNotStopHealthyRoutes(string targetName, string input, string parameter)
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        var target = OutputEntity<LogicalTimer>("target");
        Guid bad = Guid.NewGuid();
        engine.EntityOutputs.Configure([new(bad, "source", "OnTimer", targetName, input, parameter), new(Guid.NewGuid(), "source", "OnTimer", "target", "Increment", "2")]);
        engine.EntityOutputs.Bind();
        for (int i = 0; i < 5; i++)
        {
            source.FireTimer();
            engine.EntityOutputs.Drain();
        }
        DrainLogs();
        Assert.Equal(10, target.TickCounter);
        Assert.Equal(1, engine.EntityOutputs.IsolatedCount);
        Assert.Equal(0, engine.EntityOutputs.PendingCount);
        Assert.Single(engine.Console.Lines, l => l.Text.Contains(bad.ToString()) && l.Text.Contains("isolated"));
        string state = engine.EntityOutputs.Capture();
        engine.EntityOutputs.Restore(state);
        source.FireTimer();
        engine.EntityOutputs.Drain();
        DrainLogs();
        Assert.Equal(12, target.TickCounter);
        Assert.Single(engine.Console.Lines, l => l.Text.Contains(bad.ToString()) && l.Text.Contains("isolated"));
    }
    [Fact]
    public void MissingOutputsAndLegacyIoFailuresAreIsolatedWithoutRepeatedDiagnostics()
    {
        ConsoleForTest();
        var source = OutputEntity<LogicalTimer>("source");
        Guid bad = Guid.NewGuid();
        engine.EntityOutputs.Configure([new(bad, "source", "MissingOutput", "source", "Reset")]);
        for (int i = 0; i < 5; i++)
            engine.EntityOutputs.Bind();
        for (int i = 0; i < 5; i++)
        {
            engine.Entities.FireInput("missing", "Reset");
            engine.Entities.FireInput("source", "NotExposed");
            engine.Entities.RegisterOutput("source", "MissingOutput", (TimerEvent) (_ => { }));
        }
        engine.Entities.FireInput("source", "Increment", 7);
        DrainLogs();
        Assert.Equal(7, source.TickCounter);
        Assert.Equal(3, engine.EntityOutputs.IsolatedCount);
        Assert.Equal(3, engine.Console.Lines.Count(l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning && l.Text.Contains("isolated")));
        Assert.Single(engine.Console.Lines, l => l.Text.Contains("missing.Reset") && l.Text.Contains("skipped"));
        engine.EntityOutputs.Restore(engine.EntityOutputs.Capture());
        engine.Entities.FireInput("missing", "Reset");
        engine.EntityOutputs.Bind();
        DrainLogs();
        Assert.Equal(3, engine.Console.Lines.Count(l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning && l.Text.Contains("isolated")));
        Assert.Single(engine.Console.Lines, l => l.Text.Contains("missing.Reset") && l.Text.Contains("skipped"));
    }
}
