using System.Reflection;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class FixedRateClockTests
{
    [Theory]
    [InlineData(30)] [InlineData(50)] [InlineData(59.94)] [InlineData(60)]
    [InlineData(75)] [InlineData(90)] [InlineData(120)] [InlineData(144)]
    [InlineData(165)] [InlineData(240)]
    public void LogicalRateNeverExceedsAvailablePresentationsOrSixtyHertz(double refresh)
    {
        const long frequency = 10_000_000;
        var clock = new FixedRateClock(frequency, 60);
        Assert.Equal(1, clock.Consume(0));
        int total = 0;
        long previous = 0;
        for (int display = 1; ; display++)
        {
            long now = System.Math.Min(frequency * 10, (long) (display * frequency / refresh));
            int due = clock.Consume(now);
            Assert.InRange(due, 0, 1);
            total += due;
            previous = now;
            if (now == frequency * 10) break;
        }
        Assert.Equal(frequency * 10, previous);
        Assert.Equal((int)System.Math.Min(600,System.Math.Ceiling(refresh*10)), total);
    }

    [Fact]
    public void HighRefreshRepeatsWithoutConsumingInputAndLowRefreshSlowsGameplay()
    {
        var clock = new FixedRateClock(1000, 60);
        Assert.Equal(1, clock.Consume(0));
        Assert.Equal(0, clock.Consume(6));
        Assert.Equal(0, clock.Consume(13));
        Assert.Equal(1, clock.Consume(20));
        Assert.Equal(1, clock.Consume(54));
        Assert.Equal(0, clock.Consume(54));
    }

    [Fact]
    public void SlowPresentationNeverRunsUnshownSimulationUpdates()
    {
        var clock = new FixedRateClock(1000, 60);
        Assert.Equal(1, clock.Consume(0));
        Assert.Equal(1, clock.Consume(100));
        Assert.Equal(0, clock.Consume(100));
        Assert.Equal(1, clock.Consume(200));
    }

    [Fact]
    public void HostDiscontinuitiesDoNotReplayAnUnboundedBacklog()
    {
        var clock = new FixedRateClock(1000, 60);
        Assert.Equal(1, clock.Consume(0));
        Assert.Equal(1, clock.Consume(12000));
        Assert.Equal(0, clock.Consume(12001));
        Assert.Equal(1, clock.Consume(0));
        clock.Reset();
        Assert.Equal(1, clock.Consume(0));
    }
}

public sealed class FrameDeadlineClockTests
{
    [Fact]
    public void FractionalPeriodsDoNotAccumulateMillisecondRoundingDrift()
    {
        var clock=new FrameDeadlineClock(1000,60);clock.Reset(0);
        foreach(long expected in new long[]{16,33,50,66,83,100})
        {
            Assert.Equal(expected,clock.NextDeadline);
            clock.Complete(expected);
        }
        for(int frame=7;frame<=6000;frame++)
        {
            if(frame==6000)Assert.Equal(100000,clock.NextDeadline);
            clock.Complete(clock.NextDeadline);
        }
    }
    [Fact]
    public void SmallSleepOvershootsShortenTheFollowingWaitInsteadOfSlowingTheGame()
    {
        var clock=new FrameDeadlineClock(1000,60);clock.Reset(0);
        clock.Complete(19);
        Assert.Equal(33,clock.NextDeadline);Assert.Equal(14,clock.Remaining(19));
        clock.Complete(35);Assert.Equal(50,clock.NextDeadline);Assert.Equal(15,clock.Remaining(35));
    }
    [Fact]
    public void LongStallsRebaseWithoutBurstingAndPastDeadlinesNeverRequestNegativeWaits()
    {
        var clock=new FrameDeadlineClock(1000,60);clock.Reset(0);
        Assert.Equal(0,clock.Remaining(12000));clock.Complete(12000);
        Assert.Equal(12016,clock.NextDeadline);Assert.Equal(16,clock.Remaining(12000));
    }
    [Theory]
    [InlineData(0,60)] [InlineData(1000,0)] [InlineData(10,60)]
    public void InvalidClockParametersAreRejected(long frequency,int rate)
        =>Assert.Throws<ArgumentOutOfRangeException>(()=>new FrameDeadlineClock(frequency,rate));
}

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void VSyncDefaultsOffAndIsAnArchivedPresentationPreference()
    {
        Assert.False(Consts.VSYNC);Assert.False(engine.VerticalSync);
        var variable=engine.Console.Variables["r_vsync"];
        Assert.Equal("0",variable.DefaultValue);Assert.Equal("0",variable.String);
        Assert.False(variable.AffectsSimulation);Assert.Equal(ConVarPersistence.AcrossSessions,variable.Persistence);
        Assert.Equal("XSHARP_CVAR_R_VSYNC",variable.EnvironmentVariable);
        engine.Console.Enqueue("r_vsync 1");engine.Console.Flush();
        Assert.True(engine.VerticalSync);Assert.Contains("r_vsync \"1\"",engine.Console.ExportConfig());
        var random=new RNG(0x0D37);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine,random);
        long frame=engine.FrameCounter;ushort seed=random.Value;
        engine.Console.ApplyEnvironment(name=>name=="XSHARP_CVAR_R_VSYNC"?"0":null);
        Assert.False(engine.VerticalSync);Assert.Equal(frame,engine.FrameCounter);Assert.Equal(seed,engine.RNG.Value);
        Assert.Contains("r_vsync \"1\"",engine.Console.ExportConfig());
    }
    [Fact]
    public void GraphicsMenuShowsTheCurrentVSyncPreference()
    {
        var hud=new PauseSettingsHUD{Section=2};
        var rows=typeof(BaseEngine).GetMethod("SettingsRows",BindingFlags.Instance|BindingFlags.NonPublic)!;
        string[] Read()=>(string[])rows.Invoke(engine,[hud])!;
        Assert.Contains("VSync: Off",Read());
        engine.VerticalSync=true;Assert.Contains("VSync: On",Read());
        Assert.Equal("Back",Read()[^1]);
    }
}
