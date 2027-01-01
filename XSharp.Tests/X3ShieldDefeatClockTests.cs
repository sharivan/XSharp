using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ShieldDefeatClockTests
{
    [Fact]
    public void DefeatBypassesThePlayerPairAndTheLateScanStopsAtTheFirstClear()
    {
        var body = new X3EarthCommanderClock(0x0D58);
        var state = new X3CommanderState(1, 2, 4, 0, 0, 0, 0, 80, 8, 0, -160);
        var calls = new X3CommanderServices(820, 738, 780, 700, 0, null, true, null, 0x10D8, null, 0, 0);
        var hit = new X3PairResult(true, -4, 20);
        var step = body.ShieldDefeat(state, calls, hit, -200, true);
        Assert.Equal(5022, step.CpuMasterCycles);
        Assert.Equal(X3MotionKind.SubtractBoth, step.Move);
        Assert.Equal(state with { Routine = 4, Phase = 0, Volley = 7, Vy = -224 }, step.State);
        Assert.Equal(4998, body.ShieldDefeat(state, calls, hit, -200, false).CpuMasterCycles);
        Assert.Equal(4958, body.ShieldDefeat(state, calls, hit, 200, true).CpuMasterCycles);
        Assert.Equal(5048, body.ShieldDefeat(state, calls, hit, 0, true).CpuMasterCycles);
        Assert.Throws<System.NotSupportedException>(() => body.ShieldDefeat(state, calls with { Draw = true }, hit, 0, true));
        Assert.Throws<System.NotSupportedException>(() => body.ShieldDefeat(state, calls with { Pair = false }, hit, 0, true));
        Assert.Throws<System.NotSupportedException>(() => body.ShieldDefeat(state, calls with { Weapon = 0 }, hit, 0, true));
        Assert.Throws<System.NotSupportedException>(() => body.ShieldDefeat(state, calls, hit with { OverlapY = 17 }, 0, true));
        Assert.Throws<System.NotSupportedException>(() => body.ShieldDefeat(state, calls, hit with { OverlapX = -11 }, 0, true));

        var first = new X3EarthArcClock(0x1318, 0, 0, false);
        Assert.Equal(676, first.ShieldClear(0));
        Assert.Equal(2126, (first with { Page = 0x1458 }).ShieldClear(4));
        Assert.Equal(2860, (first with { Page = 0x14D8 }).ShieldClear(7));
        Assert.Throws<System.ArgumentOutOfRangeException>(() => first.ShieldClear(1));
        Assert.Throws<System.ArgumentOutOfRangeException>(() => first.ShieldClear(-1));
    }
}
