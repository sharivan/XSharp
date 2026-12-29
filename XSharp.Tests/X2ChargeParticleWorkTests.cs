using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ChargeParticleWorkTests
{
    private static SnesBusterChargeControl.State Charge(int counter, byte phase = 4) =>
        new((byte)counter, phase, 1, 1, 0);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PromotionsDoNotRestartTheParticleScript(bool arms)
    {
        var ram = new byte[8192];
        ram[0xB48] = 1;
        ram[0xB68 + 4] = 217;
        ram[0xB68 + 7] = 63;
        var task = new X2ChargeParticleTask(ram);
        byte trigger = task.Request(0x8C);
        Assert.Equal(0xB68, task.Address);
        Assert.Equal(0x8D, trigger);
        Assert.Throws<InvalidOperationException>(() => task.Request(trigger));
        for (int count = 20; count <= 200; count++)
        {
            int tick = count - 20;
            int clocks = count == 80 ? 2516 : arms && count == 140 ? 2676 : arms ? 2570 : 2490;
            int image = (tick + 1) % 22;
            byte flags = tick % 2 != 0 ? (byte)0xCF : (byte)0xA1;
            Assert.Equal(trigger, task.Visit(trigger, Charge(count), 16, arms, 128, 127, flags, 0, 0));
            Assert.Equal(clocks + (tick == 0 ? 1476 : 0) + (image == 0 ? 108 : 0), task.HandlerMasterCycles);
            Assert.True(task.Submitted);
            Assert.Equal(image, task.Image);
            int palette = arms && count >= 140 ? 6 : count >= 80 ? 4 : 0;
            Assert.Equal((flags & 0x70) | palette, task.Flags11);
            Assert.Equal(palette == 6 ? 0x71 : palette == 4 ? 0x70 : 0x6F, task.Group);
            Assert.Equal(new Vector(128 + FixedSingle.FromSubpixels(217), 127 + FixedSingle.FromSubpixels(63)),
                task.Origin);
        }
    }

    [Theory]
    [InlineData(0, 4, 522)]
    [InlineData(128, 10, 522)]
    [InlineData(16, 3, 580)]
    [InlineData(16, 0, 580)]
    public void TheReleaseVisitOnlyRetiresAnAllocatedParticle(byte health, byte phase, int clocks)
    {
        foreach (bool warm in new[] { false, true })
        {
            var task = new X2ChargeParticleTask(new byte[8192]);
            byte trigger = task.Request(0x8C);
            if (warm) task.Visit(trigger, Charge(20), 16, true, 128, 127, 64, 0, 0);
            Assert.Equal(0x8C, task.Visit(trigger, Charge(20, phase), health, true, 128, 127, 64, 0, 0));
            Assert.False(task.Active || task.Submitted);
            Assert.Equal(clocks + (warm ? 0 : 1476), task.HandlerMasterCycles);
            Assert.Equal(trigger, task.Visit(trigger, Charge(20), 16, true, 128, 127, 64, 0, 0));
            Assert.Equal(0, task.HandlerMasterCycles);
        }

        var ram = new byte[8192];
        for (int i = 0; i < 12; i++) ram[0xB48 + i * 32] = 1;
        var crowded = new X2ChargeParticleTask(ram);
        Assert.Equal(0x8D, crowded.Request(0x8C));
        Assert.False(crowded.Active);
        Assert.Equal(0x8D, crowded.Visit(0x8D, Charge(20, phase), health, true, 128, 127, 64, 0, 0));
        Assert.Equal(0, crowded.HandlerMasterCycles);
    }

    [Theory]
    [InlineData(-33, 0, 2022)]
    [InlineData(-32, 0, 2570)]
    [InlineData(287, 0, 2570)]
    [InlineData(288, 0, 2022)]
    [InlineData(0, -17, 2186)]
    [InlineData(0, -16, 2570)]
    [InlineData(0, 239, 2570)]
    [InlineData(0, 240, 2186)]
    public void OffscreenKeepsTheSlotAndMissedThresholdsAreNotReplayed(int x, int y, int clocks)
    {
        var task = new X2ChargeParticleTask(new byte[8192]);
        task.Request(0);
        task.Visit(1, Charge(79), 16, true, 128, 127, 64, 0, 0);
        Assert.Equal(1, task.Visit(1, Charge(141), 16, true, (ushort)(x + 500), (ushort)(y + 400), 64, 500, 400));
        Assert.Equal(clocks, task.HandlerMasterCycles);
        Assert.Equal(clocks == 2570, task.Submitted);
        Assert.True(task.Active);
        Assert.Equal(0x6F, task.Group);
        Assert.Equal(2, task.Image);
    }
}
