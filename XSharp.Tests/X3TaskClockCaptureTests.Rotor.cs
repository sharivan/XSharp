using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record RotorCall(ushort Page, byte[] Before, byte[] After, byte? Owner,
        int? Ticks, int? Lifetime, int? Scan, int? Window);

    private sealed record RotorInput(RotorCall[] Calls, int Skipped, int Other, int[]? DirectEntries = null);

    private static int RotorWork(SweepInput pass, int other)
    {
        if (pass.Rotor is not { } input) return other;
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
        {
            Assert.Null(input.DirectEntries);
            Assert.Equal(wrappers.Calls.Count(w => w.Entry is 0x04EB26 or 0x01F31C),
                input.Calls.Length + input.Skipped);
        }
        else
        {
            Assert.Empty(pass.Visits);
            Assert.Null(pass.Repeated);
            Assert.NotNull(input.DirectEntries);
            Assert.Equal(0, input.Skipped);
            Assert.Equal(input.Calls.Select(c => c.Before.Length == 32 ? 0x01F31C : 0x04EB26),
                input.DirectEntries);
        }
        int clocks = input.Other;
        foreach (var call in input.Calls)
        {
            byte[] before = call.Before, after = call.After;
            Assert.Equal(before.Length, after.Length);
            byte? flags = null;
            if (call.Ticks is int i)
            {
                var tick = pass.Display!.Ticks[i];
                Assert.Equal(new X3AnimationTick(call.Page, before[19],
                    BinaryPrimitives.ReadUInt16LittleEndian(before.AsSpan(20)), before[15], before[23]), tick.Before);
                flags = tick.After.Flags;
                Assert.Equal((call.Page, after[19], BinaryPrimitives.ReadUInt16LittleEndian(after.AsSpan(20))),
                    (tick.After.Page, tick.After.Timer, tick.After.Pointer));
            }
            bool? Window(int? ordinal, X3WindowKind kind)
            {
                if (ordinal is not int index) return null;
                var window = pass.Visibility!.Checks[index];
                Assert.Equal((call.Page, kind), (window.Entry.Page, window.Entry.Kind));
                return window.Inside;
            }
            bool? submitted = Window(call.Window, X3WindowKind.Ordinary);
            if (submitted.HasValue) Assert.Equal(submitted.Value, after[14] != 0);

            X3ActorBodyStep step;
            if (before.Length == 32)
            {
                Assert.Equal((2, 5, 8), ((int)before[10], (int)before[11], (int)before[22]));
                Assert.Null(call.Owner);
                Assert.Null(call.Lifetime);
                Assert.Null(call.Scan);
                step = new X3SmallExplosionClock(call.Page, before[1]).Advance(flags);
                Assert.Equal(step.Active != 0, submitted.HasValue);
            }
            else
            {
                Assert.Equal(64, before.Length);
                Assert.Equal(3, before[10]);
                Assert.Equal(before[1] == 2, flags.HasValue);
                Assert.Equal(before[1] != 4, call.Owner.HasValue);
                bool? inside = Window(call.Lifetime, X3WindowKind.Lifetime);
                ushort? weapon = null;
                if (call.Scan is int index)
                {
                    var scan = pass.Collisions!.Scans[index];
                    Assert.Equal((call.Page, before[39]), (scan.Before.Page, scan.Before.Health));
                    weapon = scan.Slot;
                }
                step = new X3RotorClock(call.Page, before[1], before[2])
                    .Advance(call.Owner ?? 0, inside, weapon, submitted);
            }
            Assert.Equal((step.Active, step.Routine, step.Phase), (after[0], after[1], after[2]));
            clocks += step.CpuMasterCycles;
        }
        Assert.Equal(other, clocks);
        return clocks;
    }
}
