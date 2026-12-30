using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record CommanderCall(ushort Page, byte[] Before, byte[] After, ushort X,
        byte? Rotor, byte? Occupied, byte? Allocated, int? Tick, int? Scan, int? Pair,
        int? Window, int? Move, int? First, int? Last);

    private sealed record CommanderInput(CommanderCall[] Calls, int Skipped, int Other, int[]? DirectEntries = null);

    private static int CommanderWork(SweepInput pass, int other, int clocks)
    {
        if (pass.Commanders is not { } input) return clocks;
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
        {
            Assert.Null(input.DirectEntries);
            Assert.Equal(wrappers.Calls.Count(w => w.Entry == 0x07995D), input.Calls.Length + input.Skipped);
        }
        else
        {
            Assert.Empty(pass.Visits);
            Assert.Null(pass.Repeated);
            Assert.NotNull(input.DirectEntries);
            Assert.Equal(0, input.Skipped);
            Assert.Equal(Enumerable.Repeat(0x07995D, input.Calls.Length), input.DirectEntries);
        }

        Assert.Equal(input.Other, clocks);
        foreach (var call in input.Calls) clocks += CheckCommander(pass, call);
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int CheckCommander(SweepInput pass, CommanderCall c)
    {
        static ushort Word(byte[] b, int at) => BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(at));
        static int Position(byte[] b, int i) => (Word(b, i) << 8) | b[i - 1];
        static X3AnimationTick Tick(ushort page, byte[] b) => new(page, b[19], Word(b, 20), b[15], b[23]);
        static X3CommanderState State(byte[] b) => new(b[0], b[1], b[2], b[3],
            b[53], b[54], b[55], b[56], b[57], (short)Word(b, 26), (short)Word(b, 28));

        byte[] before = c.Before, after = c.After;
        Assert.Equal(64, before.Length);
        Assert.Equal(64, after.Length);
        Assert.Equal((6, 0), ((int)before[10], (int)before[11]));
        var actor = State(before);
        bool live = actor.Routine == 2;
        Assert.Equal(live, c.Tick.HasValue);
        Assert.Equal(live && actor.Phase is 0 or 2, c.Rotor.HasValue);
        Assert.Equal(actor.Routine == 0 || live && (actor.Volley == 0 || c.Rotor == 4), c.Occupied.HasValue);
        Assert.Equal(c.Occupied.HasValue, c.Allocated.HasValue);
        if (c.Rotor.HasValue)
        {
            int offset = Word(before, 60) - 0x1318;
            Assert.InRange(offset, 0, 448);
            Assert.Equal(0, offset % 64);
            if (c.Occupied is byte occupied) Assert.NotEqual(0, occupied & (1 << (offset / 64)));
        }

        ushort page = c.Page;
        ushort x = Word(before, 5), y = Word(before, 8);
        byte? Probe(int? index)
        {
            if (index is not int i) return null;
            var probe = pass.Terrain!.Contacts![i];
            Assert.Equal((page, x, y), (probe.Page, Word(probe.Actor, 5), Word(probe.Actor, 8)));
            (x, y) = (probe.X, probe.Y);
            return probe.Flags;
        }

        byte? first = Probe(c.First);
        MotionCall? motion = null;
        if (c.Move is int m)
        {
            motion = pass.Motion!.Moves[m];
            Assert.Equal(page, motion.Entry.Page);
            Assert.Equal((Position(before, 5), Position(before, 8), actor.Vy),
                (motion.Before.X, motion.Before.Y, motion.Before.Vy));
            x = (ushort)(motion.After.X >> 8);
            y = (ushort)(motion.After.Y >> 8);
            Assert.Equal(((byte)motion.After.X, (byte)motion.After.Y), (after[4], after[7]));
        }
        byte? last = Probe(c.Last);
        if (live) Assert.Equal((x, y), (Word(after, 5), Word(after, 8)));
        if (c.Tick is int tick)
        {
            var animation = pass.Display!.Ticks[tick];
            // Losing the rotor installs the fall sequence before the call.
            if (c.Rotor == 4) Assert.Equal(page, animation.Before.Page);
            else Assert.Equal(Tick(page, before), animation.Before);
            Assert.Equal(Tick(page, after), animation.After);
        }

        ushort? weapon = null;
        if (c.Scan is int index)
        {
            var scan = pass.Collisions!.Scans[index];
            Assert.Equal((page, before[39]), (scan.Before.Page, scan.Before.Health));
            weapon = scan.Slot;
        }
        bool? hit = null;
        if (c.Pair is int pair)
        {
            var boxes = pass.Collisions!.Pairs[pair];
            var a = boxes.Before.First;
            Assert.Equal((page, x, y, Word(before, 32), c.X),
                (boxes.Before.Page, a.X, a.Y, a.Descriptor, boxes.Before.Second.X));
            hit = boxes.Result.Hit;
        }
        bool? draw = null;
        if (c.Window is int window)
        {
            var w = pass.Visibility!.Checks[window];
            Assert.Equal((page, X3WindowKind.Ordinary, x, y), (w.Entry.Page, w.Entry.Kind, w.Entry.X, w.Entry.Y));
            Assert.Equal(w.Inside, (after[14] & 128) != 0);
            draw = w.Inside;
        }

        var services = new X3CommanderServices(x, y, c.X, Word(before, 58),
            c.Occupied ?? 0, c.Rotor, before[14] != 0, hit, weapon, draw, first, last);
        var step = new X3EarthCommanderClock(page).Advance(actor, services);
        Assert.Equal(step.Move, motion?.Entry.Kind);
        if (motion is not null)
            Assert.Equal(actor.Phase == 6 ? step.State.Vx : actor.Vx, motion.Before.Vx);
        Assert.Equal(step.State, State(after));
        Assert.Equal(c.Allocated ?? 0, step.Allocated);
        if (actor.Routine == 0)
            Assert.Equal(step.InstalledRotor ?? Word(before, 60), Word(after, 60));
        return step.CpuMasterCycles;
    }
}
