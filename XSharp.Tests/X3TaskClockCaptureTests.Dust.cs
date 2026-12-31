using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record DustCall(ushort Page, byte[] Before, byte[] After, int? Ticks, int? Move, int? Window);
    private sealed record DustInput(DustCall[] Calls, int Skipped, int Other);

    private static int DustWork(SweepInput pass, int before, int? nested = null)
    {
        if (pass.Dust is not { } input) return nested ?? before;
        Assert.NotEmpty(input.Calls);
        Assert.InRange(input.Other, 0, before);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
            Assert.Equal(wrappers.Calls.Count(w => w.Entry == 0x01FE20), input.Calls.Length + input.Skipped);
        else Assert.Empty(pass.Visits);

        static ushort Word(byte[] data, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset));
        static X3ActorMotion Motion(byte[] data) => new(
            data[4] | Word(data, 5) << 8, data[7] | Word(data, 8) << 8, (short)Word(data, 26), (short)Word(data, 28));

        int total = nested ?? input.Other;
        foreach (var call in input.Calls)
        {
            byte[] row = call.Before, after = call.After;
            Assert.Equal(32, row.Length);
            Assert.Equal(32, after.Length);
            Assert.Equal(1, row[0]);
            Assert.Equal(0x31, row[10]);
            var job = new X3DashDustClock(call.Page, row[1], row[11], row[15]);
            total += job.Work(out byte routine);
            Assert.Equal(routine, after[0]);
            Assert.Equal(routine, after[1]);
            bool active = row[1] == 1 && routine == 1;
            Assert.Equal(active, call.Ticks.HasValue);
            Assert.Equal(active, call.Move.HasValue);
            Assert.Equal(active, call.Window.HasValue);

            if (row[1] == 0)
            {
                Assert.Equal(Motion(row) with { Vx = 0, Vy = 0 }, Motion(after));
                Assert.Equal((row[17] & 0x70) | 4, after[17]);
                Assert.Equal(0, after[18]);
                Assert.Equal(6 - row[11], after[19]);
                Assert.Equal(row[11] == 0 ? 0xA98E : 0xA9A5, Word(after, 20));
                Assert.Equal(0x17, after[22]);
                Assert.Equal(row[11] == 0 ? 0x83 : 0x80, after[23]);
                Assert.Equal(row[11] == 0 ? 16 : 8, Word(after, 30));
            }
            else if (active)
            {
                var tick = pass.Display!.Ticks[call.Ticks!.Value];
                Assert.Equal(new X3AnimationTick(call.Page, row[19], Word(row, 20), row[15], row[23]), tick.Before);
                Assert.Equal((tick.After.Timer, tick.After.Pointer, tick.After.Flags, tick.After.Pose),
                    (after[19], Word(after, 20), after[15], after[23]));
                var move = pass.Motion!.Moves[call.Move!.Value];
                Assert.Equal(new X3ActorMotionClock(call.Page, X3MotionKind.SubtractXAddY, row[31], row[30]), move.Entry);
                Assert.Equal((Motion(row), Motion(after)), (move.Before, move.After));
                var window = pass.Visibility!.Checks[call.Window!.Value];
                Assert.Equal((call.Page, X3WindowKind.Ordinary, after[14] != 0),
                    (window.Entry.Page, window.Entry.Kind, window.Inside));
            }
            else Assert.Equal(Motion(row), Motion(after));
        }
        Assert.Equal(before, total);
        return total;
    }

    [Theory]
    [InlineData(0, 1762)]
    [InlineData(1, 1780)]
    public void DustTestsTheMarkerBeforeItsScriptTick(byte kind, int initial)
    {
        var slot = new X3DashDustClock(0x1958, 0, kind, 0x80);
        Assert.Equal(initial, slot.Work(out byte routine));
        Assert.Equal(1, routine);
        var active = slot with { Routine = routine, Flags = 0 };
        Assert.Equal(260, active.Work(out routine));
        Assert.Equal(1, routine);
        Assert.Equal(332, (active with { Flags = 0x80 }).Work(out routine));
        Assert.Equal(0, routine);
        Assert.Throws<NotSupportedException>(() => (slot with { Page = 0x1D18 }).Work(out _));
        Assert.Throws<NotSupportedException>(() => (slot with { Page = 0x1919 }).Work(out _));
        Assert.Throws<NotSupportedException>(() => (slot with { Kind = 2 }).Work(out _));
    }
}
