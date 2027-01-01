using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ShieldDefeatClockTests
{
    [Fact]
    public void CrablasterFeedbackUsesBothShieldRadiiAndTheRetainedSpeed()
    {
        foreach (bool right in new[] { false, true })
        {
            int turn = right ? 24 : 0;
            var clock = new X3DefeatFeedbackClock(-200, right);
            Assert.Equal(3258 + turn, clock.Cycles(new(true, 3, -15), 14, 7));
            Assert.Equal(3258 + turn, clock.Cycles(new(true, 3, -30), 10, 17));
            Assert.Equal(3266 + turn, (clock with { Vx = 200 }).Cycles(new(true, -1, -15), 14, 7));
            Assert.Equal(3328, clock.Cycles(new(true, 17, -2), 10, 17));
            var still = clock with { Vx = 0 };
            Assert.Equal(3282, still.Cycles(new(true, -19, 6), 10, 17));
            Assert.Equal(3368, (still with { WeaponAtOrRight = true }).Cycles(new(true, 17, 6), 10, 17));
        }
    }

    [Fact]
    public void TheDetachedHitUsesTheOldIcePositionAndBothPenetrationDepths()
    {
        var clock = new X3EarthCommanderClock(0x0D18);
        var s = new X3CommanderState(1, 2, 2, 1, 0, 17, 0, 0, 15, -99, -501);
        var calls = new X3CommanderServices(500, 340, 472, 300, 1, 2, true, null, 0x1158, null);
        var hit = new X3PairResult(true, -11, 7);
        var step = clock.IceDefeat(s, calls, hit, -256, true);
        Assert.Equal(6032, step.CpuMasterCycles);
        Assert.Equal(X3MotionKind.VelocityOnly, step.Move);
        Assert.Equal(s with { Routine = 4, Phase = 0, Angle = 16, Delay = 6, Volley = 14 }, step.State);
        Assert.Equal(5960, clock.IceDefeat(s, calls, hit with { OverlapX = 11 }, -256, true).CpuMasterCycles);
        Assert.Equal(5494, clock.IceDefeat(s, calls, hit with { OverlapX = -12 }, -256, true).CpuMasterCycles);
        Assert.Equal(6104, clock.IceDefeat(s, calls, hit with { OverlapY = -7 }, -256, true).CpuMasterCycles);
        Assert.Equal(5592, clock.IceDefeat(s, calls, hit with { OverlapY = 8 }, -256, true).CpuMasterCycles);
        Assert.Equal(6008, clock.IceDefeat(s, calls, hit, -256, false).CpuMasterCycles);
        Assert.Equal(6058, clock.IceDefeat(s, calls, hit, 0, true).CpuMasterCycles);
        Assert.Equal(5968, clock.IceDefeat(s, calls, hit, 256, true).CpuMasterCycles);
        Assert.Throws<System.NotSupportedException>(() => clock.IceDefeat(s, calls with { Rotor = 4 }, hit, 0, true));
        Assert.Throws<System.NotSupportedException>(() => clock.IceDefeat(s, calls, hit with { Hit = false }, 0, true));
        Assert.Throws<System.NotSupportedException>(() => clock.IceDefeat(s, calls, hit with { OverlapY = 17 }, 0, true));
        Assert.Throws<System.NotSupportedException>(() => clock.IceDefeat(s with { Volley = 0 }, calls, hit, 0, true));
    }

    [Fact]
    public void TheDetachedBurstSearchesAllFourTimesBeforeTheFragmentsTick()
    {
        foreach (var (mask, next, count, cost) in new (ulong, ulong, byte, int)[]
        {
            (0, 15, 8, 8114), (0x15F, 0x7FF, 8, 12464), (0x3EBF, 0xFFFF, 8, 14552),
            (0x7FFFFFFFFF, 0xFFFFFFFFFF, 5, 31856), (0xFFFFFFFFFF, 0xFFFFFFFFFF, 4, 31070)
        })
        {
            var burst = new X3FrostBurstClock(0x11D8, mask, 4);
            Assert.Equal((next, count), burst.DetachedImpact(out int work));
            Assert.Equal(cost, work);
            Assert.Equal((next, count), (burst with { Page = 0x1200 }).DetachedImpact(out work));
            Assert.Equal(cost - 42 - 30 * (count - 4), work);
        }
    }

    [Fact]
    public void BodyAndRotorClaimTheirOwnPiecesBeforeTheExplosion()
    {
        foreach (var (used, rotorWork, bodyWork) in new[]
        {
            (0, 5772, 9856), (10, 10992, 18556), (16, 14124, 23776),
            (36, 24564, 40646), (37, 25086, 40450), (38, 25078, 40080),
            (39, 24534, 39536), (40, 23816, 38818)
        })
        {
            foreach (bool rotor in new[] { false, true })
            {
                ulong occupied = (1UL << used) - 1;
                int count = System.Math.Min(40 - used, rotor ? 2 : 4);
                ulong pieces = ((1UL << count) - 1) << used;
                ulong blast = used + count == 40 ? 0 : 1UL << (used + count);
                var clock = new X3CommanderBreakClock(rotor, 1020, 1000);
                Assert.Equal((pieces, blast), clock.Advance(occupied, out int work));
                Assert.Equal(rotor ? rotorWork : bodyWork, work);
            }
        }
        const ulong full = (1UL << 40) - 1;
        foreach (var (x, expected) in new[] { (745, 58), (746, 18), (999, 18), (1000, 0), (1253, 0), (1254, 18) })
        {
            var clock = new X3CommanderBreakClock(true, (ushort)x, 1000);
            Assert.Equal((0UL, 0UL), clock.Advance(full, out int work));
            Assert.Equal(23816 + expected, work);
        }
        var gaps = new X3CommanderBreakClock(true, 0, 0);
        Assert.Equal((0xAUL, 0x20UL), gaps.Advance(0x15, out int search));
        Assert.Equal(5772 + 6 * 174, search);
        Assert.Throws<System.ArgumentOutOfRangeException>(() => gaps.Advance(1UL << 40, out _));
        Assert.Equal(636, X3CommanderBreakClock.ReleaseBody(false));
        Assert.Equal(784, X3CommanderBreakClock.ReleaseBody(true));
    }

    [Fact]
    public void CarriedShieldUsesItsOwnRadiiAtTheRotor()
    {
        var rotor = new X3RotorClock(0x1318, 2, 0);
        Assert.Equal(4506, rotor.FrostDefeat(new(true, -1, 3), -200, true, carried: true).CpuMasterCycles);
        Assert.Equal(4506, rotor.FrostDefeat(new(true, -10, 17), -200, true, carried: true).CpuMasterCycles);
        Assert.Equal(3544, rotor.FrostDefeat(new(true, -11, 18), -200, true, carried: true).CpuMasterCycles);
        Assert.Throws<System.NotSupportedException>(() => rotor.FrostDefeat(new(true, -24, 3), -200, true, carried: true));
        Assert.Throws<System.NotSupportedException>(() => rotor.FrostDefeat(new(true, -1, 23), -200, true, carried: true));
    }

    [Fact]
    public void AHitOnTheRaisedRotorLeavesItWaitingForBreakup()
    {
        var rotor = new X3RotorClock(0x1358, 2, 0);
        foreach (var (x, y, right, vx, clocks) in new (short, short, bool, short, int)[]
        {
            (-1, 4, false, 160, 4418), (-3, 3, true, -160, 4506), (-5, 7, true, 0, 4532),
            (-6, 7, true, -160, 3968), (-5, 8, true, -160, 4082), (-6, 8, true, -160, 3544),
            (-5, -7, true, -160, 4578), (5, 7, true, -160, 4434), (5, -8, true, -160, 4010)
        })
            Assert.Equal(new X3ActorBodyStep(1, 4, 0, clocks), rotor.FrostDefeat(new(true, x, y), vx, right));

        var hit = new X3PairResult(true, -1, 4);
        Assert.Throws<System.NotSupportedException>(() => rotor.FrostDefeat(hit with { OverlapX = -19 }, 0, true));
        Assert.Throws<System.NotSupportedException>(() => rotor.FrostDefeat(hit with { OverlapY = 13 }, 0, true));
        Assert.Throws<System.NotSupportedException>(() => (rotor with { Routine = 4 }).FrostDefeat(hit, 0, true));
    }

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
