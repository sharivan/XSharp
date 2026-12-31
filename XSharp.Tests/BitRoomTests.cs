using System.Buffers.Binary;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static byte[] BitBank()
    {
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream("Objects/X3/Bit.bin")!;
        using var result = new MemoryStream();
        stream.CopyTo(result);
        return result.ToArray();
    }

    [ContactSourceFact]
    public void BitRoomBankAndDamageUseX3Sources()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var bank = BitBank();
        Assert.Equal(Convert.FromHexString("8A6E01201A"), rom.Read(0x06E3E7, 5));
        Assert.Equal(rom.Read(0x0CEE48, 64), bank[..64]);
        Assert.Equal(rom.Read(0x06E87B, 38), Enumerable.Range(0, 38).Select(i => (byte)BitControl.Damage(i)).ToArray());
        int cursor = 64 + 167 * 32;
        for (int i = 0; i < 23; i++)
        {
            var pointer = rom.Read(0x0DAE1D + 3 * i, 3);
            int address = pointer[0] | pointer[1] << 8 | pointer[2] << 16;
            int size = 1 + rom.Read(address, 1)[0] * 4;
            Assert.Equal(rom.Read(address, size), bank[cursor..(cursor + size)]);
            cursor += size;
        }
        Assert.Equal(rom.Read(BitControl.Script, BitControl.ScriptLength), bank[cursor..(cursor + BitControl.ScriptLength)]);
        cursor += BitControl.ScriptLength;
        for (int message = 0x38; message <= 0x3A; message++)
        {
            int address = 0x390000 + BinaryPrimitives.ReadUInt16LittleEndian(rom.Read(0x39C1BC + message * 2, 2));
            int count = Array.IndexOf(bank, (byte)0x82, cursor) - cursor + 1;
            Assert.True(count > 0);
            Assert.Equal(rom.Read(address, count), bank[cursor..(cursor + count)]);
            cursor += count;
        }
        Assert.Equal(bank.Length, cursor);
    }

    [Theory]
    [InlineData(false, 16, 0)]
    [InlineData(true, 15, 3)]
    public void BitUsesScriptMarkersAndHealthBoundaryBeforeAlternatingProjectiles(bool retry, int hp, int roll)
    {
        byte[] data = BitBank()[^(BitControl.ScriptLength + 342)..];
        int Read(int address, bool single)
        {
            var block = data.AsSpan(address - BitControl.Script);
            return single ? block[0] : BinaryPrimitives.ReadUInt16LittleEndian(block);
        }
        var control = new BitControl();
        int rolls = 0;
        BitAttack Tick(bool talking = false) => control.Advance(new Vector(40, 176),
            control.Fighting ? hp : 32, () => { rolls++; return (byte)roll; }, Read, talking);
        control.Enter(192, retry);
        for (int i = 0; i < 29; i++) Tick();
        Assert.Equal(BitPhase.Load, control.Phase);
        Tick();
        Assert.Equal(BitPhase.Drop, control.Phase);
        Assert.Equal(3, control.Pose);
        for (int i = 0; i < 67; i++) Tick();
        Assert.Equal(BitPhase.Land, control.Phase);
        Assert.Equal(168, control.Y.Floor());
        for (int i = 0; i < 80 && control.Phase != BitPhase.Fill; i++) Tick(!retry);
        if (!retry)
        {
            Assert.Equal(BitPhase.Introduction, control.Phase);
            Tick();
        }
        Assert.Equal(BitPhase.Fill, control.Phase);
        Assert.Equal(retry ? 120 : 2, control.Timer);
        while (control.Timer > 0) Tick();
        Assert.Equal(BitPhase.Throw, control.Phase);
        int rings = 0, dashes = 0;
        for (int i = 1; i <= 1500; i++)
        {
            var attack = Tick();
            if (attack == BitAttack.Ring)
            {
                if (rings == 0) Assert.Equal(16, i);
                Assert.Equal(4, control.Pose);
                rings++;
            }
            if (attack == BitAttack.Dash)
            {
                Assert.Equal(2, control.Pose);
                Assert.Equal(BitPhase.Dash, control.Phase);
                dashes++;
            }
            if (attack == BitAttack.Fireball)
            {
                Assert.Equal(1, rolls);
                Assert.Equal(3 + roll, dashes);
                Assert.Equal(hp < 16 ? 2 : 1, rings);
                Assert.Equal(1, control.Cycle);
                control.Finish(retry);
                control.Advance((control.X, control.Y), 0, () => 0, Read);
                Assert.Equal(29, control.Timer);
                Assert.True(control.Right);
                for (int wait = 0; wait < 28; wait++)
                    control.Advance((control.X - 1, control.Y), 0, () => 0, Read);
                Assert.Equal(BitPhase.Defeated, control.Phase);
                Assert.True(control.Right);
                Tick();
                Assert.Equal(BitPhase.Farewell, control.Phase);
                Tick();
                Assert.False(control.Phase is BitPhase.Explosion or BitPhase.Retreat);
                Tick();
                Assert.Equal(retry ? BitPhase.Explosion : BitPhase.Retreat, control.Phase);
                return;
            }
        }
        Assert.Fail("The second throw cycle did not start.");
    }
}
