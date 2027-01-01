using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PostedSpriteTaskTests
{
    private static (byte[] Memory, byte[] Image) Posted()
    {
        var (memory, bank) = X2CameraColumnInterruptTests.RisingBand();
        memory[0x30] = 3;
        memory[0xC3] = 0xB1;
        memory[0xD0] = 2;
        memory[0xD1] = memory[0xD2] = 4;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x9E0), 704);
        var image = X2Cx4SpriteWorkTests.Image(1);
        Array.Resize(ref image, 0x2A * 0x8000);
        bank.CopyTo(image, 0x29 * 0x8000);
        const int groups = 13 * 0x8000;
        // Each component has one synthetic piece. No graphics payload.
        for (int i = 0x5D; i <= 0x5F; i++)
            image.AsSpan(groups, 3).CopyTo(image.AsSpan(groups + 3 * i));
        return (memory, image);
    }

    // Slot zero, one skipped header and a full bank. Each entry here
    // aligns the sample just before the instruction's last bus cycle.
    [Theory]
    [InlineData(0, 212, 1238, 307008, 0xDD3D)]
    [InlineData(0, 212, 860, 307008, 0xDA70)]
    [InlineData(0, 212, 654, 307006, 0xDB01)]
    [InlineData(0, 212, 430, 307008, 0xDD60)]
    [InlineData(0, 212, 390, 307008, 0xDD62)]
    [InlineData(0, 211, 1060, 307008, 0xDD8E)]
    [InlineData(1, 212, 530, 307006, 0xDA82)]
    [InlineData(1, 211, 832, 307008, 0xDD92)]
    [InlineData(1, 211, 786, 307008, 0xDD95)]
    [InlineData(16, 210, 616, 307008, 0xDA92)]
    [InlineData(16, 210, 494, 307008, 0xDD55)]
    [InlineData(16, 210, 470, 307006, 0xDD95)]
    public void InterruptingTheLastColumnDoesNotReplayTheReservation(
        int slot, int line, int h, long entry, ushort resume)
    {
        var (memory, image) = Posted();
        var bank = memory.AsSpan(0x1518, 0x300);
        bank.Clear();
        for (int i = 0; i < slot; i++)
            bank[48 * i + i % 2] = 2;
        if (slot < 16)
            for (int i = 2; i < 48; i++)
                bank[48 * slot + i] = (byte)(0x40 + i);
        byte[] before = (byte[])memory.Clone();
        var placements = new X2TriggerPlacementBuffer(0);
        var clock = new SnesNtscCpuClock(line * 1364 + h, h, line);
        var task = X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true, placements);
        Assert.Equal(entry, task.BlockedNmi!.Value.Entry);
        Assert.Equal(0x1A, task.BlockedNmi.Value.CameraColumn);
        Assert.Equal(resume, task.BlockedNmi.Value.Continuation);
        Assert.Equal(before, memory);
        Assert.Equal(1, placements.AllocationCount);
        Assert.Equal(3, task.Work.Examined); // No draw in the reservation pass.
        if (slot < 16)
        {
            var actor = bank[(48 * slot)..];
            actor[0] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(actor[5..], 848);
            new byte[] { 0xB0, 2, 4, 0x80, 0x34, 0xFA }.CopyTo(actor[8..]);
        }
        Assert.Equal(bank.ToArray(), placements.ItemSlots.ToArray());
    }

    // From $CF49, 796 + 2*740 and two refreshes reach $CF4E on
    // line 216 H928..954. The next difference is one two-clock step.
    [Theory]
    [InlineData(1300, 928, 307038, 0xDD1A)]
    [InlineData(1302, 930, 307008, 0xDD18)]
    [InlineData(1324, 952, 307030, 0xDD18)]
    [InlineData(1326, 954, 307008, 0xDD15)]
    public void TheNinthSearchTakesTheInterruptBeforeTheLinkedItem(
        int h, int post, long entry, ushort resume)
    {
        var (memory, image) = Posted();
        var original = (byte[]) memory.Clone();
        var clock = new SnesNtscCpuClock(214 * 1364 + h, h, 214);
        var task = X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true);
        Assert.Equal(216 * 1364 + post, task.Preparation.PostMainEntry);
        Assert.Equal(entry, task.Preparation.Work.NmiEntry);
        Assert.Equal(entry, task.BlockedNmi!.Value.Entry);
        Assert.Equal(0x19, task.BlockedNmi.Value.CameraColumn);
        Assert.Equal(resume, task.BlockedNmi.Value.Continuation);
        Assert.Equal(3, task.Work.Examined);
        Assert.Equal(3, task.Work.Accepted);
        Assert.Equal(0, task.Command.NmiCount);
        Assert.Equal(task.Command.Restored + 44, task.CommandReturn);
        Assert.Equal(clock.MasterCycles, task.SlotOneEntry);
        Assert.Equal(original, memory);
    }

    [Fact]
    public void TheRecordedColumnConstrainsTheDifferenceFromThePaletteRun()
    {
        // Keep the earlier 210/714 reference phase fixed as a control.
        // This synthetic sweep only locates the call to $DCE9. It never
        // changes the clock used by the player or the approach test.
        var (memory, image) = Posted();
        for (int offset = 4402; offset <= 6580; offset += 2)
        {
            var clock = new SnesNtscCpuClock(210 * 1364 + 714, 714, 210);
            clock.AdvanceCpuWork(offset);
            var task = X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true);
            var interrupt = task.BlockedNmi!.Value;
            Assert.Equal(offset is >= 4404 and <= 6578, interrupt.CameraColumn == 0x19);
            Assert.Equal(offset is >= 5884 and <= 5906, interrupt.Continuation == 0xDD18);
        }
    }

    [Fact]
    public void TheTwoQueueGroupsBracketTheFixedSlotsAndPlayer()
    {
        var (memory, image) = Posted();
        memory[0xEA] = memory[0xEB] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x780), 0x0D18);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x7C0), 0x1818);
        // $D42A does not retest activation or draw. Only the first queued
        // slot falls in range. Its horizontal flip costs one device tick.
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0xD20), 704);
        memory[0xD29] = 0x40;
        var expected = X2Cx4SpriteWork.Measure(image, 702, 16,
            [new(0, 0, 0x40, 704), new(0x5F, 0, 0, 704), new(0x5D, 0, 0, 704),
                new(0, 0, 0, 704), new(0, 0, 0, 0)]);
        var clock = new SnesNtscCpuClock();
        var task = X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true);
        Assert.Null(task.BlockedNmi);
        Assert.Equal(5, task.Work.Examined);
        Assert.Equal(4, task.Work.Accepted);
        Assert.Equal(expected.DeviceCycles, task.Work.DeviceCycles);
        var reference = new SnesNtscCpuClock();
        reference.AdvanceCpuWork(796 + 2 * 740 + 24476 + 3234 + 2 * 1828 + 2 * 1996);
        Assert.Equal(X2SpriteCommandClock.Run(reference, expected, true, true), task.Command);
        Assert.Equal(reference.MasterCycles, task.CommandReturn);
        reference.AdvanceCpuWork(1304);
        Assert.Equal(reference.MasterCycles, task.SlotOneEntry);
    }

    [Theory]
    [InlineData(16, 180, 0x8118)]
    [InlineData(18, 182, 0x817E)]
    [InlineData(40, 204, 0x817E)]
    [InlineData(42, 206, 0x817C)]
    public void TheSameLiveListsCanReachTheYieldBeforeAnInterrupt(int h, int returned, ushort resume)
    {
        var (memory, image) = Posted();
        var clock = new SnesNtscCpuClock(196 * 1364 + h, h, 196);
        var result = X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true);
        Assert.Null(result.Preparation.Work.NmiEntry);
        Assert.Equal(0, result.Command.NmiCount);
        Assert.Equal(224 * 1364 + returned, result.CommandReturn);
        Assert.Equal(resume, result.BlockedNmi!.Value.Continuation);
        Assert.Null(result.BlockedNmi.Value.CameraColumn);
    }

    [Theory]
    [InlineData(822, true, 1, 307024)]
    [InlineData(836, false, 0, 307008)]
    public void ALineAssertedOnTheJslSurvivesEntryToTheCx4Routine(int h, bool pending, int count, long entry)
    {
        var (memory, image) = Posted();
        var clock = new SnesNtscCpuClock(199 * 1364 + h, h, 199);
        var result = X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true);
        Assert.Equal(pending, result.Preparation.Work.AwaitingSample);
        Assert.Equal(!pending, result.Preparation.Work.NmiEntry.HasValue);
        Assert.Equal(count, result.Command.NmiCount);
        Assert.Equal(entry, result.BlockedNmi!.Value.Entry);
        Assert.True(result.Command.Masked > entry);
    }

    [Theory]
    [InlineData(0x30, 2)]
    [InlineData(0xA0, 16)]
    [InlineData(0xC3, 0x01)]
    [InlineData(0xC4, 0x30)]
    [InlineData(0xD2, 6)]
    [InlineData(0xE8, 1)] // Missing actor pointer.
    [InlineData(0x9CE, 0)]
    [InlineData(0xA13, 0x10)]
    [InlineData(0x1F2A, 1)] // Ordinary calls cannot skip held triggers.
    [InlineData(0x1F36, 1)]
    [InlineData(0x1F69, 1)]
    [InlineData(0x1F6A, 1)]
    [InlineData(0x1F6C, 1)]
    public void UnsupportedTaskInputsLeaveTheClockAlone(int address, byte value)
    {
        var (memory, image) = Posted();
        memory[address] = value;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.FinishPostedTask(clock, memory, image, true, true));
        Assert.Equal(0, clock.MasterCycles);
    }
}
