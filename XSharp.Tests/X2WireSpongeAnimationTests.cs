using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;

using static XSharp.Bosses.X2.WireSpongeAnimation;

namespace XSharp.Tests;

public sealed class X2WireSpongeAnimationTests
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
        const int group = 0x3E, table = 0x2FE932, count = 54;
        Assert.Equal(table, rom.Number(0x2FA000 + 3 * group, 3));
        Assert.Equal(count * 2, rom.Number(table, 2));
        int total = 0;
        for (int script = 0; script < count; script++)
        {
            int start = table + rom.Number(table + 2 * script, 2);
            int address = start, age = 0, elapsed = 0, wraps = 0;
            while (wraps < 2)
            {
                Assert.InRange(address, start, start + 3 * 13);
                int duration = rom.Number(address);
                int expectedFlags = rom.Number(address + 1);
                int frame = rom.Number(address + 2);
                for (int tick = 0; tick < duration; tick++)
                {
                    Assert.Equal(frame, Pose(script, age));
                    Assert.Equal(frame, Pose(script, elapsed));
                    Assert.Equal(expectedFlags, (int)Flags(script, age));
                    Assert.Equal(expectedFlags, (int)Flags(script, elapsed));
                    Assert.Equal((expectedFlags & 0x40) != 0, Marker(script, age));
                    Assert.Equal((expectedFlags & 0x80) != 0, Terminal(script, age));
                    age = Advance(script, age);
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
        Assert.Equal(1769, total);
    }

    [Theory]
    [InlineData(0x06, 23, 23, 31)]
    [InlineData(0x07, 7, 13, 21)]
    [InlineData(0x0A, 36, 36, 43)]
    [InlineData(0x0B, 29, 29, 35)]
    [InlineData(0x0D, 17, 31, 46)]
    [InlineData(0x11, 17, 18, 43)]
    [InlineData(0x35, 47, 47, 75)]
    public void MarkerIntervalsAndTerminalStepsAreIndependent(int script, int first, int last, int end)
    {
        Assert.False(Marker(script, first - 1));
        for (int age = first; age <= last; age++)
            Assert.True(Marker(script, age));
        Assert.False(Marker(script, last + 1));
        Assert.False(Terminal(script, end - 1));
        Assert.True(Terminal(script, end));
    }

    [Fact]
    public void LandingPausesAtAgeEighteenUntilTheEntryHookAcknowledges()
    {
        var body = new WireSpongeControl();
        int age = 0;
        void Tick(bool acknowledge = false)
        {
            var effects = body.Advance(new(6200, 6144, 0,
                Marker: Marker(body.Animation, age), End: acknowledge || Terminal(body.Animation, age),
                Resolve: _ => new(Floor: true)));
            if (effects.RestartAnimation)
                age = 0;
            if (effects.AdvanceAnimation)
                age = Advance(body.Animation, age);
        }

        Tick();
        Tick();
        Assert.Equal(27, Pose(body.Animation, age));
        for (int i = 0; i < 20; i++)
            Tick();
        Assert.Equal(WireSpongeControl.Phase.Dropping, body.State);
        Tick();
        Assert.Equal(1, age);
        for (int i = 0; i < 16; i++)
            Tick();
        Assert.Equal(WireSpongeControl.Phase.LandingMarker, body.State);
        Assert.Equal(17, age);

        for (int i = 0; i < 90; i++)
            Tick();
        Assert.Equal(WireSpongeControl.Phase.LandingEnd, body.State);
        Assert.Equal(18, age);
        Assert.Equal(24, Pose(body.Animation, age));
        Tick(acknowledge: true);
        Assert.Equal(WireSpongeControl.Phase.Pause, body.State);
        Assert.Equal(0, age);
        Assert.Equal(0, Pose(body.Animation, age));
    }

    [Theory]
    [InlineData(0x07, 28, 21)]
    [InlineData(0x0A, 59, 43)]
    [InlineData(0x23, 8, 0)]
    [InlineData(0x25, 28, 26)]
    [InlineData(0x34, 139, 0)]
    [InlineData(0x35, 85, 0)]
    public void SelectorLoopsAtTheNativeTarget(int script, int duration, int restart)
    {
        Assert.Equal(restart, Advance(script, duration - 1));
        Assert.Equal(Pose(script, restart), Pose(script, duration));
        Assert.Equal(Flags(script, restart), Flags(script, duration));
    }

    [Fact]
    public void LightningChangesGeometryUntilTheFinalPose()
    {
        for (int age = 0; age < 10; age++)
        {
            Assert.Equal(76 + age, Pose(0x24, age));
            Assert.Equal(age * 4, (int)Flags(0x24, age));
        }
        Assert.Equal(85, Pose(0x24, 10));
        Assert.Equal(0x80, (int)Flags(0x24, 10));
        Assert.Equal(10, Advance(0x24, 10));
    }
}
