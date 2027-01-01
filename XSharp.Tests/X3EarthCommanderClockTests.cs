using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3EarthCommanderClockTests
{
    private static readonly X3CommanderState Hover = new(1, 2, 0, 0, 0, 0, 0, 0, 12, 0, 208);
    private static readonly X3CommanderServices InFlight = new(130, 120, 18, 137, 1, 2, true, false, 0, true);

    [Fact]
    public void RunningTimeoutRetiresBothArcsAndOnlyRequestsAnExplosion()
    {
        var arc = new X3EarthArcClock(0x1318, 2, 3, true);
        Assert.Equal(new X3ArcStep(1, 4, 2, 1780), arc.RetiringOwner(false, -512, 0));
        var body = new X3CommanderBreakClock(false, 1020, 1000);
        Assert.Equal((0UL, 4UL), body.Advance(3, out int work, blastOnly: true));
        Assert.Equal(2742, work);
        Assert.Equal((0UL, 0UL), body.Advance((1UL << 40) - 1, out work, blastOnly: true));
        Assert.Equal(8824, work);
    }

    [Fact]
    public void RotatingPairLosesItsOwnerBeforeTheNextVolleyReusesAFreedSlot()
    {
        var spawn = new X3EarthArcClock(0x1418, 0, 0, false);
        Assert.Equal(new X3ArcStep(1, 2, 5, 4146), spawn.StartRotation(false));
        Assert.Equal(new X3ArcStep(1, 2, 5, 4216), spawn.StartRotation(true));
        var arc = spawn with { Routine = 2, Timer = 5 };
        Assert.Equal(new X3ArcStep(1, 4, 4, 1974), arc.LostOwner(true, -256, -501));
        Assert.Equal(new X3ArcStep(1, 4, 4, 1826), arc.LostOwner(false, 0, 0));
        Assert.Throws<NotSupportedException>(() => (arc with { Timer = 1 }).LostOwner(true, 0, 0));

        // A rotor and two rotating arcs survive. Two ordinary arcs
        // have released slots 2 and 3 before the commander's search.
        var clock = new X3EarthCommanderClock(0x0D58);
        var step = clock.Advance(Hover with { Volley = 0 }, InFlight with { Occupied = 0x32 });
        Assert.Equal(0x05, step.Allocated);
    }

    [Theory]
    [InlineData(0x0D18, 1, 0x06, 6750)]
    [InlineData(0x0D58, 3, 0x0C, 7098)]
    [InlineData(0x0D98, 5, 0x0A, 6924)]
    [InlineData(0x1098, 0x3F, 0xC0, 8490)]
    public void SecondArcSearchSeesTheFirstReservation(ushort page, byte occupied, byte allocated, int work)
    {
        var clock = new X3EarthCommanderClock(page);
        var volley = Hover with { Volley = 0 };
        var step = clock.Advance(volley, InFlight with { Occupied = occupied });
        Assert.Equal((work, allocated, (byte)23), (step.CpuMasterCycles, step.Allocated, step.State.Volley));
        Assert.Equal((byte)0, clock.Advance(step.State, InFlight).Allocated);
    }

    [Theory]
    [InlineData(47, 0, 2550, 0, 0)]
    [InlineData(48, -65, 3332, 0, 0)]
    [InlineData(48, -64, 3660, 2, 24)]
    [InlineData(48, -1, 3660, 2, 24)]
    [InlineData(48, 0, 3660, 2, 24)]
    [InlineData(48, 1, 3632, 2, 8)]
    [InlineData(48, 63, 3632, 2, 8)]
    [InlineData(48, 64, 3332, 0, 0)]
    [InlineData(-48, 1, 2550, 0, 0)]
    [InlineData(-49, 1, 2768, 0, 0)]
    public void HoverUsesIntegratedYAndOnlyTurnsTowardXOnAscent(int height, int dx, int work, byte phase, byte angle)
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        var state = Hover with { Vy = (short)(height < 0 ? -208 : 208) };
        var input = InFlight with { Home = (ushort)(120 + height), Player = (ushort)(130 + dx) };
        var step = clock.Advance(state, input);
        Assert.Equal((work, phase, angle), (step.CpuMasterCycles, step.State.Phase, step.State.Angle));
        Assert.Equal(X3MotionKind.VelocityOnly, step.Move);
        Assert.Equal(height is >= -48 and < 48 ? state.Vy : -state.Vy, step.State.Vy);
    }

    [Theory]
    [InlineData(0x7F, 0x80, 7874)]
    [InlineData(0xFF, 0, 7006)]
    [InlineData(0xFD, 2, 6830)]
    [InlineData(0xF9, 6, 6750)]
    [InlineData(0xDF, 0x20, 7526)]
    [InlineData(0x5F, 0xA0, 8316)]
    public void FailedAllocationStillConsumesTheVolley(byte occupied, byte expected, int work)
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        var step = clock.Advance(Hover with { Volley = 0 }, InFlight with { Occupied = occupied });
        Assert.Equal((work, expected, (byte)23), (step.CpuMasterCycles, step.Allocated, step.State.Volley));
    }

    [Theory]
    [InlineData(-32768, 6808)]
    [InlineData(-32767, 6768)]
    [InlineData(-254, 6768)]
    [InlineData(-253, 6750)]
    [InlineData(0, 6750)]
    [InlineData(1, 6768)]
    [InlineData(254, 6768)]
    [InlineData(255, 6808)]
    [InlineData(32767, 6808)]
    public void VolleyUsesThePlayersSideAfterMovement(int dx, int work)
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        var input = InFlight with { X = 512, Player = unchecked((ushort)(512 + dx)) };
        Assert.Equal(work, clock.Advance(Hover with { Volley = 0 }, input).CpuMasterCycles);
    }

    [Fact]
    public void SweepTurnsAfterTheLastDelayAndConsumesThePreviousSpeed()
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        var state = Hover with { Phase = 2, Side = 1, Angle = 24, Delay = 1, Vy = -208 };
        var step = clock.Advance(state, InFlight);
        Assert.Equal(new X3CommanderState(1, 2, 2, 1, 0, 24, 0, 0, 11, -512, 0), step.State);
        Assert.Equal(2600, step.CpuMasterCycles);
        step = clock.Advance(step.State, InFlight);
        Assert.Equal((2776, (byte)23, (byte)6), (step.CpuMasterCycles, step.State.Angle, step.State.Delay));
        var wrap = clock.Advance(state with { Angle = 0, Delay = 0 }, InFlight);
        Assert.Equal((2768, (byte)31), (wrap.CpuMasterCycles, wrap.State.Angle));
        var other = clock.Advance(state with { Side = 0, Angle = 8, Delay = 0 }, InFlight);
        Assert.Equal((2754, (byte)9), (other.CpuMasterCycles, other.State.Angle));
    }

    [Theory]
    [InlineData(0, 2904, 17)]
    [InlineData(1, 2926, 15)]
    public void BrakeWaitAndRiseHaveSeparateTimers(byte side, int work, byte next)
    {
        var clock = new X3EarthCommanderClock(0x0D58);
        var step = clock.Advance(Hover with { Phase = 2, Side = side, Angle = 16 }, InFlight);
        Assert.Equal((work, next, (byte)1, (byte)40), (step.CpuMasterCycles, step.State.Angle, step.State.Stage, step.State.Wait));
        Assert.Equal((side ^ 1, -512), ((int)step.State.Side, (int)step.State.Vy));
        step = clock.Advance(step.State, InFlight);
        Assert.Equal((2598, (short)-496), (step.CpuMasterCycles, step.State.Vy));
        step = clock.Advance(step.State with { Vy = -16 }, InFlight);
        Assert.Equal((2658, (byte)2), (step.CpuMasterCycles, step.State.Stage));
        step = clock.Advance(step.State with { Wait = 1 }, InFlight);
        Assert.Null(step.Move);
        Assert.Equal((2350, (byte)0), (step.CpuMasterCycles, step.State.Wait));
        step = clock.Advance(step.State, InFlight);
        Assert.Equal((2366, (byte)3), (step.CpuMasterCycles, step.State.Stage));
        step = clock.Advance(step.State, InFlight);
        Assert.Equal((2648, (short)16), (step.CpuMasterCycles, step.State.Vy));
        step = clock.Advance(step.State with { Vy = 448 }, InFlight);
        Assert.Equal((2786, (byte)0, (byte)0), (step.CpuMasterCycles, step.State.Stage, step.State.Angle));
    }

    [Theory]
    [InlineData(0x7F, 0x80, 18, 6102, 0x1318, 0x14D8)]
    [InlineData(0xFF, 0, 18, 5414, 0x1318, 0x1318)]
    [InlineData(0xFF, 0, 130, 5398, 0x1488, 0x1488)]
    public void MissingRotorDoesNotCancelBodySetup(byte occupied, byte allocated,
        ushort player, int work, ushort retained, ushort expected)
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        var start = new X3CommanderServices(130, 120, player, 120, occupied, null, false, null, null, null);
        var step = clock.Advance(new(1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), start);
        Assert.Equal(expected, step.InstalledRotor ?? retained);
        Assert.Equal(allocated != 0, step.InstalledRotor.HasValue);
        Assert.Equal((work, allocated, (byte)2, (byte)0),
            (step.CpuMasterCycles, step.Allocated, step.State.Routine, step.State.Phase));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(18)]
    public void SetupRetainsTheAngleUntilTheSweep(byte retained)
    {
        var clock = new X3EarthCommanderClock(0x0D58);
        var prior = new X3CommanderState(1, 0, 0, 0, 0, retained, 5, 80, 20, -256, 0);
        var blank = InFlight with { Occupied = 0, Rotor = null, Submitted = false, Pair = null, Weapon = null, Draw = null };
        var step = clock.Advance(prior, blank);
        Assert.Equal(Hover with { Angle = retained, Volley = 8 }, step.State);
        step = clock.Advance(step.State, InFlight);
        Assert.Equal(retained, step.State.Angle);
        step = clock.Advance(step.State, InFlight with { Player = 130, Home = 168 });
        Assert.Equal(24, step.State.Angle);
    }

    [Theory]
    [InlineData(-1, 4884, 6750, 8980)]
    [InlineData(0, 4868, 6750, 8964)]
    [InlineData(1, 4868, 6768, 8982)]
    public void EqualXUsesDifferentBranchesForFacingAndFiring(int dx, int setup, int volley, int loss)
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        var s = InFlight with { Player = (ushort)(130 + dx) };
        var start = s with { Occupied = 0, Rotor = null, Submitted = false, Pair = null, Weapon = null, Draw = null };
        var step = clock.Advance(new(1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), start);
        Assert.Equal((setup, (byte)1, Hover with { Volley = 8 }), (step.CpuMasterCycles, step.Allocated, step.State));
        step = clock.Advance(Hover with { Volley = 0 }, s);
        Assert.Equal(volley, step.CpuMasterCycles);
        var lost = s with { Occupied = 5, Rotor = 4, Draw = false };
        step = clock.Advance(Hover, lost);
        Assert.Equal((loss, (byte)10, (byte)4, (byte)4),
            (step.CpuMasterCycles, step.Allocated, step.State.Routine, step.State.Phase));
        Assert.Equal(loss - 70, clock.Advance(Hover, lost with { Draw = true }).CpuMasterCycles);
    }

    [Fact]
    public void RotorLossClearsTheSweepBeforeTheFirstFall()
    {
        var clock = new X3EarthCommanderClock(0x0D58);
        var state = new X3CommanderState(1, 2, 2, 0, 2, 15, 6, 31, 8, 0, 0);
        var step = clock.Advance(state, InFlight with { Rotor = 4, Occupied = 3 });
        Assert.Equal((8884, (byte)12), (step.CpuMasterCycles, step.Allocated));
        Assert.Equal(new X3CommanderState(1, 2, 4, 0, 0, 0, 6, 80, 7, 0, 0), step.State);
        var descent = InFlight with { Rotor = null, First = 0, Last = 0 };
        step = clock.Advance(step.State, descent);
        Assert.Equal((2206, (short)-64), (step.CpuMasterCycles, step.State.Vy));
        Assert.Throws<NotSupportedException>(() => clock.Advance(step.State, descent with { First = 4 }));
        step = clock.Advance(step.State, descent with { Last = 4 });
        Assert.Equal((2510, (byte)6, (short)-32), (step.CpuMasterCycles, step.State.Phase, step.State.Vx));
        var supported = descent with { First = 4, Last = 4 };
        step = clock.Advance(step.State, supported);
        Assert.Equal((3408, (short)-64), (step.CpuMasterCycles, step.State.Vx));
        step = clock.Advance(step.State with { Vx = -512 }, supported);
        Assert.Equal((3426, (short)-512), (step.CpuMasterCycles, step.State.Vx));
        step = clock.Advance(step.State with { Wait = 1 }, InFlight with { Rotor = null });
        Assert.Equal((1862, (byte)4, (byte)2), (step.CpuMasterCycles, step.State.Routine, step.State.Phase));
        Assert.Null(step.Move);
    }

    [Fact]
    public void PlayerAndWeaponChecksAndRetirementRemainIndependent()
    {
        var clock = new X3EarthCommanderClock(0x0D98);
        Assert.Equal(2550, clock.Advance(Hover, InFlight).CpuMasterCycles);
        var noPair = InFlight with { Pair = null };
        Assert.Equal(2454, clock.Advance(Hover, noPair).CpuMasterCycles);
        Assert.Equal(2304, clock.Advance(Hover, noPair with { Submitted = false }).CpuMasterCycles);
        Assert.Throws<NotSupportedException>(() => clock.Advance(Hover, InFlight with { Weapon = 0x10D8 }));
        Assert.Throws<NotSupportedException>(() => clock.Advance(Hover, InFlight with { Pair = true }));
        Assert.Throws<NotSupportedException>(() => clock.Advance(Hover, InFlight with { Rotor = null }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X3EarthCommanderClock(0x10D8).Advance(Hover, InFlight));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X3EarthCommanderClock(0x0D19).Advance(Hover, InFlight));
        var retired = Hover with { Routine = 4, Phase = 4, Side = 1 };
        var empty = InFlight with { Submitted = false, Rotor = null, Weapon = null, Pair = null, Draw = null };
        var step = clock.Advance(retired, empty);
        Assert.Equal((784, (byte)0, (byte)0), (step.CpuMasterCycles, step.State.Active, step.State.Side));
        Assert.Throws<NotSupportedException>(() => clock.Advance(retired, InFlight));
    }
}
