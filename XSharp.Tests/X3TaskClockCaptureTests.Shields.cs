using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record BurstInput(ulong Occupied, byte Count, ulong Next, byte Total);

    private sealed record ShieldCall(ushort Page, byte[] Before, byte[] After, BurstInput? Burst,
        int? Contact, int? Move, int? Window, int? Ticks, int? Steering);

    private sealed record ShieldInput(ShieldCall[] Calls, int Skipped, int Other);

    private static int ShieldWork(SweepInput pass, int other)
    {
        if (pass.Shields is not { } input) return other;
        Assert.NotNull(pass.Wrappers);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Pool == 0 && w.Entry == 0x01A672),
            input.Calls.Length + input.Skipped);
        int clocks = input.Other;
        foreach (var call in input.Calls)
        {
            byte[] before = call.Before, after = call.After;
            Assert.Equal(64, before.Length);
            Assert.Equal(64, after.Length);
            Assert.Equal(13, before[10]);
            byte routine = before[1], phase = before[2], timer = before[58];
            bool outside = false;
            if (call.Window is int index)
            {
                var check = pass.Visibility!.Checks[index];
                Assert.Equal(call.Page, check.Entry.Page);
                Assert.Equal(after[14] != 0, check.Inside);
                outside = !check.Inside;
            }
            Assert.Equal(outside || !call.Window.HasValue ? 10 : 2, after[1]);
            if (call.Burst is { } burst)
            {
                Assert.True(routine is 4 or 6);
                Assert.Equal(0, before[59]);
                var clock = new X3FrostBurstClock(call.Page, burst.Occupied, burst.Count);
                Assert.Equal((burst.Next, burst.Total), clock.Advance(outside, out int work));
                Assert.Equal((4, 8, 2), ((int)after[2], (int)after[48], (int)after[59]));
                clocks += work;
                continue;
            }

            byte flags = 0, contact = 0;
            if (call.Ticks is int tick)
            {
                var next = pass.Display!.Ticks[tick].After;
                Assert.Equal(call.Page, next.Page);
                flags = next.Flags;
            }
            if (call.Contact is int probe)
            {
                var hit = pass.Terrain!.Contacts![probe];
                Assert.Equal(call.Page, hit.Page);
                Assert.Equal(after[43], hit.Flags);
                contact = hit.Flags;
            }
            if (call.Steering is int pulse)
            {
                var steering = pass.Display!.Steering![pulse];
                Assert.Equal((call.Page, timer), (steering.Before.Page, steering.Before.Timer));
                Assert.Equal(steering.Timer, after[58]);
            }

            bool falling = phase == 4;
            short speed = BinaryPrimitives.ReadInt16LittleEndian(before.AsSpan(falling ? 28 : 26));
            short cap = BinaryPrimitives.ReadInt16LittleEndian(before.AsSpan(60));
            byte acceleration = before[falling ? 30 : 31];
            if (call.Move is int movement)
            {
                var move = pass.Motion!.Moves[movement];
                Assert.Equal(call.Page, move.Entry.Page);
                if (phase is 2 or 4)
                {
                    Assert.Equal(speed, falling ? move.Before.Vy : move.Before.Vx);
                    Assert.Equal(acceleration, falling ? move.Entry.Ay : move.Entry.Ax);
                }
            }
            if (routine == 2)
            {
                Assert.Equal(0, before[3]);
                Assert.True(before[56] >= 128);
                Assert.Equal(System.Math.Max(0, before[48] - 1), after[48]);
                bool next = phase == 4 && (contact & 4) != 0 || phase is 6 or 8 && (flags & 128) != 0;
                Assert.Equal(next ? phase + 2 : phase, after[2]);
                if (call.Window.HasValue) Assert.Equal(after[15], after[55]);
            }
            var body = new X3FrostBodyClock(call.Page, routine, phase, before[48], before[59], timer,
                before[55], speed, acceleration, (before[17] & 64) != 0, cap);
            clocks += body.CpuMasterCycles(contact, flags, outside);
        }
        Assert.Equal(other, clocks);
        return clocks;
    }
}
