using System.Buffers.Binary;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CameraEventScanTests
{
    private static byte[] Bank(byte column = 0xFF)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D1), 0xD3F1);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D3), (ushort) (column == 0xFF ? 0xD3F2 : 0xD3FA));
        bank[0x53F1] = column;
        if (column != 0xFF)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53F7), (ushort) (0x8000 | column << 5));
            bank[0x53F9] = column;
        }
        return bank;
    }

    [Fact]
    public void TheLeadingColumnDependsOnTravelDirectionAndEmptyListsStillTakeCpuTime()
    {
        Assert.Equal(640, X2CameraEventScan.Measure(32, 0, 32, 0));
        Assert.Equal(646, X2CameraEventScan.Measure(32, 0, 33, 0));
        Assert.Equal(1788, X2CameraEventScan.Measure(31, 0, 32, 0, Bank(1), 0));
        Assert.Equal(1766, X2CameraEventScan.Measure(32, 0, 31, 0, Bank(9), 0));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(31, 0, 32, 0, Bank(9), 0));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(32, 0, 31, 0, Bank(0), 0));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(31, 0, 32, 0));
    }

    [Fact]
    public void VerticalMotionVisitsTenColumnsAndOutOfRangeColumnsSkipDirectoryLookups()
    {
        Assert.Equal(11482, X2CameraEventScan.Measure(32, 0, 32, 1, Bank(), 0));
        Assert.Equal(11498, X2CameraEventScan.Measure(32, 1, 32, 0, Bank(), 0));
        Assert.Equal(11482 - 504, X2CameraEventScan.Measure(0, 0, 0, 1, Bank(), 0));
        Assert.Equal(1788 - 504, X2CameraEventScan.Measure(0x1EFF, 0, 0x1F00, 0, Bank(0), 0));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(32, 2, 32, 1, Bank(5), 0));
        Assert.Throws<InvalidDataException>(() => X2CameraEventScan.Measure(31, 0, 32, 0, new byte[0x8000], 0));
    }

    [Fact]
    public void OccupiedColumnsCompareEveryHeightUntilAnEntryCouldSpawn()
    {
        var bank = Bank(5);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D3), 0xD401);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53F3), 63);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53F7), 5 << 5);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FA), 96);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FE), 0x8000 | 5 << 5);
        bank[0x5400] = 5;

        // Upward leading edge covers [64, 96). A downward pass searches
        // [336, 368). Both rows miss, including the exact upper endpoint.
        Assert.Equal(11498 + 2 * 326, X2CameraEventScan.Measure(32, 97, 32, 96, bank));
        Assert.Equal(11482 + 2 * 326, X2CameraEventScan.Measure(32, 95, 32, 96, bank));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(32, 96, 32, 95, bank));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(32, 98, 32, 97, bank));

        var leading = Bank(9);
        BinaryPrimitives.WriteUInt16LittleEndian(leading.AsSpan(0x53F3), 256);
        Assert.Equal(1788 + 326, X2CameraEventScan.Measure(31, 0, 32, 0, leading));
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(31, 1, 32, 1, leading));
    }

    [Fact]
    public void TypeTwoUsesTheFirstFreeHeaderAndRelinksBeforeTheNextSearch()
    {
        var bank = Bank(9);
        bank[0x53F2] = 0x82; // The low nibble selects $DACB.
        bank[0x53F5] = 0x1A;
        bank[0x53F6] = 0x54;
        var pool = new X2TriggerPlacementBuffer(0b1011);
        Assert.Equal(1788 + 136 + 1770 + 2 * 174 + 156,
            X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: pool));
        Assert.Equal(0b1111, pool.OccupiedSlots);
        Assert.Equal(new X2GraphicsTrigger(0x1A, 0x54, 0, 0, 288, 0, true, 0xFA02, 2),
            Assert.Single(pool.Added));
        Assert.Equal(1788 + 386, X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: pool));
        Assert.Single(pool.Added);

        var full = new X2TriggerPlacementBuffer(0xFFFF);
        Assert.Equal(1788 + 136 + 3542 + 156, X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: full));
        Assert.Empty(full.Added);
        Assert.Equal(0xFFFF, full.OccupiedSlots);
        var empty = new X2TriggerPlacementBuffer(0);
        bank[0x53F2] = 1;
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: empty));
        bank[0x53F2] = 2;
        bank[0x53F5] = 0xFF;
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: empty));
        Assert.Empty(empty.Added);
    }

    [Fact]
    public void TwoLocksInTheSameColumnAllocateInOrderAndInitializeOnTheFollowingPass()
    {
        var bank = Bank(9);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D3), 0xD401);
        bank[0x53F2] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53F7), 9 << 5);
        bank[0x53F9] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FA), 48);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FE), 0x8000 | 9 << 5);
        bank[0x5400] = 9;
        var pool = new X2TriggerPlacementBuffer(0b10);
        Assert.Equal(1788 + 136 + 1770 + 346 + 1770 + 2 * 174 + 156,
            X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: pool));
        Assert.Equal(0b111, pool.OccupiedSlots);
        Assert.Equal(2, pool.Added.Count);
        Assert.Equal(new X2GraphicsTrigger(0, 0, 0, 0, 288, 0, true, 0xFA02, 0), pool.Added[0]);
        Assert.Equal(new X2GraphicsTrigger(0, 0, 0, 0, 288, 48, true, 0xFA07, 2), pool.Added[1]);

        var data = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(0x6BE9), 0x8100);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(0x100), 0x8200);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(0x200), 120);
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(0x204), 90);
        var view = new X2TriggerView(0, 100, 60, 32, 0);
        var first = X2GraphicsTriggerWorkPlanner.Visit(pool.Added[0], view, data, []);
        var next = X2GraphicsTriggerWorkPlanner.Visit(pool.Added[0] with { Routine = 2 }, view, data, []);
        Assert.Equal(next.IntrinsicMasterCycles + 474, first.IntrinsicMasterCycles);
        Assert.False(first.Retired);
    }

    [Fact]
    public void ALivePlacementUsesItsFiveByteLinkAndStopsAtTheFirstLaterMiss()
    {
        var bank = Bank(9);
        // $DD34 finds the first linked placement. The $DDA2 branch
        // bypasses the ordinary end comparison at $DD1A.
        Assert.Equal(1788 + 386, X2CameraEventScan.Measure(31, 0, 32, 0, bank, 0, [0xFA02]));
        Assert.Throws<NotSupportedException>(() =>
            X2CameraEventScan.Measure(31, 0, 32, 0, bank, 0, [0xFA07]));

        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53D3), 0xD401);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53F7), 9 << 5);
        bank[0x53F9] = 0;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FA), 48);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FE), 0x8000 | 9 << 5);
        bank[0x5400] = 9;
        Assert.Equal(1788 + 826, X2CameraEventScan.Measure(31, 0, 32, 0, bank, 0, [0xFA07, 0xFA02]));
        Assert.Throws<NotSupportedException>(() =>
            X2CameraEventScan.Measure(31, 0, 32, 0, bank, 0, [0xFA02]));
        Assert.Equal(1788 + 326 + 386, X2CameraEventScan.Measure(31, 64, 32, 64, bank, 0, [0xFA07]));
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x53FA), 256);
        Assert.Equal(1788 + 558, X2CameraEventScan.Measure(31, 0, 32, 0, bank, 0, [0xFA02]));
    }
}
