using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteTriggerTests
{
    internal static void Follower(byte[] memory, int address, bool initialized = true, byte draw = 1)
    {
        byte ordinal = (byte) ((address - 0xAE8) / 32);
        memory[address] = 1;
        memory[address + 1] = initialized ? (byte) 1 : (byte) 0;
        memory[address + 11] = ordinal;
        memory[address + 14] = draw;
        memory[address + 16] = 0x5D;
        memory[address + 22] = initialized ? (byte) (0x5D + ordinal) : (byte) 0xFE;
    }

    [Theory]
    [InlineData(true, true, 5136)]
    [InlineData(false, true, 5308)]
    [InlineData(true, false, 1576)]
    [InlineData(false, false, 1748)]
    public void TheFollowerVisitCopiesTheNewDrawGateBeforePacking(bool initialized, bool visible, int extra)
    {
        var memory = State(enabled: false);
        memory[0x9E6] = visible ? (byte) 1 : (byte) 0;
        byte oldGate = visible ? (byte) 0 : (byte) 1;
        Follower(memory, 0xAE8, initialized, oldGate);
        Follower(memory, 0xB28, draw: oldGate);
        var original = (byte[]) memory.Clone();
        var pass = X2SpriteCommandClock.PrepareAfterSmallObjects(new(), memory, [0, 0, 0, 0, 0, 0]);
        int main = X2SpriteCommandWorkPlanner.PrepareNormal(368, 784, 367, 784, 16, 16, visible, 0);
        Assert.Equal(4104 + main + extra, pass.Work.IntrinsicMasterCycles);
        var reference = new SnesNtscCpuClock();
        reference.AdvanceCpuWork(4104 + 2 * 740 + (initialized ? 0 : 172));
        Assert.Equal(reference.MasterCycles, pass.PostMainEntry);
        Assert.Equal(original, memory);
    }

    private static byte[] State(ushort previousX = 368, ushort x = 367, bool enabled = true, bool requested = true)
    {
        var memory = X2SpriteHudTests.State(previousX, x, enabled: enabled, requested: requested);
        memory[0x9CE] = 0xFF; // The live post at $CF3C, before $812B clears it.
        return memory;
    }

    [Fact]
    public void TheCopyReinitializesInAddressOrderAndPublishesBodyLegsArms()
    {
        var memory = State(enabled: false);
        memory[0x9DD] = 41;
        memory[0x9DE] = 1;
        memory[0x9E0] = 37;
        memory[0x9E1] = 2;
        memory[0x9E9] = 0xD5;
        memory[0x9EF] = 0x8F;
        for (int slot = 0xAE8; slot <= 0xB28; slot += 32)
            Follower(memory, slot, initialized: false, draw: 0);
        var original = (byte[]) memory.Clone();
        var pass = X2SpriteCommandClock.PrepareAfterTriggers(new(), memory);
        Assert.Equal(new X2Cx4SpriteRecord[]
        {
            new(0x5E, 0x8F, 0xD5, 549) { OwnerAddress = 0x0B08, X = 297 },
            new(0x5F, 0x8F, 0xD5, 549) { OwnerAddress = 0x0B28, X = 297 },
            new(0x5D, 0x8F, 0xD5, 549) { OwnerAddress = 0x0AE8, X = 297 }
        }, pass.Work.ArmorRecords);
        int main = X2SpriteCommandWorkPlanner.PrepareNormal(368, 784, 367, 784, 16, 16, true, 0);
        Assert.Equal(796 + main + 3 * (740 + 172 + 1828), pass.Work.IntrinsicMasterCycles);
        Assert.Equal(original, memory);
    }

    [Theory]
    [InlineData(0xAE9, 2)]
    [InlineData(0xAF2, 1)]
    [InlineData(0xAF3, 2)]
    [InlineData(0xAF8, 0)]
    [InlineData(0xAFE, 0x5F)]
    [InlineData(0x9CE, 0)]
    [InlineData(0x1F2A, 2)]
    public void AnInvalidLiveSlotOrTaskCannotAdvanceTheClock(int address, byte value)
    {
        var memory = State(enabled: false);
        Follower(memory, 0xAE8);
        memory[address] = value;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2SpriteCommandClock.PrepareAfterTriggers(clock, memory));
        Assert.Equal(0L, clock.MasterCycles);
    }

    [Fact]
    public void InvalidBytesUnderVacantHeadersAreIgnored()
    {
        var memory = State(enabled: false);
        memory.AsSpan(0xAE9, 31).Fill(0xFF);
        var pass = X2SpriteCommandClock.PrepareAfterTriggers(new(), memory);
        Assert.Empty(pass.Work.ArmorRecords);
        int main = X2SpriteCommandWorkPlanner.PrepareNormal(368, 784, 367, 784, 16, 16, true, 0);
        Assert.Equal(796 + main, pass.Work.IntrinsicMasterCycles);
    }

    [Fact]
    public void EmptyTriggerAndAuxiliaryVisitsReachPostMainWithPublishedTransfers()
    {
        var clock = new SnesNtscCpuClock(3300557554L, 194, 207, oddField: true);
        var pass = X2SpriteCommandClock.PrepareAfterSmallObjects(clock, State(), [0, 5, 0, 3, 1, 0]);
        Assert.Equal(3300561972L, pass.PostMainEntry);
        Assert.Equal(3300562100L, pass.EventScanEntry);
        Assert.Equal(3300563190L, pass.HudEntry);
        Assert.Equal(3300573706L, pass.ListsEntry);
        Assert.Equal(36074, pass.Work.IntrinsicMasterCycles);
        Assert.Equal(17, pass.Work.HdmaLines);
        Assert.Equal(1150, pass.Work.HdmaMasterCycles);
        Assert.Equal(3300582028L, pass.Work.NmiEntry);
        Assert.True(pass.Work.ReplacedIdle);
        Assert.Equal(5378, pass.Work.NmiDuration);
        Assert.Equal(3300601424L, clock.MasterCycles);

        var control = new SnesNtscCpuClock(3300557554L, 194, 207, oddField: true);
        var memory = State(enabled: false);
        var idle = X2SpriteCommandClock.PrepareAfterSmallObjects(control, memory, [0, 5, 0, 3, 1, 0]);
        Assert.Equal(3300561778L, idle.PostMainEntry);
        Assert.Equal(0, idle.Work.HdmaLines);
        Assert.Equal(pass.Work.IntrinsicMasterCycles, idle.Work.IntrinsicMasterCycles);
    }

    // Remaining complete intervals, including the empty column crossing
    // and both sides of the descriptor disable.
    [Theory]
    [InlineData(3296164532L, 592, 130, 386, 384, 4, 4, 2, true, true, 3296168958L, 3296180644L, 3296205832L)]
    [InlineData(3296588644L, 504, 179, 384, 383, 4, 4, 2, true, true, 3296593108L, 3296606056L, 3296631196L)]
    [InlineData(3296884118L, 1354, 133, 383, 381, 4, 4, 2, true, true, 3296888550L, 3296900190L, 3296925366L)]
    [InlineData(3297241350L, 1222, 133, 381, 380, 4, 4, 2, true, true, 3297245768L, 3297257420L, 3297282610L)]
    [InlineData(3297603134L, 182, 137, 380, 378, 4, 4, 2, true, true, 3297607550L, 3297619256L, 3297644378L)]
    [InlineData(3297958398L, 810, 135, 378, 377, 5, 4, 2, true, true, 3297962886L, 3297974540L, 3298001856L)]
    [InlineData(3298351040L, 620, 161, 377, 375, 5, 4, 2, true, true, 3298355460L, 3298367134L, 3298394460L)]
    [InlineData(3298672024L, 1068, 134, 375, 374, 5, 4, 2, true, true, 3298676508L, 3298688158L, 3298715508L)]
    [InlineData(3299031538L, 486, 136, 374, 372, 5, 4, 2, true, true, 3299035998L, 3299047670L, 3299075006L)]
    [InlineData(3299396726L, 126, 142, 372, 371, 5, 4, 2, true, true, 3299401138L, 3299412848L, 3299440172L)]
    [InlineData(3299767670L, 62, 152, 371, 369, 6, 4, 2, true, true, 3299772104L, 3299783856L, 3299813304L)]
    [InlineData(3300128728L, 1028, 154, 369, 368, 6, 4, 2, true, true, 3300133204L, 3300144880L, 3300174360L)]
    [InlineData(3301100674L, 446, 81, 367, 365, 5, 3, 1, true, false, 3301105146L, 3301116824L, 3301139872L)]
    [InlineData(3301428024L, 440, 59, 365, 365, 5, 3, 1, false, false, 3301432288L, 3301443380L, 3301465218L)]
    public void TheEarlierBoundaryAlsoReachesTheCapturedListAndCommand(
        long start, int horizontal, int line, ushort previousX, ushort x, byte second, byte fourth, byte fifth,
        bool enabled, bool requested, long postMain, long lists, long command)
    {
        var clock = new SnesNtscCpuClock(start, horizontal, line);
        var memory = State(previousX, x, enabled, requested);
        var pass = X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory,
            [0, second, 0, fourth, fifth, 0], X2SpriteHudTests.Bank());
        Assert.Equal(postMain, pass.PostMainEntry);
        Assert.Equal(lists, pass.ListsEntry);
        Assert.Null(pass.Work.NmiEntry);
        Assert.Equal(command, clock.MasterCycles);
    }

    [Theory]
    [InlineData(1244, 306912, 307048, 312590)] // Accepted on $CF4E RTS.
    [InlineData(1246, 312570, 307008, 312658)] // Accepted on $CF4D PLP.
    public void ThePendingNmiSurvivesTheReturnFromBothPools(int horizontal, long postMain, long nmi, long events)
    {
        var clock = new SnesNtscCpuClock(221 * 1364 + horizontal, horizontal, 221);
        var pass = X2SpriteCommandClock.PrepareAfterSmallObjects(clock, State(enabled: false), [0, 0, 0, 0, 0, 0]);
        Assert.Equal(postMain, pass.PostMainEntry);
        Assert.Equal(nmi, pass.Work.NmiEntry);
        Assert.Equal(events, pass.EventScanEntry);
    }

    [Theory]
    [InlineData(774, 28386, 28564, 290)] // Halt during $CF4E RTS.
    [InlineData(778, 28496, 28584, 306)] // Halt during $CF4D PLP.
    [InlineData(788, 28394, 28570, 282)] // Halt on the first RTS cycle.
    public void TheLastTransferCanStraddleThePostMainBoundary(int horizontal, long postMain, long events, int extra)
    {
        var clock = new SnesNtscCpuClock(17 * 1364 + horizontal, horizontal, 17);
        var memory = State();
        memory[0x916] = memory[0x936] = 0x95;
        memory[0x919] = memory[0x939] = 0;
        var pass = X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(postMain, pass.PostMainEntry);
        Assert.Equal(events, pass.EventScanEntry);
        Assert.Equal(4, pass.Work.HdmaLines);
        Assert.Equal(extra, pass.Work.HdmaMasterCycles);
    }

    [Theory]
    [InlineData(1104, 96)]
    [InlineData(1110, 88)]
    [InlineData(1116, 88)]
    [InlineData(1200, 0)]
    public void TheSmallObjectRtsCanLeaveAPendingTransfer(int horizontal, int delay)
    {
        var clock = new SnesNtscCpuClock(20 * 1364 + horizontal, horizontal, 20);
        var memory = State();
        memory[0x916] = memory[0x936] = 0x95;
        memory[0x919] = memory[0x939] = 0;
        memory[0x1D19] = memory[0x1E09] = 0xFF; // Neither high byte activates a trigger.
        var pass = X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(delay, pass.Work.HdmaMasterCycles);
        Assert.Equal(delay == 0 ? 0 : 1, pass.Work.HdmaLines);
    }

    [Theory]
    [InlineData(0x9CE, 0)]
    [InlineData(0x1F29, 1)]
    [InlineData(0x1F2A, 1)]
    [InlineData(0x1D18, 1)]
    [InlineData(0x1D98, 0x80)]
    [InlineData(0x1E08, 1)]
    [InlineData(0xAE8, 1)]
    [InlineData(0xB28, 1)]
    [InlineData(0x1F22, 2)]
    [InlineData(0xA13, 0x10)]
    [InlineData(0x9FF, 0)]
    public void AnUnsupportedPathLeavesThePostSmallClockUnchanged(int address, byte value)
    {
        var clock = new SnesNtscCpuClock(120 * 1364, 0, 120);
        var memory = State();
        memory[address] = value;
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory, [0, 0, 0, 0, 0, 0]));
        Assert.Equal(120 * 1364, clock.MasterCycles);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CrossingAndQueueChecksPrecedeAnyPoolCharge(bool enabled)
    {
        var clock = new SnesNtscCpuClock(120 * 1364, 0, 120);
        var memory = State(384, 383, enabled);
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory, [0, 0, 0, 0, 0, 0]));
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory,
                [0, 0, 0, 0, 0, 0], X2SpriteHudTests.Bank(populated: true)));
        Assert.Throws<ArgumentException>(() =>
            X2SpriteCommandClock.PrepareAfterSmallObjects(clock, memory, [33, 0, 0, 0, 0, 0], X2SpriteHudTests.Bank()));
        Assert.Equal(120 * 1364, clock.MasterCycles);
    }
}
