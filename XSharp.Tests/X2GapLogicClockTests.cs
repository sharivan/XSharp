using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void GapMovieClockReplacesDispatcherWarmupPhaseAndLeavesTheFirstNativeHoldObservable()
    {
        PrepareX2CameraPool(true);
        var player = Target();
        void HostFrame(long frame) =>
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame);
        int ObservedCounter() => JsonSerializer.SerializeToElement(engine.ObserveMovieSceneGlobals())
            .GetProperty("logicCounter").GetInt32();

        // A live dispatcher has already processed the checkpoint bootstrap.
        HostFrame(1);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        HostFrame(303);
        Assert.Equal(46, ObservedCounter());

        // Only row zero supplies a phase. Later native counters are assertions,
        // never scheduling decisions or replacements for the engine frame.
        string file = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "player-animation-control-gap.csv");
        var counters = File.ReadLines(file).Skip(1).Select(line => byte.Parse(line.Split(',')[19])).ToArray();
        var ram = new byte[8192];
        ram[0x09CC] = counters[0];
        ram[0x09D9] = 2;
        var start = MovieInventoryStart(OriginalGame.X2, ram);
        Assert.True(start.PlayerInitialized);
        Assert.Equal(0, start.ReadyFrames);
        foreach (var receiver in engine.Entities.OfType<IX2LogicClockReceiver>())
            receiver.AlignLogicClock(start.LowRam.Span[0x09CC]);

        Assert.Equal(222, ObservedCounter());
        Assert.Equal(222L, ILogicClockSource.GetTick(player));
        Assert.Equal(303L, engine.FrameCounter);
        for (int input = 1; input <= 2184; input++)
        {
            HostFrame(303L + input);
            Assert.Equal(counters[input], ((ILogicClockSource)dispatcher).LogicCounter);
            if (input is 1 or 33 or 34 or 125 or 126 or 2184)
                Assert.Equal((int)counters[input], ObservedCounter());
        }
        Assert.Equal(102, ObservedCounter());
        HostFrame(303L + 2185);
        Assert.Equal(102, counters[2185]);
        Assert.Equal(103, ObservedCounter());
    }
}
