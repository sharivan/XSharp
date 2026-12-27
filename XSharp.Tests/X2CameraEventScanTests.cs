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
        Assert.Throws<NotSupportedException>(() => X2CameraEventScan.Measure(32, 1, 32, 0, Bank(5), 0));
        Assert.Throws<InvalidDataException>(() => X2CameraEventScan.Measure(31, 0, 32, 0, new byte[0x8000], 0));
    }
}
