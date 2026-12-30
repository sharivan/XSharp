using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record HealthItemCall(ushort Page, byte[] Before, byte[] After,
        X3HealthItemMeters Meters, byte Health, byte Reserve, byte Request,
        int? Lifetime, int? Move, int? Window, int? Contact, int? Pair, int? Tick);

    private sealed record HealthItemInput(HealthItemCall[] Calls, int Skipped, int Other, int[]? DirectEntries = null);

    private static int HealthItemWork(SweepInput pass, int other)
    {
        if (pass.HealthItems is not { } input) return other;
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
        {
            Assert.Null(input.DirectEntries);
            Assert.Equal(wrappers.Calls.Count(w => w.Entry == 0x01D6BD), input.Calls.Length + input.Skipped);
        }
        else
        {
            Assert.Empty(pass.Visits);
            Assert.Null(pass.Repeated);
            Assert.NotNull(input.DirectEntries);
            Assert.Equal(0, input.Skipped);
            Assert.Equal(Enumerable.Repeat(0x01D6BD, input.Calls.Length), input.DirectEntries);
        }
        int clocks = input.Other;
        foreach (var call in input.Calls)
        {
            byte[] before = call.Before, after = call.After;
            Assert.Equal(48, before.Length);
            Assert.Equal(48, after.Length);
            Assert.Equal(2, before[10]);
            ushort page = call.Page;
            static ushort Word(byte[] b, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(offset));
            static int Position(byte[] b, int index) => (Word(b, index) << 8) | b[index - 1];
            static X3AnimationTick Tick(ushort page, byte[] b) => new(page, b[19], Word(b, 20), b[15], b[23]);

            ushort x = Word(before, 5), y = Word(before, 8);
            void Window(int index, X3WindowKind kind)
            {
                var w = pass.Visibility!.Checks[index];
                Assert.Equal((page, kind, x, y, true), (w.Entry.Page, w.Entry.Kind, w.Entry.X, w.Entry.Y, w.Inside));
            }
            Assert.Equal(before[1] == 2, call.Lifetime.HasValue);
            if (call.Lifetime is int lifetime) Window(lifetime, X3WindowKind.Lifetime);

            short speed = (short)Word(before, 28);
            if (call.Move is int move)
            {
                var motion = pass.Motion!.Moves[move];
                Assert.Equal(new X3ActorMotionClock(page, X3MotionKind.SubtractBoth, 0, 55), motion.Entry);
                Assert.Equal(new X3ActorMotion(Position(before, 5), Position(before, 8), 0, speed), motion.Before);
                x = (ushort)(motion.After.X >> 8);
                y = (ushort)(motion.After.Y >> 8);
                Assert.Equal(motion.After.X, Position(after, 5));
                Assert.Equal((byte)motion.After.Y, after[7]);
                Assert.Equal((short)(before[2] == 0 && motion.After.Vy < 0 ? 0 : motion.After.Vy),
                    (short)Word(after, 28));
            }
            if (call.Window is int draw) Window(draw, X3WindowKind.Ordinary);

            byte? contact = null;
            if (call.Contact is int terrain)
            {
                var probe = pass.Terrain!.Contacts![terrain];
                Assert.Equal((page, x, y, before[10], before[11], before[43]),
                    (probe.Page, Word(probe.Actor, 5), Word(probe.Actor, 8), probe.Actor[10], probe.Actor[11], probe.Actor[43]));
                Assert.Equal((Word(after, 5), Word(after, 8), after[43]), (probe.X, probe.Y, probe.Flags));
                contact = probe.Flags;
            }
            bool? hit = null;
            if (call.Pair is int pair)
            {
                var boxes = pass.Collisions!.Pairs[pair];
                Assert.Equal(page, boxes.Before.Page);
                Assert.Equal(new X3ActorCollider(Word(after, 5), Word(after, 8), before[17], Word(before, 32)),
                    boxes.Before.First);
                hit = boxes.Result.Hit;
            }
            if (call.Tick is int tick)
            {
                var animation = pass.Display!.Ticks[tick];
                // Landing installs a fresh sequence before the first tick.
                if (before[3] == 0) Assert.Equal(page, animation.Before.Page);
                else Assert.Equal(Tick(page, before), animation.Before);
                Assert.Equal(Tick(page, after), animation.After);
            }

            var clock = new X3HealthItemClock(page, before[11], speed, before[43]);
            var step = clock.Advance(X3HealthItemState.Read(before), call.Meters, contact, hit);
            Assert.Equal(step.State, X3HealthItemState.Read(after));
            Assert.Equal((step.Move, step.Tick, step.Draw, step.Draw),
                (call.Move.HasValue, call.Tick.HasValue, call.Window.HasValue, (after[14] & 128) != 0));
            Assert.Equal(call.Meters.Health + step.HealthGain, call.Health);
            Assert.Equal(call.Meters.Reserve + step.ReserveGain, call.Reserve);
            if (step.Request.HasValue) Assert.Equal(step.Request.Value, call.Request);
            clocks += step.CpuMasterCycles;
        }
        Assert.Equal(other, clocks);
        return clocks;
    }
}
