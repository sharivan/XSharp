using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Fact]
    public void LogicTimerRandomPeriodAndAlternatingOutputSurviveSave()
    {
        var timer = OutputEntity<LogicalTimer>("timer");
        var sink = OutputEntity<LogicalTimer>("sink");
        var io = engine.EntityOutputs;
        io.Configure([
            new(Guid.NewGuid(), "timer", "OnTimerLow", "sink", "Increment", "1"),
            new(Guid.NewGuid(), "timer", "OnTimerHigh", "sink", "Increment", "10"),
            new(Guid.NewGuid(), "timer", "OnTimer", "sink", "Increment", "100")
        ]);
        io.Bind();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x0D37));
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        timer.UpDown = true;
        io.FireTextInput("timer", "LowerRandomBound", "0.1");
        io.FireTextInput("timer", "UpperRandomBound", "0.2");
        io.FireTextInput("timer", "UseRandomTime", "1");
        timer.FireTimer();
        io.Drain();
        Assert.Equal(1, sink.TickCounter);
        Assert.True(timer.NextHigh);
        int period = timer.ScheduledFrames;
        Assert.InRange(period, 6, 12);
        TickLogicTimer(timer, 2);
        int timerIndex = timer.Index, sinkIndex = sink.Index;
        var state = io.Capture();
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        io.Reset();
        using (var stream = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(stream)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        io.Restore(state);
        timer = Assert.IsType<LogicalTimer>(engine.Entities[timerIndex]);
        sink = Assert.IsType<LogicalTimer>(engine.Entities[sinkIndex]);
        Assert.Equal(period, timer.ScheduledFrames);
        TickLogicTimer(timer, period - 3);
        io.Drain();
        Assert.Equal(1, sink.TickCounter);
        Assert.Equal(1, draws);
        TickLogicTimer(timer, 1);
        io.Drain();
        Assert.Equal(11, sink.TickCounter);
        Assert.False(timer.NextHigh);
        Assert.Equal(2, draws);
    }

    [Fact]
    public void LogicTimerPackagedStartDisabledAndToggleRespectRefireTime()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse(
            """{"ClassName":"logic_timer","Properties":{"StartDisabled":true,"RefireTime":0.05}}"""));
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        package.ValidateForRuntime();
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var timer = engine.Entities.OfType<LogicalTimer>().Single();
        timer.NotifySpawn();
        timer.PostSpawn();
        Assert.False(timer.Enabled);
        int calls = 0;
        timer.OnTimer += _ => calls++;
        timer.Toggle();
        TickLogicTimer(timer, 2);
        timer.Enable();
        TickLogicTimer(timer, 2);
        Assert.Equal(0, calls);
        TickLogicTimer(timer, 1);
        Assert.Equal(1, calls);
    }

    private static void TickLogicTimer(LogicalTimer timer, int count)
    {
        for (int i = 0; i < count; i++)
        {
            timer.PreThink();
            timer.DoFrame();
        }
    }

    [Fact]
    public void LogicTimerInputsRescheduleInSecondsWithoutChangingLegacyInterval()
    {
        var timer = OutputEntity<LogicalTimer>("timer");
        timer.Interval = 9;
        int calls = 0;
        timer.OnTimer += _ => calls++;
        void Send(string name, string? value = null) => engine.EntityOutputs.FireTextInput("timer", name, value);
        TickLogicTimer(timer, 9);
        Assert.Equal(0, calls);
        TickLogicTimer(timer, 1);
        Assert.Equal(1, calls);
        Send("RefireTime", "0.1");
        TickLogicTimer(timer, 5);
        Assert.Equal(1, calls);
        Send("RefireTime", "0.1");
        TickLogicTimer(timer, 1);
        Assert.Equal(2, calls);
        Send("AddToTimer", "0.05");
        TickLogicTimer(timer, 8);
        Assert.Equal(2, calls);
        Send("SubtractFromTimer", "1");
        Assert.Equal(2, calls);
        TickLogicTimer(timer, 1);
        Assert.Equal(3, calls);
        TickLogicTimer(timer, 5);
        Send("FireTimer");
        TickLogicTimer(timer, 5);
        Assert.Equal(4, calls);
        Send("Disable");
        Send("FireTimer");
        TickLogicTimer(timer, 10);
        Send("Enable");
        TickLogicTimer(timer, 5);
        Assert.Equal(4, calls);
        Send("ResetTimer");
        TickLogicTimer(timer, 6);
        Assert.Equal(5, calls);
        Send("RefireTime", "0");
        TickLogicTimer(timer, 1);
        Assert.Equal(6, calls);
        Assert.Equal(9, timer.Interval);
    }
}
