using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WallFacingTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void TheSlideTurnsBeforeTheKickRestoresTheWallSide(bool right, bool immediate)
    {
        byte wall = right ? (byte)64 : (byte)0;
        ushort side = right ? (ushort)0x100 : (ushort)0x200;
        byte Tile(ushort x, ushort y) => (right ? x >= 142 : x <= 114) ? (byte)0x3B : (byte)0;
        var slide = new X2PlayerDispatchState(
            new(128 << 8, 128 << 8, right ? (short)256 : (short)-256, 0, 376, -1408, 64),
            new(0, 0, 0, 0, 0, 0, wall, wall), new(1, 0, 39, 0xA5F6), 39,
            0x12, 2, 0xA153, (byte)(0x22 | wall), (byte)(side >> 8), 0, SideTile2D: 0x3B,
            Wall: new(3, 0, -512)) { Arm = new() { Direction69 = wall } };
        var jump = new X2PlayerDispatchInput((ushort)(side | 0x8000), 0x8000, 6, 0);
        if (!immediate)
        {
            slide = X2PlayerDispatchWorkPlanner.MeasureNormal(slide, new(side, 0, 5, 0), Tile).Player;
            Assert.Equal(0x12, slide.Mode);
            Assert.Equal(wall ^ 64, slide.Arm.Direction69);
            Assert.Equal(wall, slide.Timers.StepTime);
        }

        var pending = X2PlayerDispatchWorkPlanner.MeasureNormal(slide, jump, Tile).Player;
        Assert.Equal(0x10, pending.Mode);
        Assert.Equal(0, pending.Substate);
        Assert.Equal(wall ^ 64, pending.Flags11 & 64);
        Assert.Equal(wall ^ 64, pending.Arm.Direction69);
        Assert.Equal(wall, pending.Timers.WalkGrace);

        var kick = X2PlayerDispatchWorkPlanner.MeasureNormal(pending with { Contacts2B = 0 },
            jump with { Pressed = 0 }, Tile).Player;
        Assert.Equal(2, kick.Substate);
        Assert.Equal(wall, kick.Flags11 & 64);
        Assert.Equal(wall, kick.Arm.Direction69);
    }
}
