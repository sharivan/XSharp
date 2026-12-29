using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CameraAdmissionTests
{
    private static readonly JsonElement Entries = JsonSerializer.SerializeToElement(new[]
    {
        new { index = 0, type = 2, id = 0, subtype = 3, x = 105, y = 466 },
        new { index = 1, type = 1, id = 0, subtype = 4, x = 105, y = 466 },
        new { index = 2, type = 2, id = 0, subtype = 4, x = 105, y = 466 },
        new { index = 3, type = 2, id = 0x15, subtype = 0x12, x = 105, y = 466 },
        new { index = 4, type = 2, id = 4, subtype = 7, x = 105, y = 466 },
        new { index = 5, type = 2, id = 6, subtype = 0, x = 105, y = 466 }
    });

    private static byte[] Record(int source, bool pending)
    {
        var row = new byte[16];
        row[0] = 1;
        row[1] = pending ? (byte)0 : (byte)2;
        row[10] = Entries[source].GetProperty("id").GetByte();
        row[11] = Entries[source].GetProperty("subtype").GetByte();
        BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(12), (ushort)(0xFA02 + source * 5));
        if (row[10] == 0 && !pending)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(4), 0xE200);
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(6), 640);
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(8), 256);
        }
        else
        {
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(5), 105);
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(8), 466);
        }
        return row;
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 1)]
    [InlineData(3, 0)]
    [InlineData(4, 0)]
    public void ALinkDisambiguatesOverlappingMarkersBeforeAndAfterInitialization(int index, int ordinal)
    {
        foreach (bool pending in new[] { false, true })
        {
            var row = Record(index, pending);
            Assert.True(BaseEngine.TryReadX3CameraMarker(Entries, row, 320, out var marker));
            Assert.Equal((105, 466, ordinal), marker);
            foreach (int offset in new[] { 0, 1, 3, 6, 8, 10, 11, 12, 13 })
            {
                row[offset] ^= 1;
                Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, row, 320, out _));
                row[offset] ^= 1;
            }
            row[2] = 2;
            Assert.Equal(!pending && index >= 3, BaseEngine.TryReadX3CameraMarker(Entries, row, 320, out _));
            row[2] = 4;
            Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, row, 320, out _));
        }
    }

    [Fact]
    public void ForeignLinksAndIncompleteRecordSetsDoNotRestoreOwners()
    {
        var row = Record(2, false);
        Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, row.AsSpan(1), 320, out _));
        Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, row, 321, out _));
        Assert.False(BaseEngine.TryReadX3CameraMarker(default, row, 320, out _));
        Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, Record(1, false), 320, out _));
        Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, Record(5, false), 320, out _));
        BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(4), 0xE1EE);
        Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, row, 320, out _));
        BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(4), 0xF2CC);
        Assert.False(BaseEngine.TryReadX3CameraMarker(Entries, row, 320, out _));
    }
}
