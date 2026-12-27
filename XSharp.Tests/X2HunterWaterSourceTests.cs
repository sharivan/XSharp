using XSharp.Engine.Parity;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [X2WaterSourceFact]
    public void X2HunterWaterSourceSeparatesTheRisingLineFromTheLargeActorCameraRelease()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);

        int Operand(int pc, int opcode, int width = 2)
        {
            Assert.Equal(opcode, rom.Number(pc));
            return rom.Number(pc + 1, width);
        }

        // The small event reads the first matching low nibble in slot order
        // and tests the defeat bit in that same slot, including duplicates.
        for (int i = 0; i < 3; i++)
        {
            int pc = 0x04BE6B + 11 * i;
            Assert.Equal(0x1FD6 + i, Operand(pc, 0xAD));
            Assert.Equal(15, Operand(pc + 3, 0x29, 1));
            Assert.Equal(0x1FAD, Operand(pc + 5, 0xCD));
        }

        Assert.Equal(0x1FD6, Operand(0x29D32F, 0xBD));
        Assert.Equal(0x0A7D, Operand(0x29D340, 0xAD));
        Assert.Equal(0x10, Operand(0x29D343, 0x89, 1));
        int x = Operand(0x29D357, 0xA9);
        int y = Operand(0x29D360, 0xA9);
        Assert.Equal(new X2CameraLimits(x, x, y, y), X2HunterWaterControl.Room);
        Assert.Equal(x, rom.Number(0x06CF7D, 2));
        Assert.Equal(y, rom.Number(0x06CF7F, 2));

        int initial = Operand(0x29D369, 0xA9);
        int target = Operand(0x29D37F, 0xC9);
        int high = Operand(0x29D3A8, 0xA9, 1);
        Assert.Equal(initial, Operand(0x29D339, 0xC9));
        Assert.Equal(0x1F40, Operand(0x29D36C, 0x8D));
        Assert.Equal(0x1F41, Operand(0x29D3AA, 0x8D));
        Assert.InRange(target - initial, 1, 255);
        var event36 = new X2HunterWaterControl();
        Assert.False(event36.TryBegin(0, 0, initial, false, true, true));
        Assert.True(event36.TryBegin(0, 0, initial - 1, false, true, true));
        Assert.Equal(initial, event36.SurfaceY);
        var room = X2HunterWaterControl.Room;
        for (int row = initial + 1; row <= target; row++)
            Assert.Equal(row == target, event36.Advance(room, room));
        Assert.Equal((high << 8) | (target & 255), event36.SurfaceY);

        // The large actor reads bank 06 after the room reload. Advancing
        // the line to its final value does not publish these limits.
        Assert.Equal(0xBB99, rom.Number(0x04BAA0 + 4, 2));
        Assert.Equal(0x0040, Operand(0x04BB99, 0xAD));
        int Limit(int pc) => rom.Number(0x060000 + Operand(pc, 0xBD) + 3 * 4, 2);
        var after = new X2CameraLimits(Limit(0x04BBC6), Limit(0x04BBCC), Limit(0x04BBD2), Limit(0x04BBD8));
        Assert.Equal(new X2CameraLimits(3072, 3328, 512, 1280), after);
        Assert.NotEqual(room, after);
    }
}
