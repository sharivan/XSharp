using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record ArcCall(ushort Page, byte[] Before, byte[] After, X3ArcParent? Parent,
        int? Ticks, int? Lifetime, int? Pair, int? Window);

    private sealed record ArcInput(ArcCall[] Calls, int Skipped, int Other);

    private static int ArcWork(SweepInput pass, int before, int? nested = null)
    {
        if (pass.Arcs is not { } input) return nested ?? before;
        Assert.NotEmpty(input.Calls);
        Assert.InRange(input.Other, 0, before);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
            Assert.Equal(wrappers.Calls.Count(w => w.Entry == 0x04EC0A), input.Calls.Length + input.Skipped);
        else Assert.Empty(pass.Visits);
        int total = nested ?? input.Other;
        foreach (var call in input.Calls)
        {
            byte[] row = call.Before, after = call.After;
            Assert.Equal(64, row.Length);
            Assert.Equal(64, after.Length);
            Assert.Equal(4, row[10]);
            Assert.InRange(row[11], (byte)0, (byte)1);
            if (row[1] == 0) Assert.Equal(9, row[22]);
            Assert.Equal(call.Lifetime.HasValue, call.Ticks.HasValue);
            if (call.Ticks is int tick)
            {
                var timer = pass.Display!.Ticks[tick];
                Assert.Equal(new X3AnimationTick(call.Page, row[19], BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(20)),
                    row[15], row[23]), timer.Before);
                Assert.Equal(timer.After.Timer, after[19]);
                Assert.Equal(timer.After.Pointer, BinaryPrimitives.ReadUInt16LittleEndian(after.AsSpan(20)));
            }

            bool? Window(int? index, X3WindowKind kind)
            {
                if (index == null) return null;
                var window = pass.Visibility!.Checks[index.Value];
                Assert.Equal((call.Page, kind), (window.Entry.Page, window.Entry.Kind));
                return window.Inside;
            }

            bool? hit = null;
            if (call.Pair is int pair)
            {
                var contact = pass.Collisions!.Pairs[pair];
                Assert.Equal(call.Page, contact.Before.Page);
                hit = contact.Result.Hit;
            }
            bool? visible = Window(call.Window, X3WindowKind.Ordinary);
            if (visible.HasValue) Assert.Equal(visible.Value, after[14] != 0);
            var step = new X3EarthArcClock(call.Page, row[1], row[57], row[14] != 0)
                .Advance(call.Parent, Window(call.Lifetime, X3WindowKind.Lifetime), hit, visible);
            Assert.Equal((step.Active, step.Routine, step.Timer), (after[0], after[1], after[57]));
            int Position(int offset) => after[offset] | BinaryPrimitives.ReadUInt16LittleEndian(after.AsSpan(offset+1)) << 8;
            if (row[1] == 2)
                Assert.Equal((step.X, step.Y), ((int?)Position(4), (int?)Position(7)));
            total += step.CpuMasterCycles;
        }
        Assert.Equal(before, total);
        return total;
    }

    [Fact]
    public void FlightArcsChargeTheLastProjectionBeforeRelease()
    {
        var parent = new X3ArcParent(2, 0, 129, 1000, 2000, 0, 208, false);
        Assert.Equal(new X3ArcStep(1, 2, 7, 2176),
            new X3EarthArcClock(0x1358, 0, 0, false).Advance(parent, null, null, null));
        var first = new X3EarthArcClock(0x1358, 2, 7, false);
        Assert.Equal(new X3ArcStep(1, 2, 6, 2232, 1000, 1792), first.Advance(parent, true, null, true));
        var displayed = new X3EarthArcClock(0x1398, 2, 6, true);
        Assert.Equal(new X3ArcStep(1, 2, 5, 2478, 1000, 1792), displayed.Advance(parent, true, false, true));
        var last = displayed with { Timer = 1 };
        Assert.Equal(new X3ArcStep(1, 4, 0, 2518, 1000, 1792), last.Advance(parent, true, false, true));
        Assert.Equal(new X3ArcStep(0, 0, 0, 502),
            new X3EarthArcClock(0x1398, 4, 0, true).Advance(null, null, null, null));
        Assert.Throws<NotSupportedException>(() => last.Advance(parent, true, true, true));
    }

    [Fact]
    public void ArcRetirementPreservesFullCoordinatesAndTheIndependentVerticalBorrow()
    {
        var arc = new X3EarthArcClock(0x1358, 2, 1, true);
        var parent = new X3ArcParent(2, 4, 1, 30, 0xFFFFF0, -256, -256, true);
        Assert.Equal(new X3ArcStep(1, 4, 0, 2606, 0xFFFF1F, 240), arc.Advance(parent, true, false, true));
        var early = arc with { Timer = 7 };
        var idle = parent with { Phase = 0 };
        Assert.Equal(1784, early.Advance(idle with { Routine = 4 }, null, null, null).CpuMasterCycles);
        Assert.Equal(1838, early.Advance(idle with { Visible = 0 }, null, null, null).CpuMasterCycles);
        Assert.Equal(1978, early.Advance(idle, false, null, null).CpuMasterCycles);
    }
}
