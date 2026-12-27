using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteHudTests
{
    [Theory]
    [InlineData(1, 1, 0x10, 96)]
    [InlineData(0x80, 0, 0, 96)]
    [InlineData(0, 1, 0x10, 158)]
    [InlineData(0, 3, 0, 158)]
    [InlineData(0, 2, 0x80, 286)]
    public void PauseRejectionStopsAtTheFirstFailedGate(byte locked, byte flags, byte edges, int cost)
    {
        var memory = State(32, 32, enabled: false);
        memory[0x9CE] = 0xFF;
        memory[0x1F4F] = locked;
        memory[0xA56] = flags;
        memory[0xA13] = edges;
        var pass = X2SpriteCommandClock.PrepareFromMain(new(), memory, [0, 0, 0, 0, 0, 0]);
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(42 + 46 + 640 + 46 + cost + 46);
        Assert.Equal(expected.MasterCycles, pass.HudEntry);
        Assert.Equal(X2SpriteCommandWorkPlanner.PrepareNormal(32, 784, 32, 784, 16, 16, true, 0)
            - 286 + cost, pass.Work.IntrinsicMasterCycles);
    }

    [Fact]
    public void TheListEntryUsesPublishedGatesEvenIfThePlayerIsNowHidden()
    {
        var memory = State(32, 32, enabled: false);
        memory[0x9E6] = 0;
        X2SpriteTriggerTests.Follower(memory, 0xAE8);
        X2SpriteTriggerTests.Follower(memory, 0xB28, draw: 0);
        var work = X2SpriteCommandClock.PrepareLists(new(), memory, false, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(1478 + 1828 + 48, work.IntrinsicMasterCycles);
    }

    [Theory]
    [InlineData(true, 1, 61)]
    [InlineData(false, 1, 62)]
    [InlineData(true, 0, 63)]
    [InlineData(false, 0, 64)]
    public void OnlySubmittedRecordsOccupyTheSpaceBeforeTheCx4Header(bool player, byte draw, int available)
    {
        var memory = State(32, 32, enabled: false);
        X2SpriteTriggerTests.Follower(memory, 0xAE8, draw: draw);
        X2SpriteTriggerTests.Follower(memory, 0xB28, draw: draw);
        var clock = new SnesNtscCpuClock();
        byte[] counts = [32, (byte) (available - 32), 1, 0, 0, 0];
        Assert.Throws<ArgumentException>(() => X2SpriteCommandClock.PrepareLists(clock, memory, player, counts));
        Assert.Equal(0L, clock.MasterCycles);
        counts[2] = 0;
        var work = X2SpriteCommandClock.PrepareLists(clock, memory, player, counts);
        Assert.Equal(available * 1996 + (player ? 3234 : 1478) + 2 * (draw == 0 ? 48 : 1828),
            work.IntrinsicMasterCycles);
    }

    [Theory]
    [InlineData(true, 63)]
    [InlineData(false, 64)]
    public void TheAggregatePlannerAlsoReservesThePlayerRecord(bool visible, int available)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2SpriteCommandWorkPlanner.PrepareNormal(0, 0, 0, 0, 16, 16, visible, available + 1));
        Assert.True(X2SpriteCommandWorkPlanner.PrepareNormal(0, 0, 0, 0, 16, 16, visible, available) > 0);
    }

    [Theory]
    [InlineData(0x10, 16)]
    [InlineData(0x90, 16)]
    [InlineData(0, 0x80)]
    [InlineData(0x10, 0)]
    public void MenuOrDeathNeedsMoreThanTheOrdinaryDisplayPath(byte edges, byte life)
    {
        var memory = State(32, 32, life: life, enabled: false);
        memory[0xA13] = edges;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0]));
        Assert.Equal(0L, clock.MasterCycles);
    }

    internal static byte[] State(ushort previousX, ushort x, ushort previousY = 784, ushort y = 784,
        byte life = 16, byte maximum = 16, bool enabled = true, bool requested = true)
    {
        var memory = X2SpriteHdmaTests.Published(enabled, requested);
        memory[0x1F23] = 4;
        memory[0x1FAD] = 2;
        memory[0x9E6] = 1;
        memory[0x9FF] = life;
        memory[0x1FD1] = maximum;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1E7A), previousX);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1E7C), previousY);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1E5D), x);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1E60), y);
        return memory;
    }

    // Minimal placement directory. The real stage also has no column $0B.
    internal static byte[] Bank(bool populated = false)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D5), 0xD3F1);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D7), (ushort) (populated ? 0xD3FA : 0xD3F2));
        bank[0x53F1] = populated ? (byte) 11 : (byte) 255;
        if (populated)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53F7), 0x8000 | 11 << 5);
            bank[0x53F9] = 11; // Height zero, outside the scan band.
        }
        return bank;
    }

    [Fact]
    public void PublishedTrafficMovesTheFirstListWhenStartingAtPostMain()
    {
        var clock = new SnesNtscCpuClock(3300561972L, 520, 210, oddField: true);
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, State(368, 367), [0, 5, 0, 3, 1, 0]);
        Assert.Equal(3300562100L, pass.EventScanEntry);
        Assert.Equal(3300563190L, pass.HudEntry);
        Assert.Equal(3300573706L, pass.ListsEntry);
        Assert.Equal(31970, pass.Work.IntrinsicMasterCycles);
        Assert.Equal(14, pass.Work.HdmaLines);
        Assert.Equal(956, pass.Work.HdmaMasterCycles);
        Assert.Equal(3300582028L, pass.Work.NmiEntry);
        Assert.Equal(5378, pass.Work.NmiDuration);
        Assert.True(pass.Work.ReplacedIdle);
        Assert.False(pass.Work.AwaitingSample);
        Assert.Equal(3300601424L, clock.MasterCycles);

        var control = new SnesNtscCpuClock(3300561972L, 520, 210, oddField: true);
        var idle = X2SpriteCommandClock.PrepareFromMain(control, State(368, 367, enabled: false), [0, 5, 0, 3, 1, 0]);
        Assert.Equal(pass.Work.IntrinsicMasterCycles, idle.Work.IntrinsicMasterCycles);
        Assert.Equal(0, idle.Work.HdmaLines);
        Assert.Equal(3300573104L, idle.ListsEntry);
        Assert.Equal(3300600468L, control.MasterCycles);
    }

    // Independent post-main, event, HUD, first-list and command observations.
    // The last two rows distinguish the request bits from the published mask.
    [Theory]
    [InlineData(3296168958L, 926, 133, 386, 384, 4, 4, 2, true, true, 3296169046L, 3296170168L, 3296180644L, 3296205832L)]
    [InlineData(3296593108L, 876, 182, 384, 383, 4, 4, 2, true, true, 3296593196L, 3296595556L, 3296606056L, 3296631196L)]
    [InlineData(3296888550L, 330, 137, 383, 381, 4, 4, 2, true, true, 3296888638L, 3296889760L, 3296900190L, 3296925366L)]
    [InlineData(3297245768L, 184, 137, 381, 380, 4, 4, 2, true, true, 3297245856L, 3297246978L, 3297257420L, 3297282610L)]
    [InlineData(3297607550L, 506, 140, 380, 378, 4, 4, 2, true, true, 3297607678L, 3297608760L, 3297619256L, 3297644378L)]
    [InlineData(3297962886L, 1206, 138, 378, 377, 5, 4, 2, true, true, 3297962974L, 3297964032L, 3297974540L, 3298001856L)]
    [InlineData(3298355460L, 948, 164, 377, 375, 5, 4, 2, true, true, 3298355548L, 3298356670L, 3298367134L, 3298394460L)]
    [InlineData(3298676508L, 96, 138, 375, 374, 5, 4, 2, true, true, 3298676596L, 3298677726L, 3298688158L, 3298715508L)]
    [InlineData(3299035998L, 854, 139, 374, 372, 5, 4, 2, true, true, 3299036086L, 3299037208L, 3299047670L, 3299075006L)]
    [InlineData(3299401138L, 446, 145, 372, 371, 5, 4, 2, true, true, 3299401266L, 3299402350L, 3299412848L, 3299440172L)]
    [InlineData(3299772104L, 404, 155, 371, 369, 6, 4, 2, true, true, 3299772192L, 3299773316L, 3299783856L, 3299813304L)]
    [InlineData(3300133204L, 48, 158, 369, 368, 6, 4, 2, true, true, 3300133292L, 3300134410L, 3300144880L, 3300174360L)]
    [InlineData(3301105146L, 826, 84, 367, 365, 5, 3, 1, true, false, 3301105234L, 3301106364L, 3301116824L, 3301139872L)]
    [InlineData(3301432288L, 612, 62, 365, 365, 5, 3, 1, false, false, 3301432376L, 3301433394L, 3301443380L, 3301465218L)]
    public void OtherPostMainIntervalsReachEachBoundaryWithoutAnInterrupt(
        long start, int horizontal, int line, ushort previousX, ushort x, byte second, byte fourth, byte fifth,
        bool enabled, bool requested, long events, long hud, long lists, long command)
    {
        var clock = new SnesNtscCpuClock(start, horizontal, line);
        var memory = State(previousX, x, enabled: enabled, requested: requested);
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, second, 0, fourth, fifth, 0], Bank());
        Assert.Null(pass.Work.NmiEntry);
        Assert.Equal(events, pass.EventScanEntry);
        Assert.Equal(hud, pass.HudEntry);
        Assert.Equal(lists, pass.ListsEntry);
        Assert.Equal(command, clock.MasterCycles);
    }

    [Theory]
    [InlineData(4641952254L, 1154, 91, true, 1, 4641952342L, 4641953406L, 4641963724L, 4641971190L)]
    [InlineData(4767381882L, 774, 87, false, 0, 4767381970L, 4767382994L, 4767393352L, 4767396706L)]
    public void BothRightwardGapControlsIncludeAPartialHealthSegment(
        long start, int horizontal, int line, bool odd, byte each, long events, long hud, long lists, long command)
    {
        var clock = new SnesNtscCpuClock(start, horizontal, line, odd);
        var memory = State(5261, 5264, 280, 280, 18, 18, enabled: false);
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, each, each, 0, 0, 0]);
        Assert.Equal(events, pass.EventScanEntry);
        Assert.Equal(hud, pass.HudEntry);
        Assert.Equal(lists, pass.ListsEntry);
        Assert.Null(pass.Work.NmiEntry);
        Assert.Equal(command, clock.MasterCycles);
    }

    [Theory]
    [InlineData(34, 307050, false, 322252)] // $D4AE JMP
    [InlineData(36, 307008, true, 322322)]  // $D4AD TAX
    public void TheHudSamplesBeforeTheFinalIdle(int horizontal, long nmi, bool idle, long lists)
    {
        var clock = new SnesNtscCpuClock(224 * 1364 + horizontal, horizontal, 224);
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, State(368, 367, enabled: false), [0, 0, 0, 0, 0, 0]);
        Assert.Equal(nmi, pass.Work.NmiEntry);
        Assert.Equal(idle, pass.Work.ReplacedIdle);
        Assert.Equal(lists, pass.ListsEntry);
    }

    [Theory]
    [InlineData(1104, 90)]
    [InlineData(1110, 84)]
    [InlineData(1112, 96)]
    [InlineData(1116, 88)]
    [InlineData(1200, 0)]
    public void ThePrecedingPlpCanArmHdmaForTheRts(int horizontal, int delay)
    {
        var clock = new SnesNtscCpuClock(20 * 1364 + horizontal, horizontal, 20);
        var memory = State(32, 32);
        memory[0x916] = memory[0x936] = 0x95;
        memory[0x919] = memory[0x939] = 0;
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(delay, pass.Work.HdmaMasterCycles);
        Assert.Equal(20 * 1364 + horizontal + 42 + 46 + delay, pass.EventScanEntry);
    }

    [Theory]
    [InlineData(8, 16)]
    [InlineData(16, 18)]
    [InlineData(9, 16)]
    [InlineData(15, 32)]
    [InlineData(0x92, 18)]
    [InlineData(20, 18)]
    public void BothSegmentLoopsAgreeWithTheIndependentHudCost(byte life, byte maximum)
    {
        var memory = State(1, 1, 5, 5, life, maximum, enabled: false);
        memory[0x9E6] = 0;
        var pass = X2SpriteCommandClock.PrepareFromMain(new(), memory, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(X2SpriteCommandWorkPlanner.PrepareNormal(1, 5, 1, 5, life, maximum, false, 0),
            pass.Work.IntrinsicMasterCycles);
    }

    [Theory]
    [InlineData(31, 0, 32, 0)]
    [InlineData(32, 0, 31, 0)]
    [InlineData(32, 0, 32, 1)]
    [InlineData(0, 0, 0, 1)]
    [InlineData(0x1EFF, 0, 0x1F00, 0)]
    [InlineData(31, 1, 32, 0)]
    public void EmptyBandsIncludeWrappedColumnsAndBothDirections(ushort px, ushort py, ushort x, ushort y)
    {
        var bank = Bank();
        var memory = State(px, x, py, y, enabled: false);
        var pass = X2SpriteCommandClock.PrepareFromMain(new(), memory, [0, 0, 0, 0, 0, 0], bank);
        var reference = new SnesNtscCpuClock();
        reference.AdvanceCpuWork(42 + 46 + X2CameraEventScan.Measure(px, py, x, y, bank, 2) + 46 + 286 + 46);
        Assert.Equal(reference.MasterCycles, pass.HudEntry);
    }

    [Fact]
    public void EvenAHeightMissNeedsRecordTimingDuringHdma()
    {
        var clock = new SnesNtscCpuClock(120 * 1364, 0, 120);
        var memory = State(384, 383);
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0], Bank(true)));
        Assert.Equal(120 * 1364, clock.MasterCycles);
        memory[0xC4] = 0;
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0], Bank(true));
        int stationary = X2SpriteCommandWorkPlanner.PrepareNormal(384, 784, 384, 784, 16, 16, true, 0);
        Assert.Equal(stationary - 640 + 1766 + 326, pass.Work.IntrinsicMasterCycles);
    }

    [Theory]
    [InlineData(0x1F4F, 1)]
    [InlineData(0xA56, 1)]
    [InlineData(0xA13, 0x10)]
    [InlineData(0x9FF, 0)]
    [InlineData(0x1F22, 2)]
    [InlineData(0x1F23, 0)]
    [InlineData(0x1F20, 1)]
    [InlineData(0xB08, 1)]
    public void UnsupportedAdmissionLeavesTheIncomingClockAlone(int address, byte value)
    {
        var clock = new SnesNtscCpuClock(120 * 1364, 0, 120);
        var memory = State(32, 32);
        memory[address] = value;
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0]));
        Assert.Equal(120 * 1364, clock.MasterCycles);
    }
}
