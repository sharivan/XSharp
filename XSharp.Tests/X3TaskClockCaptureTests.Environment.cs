using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record EnvironmentCall(ushort Page, byte[] Before, byte[] After, ushort X,
        ushort Y, byte Health, int? Ticks, int? Window, int? Pair);

    private sealed record EnvironmentInput(EnvironmentCall[] Calls, int Skipped, int Other,
        int[]? DirectEntries = null);

    private sealed record PlayerPostInput(int Contact, int Other);

    private static int PlayerPostWork(SweepInput pass, int other, CameraInput? camera, int clocks)
    {
        if (pass.PlayerPost is not { } post) return clocks;
        Assert.NotNull(camera);
        Assert.NotNull(pass.Terrain?.Contacts);
        var contact = pass.Terrain.Contacts[post.Contact];
        Assert.Equal(0x09D8, contact.Page);
        // A terrain call was admitted. Its independently checked result
        // precedes the signed comparison with $1E6A at $04:B58A.
        ushort limit = BinaryPrimitives.ReadUInt16LittleEndian(camera.Planes.AsSpan(0x12));
        ushort y = X3SweepServiceClock.FinishPlayer(0, contact.Y, limit, out int work);
        Assert.Equal((camera.X, camera.Y), (contact.X, y));
        Assert.Equal(other, clocks + work);
        return clocks + work;
    }

    private static int EnvironmentWork(SweepInput pass, int other, byte[] image, int clocks)
    {
        if (pass.Environment is not { } input) return clocks;
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        if (pass.Wrappers is { } wrappers)
        {
            Assert.Null(input.DirectEntries);
            Assert.Equal(wrappers.Calls.Count(w => w.Entry is 0x01CBA9 or 0x02FE6C),
                input.Calls.Length + input.Skipped);
        }
        else
        {
            Assert.Empty(pass.Visits);
            Assert.Null(pass.Repeated);
            Assert.NotNull(input.DirectEntries);
            Assert.Equal(0, input.Skipped);
            Assert.Equal(input.Calls.Select(c => c.Before.Length == 32 ? 0x02FE6C : 0x01CBA9),
                input.DirectEntries);
        }
        foreach (var call in input.Calls)
        {
            if (call.Before.Length == 32) clocks += PaletteWork(call, image);
            else clocks += PlatformWork(call, pass);
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int PaletteWork(EnvironmentCall call, byte[] image)
    {
        Assert.Null(call.Ticks);
        Assert.Null(call.Window);
        Assert.Null(call.Pair);
        byte[] before = call.Before, after = call.After;
        Assert.Equal(32, after.Length);
        Assert.Equal((0x33, 4), ((int)before[10], (int)before[1]));

        int table = 6 * 0x8000 + 0x5BE1 + 8 * before[11];
        ushort Bound(int i) => BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(table + 2 * i));
        var clock = new X3PaletteProgramClock(call.Page, call.X, call.Y, call.Health,
            Bound(0), Bound(1), Bound(2), Bound(3), before[24]);
        ushort cursor = BinaryPrimitives.ReadUInt16LittleEndian(before.AsSpan(20));
        var next = clock.Advance(before[19], cursor, image.AsSpan(5 * 0x8000, 0x8000), out int work);
        var expected = (byte[])before.Clone();
        expected[19] = next.Timer;
        BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(20), next.Cursor);
        Assert.Equal(expected, after);
        return work;
    }

    private static int PlatformWork(EnvironmentCall call, SweepInput pass)
    {
        byte[] before = call.Before, after = call.After;
        Assert.Equal(64, before.Length);
        Assert.Equal(64, after.Length);
        Assert.Equal((0x37, 2, 0), ((int)before[10], (int)before[1], (int)before[2]));
        Assert.NotNull(call.Window);
        Assert.NotNull(call.Ticks);
        var check = pass.Visibility!.Checks[call.Window.Value];
        ushort Word(int i) => BinaryPrimitives.ReadUInt16LittleEndian(before.AsSpan(i));
        Assert.Equal((call.Page, Word(5), Word(8)), (check.Entry.Page, check.Entry.X, check.Entry.Y));
        Assert.Equal(check.Inside, after[14] != 0);
        var tick = pass.Display!.Ticks[call.Ticks.Value];
        X3AnimationTick Animation(byte[] data) => new(call.Page, data[19],
            BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(20)), data[15], data[23]);
        Assert.Equal(Animation(before), tick.Before);
        Assert.Equal(Animation(after), tick.After);

        X3PairResult? result = null;
        if (call.Pair is int i)
        {
            var pair = pass.Collisions!.Pairs[i];
            Assert.Equal(call.Page, pair.Before.Page);
            Assert.Equal((call.X, call.Y), (pair.Before.Second.X, pair.Before.Second.Y));
            Assert.Equal(new X3ActorCollider(Word(5), Word(8), before[17], Word(32)), pair.Before.First);
            result = pair.Result;
        }
        bool rider = result is { Hit: true, OverlapY: >= -7 and < 0 };
        Assert.Equal(rider, (after[44] & 1) != 0);
        return new X3IdlePlatformClock(call.Page, call.Health).Work(result);
    }
}
