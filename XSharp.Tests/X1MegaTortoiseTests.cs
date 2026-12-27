using System.Buffers.Binary;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MegaTortoiseTests
{
    // Rev 1 BSNESv115+ recording. Build only the meaningful active fields,
    // including a stale, unrelated placement pointer on the second blast.
    internal static byte[] Scene(ushort x = 1120, ushort y = 4560)
    {
        byte[] ram = new byte[8192];
        void Slot(int address, int px, int py, byte selector, byte phase, byte image, byte timer,
            ushort cursor, byte flags, byte assembly, ushort descriptor, byte damage, byte hp)
        {
            var row = ram.AsSpan(address, 64);
            row[0] = 1;
            row[1] = phase;
            BinaryPrimitives.WriteUInt16LittleEndian(row[5..], (ushort)px);
            BinaryPrimitives.WriteUInt16LittleEndian(row[8..], (ushort)py);
            row[10] = selector;
            row[14] = 0x81;
            row[15] = flags;
            row[19] = timer;
            BinaryPrimitives.WriteUInt16LittleEndian(row[20..], cursor);
            row[22] = assembly;
            row[23] = image;
            BinaryPrimitives.WriteUInt16LittleEndian(row[32..], descriptor);
            row[38] = damage;
            row[39] = hp;
        }
        Slot(0xEA8, x + 140, y - 84, 0x4A, 2, 0x89, 2, 0xB6D3, 0, 0x25, 0xD2F5, 3, 3);
        Slot(0xF28, x + 139, y - 84, 0x4A, 2, 0x82, 4, 0xB6BE, 1, 0x25, 0xD2F5, 3, 3);
        ram[0xF28 + 11] = 0x12;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0xF28 + 12), 0xFA48);
        Slot(0xEE8, x, y, 0x5B, 4, 0x82, 3, 0xE188, 0, 0x98, 0xD4DD, 4, 16);
        var body = ram.AsSpan(0xEE8, 64);
        body[2] = 1;
        body[7] = 0xC0;
        body[11] = 0x40;
        BinaryPrimitives.WriteUInt16LittleEndian(body[12..], 0xFA7F);
        body[17] = 0x6B;
        body[52] = 27;
        // The last projectile is vacant but its fractions survive the next launch.
        ram[0x1428 + 4] = 0xD0;
        ram[0x1428 + 7] = 0x38;
        return ram;
    }

    [Fact]
    public void X1MegaTortoisePreservesBothFireMarkersAndTheReturnToWaiting()
    {
        Assert.True(X1MegaTortoiseControl.TryReadActive(Scene().AsSpan(0xEE8, 64), out var body));
        Assert.Equal(new Vector(1120, 4560.75), body.Origin);
        Assert.True(body.Right);
        var emissions = new List<(int, Vector)>();
        for (int tick = 1; tick <= 129; tick++)
        {
            if (body.Advance(1269) is { } point) emissions.Add((tick, point));
            if (tick == 1) Check(4, 1, 26, 0xE188, 2, 2, 0);
            if (tick == 26) Check(4, 1, 1, 0xE18B, 1, 3, 128);
            if (tick == 27) Check(6, 0, 0, 0xE190, 12, 6, 0);
            if (tick == 38) Check(6, 0, 0, 0xE190, 1, 6, 0);
            if (tick == 39) Check(6, 0, 0, 0xE193, 1, 5, 1);
            if (tick == 40) Check(6, 0, 0, 0xE196, 5, 5, 0);
            if (tick == 74) Check(6, 0, 0, 0xE199, 1, 4, 0);
            if (tick == 75) Check(6, 0, 0, 0xE19C, 1, 7, 2);
            if (tick == 76) Check(6, 0, 0, 0xE19F, 5, 7, 0);
            if (tick == 91) Check(6, 0, 0, 0xE1A2, 1, 6, 0);
            if (tick == 92) Check(4, 0, 0, 0xE188, 8, 2, 0);
            if (tick == 93) Check(4, 1, 47, 0xE188, 7, 2, 0);
            if (tick == 129) Check(4, 1, 11, 0xE188, 3, 2, 0);
        }
        Assert.Equal(new[] { (39, new Vector(1127, 4532)), (75, new Vector(1113, 4532)) }, emissions);
        Assert.True(body.InRange(1216, 4352));
        Assert.False(body.InRange(1217, 4352));
        Assert.True(body.InRange(769, 4257));
        Assert.False(body.InRange(768, 4257));
        Assert.False(body.InRange(769, 4256));

        void Check(int phase, int step, int counter, int cursor, int remaining, int image, int flags)
        {
            var clock = body.Animation;
            Assert.Equal((phase, step, counter, cursor, remaining, image, flags),
                ((int)body.Phase, (int)body.Subphase, (int)body.Counter, (int)clock.ScriptAddress,
                (int)clock.Remaining, (int)clock.Frame, (int)clock.Flags));
        }
    }

    [Fact]
    public void X1MegaTortoiseTestsFacingBeforeAWaitButNeverInterruptsTheSalvo()
    {
        var body = new X1MegaTortoiseControl();
        body.Initialize((100, 200), right: false);
        for (int i = 0; i < 42; i++) Assert.Null(body.Advance(100));
        Assert.Equal(2, body.Phase);
        Assert.Equal(1, body.Counter);
        Assert.Null(body.Advance(99));
        Assert.Equal(6, body.Phase);
        for (int i = 0; i < 8; i++) Assert.Null(body.Advance(99));
        Assert.Equal(4, body.Phase);
        Assert.Null(body.Advance(100));
        Assert.Equal(2, body.Phase);
        for (int i = 0; i < 40 + 8 + 48; i++) Assert.Null(body.Advance(99));
        Assert.Equal(0xE190, body.Animation.ScriptAddress);
        for (int i = 0; i < 11; i++) Assert.Null(body.Advance(101));
        Assert.Equal(new Vector(93, 172), body.Advance(101));
        for (int i = 0; i < 35; i++) Assert.Null(body.Advance(101));
        Assert.Equal(new Vector(107, 172), body.Advance(101));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 8)]
    [InlineData(2, 2)]
    [InlineData(10, 0x4A)]
    [InlineData(15, 1)]
    [InlineData(17, 0x2B)]
    [InlineData(19, 0)]
    [InlineData(19, 9)]
    [InlineData(20, 0x89)]
    [InlineData(22, 0x25)]
    [InlineData(23, 0x83)]
    [InlineData(26, 1)]
    [InlineData(32, 0xF5)]
    [InlineData(39, 0)]
    [InlineData(52, 48)]
    public void X1MegaTortoiseRejectsInvalidClocksAndOtherOwners(int offset, byte value)
    {
        var row = Scene().AsSpan(0xEE8, 64);
        row[offset] = value;
        Assert.False(X1MegaTortoiseControl.TryReadActive(row, out _));
    }

    [Theory]
    [InlineData(0xEA8, 3)]
    [InlineData(0xF28, 39)]
    public void X1MegaTortoiseBlastResumesItsOwnClockIncludingTheLastImage(int address, int releasesAfter)
    {
        var record = Scene().AsSpan(address, 64);
        Assert.True(X1SkyClawBlastControl.TryReadActive(record, out var blast));
        Assert.Equal(record[19], blast.Animation.Remaining);
        for (int i = 1; i < releasesAfter; i++)
        {
            blast.Advance();
            Assert.True(blast.Alive);
        }
        Assert.Equal(0xB6D6, blast.Animation.ScriptAddress);
        Assert.Equal(4, blast.Animation.Remaining);
        Assert.False(blast.Damaging);
        blast.Advance();
        Assert.False(blast.Alive);
        record[19] = 5;
        Assert.False(X1SkyClawBlastControl.TryReadActive(record, out _));
        record[19] = 1;
        record[15] ^= 1;
        Assert.False(X1SkyClawBlastControl.TryReadActive(record, out _));
    }

    [Theory]
    [InlineData(1127, 208, 56, 1136, 240, 136)]
    [InlineData(1113, 240, 136, 1248, 48, 216)]
    public void X1MegaTortoiseBombAcceleratesBeforeMovingAndDetonatesAfterTerrain(
        int x, byte fx, byte fy, int horizontal, byte endX, byte endY)
    {
        var bomb = new X1MegaTortoiseBombControl();
        bomb.Initialize(new Vector(FixedSingle.FromPixelsAndSubPixels(x, fx),
            FixedSingle.FromPixelsAndSubPixels(4532, fy)), 1269, right: true);
        Assert.Equal(horizontal, bomb.Horizontal);
        Assert.Equal(1542, bomb.Upward);
        for (int i = 1; i <= 30; i++)
        {
            Assert.False(bomb.Advance(_ => throw new Exception("Premature terrain check.")));
            Assert.Equal(i < 23 ? 0 : 2, bomb.Subphase);
            Assert.Equal(1542 - 68 * i, bomb.Upward);
            Assert.Equal(x * 256 + fx + horizontal * i, bomb.Origin.X.RawValue >> 8);
            Assert.Equal(4532 * 256 + fy - 1542 * i + 34 * i * (i + 1), bomb.Origin.Y.RawValue >> 8);
            if (i == 22) Assert.Equal(0xE1C3, bomb.Animation.ScriptAddress);
            if (i == 23) Assert.Equal(0xE1B8, bomb.Animation.ScriptAddress);
            if (i == 30) Assert.Equal(0xE1BE, bomb.Animation.ScriptAddress);
        }
        Assert.False(bomb.Advance(_ => throw new Exception("Premature terrain check.")));
        Assert.Equal(4, bomb.Subphase);
        Assert.Equal(0, bomb.Horizontal);
        Assert.Equal(-384, bomb.Upward);
        Assert.Equal(4472, bomb.Origin.Y.Floor());
        Assert.False(bomb.Advance(p => (byte)(p.Y >= 4480 ? 0x3B : 0)));
        Assert.Equal(4, bomb.Phase);
        Assert.Equal(0, bomb.Subphase);
        Assert.Equal(0xE1C8, bomb.Animation.ScriptAddress);
        Assert.Equal(7, bomb.Animation.Remaining);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(1260, endX),
            FixedSingle.FromPixelsAndSubPixels(4476, endY)), bomb.Origin);
        Assert.True(bomb.Advance(_ => throw new Exception("Terrain after detonation.")));
    }
}
