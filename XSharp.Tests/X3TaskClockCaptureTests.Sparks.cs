using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record SparkCall(ushort Page, byte[] Before, byte[] After, byte Action, ushort X, ushort Y,
        int? Ticks, int? Window);
    private sealed record SparkInput(SparkCall[] Calls, int Skipped, int Other);

    private static int SparkWork(SweepInput pass, int before, int? nested = null)
    {
        if (pass.Sparks is not { } input) return nested ?? before;
        Assert.NotEmpty(input.Calls);
        Assert.InRange(input.Other, 0, before);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
            Assert.Equal(wrappers.Calls.Count(w => w.Entry == 0x01F5BC), input.Calls.Length + input.Skipped);
        else Assert.Empty(pass.Visits);

        static ushort Word(byte[] data, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset));
        int total = nested ?? input.Other;
        foreach (var call in input.Calls)
        {
            byte[] row = call.Before, after = call.After;
            Assert.Equal(32, row.Length);
            Assert.Equal(32, after.Length);
            Assert.Equal(row[1] == 0 ? 1 : 0x81, row[0]);
            Assert.Equal(11, row[10]);
            var job = new X3MovementSparkClock(call.Page, row[1], row[11], row[15]);
            var step = job.Advance(call.Action);
            total += step.CpuMasterCycles;
            Assert.Equal(step.Alive ? 0x0181 : 0, Word(after, 0));
            Assert.Equal(step.Submit, call.Window.HasValue);
            Assert.Equal(step.Submit, call.Ticks.HasValue);
            Assert.Equal((row[4], row[7]), (after[4], after[7]));
            Assert.Equal(step.SamplePlayer ? (call.X, call.Y) : (Word(row, 5), Word(row, 8)),
                (Word(after, 5), Word(after, 8)));

            if (row[1] == 0)
            {
                Assert.Equal((row[17] & 0x70) | 2, after[17]);
                Assert.Equal(2, after[18]);
                Assert.Equal(row[11] == 3 ? 0x39 : 0x60, after[22]);
                if (row[11] != 3)
                {
                    Assert.Equal(4, after[19]);
                    Assert.Equal(row[11] == 0 ? 0xDA15 : 0xDA26, Word(after, 20));
                    Assert.Equal(row[11] == 0 ? 0x80 : 0x85, after[23]);
                }
            }
            if (step.Submit)
            {
                var window = pass.Visibility!.Checks[call.Window!.Value];
                Assert.Equal((call.Page, X3WindowKind.Ordinary, after[14] != 0),
                    (window.Entry.Page, window.Entry.Kind, window.Inside));
                var tick = pass.Display!.Ticks[call.Ticks!.Value];
                var previous = row[1] == 0
                    ? new X3AnimationTick(call.Page, 2, 0xDDA4, 0, 0x80)
                    : new X3AnimationTick(call.Page, row[19], Word(row, 20), row[15], row[23]);
                Assert.Equal(previous, tick.Before);
                Assert.Equal((tick.After.Timer, tick.After.Pointer, tick.After.Flags, tick.After.Pose),
                    (after[19], Word(after, 20), after[15], after[23]));
            }
        }
        Assert.Equal(before, total);
        return total;
    }

    [Fact]
    public void DashReservesDustBeforeTheSparkWhenBothMarkersApply()
    {
        var dash = new DashInput(false, 1, 3, false, false, null, 1, 11);
        Assert.Equal(4262 + 172, ActionWork(new(0, 0, 0, Dash: dash), 4262 + 172));
        Assert.Equal(904, X3MovementSparkClock.GroundRequest(1, 0));
        Assert.Equal(7364, X3MovementSparkClock.GroundRequest(40, 39));
        Assert.Equal(7364, X3MovementSparkClock.GroundRequest(40, 40));
        Assert.Throws<ArgumentException>(() => X3MovementSparkClock.GroundRequest(11, 11));
        Assert.Throws<ArgumentException>(() => X3MovementSparkClock.GroundRequest(41, null));
    }

    [Theory]
    [InlineData(0, 0x0E)]
    [InlineData(1, 0x14)]
    [InlineData(2, 0x54)]
    [InlineData(3, 0x68)]
    public void SparksCheckTheActionBeforeThePreviousMarker(byte kind, byte action)
    {
        var spark = new X3MovementSparkClock(0x1978, 0, kind, 128);
        Assert.Equal(new X3SparkStep(true, kind == 3, true, kind == 3 ? 2182 : 1904), spark.Advance(action));
        Assert.Equal(new X3SparkStep(kind != 3, false, true, kind == 3 ? 2276 : 1904), spark.Advance(32));
        bool follows = kind == 0;
        var active = spark with { Routine = 1, Flags = 0 };
        Assert.Equal(new X3SparkStep(true, true, follows, follows ? 524 : 330), active.Advance(action));
        var last = active with { Flags = 128 };
        Assert.Equal(new X3SparkStep(false, false, follows, follows ? 658 : 464), last.Advance(action));
        Assert.Equal(new X3SparkStep(false, false, follows, follows ? 618 : 424), last.Advance(32));
    }
}
