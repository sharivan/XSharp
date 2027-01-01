using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ObjectUploadTests
{
    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(3, 5, 3)]
    [InlineData(255, 255, 254)]
    public void ThePoseBudgetDropsEachHalfUnitBeforeAccumulating(byte first, byte second, byte units)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x140A), 0x100);
        bank[0x1500] = first;
        bank[0x1506] = second;
        bank[0x150B] = 128;
        var queue = new X3ObjectUploadQueue();
        queue.AppendPose(bank, 0x9400, 5);
        Assert.Equal(units, queue.PoseUnits);
        queue.AppendPose(bank, 0x9400, 5);
        Assert.Equal(unchecked((byte)(units * 2)), queue.PoseUnits);
        Assert.Equal(32, queue.Cursor);
    }

    private static byte[] Request(ushort size, ushort source)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x17AD + 0x56), 0xA000);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x2000), size);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x2004), source);
        bank[0x2007] = 3;
        return bank;
    }

    [Theory]
    [InlineData(0xFF9F, 96)]
    [InlineData(0xFFA0, 96)]
    [InlineData(0xFFA1, 95)]
    public void TheBankBoundarySplitsOnlyTheOverflowAndPreservesThePose(ushort source, int first)
    {
        var ram = new byte[8192];
        ram[0x501] = 77;
        var queue = new X3ObjectUploadQueue();
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x140A), 0x100);
        bank[0x1500] = 5;
        bank[0x1506] = 32;
        bank[0x150B] = 128;
        queue.AppendPose(bank, 0x9400, 0x85);
        queue.AppendRequest(Request(96, source), 0x56);
        queue.WriteLengths(ram);
        Assert.Equal(first == 96 ? new ushort[] { 80, 512, 96 } : new ushort[] { 80, 512, 95, 1 }, queue.Sizes);
        Assert.Equal(queue.Cursor, ram[0xA4]);
        Assert.Equal(77, ram[0x501]);
        Assert.Equal(18, queue.PoseUnits);
        for (int i = 0; i < queue.Sizes.Count; i++)
            Assert.Equal(queue.Sizes[i], BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x503 + 8 * i)));
    }

    [Fact]
    public void EmptyListsCannotSubmitStaleLengthsAndInvalidQueuesStop()
    {
        var queue = new X3ObjectUploadQueue();
        var ram = new byte[8192];
        ram[0xA4] = 24;
        var bank = new byte[0x8000];
        queue.AppendPose(bank, 0x9400, 0);
        queue.AppendRequest(Request(1, 0), 0x56);
        queue.WriteLengths(ram);
        Assert.Equal(0, ram[0xA4]);
        Assert.Empty(queue.Sizes);
        Assert.Throws<ArgumentException>(() => queue.WriteLengths(new byte[48]));
        Assert.Throws<NotSupportedException>(() => queue.AppendRequest(Request(0, 0), 0x56));
        Assert.Throws<NotSupportedException>(() => queue.AppendRequest(bank, 0x56));
        Assert.Throws<NotSupportedException>(() => queue.AppendPose(bank, 0x7FFF, 1));
        Assert.Throws<NotSupportedException>(() => queue.AppendPose(bank, 0xFFFF, 0));
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x140A), 0x6BFF);
        bank[^1] = 5;
        Assert.Throws<NotSupportedException>(() => queue.AppendPose(bank, 0x9400, 5));
        var valid = Request(2, 0);
        for (int i = 0; i < 31; i++) queue.AppendRequest(valid, 0x56);
        Assert.Equal(248, queue.Cursor);
        Assert.Throws<NotSupportedException>(() => queue.AppendRequest(valid, 0x56));
    }
}
