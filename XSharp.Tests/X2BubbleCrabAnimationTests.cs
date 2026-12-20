using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;
using Mode = XSharp.Bosses.X2.BubbleCrabControl.BarrierMode;

using static XSharp.Bosses.X2.BubbleCrabAnimation;

namespace XSharp.Tests;

public sealed class X2BubbleCrabAnimationTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }

    [SourceFact]
    public void EverySelectorMatchesTheRomAcrossTwoBackwardBranches()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        const int group = 0x33, table = 0x2FE045, count = 27;
        Assert.Equal(table, rom.Number(0x2FA000 + 3 * group, 3));
        Assert.Equal(count * 2, rom.Number(table, 2));
        int total = 0;
        for (int script = 0; script < count; script++)
        {
            int start = table + rom.Number(table + 2 * script, 2);
            int address = start, age = 0, elapsed = 0, wraps = 0;
            while (wraps < 2)
            {
                Assert.InRange(address, start, start + 3 * 19);
                int duration = rom.Number(address);
                int expectedFlags = rom.Number(address + 1);
                int frame = rom.Number(address + 2);
                for (int tick = 0; tick < duration; tick++)
                {
                    Assert.Equal(frame, Pose(group, script, age));
                    Assert.Equal(frame, Pose(group, script, elapsed));
                    Assert.Equal(expectedFlags, (int)Flags(group, script, age));
                    Assert.Equal(expectedFlags, (int)Flags(group, script, elapsed));
                    Assert.Equal((expectedFlags & 0x40) != 0, Marker(group, script, age));
                    Assert.Equal((expectedFlags & 0x80) != 0, Terminal(group, script, age));
                    Assert.Equal((address - start) / 3, StepIndex(group, script, age));
                    Assert.Equal(duration - tick, (int)Remaining(group, script, age));
                    age = Advance(group, script, age);
                    elapsed++;
                    total++;
                }

                address += 3;
                if ((expectedFlags & 0x80) == 0)
                    continue;

                address += unchecked((short)rom.Number(address, 2));
                int loop = 0;
                for (int step = start; step < address; step += 3)
                    loop += rom.Number(step);
                Assert.Equal(loop, age);
                wraps++;
            }
        }
        Assert.Equal(1018, total);
    }

    [SourceFact]
    public void EveryBandMatchesTheSignedHorizontalScrollTable()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var barrier = new BubbleCrabBarrierAnimation();
        for (int i = 1; i <= 16; ++i)
        {
            barrier.Advance(default, true, true);
            for (int y = -56; y < 56; ++y)
            {
                int entry = ((i & 15) * 16) + (y + 56) / 7;
                Assert.Equal(unchecked((sbyte)rom.Number(0x06C6F7 + entry)), barrier.SourceX(y));
            }
        }
    }

    [Fact]
    public void ShieldStartsBeforeTheBodyReturnsToItsDecision()
    {
        for (int age = 0; age <= 46; ++age)
        {
            Assert.Equal(age is >= 15 and < 46, Marker(0x33, 14, age));
            Assert.Equal(age == 46, Terminal(0x33, 14, age));
        }
        Assert.Equal(24, Pose(0x33, 14, 15));
        Assert.Equal(24, Pose(0x33, 14, 46));
        Assert.Equal(1, Flags(0x33, 10, 45));
        Assert.False(Marker(0x33, 10, 45));
    }

    [Theory]
    [InlineData(3, 116)]
    [InlineData(7, 25)]
    [InlineData(0x17, 36)]
    [InlineData(0x18, 26)]
    public void EndFlagAppearsOnTheFinalTick(int script, int end)
    {
        Assert.False(Terminal(0x33, script, end - 1));
        Assert.True(Terminal(0x33, script, end));
        Assert.Equal(end, Advance(0x33, script, end));
    }

    [Fact]
    public void ShieldEdgesTrackTheFormAndBurstCounters()
    {
        var barrier = new BubbleCrabBarrierAnimation();
        Assert.False(barrier.Includes(0));
        for (int i = 1; i <= 44; ++i)
        {
            barrier.Advance(Mode.Form, true, true);
            Assert.Equal(4 + 2 * i, Enumerable.Range(-56, 112).Count(barrier.Includes));
        }
        barrier.Advance(default, true, false);
        Assert.Equal(112, Enumerable.Range(-56, 112).Count(barrier.Includes));
        for (int i = 1; i <= 11; ++i)
        {
            barrier.Advance(Mode.Burst, true, false);
            Assert.Equal(92 - 8 * i, Enumerable.Range(-56, 112).Count(barrier.Includes));
        }
        barrier.Advance(default, false, false);
        Assert.False(barrier.Includes(0));
    }

    [Fact]
    public void RisingAndLandingReverseTheVerticalRamps()
    {
        var barrier = new BubbleCrabBarrierAnimation();
        for (int i = 0; i < 16; ++i)
            barrier.Advance(Mode.Rise, true, false);
        Assert.Equal(-16, barrier.SourceY(-56));
        Assert.Equal(0, barrier.SourceY(-8));
        Assert.Equal(-15, barrier.SourceY(39));
        Assert.Equal(0, barrier.SourceY(40));
        barrier.Advance(Mode.Fall, true, false);
        Assert.Equal(-12, barrier.SourceY(-56));
        barrier.Advance(Mode.Land, true, false);
        Assert.Equal(0, barrier.SourceY(-56));
        Assert.Equal(-11, barrier.SourceY(-1));
        Assert.Equal(0, barrier.SourceY(54));
    }
}
