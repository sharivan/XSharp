using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MainActorWorkPlannerTests
{
    [Fact]
    public void InactiveActiveAndImmediateReturnsUseDifferentPaths()
    {
        const int empty = 15194;
        Assert.Equal(empty, X2MainActorWorkPlanner.BetweenPlayerCalls());
        Assert.Equal(empty + 400 + 42,
            X2MainActorWorkPlanner.BetweenPlayerCalls(pool1518: [X2MainActorWorkPlanner.ImmediateReturn]));
        Assert.Equal(empty + 226 + 104 + 44,
            X2MainActorWorkPlanner.BetweenPlayerCalls(pool0B48: [X2MainActorWorkPlanner.LongHandler(44)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2MainActorWorkPlanner.BetweenPlayerCalls(pool1318: new int[9]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2MainActorWorkPlanner.BetweenPlayerCalls(pool0D18: [0]));
        Assert.Throws<NotSupportedException>(() => X2MainActorWorkPlanner.IdleWeatherLink(true, 0x19, 8));
        Assert.Throws<NotSupportedException>(() => X2MainActorWorkPlanner.IdleWeatherLink(false, 0x19, 0));
        Assert.Throws<NotSupportedException>(() => X2MainActorWorkPlanner.DormantObject2B(0x14FF));
        Assert.Throws<NotSupportedException>(() => X2MainActorWorkPlanner.DormantObject2B(0x1780));
        Assert.Equal(532, X2MainActorWorkPlanner.DormantObject2B(0x1500));
        Assert.Equal(532, X2MainActorWorkPlanner.DormantObject2B(0x177F));
    }

    [Theory]
    [InlineData(4641804686L, 898, 245, false, 4641805282L, 4641818222L, 794, 255, 4641835666L)]
    [InlineData(4767227912L, 932, 236, true, 4767228508L, 4767243386L, 42, 248, 4767260870L)]
    public void NativeMainEntryAndFiveScansMatchAtBothMeasuredCallPhases(
        long start, int h, int v, bool odd, long firstCall, long afterPlayer, int h2, int v2, long lateCall)
    {
        var clock = new SnesNtscCpuClock(start, h, v, odd);
        clock.AdvanceCpuWork(X2MainActorWorkPlanner.NormalEntryMasterCycles);
        Assert.Equal(firstCall, clock.MasterCycles);

        // The two variable player calls are separate intervals. Between them
        // only $1318 ID 19 and $0DD8 ID 2B are active in these two captures.
        clock = new SnesNtscCpuClock(afterPlayer, h2, v2, odd);
        clock.AdvanceCpuWork(X2MainActorWorkPlanner.BetweenPlayerCalls(
            pool1318: [X2MainActorWorkPlanner.IdleWeatherLink(true, 0x19, 0)],
            pool0D18: [X2MainActorWorkPlanner.DormantObject2B(0x1510)]));
        Assert.Equal(lateCall, clock.MasterCycles);
    }
}
