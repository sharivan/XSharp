using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record FragmentStartCall(ushort Page, bool Checked, byte[] Before, byte[] After,
        ushort Seed, ushort NextSeed, byte? Palette);
    private sealed record FragmentStartInput(FragmentStartCall[] Calls, int Skipped, int Other);
    private sealed record BreakAllocation(ushort Page, byte[] Before, byte[] After);
    private sealed record CrabBreakCall(ushort Page, byte[] Before, byte[] After, ushort Seed, ushort NextSeed,
        byte StageState, ushort PlayerX, byte Queue, byte NextQueue, ushort Command, ulong Effects, ulong NextEffects,
        ushort Items, ushort NextItems, BreakAllocation[] Slots, byte? EventBefore, byte? EventAfter);
    private sealed record CrabBreakInput(CrabBreakCall[] Calls, int Skipped, int Other);

    private static int FragmentStartWork(SweepInput pass, int before, byte[] image)
    {
        int clocks = CrabBreakWork(pass, pass.FragmentStarts?.Other ?? before, image);
        if (pass.FragmentStarts is not { } input) return clocks;
        Assert.NotNull(pass.Wrappers);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Pool == 5 && w.Entry is 0x02FD23 or 0x02FD2B),
            input.Calls.Length + input.Skipped);
        Assert.Equal(input.Other, clocks);
        Assert.InRange(input.Other, 0, before);
        foreach (var call in input.Calls)
        {
            byte[] slot = (byte[])call.Before.Clone();
            var clock = new X3FragmentStartClock(call.Page, call.Checked, call.Palette);
            ushort seed = clock.Advance(slot, call.Seed, image.AsSpan(6 * 0x8000, 0x8000),
                image.AsSpan(0x3F * 0x8000, 0x8000), out int cost);
            Assert.Equal(call.NextSeed, seed);
            Assert.Equal(call.After, slot);
            clocks += cost;
        }
        Assert.Equal(before, clocks);
        return clocks;
    }

    private static int CrabBreakWork(SweepInput pass, int before, byte[] image)
    {
        int clocks = CatfishWork(pass, pass.CrabBreaks?.Other ?? before, image);
        if (pass.CrabBreaks is not { } input) return clocks;
        Assert.NotNull(pass.Wrappers);
        Assert.NotEmpty(input.Calls);
        Assert.True(input.Skipped >= 0);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Pool == 4 && w.Entry == 0x07B68F),
            input.Calls.Length + input.Skipped);
        Assert.InRange(input.Other, 0, before);
        Assert.Equal(input.Other, clocks);
        foreach (var call in input.Calls)
        {
            byte[] body = (byte[])call.Before.Clone();
            bool linked = BinaryPrimitives.ReadUInt16LittleEndian(body.AsSpan(12)) != 0;
            Assert.Equal(linked, call.EventBefore.HasValue);
            var slots = call.Slots.Select(s => new X3BreakSlot(s.Page, (byte[])s.Before.Clone())).ToArray();
            var clock = new X3CrablasterBreakClock(call.Page, call.PlayerX, call.StageState, call.Queue,
                call.Effects, call.Items);
            var result = clock.Advance(body, call.Seed, slots, image.AsSpan(6 * 0x8000, 0x8000));
            Assert.Equal(call.NextSeed, result.Seed);
            Assert.Equal(call.After, body);
            Assert.Equal(call.NextEffects, result.Effects);
            Assert.Equal(call.NextItems, result.Items);
            Assert.Equal((call.NextQueue, call.Command), (result.Queue, result.Command));
            Assert.Equal(call.EventAfter, result.EventFlag);
            for (int i = 0; i < slots.Length; ++i)
                Assert.Equal(call.Slots[i].After, slots[i].Data);
            clocks += result.CpuMasterCycles;
        }
        Assert.Equal(before, clocks);
        return clocks;
    }
}
