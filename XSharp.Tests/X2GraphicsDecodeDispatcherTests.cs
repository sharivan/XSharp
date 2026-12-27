using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GraphicsDecodeDispatcherTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SignalAfterLastPollIsDiscardedAtTheEndOfTheScan(bool arriveDuringRelease)
    {
        var slot = Fresh([64, 42, 24, 1], 7);
        Assert.Equal(310, slot.Dispatch().IntrinsicMasterCycles);
        Assert.False(slot.DisplaySignalPending);
        Assert.Equal(768, slot.Advance().IntrinsicMasterCycles);
        Assert.Equal(22, slot.Advance().IntrinsicMasterCycles);
        Assert.Equal(X2GraphicsDispatchBoundary.ReadSignal, slot.Boundary);
        var copy = slot.Advance();
        Assert.Equal(new X2GraphicsDecodeWork(1, 1, 1, 6), copy.Decode);
        Assert.Equal(2870 - 22, copy.IntrinsicMasterCycles);
        Assert.Equal(X2GraphicsDispatchBoundary.Release, slot.Boundary);
        Assert.Equal(X2GraphicsSlotState.Running, slot.State);
        if (!arriveDuringRelease)
            slot.PostDisplaySignal();
        Assert.Equal(268, slot.Advance().IntrinsicMasterCycles);
        if (arriveDuringRelease)
            slot.PostDisplaySignal();
        Assert.Equal(X2GraphicsSlotState.Inactive, slot.State);
        Assert.Equal(X2GraphicsDispatchBoundary.ClearSignal, slot.Boundary);
        Assert.True(slot.DisplaySignalPending);
        slot = Restore(slot);
        var clear = slot.Advance();
        Assert.Equal(56, clear.IntrinsicMasterCycles);
        Assert.True(clear.DiscardedDisplaySignal);
        Assert.False(slot.DisplaySignalPending);
        Assert.Equal(X2GraphicsDispatchBoundary.BetweenPasses, slot.Boundary);
        Assert.Throws<InvalidOperationException>(() => slot.Dispatch());
        Assert.Equal(Enumerable.Repeat((byte) 42, 7), slot.Output.ToArray());

        // A later NMI is a new pass, including when slot six is now empty.
        slot.PostDisplaySignal();
        Assert.Equal(new X2GraphicsDispatchWork(134), slot.Dispatch());
        Assert.False(slot.DisplaySignalPending);
    }

    [Fact]
    public void SignalBeforeBitSavesTheTaskAndResumeDoesNotRepeatThePollOrStartup()
    {
        var slot = Fresh([64, 42, 24, 1], 7);
        slot.Dispatch();
        slot.Advance();
        Assert.Equal(X2GraphicsDispatchBoundary.Poll, slot.Boundary);
        slot.Advance();
        slot.PostDisplaySignal();
        slot = Restore(slot);
        Assert.Equal(364 - 22, slot.Advance().IntrinsicMasterCycles);
        Assert.Equal(X2GraphicsSlotState.Suspended, slot.State);
        Assert.True(slot.DisplaySignalPending);
        Assert.Equal(7, slot.RemainingBytes);
        Assert.Equal(0, slot.ConsumedBytes);
        Assert.Throws<InvalidOperationException>(() => slot.Advance());

        slot = Restore(slot);
        Assert.Equal(360, slot.Dispatch().IntrinsicMasterCycles);
        Assert.False(slot.DisplaySignalPending);
        Assert.Equal(X2GraphicsDispatchBoundary.Resume, slot.Boundary);
        Assert.Equal(2870 - 70, slot.Advance().IntrinsicMasterCycles);
        Assert.Equal(X2GraphicsDispatchBoundary.Release, slot.Boundary);
        slot.Advance();
        Assert.False(slot.Advance().DiscardedDisplaySignal);
        Assert.False(slot.DisplaySignalPending);
        Assert.Equal(0, slot.RemainingBytes);
    }

    [Fact]
    public void EighthTokenCopyRetainsBothPollsAtTheSameOutputPosition()
    {
        var slot = Fresh([1, 1, 2, 3, 4, 5, 6, 7, 8, 1, 0, 99], 10);
        slot.Dispatch();
        slot.Advance();
        slot.Advance();
        Assert.Equal(4726 - 22, slot.Advance().IntrinsicMasterCycles);
        foreach (int resumeClocks in new[] { 382 - 70, 754 - 70 })
        {
            Assert.Equal(1, slot.RemainingBytes);
            Assert.Equal(10, slot.ConsumedBytes);
            Assert.Equal(X2GraphicsDispatchBoundary.Poll, slot.Boundary);
            slot.PostDisplaySignal();
            slot.Advance();
            slot.Advance();
            Assert.Equal(X2GraphicsSlotState.Suspended, slot.State);
            slot.Dispatch();
            slot = Restore(slot);
            Assert.Equal(resumeClocks, slot.Advance().IntrinsicMasterCycles);
        }
        Assert.Equal(X2GraphicsDispatchBoundary.Release, slot.Boundary);
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 7, 7, 99 }, slot.Output.ToArray());
    }

    [Fact]
    public void ReplacementDiscardsTheSuspendedContextAndStartsTheNewStream()
    {
        var slot = Fresh([0, 1, 2, 3, 4, 5, 6, 7, 8, 0, 9], 9);
        slot.Dispatch();
        slot.Advance();
        slot.Advance();
        slot.Advance();
        slot.PostDisplaySignal();
        slot.Advance();
        slot.Advance();
        Assert.Equal(X2GraphicsSlotState.Suspended, slot.State);
        Assert.Equal(1, slot.RemainingBytes);
        Assert.Equal(8, slot.Output.Length);

        slot.Register(new(0x1DFFFE, 1), [0, 77]);
        Assert.Equal(X2GraphicsSlotState.Registered, slot.State);
        Assert.Equal(0, slot.ConsumedBytes);
        Assert.True(slot.Output.IsEmpty);
        Assert.Equal(310, slot.Dispatch().IntrinsicMasterCycles);
        Assert.Equal(768, slot.Advance().IntrinsicMasterCycles);
        slot.Advance();
        Assert.Equal(810 - 22, slot.Advance().IntrinsicMasterCycles);
        Assert.Equal(new byte[] { 77 }, slot.Output.ToArray());
        slot.Advance();
        Assert.False(slot.Advance().DiscardedDisplaySignal);
    }

    [Fact]
    public void CallsCannotReenterTheRunningTaskOrRunWithoutAnAdmittedPass()
    {
        var slot = new X2GraphicsDecodeDispatcher();
        slot.Register(new(0x008000, 1), [0, 5]);
        Assert.Throws<InvalidOperationException>(() => slot.Dispatch());
        Assert.Throws<InvalidOperationException>(() => slot.Advance());
        slot.PostDisplaySignal();
        slot.Dispatch();
        slot.PostDisplaySignal();
        Assert.Throws<InvalidOperationException>(() => slot.Dispatch());
        Assert.Throws<InvalidOperationException>(() => slot.Register(new(0x008000, 1), [0, 6]));
        slot.Advance();
        slot.Advance();
        slot.Advance();
        Assert.Equal(X2GraphicsSlotState.Suspended, slot.State);
        Assert.Throws<ArgumentOutOfRangeException>(() => slot.Register(new(0x000100, 1), [0, 7]));
        Assert.Equal(X2GraphicsSlotState.Suspended, slot.State);
        slot.Dispatch();
        slot.Advance();
        Assert.Equal(new byte[] { 5 }, slot.Output.ToArray());
    }

    private static X2GraphicsDecodeDispatcher Fresh(ReadOnlySpan<byte> stream, ushort size)
    {
        var slot = new X2GraphicsDecodeDispatcher();
        slot.PostDisplaySignal();
        slot.Register(new(0x008000, size), stream);
        return slot;
    }

    private static X2GraphicsDecodeDispatcher Restore(X2GraphicsDecodeDispatcher slot)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(slot);
        stream.Position = 0;
        return (X2GraphicsDecodeDispatcher) serializer.ReadObject();
    }

    [Theory]
    [InlineData(222, 1218, 118, false)]
    [InlineData(220, 496, 144, true)]
    public void IdenticalSyntheticCopiesStraddlingVBlankPreserveOnlyTheNonfinalSignal(
        int line, int horizontal, int handlerHorizontal, bool finalCopy)
    {
        // One literal and two overlapping ten-byte copies. The two artificial
        // starting phases put the same observed interrupt edges in different
        // copies. No movie state, timing fixture or ROM is required.
        var slot = Fresh([0x60, 42, 40, 1, 40, 1], 21);
        var clock = new SnesNtscCpuClock(line * 1364 + horizontal, horizontal, line);
        var service = RunToInterruptBoundary(slot, clock);
        Assert.Equal(225 * 1364 + handlerHorizontal, service.NmiEntry);
        Assert.True(slot.DisplaySignalPending);
        Assert.Equal(finalCopy ? 0 : 10, slot.RemainingBytes);
        Assert.Equal(finalCopy ? X2GraphicsDispatchBoundary.Release : X2GraphicsDispatchBoundary.Poll, slot.Boundary);
        slot.Advance();
        Assert.Equal(finalCopy, slot.Advance().DiscardedDisplaySignal);
        Assert.Equal(!finalCopy, slot.DisplaySignalPending);
        Assert.Equal(finalCopy ? X2GraphicsSlotState.Inactive : X2GraphicsSlotState.Suspended, slot.State);
    }

    [SourceRomFact]
    public void SameNativeStreamYieldsOrLosesTheDisplaySignalFromTwoIndependentEntryClocks()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        var resource = X2ObjectGraphicsMetadata.ReadResource(rom.AsSpan(6 * 0x8000, 0x8000), 0x19);
        int offset = (resource.SourceAddress >> 16) * 0x8000 + (resource.SourceAddress & 0x7FFF);
        var earlier = new X2GraphicsDecodeDispatcher();
        var later = new X2GraphicsDecodeDispatcher();
        foreach (var slot in new[] { earlier, later })
        {
            slot.Register(resource, rom.AsSpan(offset, 234));
            slot.PostDisplaySignal();
        }

        // Initial $812B phases from gap-graphics-scheduler-boundaries.csv and
        // the independent physical origins in snes-ntsc-refresh-gap-source.json.
        var clock = new SnesNtscCpuClock(4641981954, 846, 113, oddField: true);
        var first = RunToInterruptBoundary(earlier, clock);
        Assert.Equal(4642133994, first.NmiEntry);
        Assert.Equal(17846, first.Handler.ElapsedMasterCycles);
        Assert.Equal(4642153812, clock.MasterCycles);
        Assert.Equal(X2GraphicsDispatchBoundary.Poll, earlier.Boundary);
        Assert.Equal(32, earlier.RemainingBytes);
        Assert.Equal(224, earlier.ConsumedBytes);
        earlier.Advance();
        earlier.Advance();
        Assert.Equal(X2GraphicsSlotState.Suspended, earlier.State);
        Assert.True(earlier.DisplaySignalPending);

        // The main update and other slots run outside this component. Import
        // the resume phase only at their return to $812B, never a hold decision.
        earlier = Restore(earlier);
        clock = new SnesNtscCpuClock(4642282152, 968, 71);
        clock.AdvanceCpuWork(earlier.Dispatch().IntrinsicMasterCycles);
        Assert.Equal(4642282512, clock.MasterCycles);
        while (earlier.Boundary != X2GraphicsDispatchBoundary.Release)
            Assert.Equal(0, clock.AdvanceCpuWork(earlier.Advance().IntrinsicMasterCycles).VBlankEdges);
        Assert.Equal(4642294408, clock.MasterCycles);
        clock.AdvanceCpuWork(earlier.Advance().IntrinsicMasterCycles);
        Assert.Equal(4642294676, clock.MasterCycles);
        Assert.False(earlier.Advance().DiscardedDisplaySignal);

        clock = new SnesNtscCpuClock(4767405128, 832, 104);
        var second = RunToInterruptBoundary(later, clock);
        Assert.Equal(4767569484, second.NmiEntry);
        Assert.Equal(17838, second.Handler.ElapsedMasterCycles);
        Assert.Equal(4767588902, clock.MasterCycles);
        Assert.Equal(X2GraphicsDispatchBoundary.Release, later.Boundary);
        Assert.Equal(0, later.RemainingBytes);
        Assert.Equal(234, later.ConsumedBytes);
        clock.AdvanceCpuWork(later.Advance().IntrinsicMasterCycles);
        Assert.Equal(4767589210, clock.MasterCycles);
        Assert.True(later.DisplaySignalPending);
        Assert.True(later.Advance().DiscardedDisplaySignal);
        Assert.False(later.DisplaySignalPending);
        Assert.Equal(earlier.Output.ToArray(), later.Output.ToArray());
        Assert.Equal("E6B86AADCF70D1B83A65C311C3AAF4815D98EA14978A671B045EC0BCC125BEB3",
            Convert.ToHexString(SHA256.HashData(later.Output)));
    }

    // Test-only interrupt contexts for the two measured $B2D7..E1 loops.
    // The clock finds the crossing. Both captures finish one more instruction
    // before vectoring. No other interrupted instruction path is assumed here.
    private static (long NmiEntry, X2NmiWorkResult Handler) RunToInterruptBoundary(
        X2GraphicsDecodeDispatcher slot, SnesNtscCpuClock clock)
    {
        Assert.Equal(0, clock.AdvanceCpuWork(slot.Dispatch().IntrinsicMasterCycles).VBlankEdges);
        ReadOnlySpan<int> copyLoop = [38, 38, 14, 14, 38, 22];
        while (slot.Boundary != X2GraphicsDispatchBoundary.Release)
        {
            var step = slot.Advance();
            int count = step.Decode.CopiedBytes;
            if (count == 0)
            {
                Assert.Equal(0, clock.AdvanceCpuWork(step.IntrinsicMasterCycles).VBlankEdges);
                continue;
            }

            // The step already includes the loop and tail. Split its work
            // around the interrupt instead of advancing that work twice.
            int tail = slot.Boundary == X2GraphicsDispatchBoundary.Release ? 586 : 638;
            int prefix = step.IntrinsicMasterCycles - (164 * count - 6) - tail;
            Assert.Equal(0, clock.AdvanceCpuWork(prefix).VBlankEdges);
            bool crossed = false;
            long entry = 0;
            X2NmiWorkResult handler = default;
            for (int index = 0; index < count; index++)
            {
                for (int op = 0; op < copyLoop.Length; op++)
                {
                    int cost = index + 1 == count && op == 5 ? 16 : copyLoop[op];
                    var elapsed = clock.AdvanceCpuWork(cost);
                    if (crossed)
                    {
                        Assert.True(op is 1 or 3);
                        // $B2DA STA and $B2DE INY respectively. The latter
                        // substitutes a slow read for an internal idle cycle.
                        clock.AdvanceCpuWork((op == 3 ? 2 : 0) + 62 + 32);
                        entry = clock.MasterCycles;
                        handler = X2NormalNmiWorkPlanner.Run(clock, [], [64, 64, 64, 64]);
                        clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles);
                        slot.PostDisplaySignal();
                    }
                    crossed = elapsed.VBlankEdges != 0;
                }
            }
            Assert.False(crossed);
            Assert.Equal(0, clock.AdvanceCpuWork(tail).VBlankEdges);
            if (slot.DisplaySignalPending)
                return (entry, handler);
        }
        throw new InvalidOperationException("Expected a display edge during a native back-reference.");
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned X2 USA ROM to compare original scheduler paths.";
        }
    }
}
