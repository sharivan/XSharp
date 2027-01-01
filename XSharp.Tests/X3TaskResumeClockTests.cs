using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TaskResumeClockTests
{
    private const int VBlank = 225 * 1364;

    private static SnesNtscCpuClock Start(int horizontal, int line = 223) =>
        new(line * 1364 + horizontal, horizontal, line);

    private static byte[] Task()
    {
        var memory = new byte[8192];
        memory[0x30] = 3;
        memory[0x36] = 0x3F;
        memory[0x37] = 1;
        memory[0xC3] = 0xB1;
        memory[0x9CB] = memory[0x9CE] = memory[0x9CF] = 0xFF;
        memory[0x9FF] = 0x90;
        memory[0xA9] = 0x41;
        memory[0xAF] = 0x10;
        Convert.FromHexString("EF8D0324345CDD005C9C8B99").CopyTo(memory, 0x132);
        return memory;
    }

    [Theory]
    [InlineData(1102, 0x8131, 0x138, 42, 0)]
    [InlineData(1074, 0x8131, 0x138, 14, 0)]
    [InlineData(1072, 0x8133, 0x138, 42, 0)]
    [InlineData(1044, 0x8133, 0x138, 14, 0)]
    [InlineData(1042, 0x8135, 0x138, 28, 0)]
    [InlineData(1026, 0x8137, 0x138, 28, 0)]
    [InlineData(1010, 0x8139, 0x138, 28, 0)]
    [InlineData(994, 0x80FB, 0x138, 36, 0)]
    [InlineData(970, 0x80FD, 0x138, 34, 0)]
    [InlineData(946, 0x8100, 0x138, 34, 0)]
    [InlineData(924, 0x8101, 0x2FF, 28, 0)]
    [InlineData(908, 0x8103, 0x2FF, 32, 0)]
    [InlineData(888, 0x8103, 0x2FF, 12, 0)]
    [InlineData(886, 0x8106, 0x2FF, 42, 1)]
    [InlineData(858, 0x8106, 0x2FF, 14, 1)]
    [InlineData(856, 0x8103, 0x2FF, 34, 1)]
    [InlineData(834, 0x8103, 0x2FF, 12, 1)]
    [InlineData(832, 0x8106, 0x2FF, 42, 2)]
    public void PostClearInterruptionsKeepTheLoadedValueAcrossRti(
        int h, int pc, int sp, int accepted, int empty)
    {
        var clock = Start(h);
        var memory = Task();
        var result = X3TaskReturnClock.ResumeFromYield(clock, memory, 0x13D, [], new(0x4180, 0x3000));
        Assert.Null(result.DiscardedPost);
        var nmi = result.NormalInterrupt;
        Assert.Equal((pc, sp, (long)VBlank + accepted, pc == 0x8101),
            (nmi.ResumePc, nmi.StackPointer, nmi.AcceptedAt, nmi.ReplacedIdle));
        Assert.Equal((2374 + 54 * empty, empty, 0x13D, (byte)0),
            (result.CpuMasterCycles, result.EmptyPolls, result.StackPointer, result.TaskCounter));
        Assert.Equal((byte)0, result.NormalHandler.VideoCounter);
        Assert.Equal(new X3Pad(0x4180, 0x4100, 0x80), result.NormalHandler.First);
        Assert.Equal(new X3Pad(0x3000, 0x1000, 0x2000), result.NormalHandler.Second);
    }

    [Theory]
    [InlineData(223, 1102, 0x8131, false)]
    [InlineData(224, 1062, 0x817F, false)]
    [InlineData(224, 1192, 0x038DF0, true)]
    public void OnlyTheAdmittedPostAdvancesOrdinaryAndChargedFrost(int line, int h, int pc, bool command)
    {
        var memory = Task();
        var clock = Start(h, line);
        var pad = new X3PadSample(0x4100, 0);
        var result = command
            ? X3TaskReturnClock.ResumeFromFinalCommandPoll(clock, memory, [], pad, pad)
            : X3TaskReturnClock.ResumeFromYield(clock, memory, 0x13D, [], pad, pad);
        Assert.Equal(pc, result.Acknowledgement.Interrupt?.ResumePc);
        Assert.Equal(pc != 0x8131, result.DiscardedPost.HasValue);

        var ice = new X3FrostShieldControl();
        ice.Begin((FixedSingle.FromSubpixels(440528), FixedSingle.FromSubpixels(297728)), true, 0, true);
        var shield = new X3ChargedFrostShieldControl();
        shield.Begin((100, 100), false);
        void Advance(int i)
        {
            ice.Step(new(0, 0, Width: 4096, Height: 4096), (p, _) => new(p, 0));
            shield.Step(new((2495, 1439), 50, false, i, 2304, 1280), (p, _) => new(p, 0));
        }
        // Independent weapon scenarios have the same return boundary.
        // No observation or held flag is fed back into either controller.
        for (int i = 0; i < 150; i++) Advance(i);
        Assert.Equal((492592, 1024, 21, 254), (ice.Snapshot.X, (int)ice.Snapshot.Vx, (int)ice.Image, shield.Timer));
        int nextPost = result.DiscardedPost.HasValue ? 1 : 0;
        for (int post = 0; post <= nextPost; post++)
        {
            if (post == nextPost) Advance(150);
            Assert.Equal(post == nextPost ? 493632 : 492592, ice.Snapshot.X);
            Assert.Equal(post == nextPost ? 253 : 254, shield.Timer);
            Assert.Equal(297728, ice.Snapshot.Y);
            Assert.Equal(1024, ice.Snapshot.Vx);
            Assert.Equal(21, ice.Image);
        }
    }

    [Theory]
    [InlineData(223, 1104, 0x812E, false)]
    [InlineData(224, 1062, 0x817F, false)]
    [InlineData(224, 1096, 0x817F, false)]
    [InlineData(224, 1192, 0x038DF0, true)]
    [InlineData(225, 0, 0x8162, false)]
    public void BlockedPostIsDiscardedButItsControllerEdgesAreConsumed(
        int line, int h, int resume, bool command)
    {
        var clock = Start(h, line);
        var memory = Task();
        var saved = memory.ToArray();
        var prior = new X3PadSample(0x4180, 0x3000);
        var current = new X3PadSample(0x41C0, 0x3000);
        var result = command
            ? X3TaskReturnClock.ResumeFromFinalCommandPoll(clock, memory, [], current, prior)
            : X3TaskReturnClock.ResumeFromYield(clock, memory, 0x13D, [], current, prior);
        var held = Assert.IsType<X3BlockedNmi>(result.DiscardedPost);
        Assert.Equal(resume, result.Acknowledgement.Interrupt?.ResumePc);
        Assert.Equal(new X3Pad(0x4180, 0x4100, 0x80), held.First);
        Assert.Equal(new X3Pad(0x3000, 0x1000, 0x2000), held.Second);
        Assert.Equal((byte)0, held.VideoCounter);
        Assert.True(clock.OddField);
        var fresh = result.NormalInterrupt;
        Assert.InRange(fresh.AcceptedAt - VBlank - 262L * 1364, 12L, 42L);
        Assert.Equal(0x2FF, fresh.StackPointer);
        Assert.True(fresh.ResumePc is 0x8103 or 0x8106);
        Assert.True(result.EmptyPolls > 0);
        Assert.Equal((command ? 3420 : 2374) + 54 * result.EmptyPolls, result.CpuMasterCycles);
        Assert.Equal((byte)0, result.TaskCounter);
        Assert.Equal((byte)1, result.NormalHandler.VideoCounter);
        Assert.Equal(new X3Pad(0x41C0, 0x4180, 0x40), result.NormalHandler.First);
        Assert.Equal(new X3Pad(0x3000, 0x3000, 0), result.NormalHandler.Second);
        Assert.Equal(saved, memory);
    }

    [Fact]
    public void OrdinaryDmaIsAlignedToTheActivationEdgeAndRefresh()
    {
        var clock = Start(1102);
        long start = clock.MasterCycles;
        var result = X3TaskReturnClock.ResumeFromYield(clock, Task(), 0x13D, [], default);
        var service = result.NormalHandler;
        Assert.Equal((94 + 7392 + 52, 4384, 1, 544),
            (service.CpuMasterCycles, service.DmaMasterCycles, service.DmaTransfers, service.PayloadBytes));
        Assert.Equal(2374L + 7538 + 4384 + 11 * 40, clock.MasterCycles - start);
        var other = X3TaskReturnClock.ResumeFromYield(Start(1074), Task(), 0x13F, [], default);
        Assert.Equal(4376, other.NormalHandler.DmaMasterCycles);
        Assert.Equal((0x13A, 0x13F), (other.NormalInterrupt.StackPointer, other.StackPointer));
    }

    // Intrinsic costs come from the bounded CPU controls in test_x3_task_resume.py.
    [Theory]
    [InlineData(0x9D1, 2, 7306, 1, 544)]
    [InlineData(0x1F6B, 1, 7426, 1, 544)]
    [InlineData(0xA1, 1, 7676, 2, 1056)]
    [InlineData(0xA2, 1, 7668, 2, 640)]
    [InlineData(0x1F75, 1, 7648, 1, 544)]
    [InlineData(0x1F66, 1, 7386, 1, 544)]
    [InlineData(0x1F67, 1, 7888, 2, 2848)]
    [InlineData(0xA3, 63, 8902, 7, 15392)]
    public void DisplayBranchesIssueTheirOwnTransfers(int address, byte value, int intrinsic, int transfers, int bytes)
    {
        var memory = Task();
        memory[address] = value;
        if (address == 0xA1)
            memory[0xA2] = 1;
        var service = X3TaskReturnClock.ResumeFromYield(Start(1102), memory, 0x13D, [], default).NormalHandler;
        Assert.Equal((94 + intrinsic + 52, transfers, bytes), (service.CpuMasterCycles, service.DmaTransfers, service.PayloadBytes));
    }

    [Theory]
    [InlineData(1, 2, 8140)]
    [InlineData(1, 64, 8140)]
    [InlineData(2, 2, 8754)]
    [InlineData(8, 2, 12438)]
    public void EachInlineRecordCrossesTheLengthBytePageAfterItsOwnDma(int count, byte length, int cpu)
    {
        var memory = Task();
        memory[0xA5] = (byte)(count * (4 + length));
        for (int i = 0; i < count; i++)
            memory[0x603 + i * (4 + length)] = length;
        var handler = X3TaskReturnClock.ResumeFromYield(Start(1102), memory, 0x13D, [], default).NormalHandler;
        Assert.Equal((94 + cpu + 52, count + 1, 544 + count * length),
            (handler.CpuMasterCycles, handler.DmaTransfers, handler.PayloadBytes));
    }

    [Fact]
    public void DescriptorInlineAndTileLengthsAreIndependentOfTheClockAndTheCursor()
    {
        var memory = Task();
        memory[0xA4] = 16;
        memory[0x503] = 8;
        memory[0x50B] = 10;
        memory[0xA5] = 18;
        memory[0x603] = 4;
        memory[0x60B] = 6;
        memory[0xA6] = 136;
        var a = X3TaskReturnClock.ResumeFromYield(Start(1102), memory, 0x13D, [64, 64], default);
        var b = X3TaskReturnClock.ResumeFromYield(Start(1102), memory, 0x13D, [132], default);
        Assert.Equal(a.NormalInterrupt, b.NormalInterrupt);
        var service = a.NormalHandler;
        Assert.Equal((94 + 11776 + 52, 5786, 7, 700),
            (service.CpuMasterCycles, service.DmaMasterCycles, service.DmaTransfers, service.PayloadBytes));
        Assert.Equal((service.CpuMasterCycles - 812, 6, 704),
            (b.NormalHandler.CpuMasterCycles, b.NormalHandler.DmaTransfers, b.NormalHandler.PayloadBytes));
    }

    [Theory]
    [InlineData(1, false, 86)]
    [InlineData(1, true, 386)]
    [InlineData(0xF0, true, 478)]
    [InlineData(0xFE, true, 510)]
    public void PortAcknowledgementIsAnIndependentTimingInput(byte command, bool ready, int additional)
    {
        var memory = Task();
        memory[0x9D4] = 0x1E;
        memory[0x9C0] = command;
        var result = X3TaskReturnClock.ResumeFromYield(Start(1102), memory, 0x13D, [], default, portReady: ready);
        Assert.Equal(94 + 7392 + additional + 52, result.NormalHandler.CpuMasterCycles);
    }

    [Fact]
    public void GatedFirstPadAndInvalidDevicesAreHandledOnBothPosts()
    {
        var memory = Task();
        memory[0x1F63] = 1;
        memory[0xAB] = 0x21;
        memory[0xAD] = 0x40;
        var result = X3TaskReturnClock.ResumeFromYield(Start(1104), memory, 0x13D, [],
            new(0x4000, 0xF001), new(0x4000, 0x2000));
        Assert.Equal(new X3Pad(0x4100, 0x2100, 0x4000), result.NormalHandler.First);
        Assert.Equal(result.DiscardedPost?.First, result.NormalHandler.First);
        Assert.Equal(new X3Pad(0, 0x2000, 0), result.NormalHandler.Second);
        Assert.Equal(94 + 7392 - 296 + 18 + 52, result.NormalHandler.CpuMasterCycles);
    }

    [Fact]
    public void RejectUnresolvedWorkBeforeTheFirstInstruction()
    {
        var clock = Start(1102);
        long start = clock.MasterCycles;
        foreach (int field in new[] { 0x40, 0x90, 0x8D1, 0x8FB, 0xA4, 0xA5, 0x9D3 })
        {
            var memory = Task();
            memory[field] = 1;
            Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromYield(clock, memory, 0x13D, [], default));
        }
        var queue = Task();
        queue[0xA4] = 8;
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromYield(clock, queue, 0x13D, [], default));
        queue[0x504] = 255;
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromYield(clock, queue, 0x13D, [], default));
        queue[0xA4] = 0;
        queue[0xA6] = 0x10;
        queue[0xA7] = 1;
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeFromFinalCommandPoll(clock, queue, [64, 64], default));
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromYield(clock, queue, 0x13D, [0], default));
        Assert.Throws<ArgumentOutOfRangeException>(() => X3TaskReturnClock.ResumeFromYield(clock, Task(), 0x119, [], default));
        Assert.Equal(start, clock.MasterCycles);
    }
}
