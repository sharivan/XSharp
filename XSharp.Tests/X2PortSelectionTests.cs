using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PortSelectionTests
{
    [Theory]
    [InlineData(false, 0x2A, 212)]
    [InlineData(false, 0x77, 212)]
    [InlineData(false, 0x78, 218)]
    [InlineData(false, 0xA9, 218)]
    [InlineData(false, 0x00, 212)]
    [InlineData(true, 0x2B, 284)]
    [InlineData(true, 0x77, 284)]
    [InlineData(true, 0x78, 290)]
    [InlineData(true, 0xAB, 290)]
    public void IndexedDescriptorAfterADependencyCrossesThePageAt78(bool primary, byte currentIndex, int cost)
    {
        var clock = new SnesNtscCpuClock();
        var cpu = new X2PortInterruptClock(clock, new(1, 0x8100, [2]));
        while (cpu.Boundary != X2PortTransferPoll.Completed)
            cpu.Advance(true);
        var next = new X2PortTransferWork(2, 0x8200, [8]);
        var expected = SnesNtscCpuClock.FromNonInterlacedPowerOn(clock.MasterCycles);
        expected.AdvanceCpuWork(cost + next.EntryMasterCycles);
        cpu.ContinueSelection(next, primary, currentIndex);
        Assert.False(cpu.AwaitingNmi);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(X2PortTransferPoll.Shadow, cpu.Boundary);
        Assert.Equal((byte) 2, cpu.Comparison.Selector);
    }

    private static byte[] Directory(byte descriptor)
    {
        byte[] image = new byte[10 * 0x8000];
        image[0x30077 + 0x17] = descriptor;
        image[0x30087 + descriptor] = 9;
        image[0x30088 + descriptor] = 7;
        image[0x30088 + (byte) (descriptor + 1)] = 8;
        image[0x30088 + (byte) (descriptor + 2)] = 255;
        for (int id = 7; id <= 9; id++)
        {
            int address = 0x48000 + 3 * id;
            image[address + 1] = (byte) id;
            image[0x48000 + 256 * id] = (byte) (id - 5);
        }
        return image;
    }

    [Theory]
    [InlineData(0x2D, 0, 0)]
    [InlineData(0x76, 0, 6)]
    [InlineData(0x77, 0, 12)]
    [InlineData(0x78, 6, 18)]
    [InlineData(0x79, 12, 24)]
    [InlineData(0xA8, 12, 24)]
    [InlineData(0xFE, 12, 18)]
    public void LongWrapperKeepsTheDescriptorIndexAndReadsOnlyLengths(byte index, int entryExtra, int totalExtra)
    {
        byte[] image = Directory(index);
        var clock = new SnesNtscCpuClock();
        var walk = new X2PortSelectionClock(clock, 0x17, image);
        // Each synthetic block stays within one page of the directory bank.
        // A caller may release its private source before any replies arrive.
        Array.Clear(image);
        var before = new SnesNtscCpuClock();
        before.AdvanceCpuWork(196 + 198 + 148 + entryExtra);
        Assert.Equal(before.MasterCycles, walk.TransferEntry);
        int cost = 196 + 198 + 148 + 212 + 284 + 108 + totalExtra;
        for (byte id = 7; id <= 9; id++)
        {
            var direct = new X2PortTransferWork(id, (ushort) (0x8000 | id << 8), [(ushort) (id - 5)]);
            cost += direct.EntryMasterCycles;
            while (direct.Boundary != X2PortTransferPoll.Completed)
            {
                Assert.Equal(id, walk.Comparison.Selector);
                Assert.Equal(direct.Boundary, walk.Comparison.Poll);
                Assert.False(walk.AwaitingNmi);
                cost += direct.Advance(true);
                walk.Advance(true);
            }
        }
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(cost);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.True(walk.Complete);
        Assert.Equal(0, walk.Interrupts);
        Assert.Throws<InvalidOperationException>(() => walk.Advance(true));
    }

    [Fact]
    public void InvalidRequestsLeaveTheClockAtTheWrapper()
    {
        var clock = new SnesNtscCpuClock();
        Assert.Throws<ArgumentException>(() => new X2PortSelectionClock(clock, 0x17, []));
        byte[] image = Directory(0x2D);
        image[0x30087 + 0x2D] = 0;
        Assert.Throws<NotSupportedException>(() => new X2PortSelectionClock(clock, 0x17, image));
        image[0x30087 + 0x2D] = 9;
        image[0x30088 + 0x2D] = 100;
        Assert.Throws<InvalidDataException>(() => new X2PortSelectionClock(clock, 0x17, image));
        image[0x30088 + 0x2D] = 7;
        image[0x48000 + 3 * 7 + 1] = 1;
        Assert.Throws<InvalidDataException>(() => new X2PortSelectionClock(clock, 0x17, image));
        image[0x48000 + 3 * 7 + 1] = 7;
        image[0x48000 + 256 * 7] = 0;
        Assert.Throws<InvalidDataException>(() => new X2PortSelectionClock(clock, 0x17, image));
        Assert.Equal(0, clock.MasterCycles);
    }

    [Fact]
    public void GateWithNoLinkJumpsToThePaletteWithoutWalkingTheDirectory()
    {
        var clock = new SnesNtscCpuClock();
        var port = X2LockedFallStageTasks.BeginGateRequest(clock, 0, []);
        Assert.Null(port);
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(1138);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        X2LockedFallStageTasks.EnterGatePalette(clock, port);
        expected.AdvanceCpuWork(32);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(0x80)]
    [InlineData(0xFF)]
    public void GateKeepsTheCallerBlockedUntilTheEntireSelectionReturns(byte link)
    {
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        byte[] image = Directory(0xA8);
        image[0x30077 + 0x26] = 0xA8;
        var port = X2LockedFallStageTasks.BeginGateRequest(clock, link, image);
        Assert.NotNull(port);
        expected.AdvanceCpuWork(1210);
        var direct = new X2PortSelectionClock(expected, 0x26, image);
        Assert.Equal(direct.TransferEntry, port.TransferEntry);
        Assert.Throws<InvalidOperationException>(() => X2LockedFallStageTasks.EnterGatePalette(clock, port));
        while (!direct.Complete)
        {
            Assert.Equal(direct.Comparison, port.Comparison);
            direct.Advance(true);
            port.Advance(true);
            Assert.Equal(direct.LastComparisonBranch, port.LastComparisonBranch);
        }
        Assert.True(port.Complete);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => X2LockedFallStageTasks.EnterGatePalette(expected, port));
        X2LockedFallStageTasks.EnterGatePalette(clock, port);
        expected.AdvanceCpuWork(32);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => X2LockedFallStageTasks.EnterGatePalette(clock, port));
    }
}
