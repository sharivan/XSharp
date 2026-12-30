using XSharp.Engine.Content;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmorFollowerClockTests
{
    [Theory]
    [InlineData(0, 716, 644)]
    [InlineData(1, 544, 502)]
    [InlineData(0x7F, 544, 502)]
    [InlineData(0x80, 120, 108)]
    [InlineData(0xFF, 120, 108)]
    public void InitializationSelectsThePosePathIndependentlyOfTheLiveByte(byte control,
        int unaligned, int aligned)
    {
        for (byte ordinal = 0; ordinal < 3; ordinal++)
        {
            var part = new X3ArmorFollower(ordinal);
            var memory = new byte[8192];
            var slot = memory.AsSpan(part.Address, 32);
            slot[0] = 0xFF;
            slot[1] = control;
            slot[4] = 0xAA;
            slot[7] = 0xBB;
            slot[11] = ordinal;
            slot[14] = 0xAB;
            slot[16] = 0x5D;
            slot[17] = 0xB7;
            slot[22] = 0x75;
            slot[23] = 0x91;
            slot[24] = 0x68;
            slot[25] = 0xA2;
            part.Import(memory, new(OriginalGame.X3));
            Assert.True(part.Active);
            var binding = new X3ArmorFollowerClock(part.Address, part.Initialization);
            Assert.Equal(unaligned, binding.CpuMasterCycles);
            Assert.Equal(aligned, (binding with { Page = 0x0C00 }).CpuMasterCycles);

            var previous = part.Pose;
            var player = new X3ArmorPose(0x1234, -292, 0x81, 0xC9, 0x53, true, 0x6F);
            part.Visit(player);
            Assert.Equal(control == 0 ? 1 : control, part.Initialization);
            Assert.Equal(control == 0 ? 0x5D + ordinal : 0x75, part.Sheet);
            Assert.Equal(control == 0 ? 0 : 0x68, part.Scratch18);
            Assert.Equal(control >= 0x80 ? previous with { DrawGate = 0 } : player, part.Pose);
            Assert.Equal(0xAA, (part.X >> 8) & 255);
            Assert.Equal(0xBB, (part.Y >> 8) & 255);
        }
    }
}
