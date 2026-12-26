using System.Buffers.Binary;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static byte[] ByteBank()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream("Objects/X3/Byte.bin")!;
        using var result = new MemoryStream();
        stream.CopyTo(result);
        return result.ToArray();
    }

    [ContactSourceFact]
    public void ByteRoomReadsTheBodyTransfersAndTheCorrectProjectileDispatch()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var bank = ByteBank();
        Assert.Equal(Convert.FromHexString("ADCC01201B"), rom.Read(0x06E3EC, 5));
        Assert.Equal(Convert.FromHexString("0A001A280004002028"), rom.Read(0x06EA5C, 9));
        Assert.Equal(rom.Read(0x06E8A1, 38), Enumerable.Range(0, 38).Select(i => (byte)ByteControl.Damage(i)).ToArray());
        Assert.Equal(Convert.FromHexString("A91F9D0A00"), rom.Read(0x3CC9DE, 5));
        int handler = BinaryPrimitives.ReadUInt16LittleEndian(rom.Read(0x00F8D8 + 2 * 0x1F, 2));
        Assert.Equal(Convert.FromHexString("2233B30560"), rom.Read(handler, 5));
        Assert.Equal(Convert.FromHexString("C948B022C932B017C91EB00B"), rom.Read(0x05B4FC, 12));
        Assert.Equal(rom.Read(0x0CF1C8, 64), bank[..64]);
        int cursor = 64 + 172 * 32;
        for (int frame = 0; frame < 43; frame++)
        {
            int transfer = 0x05F505 + rom.Number(0x05F505 + frame * 2, 2);
            while (rom.Number(transfer, 1) != 0)
            {
                int count = rom.Number(transfer, 1) * 16;
                int destination = rom.Number(transfer + 4, 2);
                Assert.Equal(count / 32, bank[cursor++]);
                Assert.Equal(((destination & 0x7FFF) - 0x7000) / 16, bank[cursor++]);
                Assert.Equal(rom.Read(rom.Number(transfer + 1, 3), count), bank[cursor..(cursor + count)]);
                cursor += count;
                if ((destination & 0x8000) != 0) break;
                transfer += 6;
            }
            Assert.Equal(0, bank[cursor++]);
            int address = rom.Number(0x0DB59A + 3 * frame, 3);
            int size = 1 + rom.Number(address, 1) * 4;
            Assert.Equal(rom.Read(address, size), bank[cursor..(cursor + size)]);
            cursor += size;
        }
        Assert.Equal(rom.Read(ByteControl.Script, ByteControl.ScriptLength), bank[cursor..(cursor + ByteControl.ScriptLength)]);
        cursor += ByteControl.ScriptLength;
        foreach (int message in new[] { 0x35, 0x36, 0x37 })
        {
            int address = 0x390000 + rom.Number(0x39C1BC + message * 2, 2);
            int size = Array.IndexOf(bank, (byte)0x82, cursor) - cursor + 1;
            Assert.True(size > 0);
            Assert.Equal(rom.Read(address, size), bank[cursor..(cursor + size)]);
            cursor += size;
        }
        Assert.Equal(bank.Length, cursor);
    }

    [Fact]
    public void ByteMagnetPushesAwayFromEitherWallWithNativeClockMasks()
    {
        for (int x = 0; x < 256; x++)
        for (int frame = 0; frame < 8; frame++)
        {
            int expected = x switch
            {
                < 16 or >= 88 => 0,
                < 46 => 1,
                < 66 => frame % 2 == 0 ? 1 : 0,
                _ => frame % 4 == 0 ? 1 : 0
            };
            Assert.Equal(expected, ByteControl.Repulsion(false, x, frame));
            Assert.Equal(-expected, ByteControl.Repulsion(true, 256 - x, frame));
        }
    }

    [Theory]
    [InlineData(false, 55, 63, true)]
    [InlineData(true, -56, -64, true)]
    [InlineData(false, 56, 0, false)]
    [InlineData(true, 0, 64, false)]
    public void ByteUsesTheThrowMarkerAndChecksRangeAfterLifting(bool retry, int dx, int dy, bool punch)
    {
        var data = ByteBank()[^(ByteControl.ScriptLength + 372)..];
        int Read(int address, bool single)
        {
            var bytes = data.AsSpan(address - ByteControl.Script);
            return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
        }
        var control = new ByteControl();
        var target = new Vector(32, 160);
        ByteAction Tick(bool hit = false) => control.Advance(target, 32, hit, false, Read);
        control.Enter(176, retry);
        for (int i = 0; i < 30; i++) Tick();
        Assert.Equal(BytePhase.Drop, control.Phase);
        Assert.Equal(-32, control.Y);
        for (int i = 0; i < 56; i++) Tick();
        Assert.Equal(136, control.Y);
        Assert.Equal(BytePhase.Land, control.Phase);
        for (int i = 0; i < 32; i++) Tick();
        Assert.Equal(retry ? BytePhase.Fill : BytePhase.Introduction, control.Phase);
        for (int i = 0; i < 125 && !control.Fighting; i++) Tick();
        Assert.Equal(BytePhase.Throw, control.Phase);
        for (int i = 0; i < 13; i++) Assert.Equal(ByteAction.None, Tick());
        Assert.Equal(20, control.Pose);
        Assert.Equal(ByteAction.Magnet, Tick());
        for (int i = 0; i < 140 && control.Phase != BytePhase.Rush; i++)
            Assert.Equal(ByteAction.None, Tick());
        Assert.Equal(BytePhase.Rush, control.Phase);
        Assert.Equal(-4, control.VelocityX);
        Assert.Equal(188, control.X);
        Tick(true);
        Assert.Equal(BytePhase.Uppercut, control.Phase);
        Assert.Equal(184, control.X);
        target = (control.X + dx, control.Y + dy);
        int lifts = 0, slams = 0;
        for (int i = 0; i < 80 && control.Phase != BytePhase.AimRush; i++)
        {
            var action = Tick();
            if (action == ByteAction.Lift) lifts++;
            if (action == ByteAction.Slam) slams++;
        }
        Assert.Equal(1, lifts);
        Assert.Equal(punch ? 1 : 0, slams);
        Assert.Equal(punch ? 60 : 120, control.Timer);

        control.Finish(punch);
        target = (control.X, control.Y);
        Tick();
        Assert.Equal(30, control.Timer);
        Assert.True(control.Right);
        target = (control.X - 1, control.Y);
        for (int i = 0; i < 29; i++) Tick();
        Assert.True(control.Right);
        Assert.Equal(BytePhase.Defeated, control.Phase);
        Tick();
        Assert.Equal(BytePhase.Farewell, control.Phase);
        Tick();
        Assert.False(control.Phase is BytePhase.Explosion or BytePhase.Retreat);
        Tick();
        Assert.Equal(punch ? BytePhase.Explosion : BytePhase.Retreat, control.Phase);
    }
}
