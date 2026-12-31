using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record CrablasterWeapon(ushort Page, byte Routine, byte Action, byte Next, ushort X, ushort Y);
    private sealed record CrablasterCall(ushort Page, byte[] Before, byte[] After, ushort PlayerX, byte Shots,
        byte NextShots, byte Queue, byte NextQueue, ushort[] Commands, X3CrablasterSpark[] Spawns,
        byte? Texture, byte? Flags, int? Window, int? Tick, int? Scan, int? Pair, CrablasterWeapon? Weapon);
    private sealed record CrablasterInput(CrablasterCall[] Calls, int Skipped, int Other);

    private static int CrablasterWork(SweepInput pass, int before, byte[] image)
    {
        int nested = FragmentStartWork(pass, pass.Crabs?.Other ?? before, image);
        if (pass.Crabs is not { } input) return nested;
        Assert.NotNull(pass.Wrappers);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.InRange(input.Other, 0, before);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Pool == 4 && w.Entry == 0x07B68F),
            input.Calls.Length + input.Skipped);
        Assert.Equal(input.Other, nested);
        int clocks = nested, previous = -1;
        foreach (var call in input.Calls)
        {
            Assert.Equal(64, call.Before.Length);
            byte[] body = (byte[])call.Before.Clone();
            ushort Word(int k) => BinaryPrimitives.ReadUInt16LittleEndian(body.AsSpan(k));
            X3CrablasterGraphics? graphics = null;
            X3AnimationTick? frame = null;
            X3ActorCollider? frost = null;
            X3PairResult? overlap = null;
            if (body[1] == 0)
            {
                Assert.Null(call.Window);
                Assert.Null(call.Tick);
                Assert.Null(call.Scan);
                Assert.Null(call.Pair);
                Assert.Null(call.Weapon);
                graphics = new(call.Texture!.Value, call.Flags!.Value);
            }
            else
            {
                Assert.NotNull(pass.Visibility);
                Assert.NotNull(pass.Display);
                Assert.NotNull(pass.Collisions);
                Assert.Null(call.Texture);
                Assert.Null(call.Flags);
                Assert.True(call.Window!.Value > previous);
                previous = call.Window.Value;
                var window = pass.Visibility.Checks[previous];
                Assert.True(window.Inside);
                Assert.Equal((X3WindowKind.Ordinary, call.Page, Word(5), Word(8), body[18]),
                    (window.Entry.Kind, window.Entry.Page, window.Entry.X, window.Entry.Y, window.Entry.Priority));
                var tick = pass.Display.Ticks[call.Tick!.Value];
                Assert.Equal(new X3AnimationTick(call.Page, body[19], Word(20), body[15], body[23]), tick.Before);
                frame = tick.After;
                var scan = pass.Collisions.Scans[call.Scan!.Value];
                var pair = pass.Collisions.Pairs[call.Pair!.Value];
                var collider = new X3ActorCollider(Word(5), Word(8), (byte)(body[16] | body[17]), Word(32));
                Assert.Equal((call.Page, collider, body[39]), (scan.Before.Page, scan.Before.Collider, scan.Before.Health));
                Assert.Equal((call.Page, collider), (pair.Before.Page, pair.Before.First));
                if (call.Weapon is { } hit)
                {
                    Assert.Equal((hit.Page, (byte)2, (byte)2), (scan.Slot, hit.Routine, hit.Action));
                    var shot = scan.Shots[(scan.Slot - 0x10D8) / 64]!.Value;
                    Assert.Equal((13, 0), ((int)shot.Family, (int)shot.Disabled));
                    Assert.Equal(shot.Collider, pair.Before.Second);
                    Assert.Equal(new SlotPair(hit.Page, pair.Result), scan.Checks.Last());
                    frost = shot.Collider;
                    overlap = pair.Result;
                }
                else
                {
                    Assert.Equal(0, scan.Slot);
                    Assert.Equal(call.PlayerX, pair.Before.Second.X);
                    Assert.False(pair.Result.Hit);
                }
            }

            var clock = new X3CrablasterClock(call.Page, call.PlayerX, call.Shots, call.Queue);
            var result = clock.Advance(body, graphics, frame, frost, overlap,
                image.AsSpan(6 * 0x8000, 0x8000), image.AsSpan(0x3F * 0x8000, 0x8000));
            Assert.Equal(call.After, body);
            Assert.Equal((call.NextShots, call.NextQueue), (result.Occupied, result.Queue));
            var shots = new[] { result.First, result.Second }.OfType<X3CrablasterSpark>().ToArray();
            Assert.Equal(call.Spawns, shots);
            Assert.Equal(Enumerable.Repeat((ushort)0x38, shots.Length), call.Commands);
            if (call.Weapon is { } target)
                Assert.Equal(new X3CrablasterImpact(target.X, target.Y, target.Next), result.Impact);
            else
                Assert.Null(result.Impact);
            clocks += result.CpuMasterCycles;
        }
        Assert.Equal(before, clocks);
        return clocks;
    }
}
