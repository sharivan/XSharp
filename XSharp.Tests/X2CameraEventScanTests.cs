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
}
