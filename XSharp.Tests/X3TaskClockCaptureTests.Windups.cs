using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record WindupCall(ushort Page, byte[] Before, byte[] After, byte Material,
        byte Resident, byte NextResident, byte Cursor, byte NextCursor, byte Queue, byte NextQueue,
        int Window, int Query, int? Move, int? Contact, int? Tick, X3FrostLaunch? Launch, ushort? Command);

    private sealed record WindupInput(WindupCall[] Calls, int Skipped, int Other);

    private static int WindupWork(SweepInput pass, int before, byte[] image, int clocks)
    {
        if (pass.Windups is not { } input) return clocks;
        Assert.NotNull(pass.Terrain);
        Assert.NotNull(pass.Wrappers);
        Assert.NotNull(pass.Visibility);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.InRange(input.Other, 0, before);
        int total = pass.Wrappers.Calls.Count(w => w.Pool == 0 && w.Entry == 0x01A672);
        Assert.Equal(total, input.Calls.Length + input.Skipped + (pass.Shields?.Calls.Length ?? 0));
        Assert.Equal(input.Other, clocks);
        int previous = -1;
        foreach (var call in input.Calls)
        {
            byte[] shot = (byte[])call.Before.Clone();
            ushort Word(int i) => BinaryPrimitives.ReadUInt16LittleEndian(shot.AsSpan(i));
            Assert.Equal(64, shot.Length);
            Assert.Equal(64, call.After.Length);
            var query = pass.Terrain.Queries[call.Query];
            Assert.True(query.Direct);
            Assert.True(call.Window > previous);
            previous = call.Window;
            var window = pass.Visibility.Checks[call.Window];
            Assert.Equal((X3WindowKind.Ordinary, call.Page), (window.Entry.Kind, window.Entry.Page));
            int x = Word(5), y = Word(8);
            X3AnimationTick? tick = null;
            if (call.Launch.HasValue)
            {
                Assert.Null(call.Move);
                Assert.Null(call.Contact);
                Assert.Null(call.Tick);
                Assert.True(call.Material is not (13 or 14));
            }
            else
            {
                Assert.NotNull(pass.Motion);
                Assert.NotNull(pass.Terrain.Contacts);
                Assert.NotNull(pass.Display);
                var move = pass.Motion.Moves[call.Move!.Value];
                Assert.Equal((X3MotionKind.HorizontalOnly, call.Page), (move.Entry.Kind, move.Entry.Page));
                Assert.Equal(((x << 8) | shot[4], (y << 8) | shot[7]), (move.Before.X, move.Before.Y));
                var contact = pass.Terrain.Contacts[call.Contact!.Value];
                Assert.Equal(call.Page, contact.Page);
                Assert.Equal(0, contact.Flags & 3);
                Assert.Equal((contact.X, contact.Y), (window.Entry.X, window.Entry.Y));
                Assert.Equal(contact.Flags, call.After[43]);
                var script = pass.Display.Ticks[call.Tick!.Value];
                Assert.Equal(new X3AnimationTick(call.Page, shot[19], Word(20), shot[15], shot[23]), script.Before);
                tick = script.After;
                Assert.True(call.Material < 0x33);
            }

            var clock = new X3FrostWindupClock(call.Page, call.Resident, call.Cursor, call.Queue);
            var visit = clock.Advance(shot, call.Launch, tick, window.Inside,
                image.AsSpan(6 * 0x8000, 0x8000), image.AsSpan(0x39 * 0x8000, 0x8000),
                image.AsSpan(0x3F * 0x8000, 0x8000));
            if (call.Launch.HasValue)
            {
                x = Word(5);
                y = Word(8);
                Assert.Equal((x, y), ((int)window.Entry.X, (int)window.Entry.Y));
                Assert.Equal(shot.AsSpan(16, 3).ToArray(), call.After.AsSpan(16, 3).ToArray());
                Assert.Equal(shot.AsSpan(26, 6).ToArray(), call.After.AsSpan(26, 6).ToArray());
                Assert.Equal(shot[59], call.After[59]);
            }
            Assert.Equal(call.Material, Material.Value(x + query.OffsetX, y + query.OffsetY));
            Assert.Equal((call.NextResident, call.NextCursor, call.NextQueue, call.Command),
                (visit.Resident, visit.Cursor, visit.Queue, visit.Command));
            Assert.Equal(window.Inside, call.After[14] != 0);
            foreach (int i in new[] { 1, 2, 15, 19, 20, 21, 22, 23, 31, 32, 33, 48, 49, 50, 55, 56, 57, 58, 60, 61, 62, 63 })
                Assert.Equal(shot[i], call.After[i]);
            clocks += visit.CpuMasterCycles;
        }
        Assert.Equal(before, clocks);
        return clocks;
    }
}
