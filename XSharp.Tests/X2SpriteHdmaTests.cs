using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteHdmaTests
{
    // Construct only the two descriptor layouts and their published run
    // lengths. Indirect source addresses and palette data do not affect work.
    internal static byte[] Published(bool enabled = true, bool requested = true)
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        if (enabled) memory[0xC4] = 0x30;
        void Channel(int descriptor, byte port, byte low)
        {
            memory[descriptor] = requested ? (byte) 1 : (byte) 0;
            memory[descriptor + 1] = 0x42;
            memory[descriptor + 2] = port;
            memory[descriptor + 3] = low;
            memory[descriptor + 4] = 9;
            memory[descriptor + 6] = 0x7F;
            for (int i = 0; i < 7; i++)
                memory[0x900 + low + 3 * i] = 0xA0;
        }
        Channel(0x8DF, 0x0D, 0x16);
        Channel(0x8E6, 0x0F, 0x36);
        return memory;
    }

    [Fact]
    public void ThePublishedPairMovesTheBlockedInterruptToTheFrameIndex()
    {
        // Actual $D36D origin, before all five active HBlanks.
        var clock = new SnesNtscCpuClock(3300573706L, 1342, 218, oddField: true);
        var work = X2SpriteCommandClock.PrepareLists(clock, Published(), true, [0, 5, 0, 3, 1, 0]);
        Assert.Equal(21198, work.IntrinsicMasterCycles);
        Assert.Equal(5, work.HdmaLines);
        Assert.Equal(354, work.HdmaMasterCycles);
        Assert.True(work.ReplacedIdle);
        Assert.Equal(3300582028L, work.NmiEntry);
        Assert.Equal(5378, work.NmiDuration);
        Assert.False(work.AwaitingSample);
        Assert.Equal(3300601424L, clock.MasterCycles);
    }

    [Fact]
    public void AnUnpublishedRequestDoesNotCreateVisibleLineTraffic()
    {
        var clock = new SnesNtscCpuClock(3300573706L, 1342, 218, oddField: true);
        var work = X2SpriteCommandClock.PrepareLists(clock, Published(false), true, [0, 5, 0, 3, 1, 0]);
        Assert.Equal(0, work.HdmaLines);
        Assert.Equal(0, work.HdmaMasterCycles);
        Assert.False(work.ReplacedIdle);
        Assert.Equal(3300582054L, work.NmiEntry);
        Assert.Equal(3300601068L, clock.MasterCycles);
    }

    // Other complete $D36D..$7E2680 intervals in the scheduler probe.
    // The two trailing rows straddle a descriptor disable. The first
    // still has both published channels and the second has neither.
    [Theory]
    [InlineData(3296180644L, 336, 142, 4, 4, 2, true, true, 3296205832L)]
    [InlineData(3296606056L, 184, 192, 4, 4, 2, true, true, 3296631196L)]
    [InlineData(3296900190L, 1058, 145, 4, 4, 2, true, true, 3296925366L)]
    [InlineData(3297257420L, 924, 145, 4, 4, 2, true, true, 3297282610L)]
    [InlineData(3297619256L, 1300, 148, 4, 4, 2, true, true, 3297644378L)]
    [InlineData(3297974540L, 584, 147, 5, 4, 2, true, true, 3298001856L)]
    [InlineData(3298367134L, 346, 173, 5, 4, 2, true, true, 3298394460L)]
    [InlineData(3298688158L, 834, 146, 5, 4, 2, true, true, 3298715508L)]
    [InlineData(3299047670L, 250, 148, 5, 4, 2, true, true, 3299075006L)]
    [InlineData(3299412848L, 1244, 153, 5, 4, 2, true, true, 3299440172L)]
    [InlineData(3299783856L, 1244, 163, 6, 4, 2, true, true, 3299813304L)]
    [InlineData(3300144880L, 812, 166, 6, 4, 2, true, true, 3300174360L)]
    [InlineData(3301116824L, 228, 93, 5, 3, 1, true, false, 3301139872L)]
    [InlineData(3301443380L, 792, 70, 5, 3, 1, false, false, 3301465218L)]
    public void TheOtherRecordedListsReachTheCommandWithoutAnExtraInterrupt(
        long start, int horizontal, int line, byte second, byte fourth, byte fifth,
        bool enabled, bool requested, long expected)
    {
        var clock = new SnesNtscCpuClock(start, horizontal, line);
        var work = X2SpriteCommandClock.PrepareLists(clock, Published(enabled, requested), true,
            [0, second, 0, fourth, fifth, 0]);
        Assert.Null(work.NmiEntry);
        Assert.Equal(enabled, work.HdmaLines != 0);
        Assert.Equal(expected, clock.MasterCycles);
    }

    [Theory]
    [InlineData(0xA0, 0xA0, 66)]
    [InlineData(0x95, 0x8B, 96)]
    [InlineData(0x95, 0x00, 90)]
    public void ThePublishedRunLengthSelectsOrdinaryReloadOrTerminalWork(
        byte first, byte next, int expected)
    {
        // XBA on the same CPU cycle at H=1116 in all three cases.
        var clock = new SnesNtscCpuClock(20 * 1364, 0, 20);
        var memory = Published();
        memory[0x916] = memory[0x936] = first;
        memory[0x919] = memory[0x939] = next;
        var work = X2SpriteCommandClock.PrepareLists(clock, memory, false, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(1478, work.IntrinsicMasterCycles);
        Assert.Equal(1, work.HdmaLines);
        Assert.Equal(expected, work.HdmaMasterCycles);
        Assert.Equal(28798 + expected, clock.MasterCycles);
    }

    [Theory]
    [InlineData(1104, 96)]
    [InlineData(1110, 88)]
    [InlineData(1112, 96)]
    [InlineData(1118, 88)]
    [InlineData(1200, 0)]
    public void TheCallerCanLeaveHdmaArmedAcrossJsr(int horizontal, int expected)
    {
        var clock = new SnesNtscCpuClock(20 * 1364 + horizontal, horizontal, 20);
        var memory = Published();
        memory[0x916] = memory[0x936] = 0x95;
        memory[0x919] = memory[0x939] = 0;
        var work = X2SpriteCommandClock.PrepareLists(clock, memory, false, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(expected, work.HdmaMasterCycles);
        Assert.Equal(expected == 0 ? 0 : 1, work.HdmaLines);
    }

    [Fact]
    public void UnsupportedProfilesAndIncompleteTablesDoNotSpendCpuTime()
    {
        var clock = new SnesNtscCpuClock(120 * 1364, 0, 120);
        var memory = Published();
        void Run() => X2SpriteCommandClock.PrepareLists(clock, memory, true, [0, 1, 0, 1, 0, 0]);
        memory[0xC4] = 0x20;
        Assert.Throws<NotSupportedException>(Run);
        memory[0xC4] = 0x30;
        memory[0x8E0] = 0x02;
        Assert.Throws<NotSupportedException>(Run);
        memory[0x8E0] = 0x42;
        memory[0x936] = 0x90;
        Assert.Throws<NotSupportedException>(Run);
        memory[0x916] = memory[0x936] = 0xFF;
        Assert.Throws<NotSupportedException>(Run);
        Assert.Equal(120 * 1364, clock.MasterCycles);
    }
}
