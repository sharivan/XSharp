using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HealthItemClockTests
{
    private static readonly X3HealthItemMeters Meters = new(19, 22, 0x80, 0x14);

    [Theory]
    [InlineData(0x1518, 0)]
    [InlineData(0x1548, 2)]
    [InlineData(0x1698, 0)]
    [InlineData(0x17E8, 2)]
    public void PreviousFloorBitSelectsTheLastIntegration(ushort page, byte type)
    {
        int extra = type == 0 ? 0 : 18;
        var clock = new X3HealthItemClock(page, type, -825, 0);
        var falling = new X3HealthItemState(1, 2, 2, 1, 255, 7);
        var touched = clock.Advance(falling, Meters, 4, false);
        Assert.Equal((falling, 1802 + extra, true), (touched.State, touched.CpuMasterCycles, touched.Move));
        Assert.Equal(touched, clock.Advance(falling, Meters, 0, false));

        var landing = (clock with { Previous = 4, Vy = -880 }).Advance(falling, Meters, 4, false);
        Assert.Equal((new X3HealthItemState(1, 2, 4, 0, 240, 0), 2024 + extra, true, false),
            (landing.State, landing.CpuMasterCycles, landing.Move, landing.Tick));

        var settled = clock with { Previous = 4, Vy = -935 };
        var first = settled.Advance(landing.State, Meters, 4, false);
        Assert.Equal((3298 + extra, false, true, true), (first.CpuMasterCycles, first.Move, first.Tick, first.Draw));
        Assert.Equal(new X3HealthItemState(1, 2, 4, 1, 239, 0), first.State);
        Assert.Equal(1946 + extra, settled.Advance(first.State, Meters, 4, false).CpuMasterCycles);
        Assert.Throws<NotSupportedException>(() => settled.Advance(first.State, Meters, 0, false));
    }

    [Theory]
    [InlineData(0, 2380, 1014, 1704, 1042)]
    [InlineData(2, 2416, 1032, 1722, 1060)]
    public void LaunchUsesTwoVisitsAndApexOmitsTerrain(byte type, int initialize, int launch, int flight, int turn)
    {
        var clock = new X3HealthItemClock(0x1518, type, -990, 4);
        var setup = clock.Advance(new(1, 0, 0, 0, 4, 7), Meters);
        Assert.Equal((initialize, true, (byte)255, (byte)7),
            (setup.CpuMasterCycles, setup.Draw, setup.State.Timer, setup.State.Counter));
        var impulse = clock.Advance(setup.State, Meters);
        Assert.Equal((launch, false), (impulse.CpuMasterCycles, impulse.Draw));
        var rising = impulse.State;
        Assert.Equal(flight, (clock with { Vy = 757 }).Advance(rising, Meters, 0, false).CpuMasterCycles);
        clock = clock with { Previous = 0, Vy = 55 };
        Assert.Equal(flight, clock.Advance(rising, Meters, 0, false).CpuMasterCycles);
        var apex = (clock with { Vy = 42 }).Advance(rising, Meters);
        Assert.Equal((turn, true, true, (byte)2), (apex.CpuMasterCycles, apex.Move, apex.Draw, apex.State.Phase));
        Assert.Throws<NotSupportedException>(() => clock.Advance(rising, Meters));
        Assert.Throws<NotSupportedException>(() => (clock with { Vy = 42 }).Advance(rising, Meters, 0, false));
        Assert.Throws<NotSupportedException>(() => (clock with { Previous = 8 }).Advance(rising, Meters));
    }

    [Fact]
    public void BlinkUsesTheOldTimerAndDoesNotSkipTheProbeOrAnimation()
    {
        var clock = new X3HealthItemClock(0x1518, 0, -935, 4);
        var step = clock.Advance(new(1, 2, 4, 1, 60, 0), Meters, 4, false);
        Assert.Equal((1946, true, true, (byte)0), (step.CpuMasterCycles, step.Draw, step.Tick, step.State.Counter));
        step = clock.Advance(step.State, Meters, 4, false);
        Assert.Equal((1928, false, true, (byte)255), (step.CpuMasterCycles, step.Draw, step.Tick, step.State.Counter));
        step = clock.Advance(step.State, Meters, 4, false);
        Assert.Equal((1984, true, true, (byte)254), (step.CpuMasterCycles, step.Draw, step.Tick, step.State.Counter));
        Assert.Throws<NotSupportedException>(() => clock.Advance(step.State, Meters));
        Assert.Throws<NotSupportedException>(() => clock.Advance(step.State with { Timer = 1 }, Meters, 4, false));
    }

    [Theory]
    [InlineData(0x14, 1600, 0x94)]
    [InlineData(6, 1706, 0x86)]
    [InlineData(4, 1706, 0x84)]
    public void AwardsAndReleaseUseSeparateVisits(byte saved, int cycles, byte request)
    {
        var meters = Meters with { SavedAction = saved };
        var clock = new X3HealthItemClock(0x1518, 2, -440, 0);
        var step = clock.Advance(new(1, 2, 2, 1, 255, 226), meters, 0, true);
        Assert.Equal((3302, (byte?)0x98, new X3HealthItemState(129, 2, 6, 2, 4, 2)),
            (step.CpuMasterCycles, step.Request, step.State));
        for (int n = 0; n < 2; n++)
        {
            for (int delay = 0; delay < 3; delay++)
            {
                step = clock.Advance(step.State, meters);
                Assert.Equal((876, 0), (step.CpuMasterCycles, step.HealthGain));
            }
            step = clock.Advance(step.State, meters);
            Assert.Equal((n == 0 ? 1690 : 1730, 1), (step.CpuMasterCycles, step.HealthGain));
            meters = meters with { Health = (byte)(meters.Health + 1) };
        }
        Assert.Equal(new X3HealthItemState(129, 2, 6, 4, 4, 0), step.State);
        var release = clock.Advance(step.State, meters);
        Assert.Equal((cycles, (byte?)request, (byte)4), (release.CpuMasterCycles, release.Request, release.State.Routine));
        var free = clock.Advance(release.State, meters);
        Assert.Equal((774, (byte)0), (free.CpuMasterCycles, free.State.Active));
    }

    [Fact]
    public void FullHealthAndCapacityOnTheNextAwardTakeDifferentPaths()
    {
        var clock = new X3HealthItemClock(0x1518, 0, -935, 4);
        var state = new X3HealthItemState(1, 2, 4, 1, 235, 0);
        var near = Meters with { Health = 21 };
        var step = clock.Advance(state, near, 4, true);
        Assert.Equal((3354, false, (byte)8), (step.CpuMasterCycles, step.Tick, step.State.Counter));
        for (int n = 0; n < 3; n++)
        {
            step = clock.Advance(step.State, near);
            Assert.Equal(858, step.CpuMasterCycles);
        }
        var due = clock.Advance(step.State, near);
        Assert.Equal((1744, 1, (byte)7, (byte)4),
            (due.CpuMasterCycles, due.HealthGain, due.State.Counter, due.State.Mode));
        var full = Meters with { Health = 22, Reserve = 0x85 };
        Assert.Equal(1582, clock.Advance(due.State, full).CpuMasterCycles);
        var reserve = clock.Advance(state, full, 4, true);
        Assert.Equal((3272, 2, (byte)6, false),
            (reserve.CpuMasterCycles, reserve.ReserveGain, reserve.State.Mode, reserve.Tick));
        Assert.Equal(3310, clock.Advance(state with { Timer = 30, Counter = 227 }, full, 4, true).CpuMasterCycles);
        for (int n = 0; n < 3; n++)
        {
            reserve = clock.Advance(reserve.State, full);
            Assert.Equal(794, reserve.CpuMasterCycles);
        }
        var free = clock.Advance(reserve.State, full);
        Assert.Equal((1618, (byte)0), (free.CpuMasterCycles, free.State.Active));
        var falling = new X3HealthItemState(1, 2, 2, 1, 255, 0);
        var capped = (clock with { Previous = 0 }).Advance(falling, full with { Reserve = 0x8D }, 0, true);
        Assert.Equal((3586, 1, (byte)4), (capped.CpuMasterCycles, capped.ReserveGain, capped.State.Routine));
    }

    [Fact]
    public void ReserveCollectionChecksSpaceBeforeStartingTheDelay()
    {
        var onFloor = new X3HealthItemClock(0x1518, 2, -990, 4);
        var meters = Meters with { Health = Meters.Capacity };
        var step = onFloor.Advance(new(1, 2, 4, 1, 223, 0), meters, 4, true);
        Assert.Equal((3166, 1, new X3HealthItemState(1, 4, 6, 0, 222, 0)),
            (step.CpuMasterCycles, step.ReserveGain, step.State));
        Assert.Equal(774, onFloor.Advance(step.State, meters).CpuMasterCycles);

        var airborne = new X3HealthItemClock(0x1548, 0, -440, 0);
        var state = new X3HealthItemState(1, 2, 2, 1, 255, 226);
        var room = meters with { Reserve = 0x8B };
        step = airborne.Advance(state, room, 0, true);
        Assert.Equal((3192, 2, new X3HealthItemState(1, 2, 6, 6, 4, 226)),
            (step.CpuMasterCycles, step.ReserveGain, step.State));
        // The exact-fill path needs its own control.
        Assert.Throws<NotSupportedException>(() => airborne.Advance(state, meters with { Reserve = 0x8C }, 0, true));
        Assert.Throws<NotSupportedException>(() => airborne.Advance(state, meters with { Reserve = 0 }, 0, true));
    }

    [Fact]
    public void UnsupportedStatesDoNotBorrowOrdinaryCosts()
    {
        var clock = new X3HealthItemClock(0x1518, 0, -935, 4);
        var state = new X3HealthItemState(1, 2, 4, 1, 235, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => (clock with { Page = 0x1818 }).Advance(state, Meters));
        Assert.Throws<ArgumentOutOfRangeException>(() => (clock with { Page = 0x1519 }).Advance(state, Meters));
        Assert.Throws<NotSupportedException>(() => (clock with { Type = 1 }).Advance(state, Meters, 4, false));
        Assert.Throws<NotSupportedException>(() => clock.Advance(state, Meters with { Health = 0 }, 4, true));
        Assert.Throws<NotSupportedException>(() => clock.Advance(state, Meters with { Health = 22, Reserve = 0x8E }, 4, true));
        Assert.Throws<NotSupportedException>(() => clock.Advance(state with { Active = 129 }, Meters, 4, false));
        Assert.Throws<NotSupportedException>(() => clock.Advance(new(129, 2, 6, 4, 4, 0), Meters with { SavedAction = 8 }));
    }
}
