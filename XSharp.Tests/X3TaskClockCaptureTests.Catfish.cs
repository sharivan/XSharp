using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record CatfishCall(ushort Page, ushort PlayerX, byte[] Before, byte[] After,
        int Window, int? Lifetime, int? Tick, int? Move, int? Query, int? Pair, int? Contact,
        int? Upper, int? Base, byte? Acquired, bool? Locked);

    private sealed record CatfishInput(CatfishCall[] Calls, int Skipped, int Other);

    private static int CatfishWork(SweepInput pass, int before, byte[] image)
    {
        int clocks = CameraLockWork(pass, pass.Catfish?.Other ?? before, image);
        if (pass.Catfish is not { } input) return clocks;
        Assert.NotNull(pass.Wrappers);
        Assert.NotNull(pass.Visibility);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.InRange(input.Other, 0, before);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Entry is 0x07E3DE or 0x04F02E or 0x07C43F),
            input.Calls.Length + input.Skipped);
        static ushort Word(byte[] data, int at) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at));
        static X3ActorMotion Motion(byte[] data) => new(data[4] | Word(data, 5) << 8, data[7] | Word(data, 8) << 8,
            (short)Word(data, 26), (short)Word(data, 28));

        Assert.Equal(input.Other, clocks);
        int previous = -1;
        foreach (var call in input.Calls)
        {
            var (slot, entry, exit) = (call.Page, call.Before, call.After);
            Assert.Equal(64, entry.Length);
            Assert.Equal(64, exit.Length);
            Assert.Equal((1, 2), ((int)entry[0], (int)entry[1]));
            Assert.Equal(entry[..4], exit[..4]);
            Assert.True(call.Window > previous);
            var window = pass.Visibility.Checks[call.Window];
            Assert.Equal((slot, X3WindowKind.Ordinary, Word(exit, 5), Word(exit, 8), entry[18]),
                (window.Entry.Page, window.Entry.Kind, window.Entry.X, window.Entry.Y, window.Entry.Priority));
            Assert.Equal(window.Inside, (exit[14] & 128) != 0);
            previous = call.Window;
            if (call.Lifetime is int lifetime)
            {
                Assert.Equal(call.Window + 1, lifetime);
                previous = lifetime;
                var check = pass.Visibility.Checks[lifetime];
                Assert.True(check.Inside);
                Assert.Equal(window.Entry with { Kind = X3WindowKind.Lifetime }, check.Entry);
            }
            var actor = new X3ActorCollider(Word(exit, 5), Word(exit, 8), exit[17], Word(exit, 32));
            if (call.Pair is int pair)
            {
                var test = pass.Collisions!.Pairs[pair];
                Assert.Equal((slot, actor, call.PlayerX), (test.Before.Page, test.Before.First, test.Before.Second.X));
                Assert.False(test.Result.Hit);
            }

            int work;
            X3AnimationTick script;
            switch (entry[10])
            {
                case 0x26:
                    Assert.Equal(4, entry[2]);
                    Assert.NotNull(call.Lifetime);
                    Assert.NotNull(call.Pair);
                    Assert.Null(call.Tick);
                    Assert.Equal(Motion(entry), Motion(exit));
                    Assert.Equal(0x80, exit[44]);
                    Assert.Equal(0x80, exit[57]);
                    bool restricted = entry[11] == 0x84;
                    bool returning = (entry[53] != 0) != restricted;
                    var lift = new X3LiftWaitClock(slot, restricted, returning, call.Acquired!.Value,
                        call.Locked!.Value, entry[54]);
                    Assert.Equal(exit[54], lift.Advance(out work));
                    bool transfer = entry[54] == 0 && (!restricted || !returning &&
                        X3VerticalLiftControl.CanStart(true, lift.Acquired, lift.Locked));
                    Assert.Equal(transfer, call.Contact.HasValue);
                    if (call.Contact is int contact)
                        Assert.Equal(0x0CC8, pass.Terrain!.Contacts![contact].Page);
                    clocks += work;
                    continue;
                case 9:
                    Assert.Equal(0, entry[2]);
                    Assert.Null(call.Lifetime);
                    var move = pass.Motion!.Moves[call.Move!.Value];
                    Assert.Equal(new X3ActorMotionClock(slot, X3MotionKind.SubtractBoth, entry[31], entry[30]), move.Entry);
                    Assert.Equal((Motion(entry), Motion(exit)), (move.Before, move.After));
                    Assert.Equal(new X3TerrainLookupClock(true, false, 0, 0), pass.Terrain!.Queries[call.Query!.Value]);
                    var shot = new X3CrablasterShotClock(slot, entry[14] != 0, entry[60]);
                    Assert.Equal(shot.Submitted, call.Pair.HasValue);
                    Assert.Equal(exit[60], shot.Advance(out work));
                    script = new(slot, entry[19], Word(entry, 20), entry[15], entry[23]);
                    break;
                case 0x18:
                    Assert.NotNull(call.Lifetime);
                    Assert.NotNull(call.Pair);
                    Assert.Equal(Motion(entry), Motion(exit));
                    Assert.Equal(call.Upper!.Value + 1, call.Base!.Value);
                    var upper = pass.Collisions!.Scans[call.Upper.Value];
                    var lower = pass.Collisions.Scans[call.Base.Value];
                    Assert.Equal((0, 0), ((int)upper.Slot, (int)lower.Slot));
                    Assert.Equal(0xC0A9, actor.Descriptor);
                    var gun = new X3HeadGunnerIdleClock(slot, Word(entry, 5), call.PlayerX,
                        (exit[17] & 64) != 0, entry[56] != 0, entry[2], entry[53]);
                    ushort top = (ushort)(gun.Reinforced ? 0xC095 : 0xC09F);
                    Assert.Equal((slot, actor with { Descriptor = top }), (upper.Before.Page, upper.Before.Collider));
                    Assert.Equal((slot, actor), (lower.Before.Page, lower.Before.Collider));
                    Assert.Equal(exit[53], gun.Advance(out work));
                    int setup = 0;
                    script = X3AnimationStart.Install(slot, 0x2A, (byte)(gun.Reinforced ? 1 : 0),
                        image.AsSpan(0x3F * 0x8000, 0x8000), ref setup);
                    Assert.Equal(1178, setup);
                    break;
                default:
                    throw new InvalidDataException("Unreviewed actor family.");
            }
            clocks += work;
            var tick = pass.Display!.Ticks[call.Tick!.Value];
            Assert.Equal(script, tick.Before);
            Assert.Equal(new X3AnimationTick(slot, exit[19], Word(exit, 20), exit[15], exit[23]), tick.After);
        }
        Assert.Equal(before, clocks);
        return clocks;
    }

    [Theory]
    [InlineData(false, 0, false, 7, 7, 2458)]
    [InlineData(false, 1, false, 7, 7, 2466)]
    [InlineData(false, 2, false, 7, 6, 2660)]
    [InlineData(false, 7, false, 7, 6, 2700)]
    [InlineData(false, 8, false, 7, 7, 2554)]
    [InlineData(false, 3, true, 7, 7, 2578)]
    [InlineData(false, 2, false, 0, 0, 4076)]
    [InlineData(false, 7, false, 0, 0, 4116)]
    [InlineData(true, 0, true, 1, 0, 1524)]
    [InlineData(true, 7, false, 0, 255, 1524)]
    public void LiftWaitingBranchesArePricedBeforeTheVehicleCallback(
        bool returning, byte acquired, bool locked, byte delay, byte next, int expected)
    {
        var clock = new X3LiftWaitClock(0xD58, true, returning, acquired, locked, delay);
        Assert.Equal(next, clock.Advance(out int work));
        Assert.Equal(expected, work);
    }

    [Fact]
    public void SparkUsesThePreviousSubmissionAndGunnerUsesTheWrappedPlayerSide()
    {
        var spark = new X3CrablasterShotClock(0x1318, false, 56);
        Assert.Equal(55, spark.Advance(out int hidden));
        Assert.Equal(1034, hidden);
        Assert.Equal(55, (spark with { Submitted = true }).Advance(out int visible));
        Assert.Equal(1280, visible);
        Assert.Throws<NotSupportedException>(() => (spark with { Timer = 1 }).Advance(out _));

        var gun = new X3HeadGunnerIdleClock(0xD98, 0, 65535, false, true, 0, 31);
        Assert.Equal(30, gun.Advance(out int left));
        Assert.Equal(3318, left);
        Assert.Equal(31, (gun with { Right = true }).Advance(out int behind));
        Assert.Equal(3258, behind);
        Assert.Equal(30, (gun with { Reinforced = false }).Advance(out int ordinary));
        Assert.Equal(3286, ordinary);
        Assert.Equal(30, (gun with { Action = 2 }).Advance(out int mortar));
        Assert.Equal(3288, mortar);
        Assert.Throws<NotSupportedException>(() => (gun with { Timer = 1 }).Advance(out _));
    }
}
