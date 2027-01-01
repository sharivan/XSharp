using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record CameraLockCall(ushort Page, ushort Region, ushort X, ushort Y,
        ushort CameraX, ushort CameraY, bool Inside, int Writes);
    private sealed record CameraLockInput(CameraLockCall[] Calls, int Skipped, int Other);
    private sealed record AirInput(X3AirActionClock Entry, byte NextTimer, int Move, int Tick, int Other);

    private static int CameraLockWork(SweepInput pass, int before, byte[] image)
    {
        int total = AirWork(pass, pass.CameraLocks?.Other ?? before);
        if (pass.CameraLocks is not { } input) return total;
        Assert.NotNull(pass.Wrappers);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.InRange(input.Other, 0, before);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Entry == 0x03DD76), input.Calls.Length + input.Skipped);
        Assert.Equal(input.Other, total);
        int previous = 0;
        foreach (var call in input.Calls)
        {
            Assert.InRange(call.Page, 0x1D18, 0x1E08);
            Assert.True(call.Page > previous);
            previous = call.Page;
            Assert.InRange(call.Region, 0x8000, 0xFFF7);
            int at = 3 * 0x8000 + call.Region - 0x8000;
            ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(at + offset));
            int commands = image.AsSpan(at + 8, 0x10000 - call.Region - 8).IndexOf((byte)0);
            var region = new X3CameraLockClock(Word(0), Word(2), Word(4), Word(6), commands);
            total += region.Measure(call.X, call.Y, call.CameraX, call.CameraY, out bool inside);
            Assert.Equal((call.Inside, call.Writes), (inside, inside ? commands : 0));
        }
        Assert.Equal(before, total);
        return total;
    }

    private static int AirWork(SweepInput pass, int before)
    {
        if (pass.Air is not { } input) return before;
        Assert.NotNull(pass.Action);
        Assert.NotNull(pass.Motion);
        Assert.NotNull(pass.Display);
        Assert.Null(pass.Action.Walk);
        Assert.Null(pass.Action.Dash);
        var move = pass.Motion.Moves[input.Move];
        Assert.Equal((0x09D8, X3MotionKind.SubtractBoth, 0),
            ((int)move.Entry.Page, move.Entry.Kind, (int)move.Entry.Ax));
        Assert.Equal(0x09D8, pass.Display.Ticks[input.Tick].Before.Page);
        var entry = input.Entry.Advance(out int work);
        Assert.Equal((move.Before.Vx, move.Before.Vy, input.NextTimer), entry);
        Assert.InRange(input.Other, 0, before);
        Assert.Equal(before, input.Other + work);
        return input.Other + work;
    }

    [Fact]
    public void CameraLocksUseExclusivePlayerEdgesAndKeepTheLowLifetimeEdge()
    {
        var region = new X3CameraLockClock(512, 320, 768, 656, 2);
        Assert.Equal(2588, region.Measure(320, 656, 400, 576, out bool inside));
        Assert.True(inside);
        Assert.Equal(1522, region.Measure(511, 768, 400, 576, out inside));
        Assert.False(inside);
        Assert.Equal(1358, region.Measure(512, 656, 576, 576, out inside));
        Assert.False(inside);
        Assert.Equal(1678, region.Measure(320, 655, 400, 416, out inside));
        Assert.False(inside);
        Assert.Throws<NotSupportedException>(() => region.Measure(320, 656, 577, 576, out _));
        Assert.Throws<NotSupportedException>(() => region.Measure(320, 656, 0, 576, out _));
    }

    [Theory]
    [InlineData(0, 0, 1926)]
    [InlineData(1, 885, 2118)]
    [InlineData(2, -885, 2096)]
    [InlineData(3, -885, 2096)]
    public void OrdinaryAirSteeringPrecedesGravityAndTheSignedXContribution(byte direction, short vx, int cost)
    {
        var fall = new X3AirActionClock(8, direction, 7, 885, 885, -384, -1408, 0);
        Assert.Equal((vx, (short)-384, (byte)7), fall.Advance(out int work));
        Assert.Equal(cost, work);
        var clamped = fall with { YSpeed = -1510, Shift = -2 };
        Assert.Equal((vx, (short)-1408, (byte)7), clamped.Advance(out work));
        Assert.Equal(cost + 32 + 56, work);
        var jump = fall with { Action = 6, YSpeed = 787 };
        Assert.Equal((vx, (short)787, (byte)7), jump.Advance(out work));
        Assert.Equal(cost - 242, work);
        var kick = fall with { Action = 0x10, YSpeed = 1363, XSpeed = -376 };
        Assert.Equal(((short)-376, (short)1363, (byte)6), kick.Advance(out work));
        Assert.Equal(794, work);
        Assert.Throws<NotSupportedException>(() => (kick with { Timer = 1 }).Advance(out _));
    }
}
