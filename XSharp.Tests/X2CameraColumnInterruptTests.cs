using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CameraColumnInterruptTests
{
    internal static (byte[] Memory, byte[] Bank) RisingBand()
    {
        var bank = Bank((3, [864]), (4, [896]), (11, [872]), (20, [864, 880]), (22, [896]),
            (25, [640, 768, 784, 800]), (26, [688, 800]));
        // Index ten is in the last column, after the four misses in column $19.
        int item = 0x53F1 + 7 + 10 * 7;
        bank[item + 3] = 4;
        bank[item + 4] = 0x80;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(item + 5), 848);
        var memory = X2SpriteHudTests.State(576, 577, 705, 702, enabled: false);
        memory[0x1FAD] = 0; // Synthetic directory.
        memory[0x9CE] = 0xFF;
        memory[0x1518] = 1;
        memory[0x1522] = 4;
        memory[0x1523] = 0x80;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1524), 0xFA34);
        X2SpriteTriggerTests.Follower(memory, 0xAE8);
        X2SpriteTriggerTests.Follower(memory, 0xB28);
        return (memory, bank);
    }

    [Theory]
    [InlineData(180, 930, null)]
    [InlineData(216, 928, 307038L)]
    [InlineData(216, 930, 307008L)]
    [InlineData(216, 952, 307030L)]
    [InlineData(216, 954, 307008L)]
    public void APostedCameraSearchUsesTheLiveItemLinkAndPublishedFollowers(
        int line, int horizontal, long? nmi)
    {
        var (memory, bank) = RisingBand();
        var clock = new SnesNtscCpuClock(line * 1364 + horizontal, horizontal, line);
        var pass = X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0], bank);
        Assert.Equal(nmi, pass.Work.NmiEntry);
        Assert.Equal(24476 + 3234 + 2 * 1828, pass.Work.IntrinsicMasterCycles);
    }

    // Synthetic placements. Only the column, height and range boundaries
    // are read when every match is linked already.
    private static byte[] Bank(params (byte Column, ushort[] Heights)[] groups)
    {
        var bank = new byte[0x8000];
        int pos = 0x53F1;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D1), (ushort) (pos + 0x8000));
        foreach (var (column, heights) in groups)
        {
            bank[pos++] = column;
            for (int i = 0; i < heights.Length; i++)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(pos + 1), heights[i]);
                int flags = i == heights.Length - 1 ? 0x8000 : 0;
                BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(pos + 5), (ushort) (flags | column << 5));
                pos += 7;
            }
        }
        bank[pos++] = groups[^1].Column;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D3), (ushort) (pos + 0x8000));
        return bank;
    }

    [Theory]
    [InlineData(0x1518, 0)]   // Residue of a released slot.
    [InlineData(0x1522, 5)]   // Another item.
    [InlineData(0x1523, 0)]   // Different subtype.
    [InlineData(0x1524, 0x39)] // Adjacent placement.
    [InlineData(0x1525, 0)]
    [InlineData(0x1548, 1)]   // A second claimant.
    public void AHeightHitNeedsOneUnambiguousOwnerBeforeChargingThePass(int address, byte value)
    {
        var (memory, bank) = RisingBand();
        memory.AsSpan(0x1518, 0x30).CopyTo(memory.AsSpan(0x1548));
        memory[0x1548] = 0;
        memory[address] = value;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2SpriteCommandClock.PrepareAfterTriggers(clock, memory, bank));
        Assert.Equal(0L, clock.MasterCycles);
    }

    // Stage 01, columns $11..$1A, Y in [670,702). The first three
    // unvisited groups preserve the $FA34 link. The interrupt phases are
    // synthetic and straddle the two height reads and their following SEC.
    [Theory]
    [InlineData(216, 928, 307038L, false)] // $DD18 LDA $14, resuming at $DD1A
    [InlineData(216, 930, 307008L, false)] // $DD15 LDY #1, resuming at $DD18
    [InlineData(216, 952, 307030L, false)] // Last phase for the same $DD18 resumption
    [InlineData(216, 954, 307008L, false)] // $DD13 STA $10, resuming at $DD15
    [InlineData(216, 788, 307022L, true)]  // $DD23 after the first $19 row
    [InlineData(216, 790, 307008L, false)] // $DD21
    [InlineData(214, 936, 307008L, false)] // $DD34 checks the live marker
    [InlineData(214, 660, 307022L, true)]  // $DDA9 after the final height read
    [InlineData(214, 662, 307008L, false)] // $DDA7
    public void APostedDisplayCanInterruptEitherLoopInAPopulatedBand(
        int line, int horizontal, long entry, bool idle)
    {
        var bank = Bank((3, [864]), (4, [896]), (11, [872]), (20, [864, 880]), (22, [896]),
            (25, [640, 768, 784, 800]), (26, [688, 800]));
        Assert.Equal(11504 + 7 * 326 + 558, X2CameraEventScan.Measure(576, 705, 577, 702, bank, 0, [0xFA34]));
        var clock = new SnesNtscCpuClock(line * 1364 + horizontal, horizontal, line);
        var timing = new X2GraphicsInterruptTiming(clock);
        new X2SpritePreparationClock(timing).BeforeLists(576, 705, 577, 702, 16, 16, bank, 0, [0xFA34]);

        Assert.Equal(1, timing.Count);
        Assert.Equal(entry, timing.LastEntry);
        Assert.Equal(idle, timing.ReplacedIdle);
        Assert.Equal(24476L, timing.Intrinsic);
    }

    [Theory]
    [InlineData(1116, 307022L, true)]
    [InlineData(1118, 307008L, false)]
    public void AHeightMissCanBeInterruptedOnThePostMainPath(int horizontal, long entry, bool idle)
    {
        var clock = new SnesNtscCpuClock(223 * 1364 + horizontal, horizontal, 223);
        var memory = X2SpriteHudTests.State(384, 383, enabled: false);
        var pass = X2SpriteCommandClock.PrepareFromMain(
            clock, memory, [0, 0, 0, 0, 0, 0], X2SpriteHudTests.Bank(true));
        Assert.Equal(entry, pass.Work.NmiEntry);
        Assert.Equal(idle, pass.Work.ReplacedIdle);
        int stationary = X2SpriteCommandWorkPlanner.PrepareNormal(384, 784, 384, 784, 16, 16, true, 0);
        Assert.Equal(stationary - 640 + 1766 + 326, pass.Work.IntrinsicMasterCycles);
    }

    [Theory]
    [InlineData(319, 826)]  // End at the second occupied placement
    [InlineData(321, 558)]  // Leave the band at the second placement
    public void HorizontalCrossingKeepsTheLinkedRunAndChargesEachVisitOnce(ushort last, int run)
    {
        var bank = Bank((9, [32, 33, last]));
        var timing = new X2GraphicsInterruptTiming(new SnesNtscCpuClock());
        var pass = new X2SpritePreparationClock(timing).BeforeLists(
            31, 65, 32, 65, 16, 16, bank, 0, [0xFA07, 0xFA0C]);
        var reference = new SnesNtscCpuClock();
        reference.AdvanceCpuWork(42 + 46 + 1788 + 326 + run + 46 + 286 + 46);
        Assert.Equal(reference.MasterCycles, pass.Hud);
        Assert.Equal(0, timing.Count);
    }

    [Theory]
    [InlineData(0, 16020)]
    [InlineData(1, 16194)]
    [InlineData(6, 17064)]
    [InlineData(15, 18630)]
    [InlineData(16, 17792)]
    public void ANewLifeChargesTheWordSearchEvenWhenItFails(int occupied, int expected)
    {
        var (memory, bank) = RisingBand();
        var slots = memory.AsSpan(0x1518, 0x300);
        slots.Clear();
        for (int i = 0; i < occupied; i++)
            slots[48 * i + i % 2] = 2;
        var placements = new X2TriggerPlacementBuffer(0);
        var timing = new X2GraphicsInterruptTiming(new SnesNtscCpuClock());
        new X2SpritePreparationClock(timing).BeforeLists(576, 705, 577, 702, 16, 16, bank, 0,
            placements: placements, itemSlots: slots);
        Assert.Equal(24476L - 14344 + expected, timing.Intrinsic);
    }

    [Fact]
    public void ADoubleStripUsesTheNewLinkAndAnExhaustedBankCanRetry()
    {
        var slots = new byte[0x300];
        for (int i = 0; i < 16; i++)
            slots[48 * i] = 1;
        var bank = Bank((9, [33, 34]));
        for (int i = 0; i < 2; i++)
        {
            bank[0x53F5 + i * 7] = 4;
            bank[0x53F6 + i * 7] = 0x80;
        }
        var full = new X2TriggerPlacementBuffer(0);
        // A move up and right revisits the same two rows on the vertical edge.
        int first = X2CameraEventScan.Measure(31, 66, 32, 65, bank, placements: full, itemSlots: slots);
        Assert.Equal(4, full.AllocationCount);
        Assert.True(slots.AsSpan().SequenceEqual(full.ItemSlots));
        slots[0] = slots[2 * 48] = 0;
        var free = new X2TriggerPlacementBuffer(0);
        var timing = new X2GraphicsInterruptTiming(new SnesNtscCpuClock());
        new X2SpritePreparationClock(timing).BeforeLists(31, 66, 32, 65, 16, 16, bank, 0,
            placements: free, itemSlots: slots);
        Assert.Equal(2, free.AllocationCount);
        Assert.Equal(0xFA02, BinaryPrimitives.ReadUInt16LittleEndian(free.ItemSlots[12..]));
        Assert.Equal(0xFA07, BinaryPrimitives.ReadUInt16LittleEndian(free.ItemSlots[(2 * 48 + 12)..]));
        Assert.Equal(24476L - 14344 + first - 4 * 3542 + 1770 + 2118 + 2 * 94, timing.Intrinsic);
    }

    [Fact]
    public void ATriggerClaimSurvivesAnInterruptInTheSameScan()
    {
        var bank = Bank((9, [33]));
        bank[0x53F2] = 2;
        bank[0x53F5] = 0x1A;
        var clock = new SnesNtscCpuClock(224 * 1364, 0, 224);
        var timing = new X2GraphicsInterruptTiming(clock);
        var placements = new X2TriggerPlacementBuffer(0);
        new X2SpritePreparationClock(timing).BeforeLists(
            31, 65, 32, 65, 16, 16, bank, 0, placements: placements);
        Assert.Single(placements.Added);
        Assert.Equal(1, timing.Count);
    }
}
