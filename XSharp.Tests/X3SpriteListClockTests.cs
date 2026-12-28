using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X3SpriteListClockTests
{
    private static readonly int[] Groups = [0xD18, 0x10D8, 0x1A38, 0x1358, 0xD58, 0x1818];
    private static readonly int[] Layers = [0xB08, 0xB28, 0xAE8, 0x9D8];

    private static byte[] Entry()
    {
        var memory = new byte[8192];
        memory[0x30] = 3;
        memory[0x36] = 0x3F;
        memory[0x37] = 1;
        memory[0xC3] = 0xB1;
        memory[0x9CB] = memory[0x9CE] = memory[0x9CF] = 0xFF;
        memory[0x9FF] = 0x90;
        memory[0xA9] = 0x41;
        Convert.FromHexString("345CDD005C9C8B99").CopyTo(memory, 0x136);
        return memory;
    }

    private static void Submit(byte[] memory, int group, int slot)
    {
        int n = memory[0xE8 + group]++;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x700 + group * 64 + n * 2), (ushort)slot);
    }

    private static SnesNtscCpuClock Start(int line, int horizontal) =>
        new(line * 1364 + horizontal, horizontal, line);

    private static X3SpriteTaskResume Run(byte[] memory, int line = 200, int horizontal = 0,
        X3Cx4BusyReads waits = default) =>
        X3TaskReturnClock.ResumeFromSpriteLists(Start(line, horizontal), memory, [], new(0x4180), new(0x4080), waits);

    [Theory]
    [InlineData(false, 0, 0, 0)]
    [InlineData(true, 0, 0, 0)]
    [InlineData(true, 1, 0, 0)]
    [InlineData(false, 0, 1, 0)]
    [InlineData(true, 0, 0, 1)]
    [InlineData(true, 3, 2, 7)]
    public void CommandZeroFollowsTheListAndFixedCallsInTheirNativeOrder(bool full, int first, int select, int complete)
    {
        var memory = Entry();
        if (full)
        {
            for (int i = 0; i < Groups.Length; i++)
                Submit(memory, i, Groups[i]);
            foreach (int slot in Layers)
                memory[slot] = memory[slot + 14] = 1;
        }
        var before = memory.ToArray();
        var work = Run(memory, waits: new(first, select, complete));
        int expected = (full ? 21766 : 2550) + 78 * (first + select + complete);
        Assert.Equal(expected, work.CpuToFinalPoll);
        Assert.Equal(expected + 2674, work.Task.Acknowledgement.CpuMasterCycles);
        Assert.Equal(0x13D, work.Task.StackPointer);
        Assert.Null(work.Task.DiscardedPost);
        Assert.Null(work.InterruptedRecord);
        Assert.Equal(before, memory);
        if (!full)
        {
            Assert.Empty(work.Records);
            return;
        }
        Assert.Equal([.. Groups[..3], .. Layers, .. Groups[3..]], work.Records.Select(r => r.Slot).ToArray());
        Assert.Equal(new[] { 0x8EC5, 0x8EDC, 0x8EF3, 0x8F4E, 0x8F5E, 0x8F6E, 0x8FEB, 0x8F0B, 0x8F22, 0x8F39 },
            work.Records.Select(r => r.EmitReturn));
        Assert.Equal(new[] { 0x8DD9, 0x8DD9, 0x8DD9, 0x8DDC, 0x8DDC, 0x8DDC, 0x8DDF, 0x8DE2, 0x8DE2, 0x8DE2 },
            work.Records.Select(r => r.CallerReturn));
    }

    [Fact]
    public void AQueuedPointerSurvivesRemovalButFixedLayersUseTheirOwnLiveFlags()
    {
        var memory = Entry();
        Submit(memory, 0, 0xD18);
        Submit(memory, 0, 0xD18);
        memory[0xB16] = 0x81;
        memory[0xB28] = 1;
        memory[0xAE8] = memory[0xAF6] = memory[0x9E6] = 1;
        var work = Run(memory);
        Assert.Equal(new[] { 0xD18, 0xD18, 0xAE8, 0x9D8 }, work.Records.Select(r => r.Slot));
        Assert.Equal(2550 + 2 * 1996 + 48 + 1828 + 1756, work.CpuToFinalPoll);
    }

    // Prefix costs from test_x3_sprite_list_work, with phase chosen so the
    // edge at line 225 H6 is first sampled on the named final bus cycle.
    [Theory]
    [InlineData(223, 886, 0x038F70, 0x131)]
    [InlineData(223, 848, 0x038F73, 0x131, 12)]
    [InlineData(223, 710, 0x038F7F, 0x131, 14, true)]
    [InlineData(223, 138, 0x038FA5, 0x12F)]
    [InlineData(222, 1138, 0x038FBE, 0x131)]
    [InlineData(222, 938, 0x038FCB, 0x12F, 14, true)] // TAY
    [InlineData(222, 940, 0x038FCB, 0x12F, 16, true)]
    [InlineData(222, 714, 0x038FD5, 0x131)]
    [InlineData(222, 452, 0x038F23, 0x133, 12)]
    [InlineData(221, 1274, 0x7E26B6, 0x130)]
    [InlineData(221, 1162, 0x7E26C2, 0x130)]
    [InlineData(221, 1106, 0x7E26C8, 0x130, 12)]
    public void InterruptedListRestoresItsStackAndConsumesEdgesBeforeTheNextTask(
        int line, int h, int resume, int stack, int offset = 14, bool implied = false)
    {
        var memory = Entry();
        Submit(memory, 4, 0xD58);
        memory[0xD62] = 0x26;
        var result = Run(memory, line, h);
        Assert.Equal(4546, result.CpuToFinalPoll);
        var nmi = result.Task.Acknowledgement.Interrupt!.Value;
        Assert.Equal((resume, stack, (long)(225 * 1364 + offset), implied),
            (nmi.ResumePc, nmi.StackPointer, nmi.AcceptedAt, nmi.ReplacedIdle));
        Assert.Equal(new X3SpriteCall(0x8DE2, 0x8F22, 0xD58, 0x26), Assert.Single(result.Records));
        Assert.Equal(resume < 0x040000 ? 0 : (int?)null, result.InterruptedRecord);
        Assert.Equal(new X3Pad(0x4080, 0x4100, 0x80), result.Task.DiscardedPost!.Value.First);
        Assert.Equal(new X3Pad(0x4180, 0x4080, 0x100), result.Task.NormalHandler.First);
        Assert.Equal(1, result.Task.NormalHandler.VideoCounter);
        Assert.Equal(0, result.Task.TaskCounter);
    }

    [Fact]
    public void FixedPlayerCallUsesItsOwnReturnsAndTheOppositeEdgeCanLandInsideTheNextInstruction()
    {
        var memory = Entry();
        memory[0x9E6] = 1;
        var player = Run(memory, 223, 600);
        Assert.Equal(new X3SpriteCall(0x8DDF, 0x8FEB, 0x9D8, 0), Assert.Single(player.Records));
        Assert.Equal(0, player.InterruptedRecord);
        Assert.Equal(0x038FA5, player.Task.Acknowledgement.Interrupt!.Value.ResumePc);
        Assert.Equal(0x038FA7, Run(memory, 223, 598).Task.Acknowledgement.Interrupt!.Value.ResumePc);
    }

    [Fact]
    public void AWaitBeforeTheMaskCanTakeTheInterruptButLaterWaitsDeferItThroughTheRtl()
    {
        var memory = Entry();
        var earlier = Run(memory, 223, 412, new(1, 0, 0));
        Assert.Equal(0x7E26C2, earlier.Task.Acknowledgement.Interrupt!.Value.ResumePc);
        var masked = Run(memory, 223, 412, new(0, 1, 0));
        var last = Run(memory, 223, 412, new(0, 0, 1));
        Assert.Equal(0x038DF0, masked.Task.Acknowledgement.Interrupt!.Value.ResumePc);
        Assert.Equal(last.Task, masked.Task);
        Assert.Equal(earlier.CpuToFinalPoll, masked.CpuToFinalPoll);
    }

    [Theory]
    [InlineData(4, 210, 130, 19744)]
    [InlineData(5, 208, 822, 21740)]
    [InlineData(6, 207, 110, 23736)]
    public void LiftCanBeInterruptedAtTheSameInstructionWithDifferentAmountsOfEarlierWork(
        int dust, int line, int h, int prefix)
    {
        var memory = Entry();
        foreach (int slot in Layers)
            memory[slot] = memory[slot + 14] = 1;
        for (int n = 0; n < dust; n++)
            Submit(memory, 1, 0x1818 + n * 32);
        foreach (int slot in new[] { 0xD18, 0xD58, 0xD98 })
            Submit(memory, 4, slot);
        memory[0xD62] = 0x26;
        var result = Run(memory, line, h);
        Assert.Equal(dust + 7, result.Records.Count);
        Assert.Equal(dust + 5, result.InterruptedRecord);
        Assert.Equal(new X3SpriteCall(0x8DE2, 0x8F22, 0xD58, 0x26), result.Records[dust + 5]);
        Assert.Equal(prefix + 4018, result.CpuToFinalPoll);
        var nmi = result.Task.Acknowledgement.Interrupt!.Value;
        Assert.Equal((0x038FA5, 0x12F, (long)225 * 1364 + 14), (nmi.ResumePc, nmi.StackPointer, nmi.AcceptedAt));
        Assert.Null(Run(memory, 195).Task.DiscardedPost);
    }

    [Fact]
    public void TheLastSafeRecordEndsBeforeTheCx4Header()
    {
        var memory = Entry();
        for (int i = 0; i < 32; i++)
        {
            Submit(memory, 0, 0xD18);
            Submit(memory, 5, 0xD58);
        }
        var work = Run(memory, 180);
        Assert.Equal(64, work.Records.Count);
        Assert.Equal(2550 + 64 * 1996, work.CpuToFinalPoll);
        Assert.NotNull(work.Task.DiscardedPost);
        Assert.Equal(1, work.Task.NormalHandler.VideoCounter);
        memory[0x9E6] = 1;
        Assert.Throws<NotSupportedException>(() => Run(memory, 180));
    }

    [Theory]
    [InlineData(true, true, 0)]
    [InlineData(false, true, 0)]
    [InlineData(true, false, 0)]
    [InlineData(false, false, 0)]
    [InlineData(true, true, 930)]
    [InlineData(true, true, 932)]
    public void MatchingWrapperEntriesUseTheSamePageAndCommandStrobes(bool previous, bool current, int horizontal)
    {
        var image = X2Cx4SpriteWorkTests.Image(1);
        var work = X2Cx4SpriteWork.Measure(image, 0, 16, [new(0, 0, 0, 0)]);
        var reference = X2SpriteCommandClock.Run(Start(100, horizontal), work, previous, current);
        var clock = Start(96, 0);
        // One visible player. Reach BRL at the same physical cycle as X2,
        // accounting for the four line refreshes preceding that cycle.
        const int beforeWrapper = 4306 - (218 + 178 + 126);
        clock.AdvanceCpuWork(4 * 1324 - beforeWrapper + horizontal - (horizontal > 540 ? 40 : 0));
        var memory = Entry();
        memory[0xE4] = 16;
        memory[0x9E6] = 1;
        var result = X3TaskReturnClock.ResumeFromSpriteLists(clock, memory, [], default,
            program: new X3Cx4Program(image, previous, current));
        var cmd = result.Command!.Value;
        Assert.Equal(reference.Masked, cmd.MaskedAt);
        Assert.Equal(reference.PageSelected, cmd.PageSelected);
        Assert.Equal(reference.PageReads, cmd.PageReads);
        Assert.Equal(reference.CommandStarted, cmd.CommandStarted);
        Assert.Equal(reference.CommandReads, cmd.CommandReads);
        Assert.Equal(work.DeviceCycles, cmd.Work.DeviceCycles);
        var control = Start(96, 0);
        control.AdvanceCpuWork(4 * 1324 - beforeWrapper + horizontal - (horizontal > 540 ? 40 : 0));
        var counted = X3TaskReturnClock.ResumeFromSpriteLists(control, memory, [], default,
            waits: new(0, cmd.PageReads - 1, cmd.CommandReads - 1));
        Assert.Equal(counted.Task, result.Task);
        Assert.Equal(control.MasterCycles, clock.MasterCycles);
    }

    [Fact]
    public void ClippedComponentsCannotSilentlyExtendTheMaskPastTheSinglePostModel()
    {
        var memory = Entry();
        // No accepted entries. The device cannot exit early at the OAM limit.
        for (int n = 0; n < 4; n++)
        {
            int slot = 0xD18 + n * 64;
            Submit(memory, 0, slot);
            BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(slot + 8), 500);
        }
        var source = new X3Cx4Program(X2Cx4SpriteWorkTests.Image(255));
        var error = Assert.Throws<NotSupportedException>(() =>
            X3TaskReturnClock.ResumeFromSpriteLists(Start(200, 0), memory, [], default, program: source));
        Assert.Contains("masked", error.Message);
    }

    [Fact]
    public void RejectBadCallerAndQueueRangesBeforeConsumingTime()
    {
        var clock = Start(200, 0);
        var origin = clock.MasterCycles;
        var memory = Entry();
        memory[0xE8] = 33;
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromSpriteLists(clock, memory, [], default));
        memory[0xE8] = 0;
        Submit(memory, 1, 0x1FF0);
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromSpriteLists(clock, memory, [], default));
        memory[0xE9] = 0;
        memory[0x138] = 0;
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromSpriteLists(clock, memory, [], default));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X3TaskReturnClock.ResumeFromSpriteLists(clock, Entry(), [], default, waits: new(-1, 0, 0)));
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeFromSpriteLists(clock, Entry(), [], default,
            waits: new(0, 0, 1), program: new X3Cx4Program(ReadOnlyMemory<byte>.Empty)));
        Assert.Equal(origin, clock.MasterCycles);
    }
}
