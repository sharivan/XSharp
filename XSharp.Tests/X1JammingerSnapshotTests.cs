using System.Buffers.Binary;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1JammingerSnapshotTests
{
    [Theory]
    [InlineData(0xE68, 275, 5616, 0xCAA0)]
    [InlineData(0xEA8, 294, 5632, 0xCAA6)]
    public void RestoredSlowdownFollowsBothAxesUntilThePause(int address, int start, int home, int cursor)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "jamminger.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse))
            .Where(row => row[1] == address && row[0] >= start)
            .Take(33).ToArray();
        Assert.Equal(33, rows.Length);
        var initial = rows[0];
        Assert.Equal(4, initial[4]);
        var record = new byte[64];
        record[0] = 1;
        record[1] = (byte) initial[4];
        record[2] = (byte) initial[5];
        for (int i = 0; i < 3; i++)
        {
            record[4 + i] = (byte) ((initial[6] >> (8 * i)) & 255);
            record[7 + i] = (byte) ((initial[7] >> (8 * i)) & 255);
        }
        record[10] = 0x36;
        record[0x13] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(record.AsSpan(0x14), (ushort) cursor);
        record[0x17] = (byte) (initial[10] | 0x80);
        BinaryPrimitives.WriteInt16LittleEndian(record.AsSpan(0x1A), (short) initial[8]);
        BinaryPrimitives.WriteInt16LittleEndian(record.AsSpan(0x1C), (short) initial[9]);
        // $83:DE30/DE43 store horizontal at +1F and upward at +1E.
        record[0x1E] = 20;
        record[0x1F] = 26;
        record[0x34] = 32;
        record[0x36] = 4;
        BinaryPrimitives.WriteUInt16LittleEndian(record.AsSpan(0x37), (ushort) home);
        var body = X1JammingerControl.FromActiveRecord(record);

        for (int tick = 1; tick <= 32; tick++)
        {
            var row = rows[tick];
            Assert.Equal(start + tick, row[0]);
            Vector Position(int index) => new(FixedSingle.FromSubpixels(row[index]), FixedSingle.FromSubpixels(row[index + 1]));
            body.Advance(Position(2), rows[tick - 1][11] != 0);
            Assert.Equal(row[8], body.Horizontal);
            Assert.Equal(row[9], body.Upward);
            Assert.Equal(Position(6), body.Origin);
            Assert.Equal(row[4], body.Phase);
            Assert.Equal(row[5], body.Subphase);
            Assert.Equal(row[10], body.Animation.Frame);
            Assert.Equal(tick == 32 ? 30 : 32 - tick, body.Counter);
        }
        Assert.Equal(6, body.Phase);
    }
}
