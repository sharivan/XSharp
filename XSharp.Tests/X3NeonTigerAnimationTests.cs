using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X3.NeonTigerAnimation;

namespace XSharp.Tests;

public sealed class X3NeonTigerAnimationTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void EveryBodyAndProjectileSelectorMatchesTheSourceThroughTwoBackEdges()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Check(0x79, 0x3FBC68, 20, Pose, Advance);
        Check(0x7A, 0x3FBD9F, 3, ProjectilePose, AdvanceProjectile);

        void Check(int assembly, int table, int count, Func<int, int, int> pose, Func<int, int, int> advance)
        {
            Assert.Equal(table, rom.Number(0x3F8000 + 3 * assembly, 3));
            Assert.Equal(count * 2, rom.Number(table, 2));
            for (int script = 0; script < count; script++)
            {
                int start = table + rom.Number(table + 2 * script, 2);
                int address = start, age = 0, elapsed = 0, wraps = 0;
                while (wraps < 2)
                {
                    Assert.InRange(address, start, start + 3 * 15);
                    int duration = rom.Number(address);
                    int flags = rom.Number(address + 1);
                    int frame = rom.Number(address + 2);
                    for (int tick = 0; tick < duration; tick++)
                    {
                        Assert.Equal(elapsed, age);
                        elapsed++;
                        Assert.Equal(frame, pose(script, age));
                        if (assembly == 0x79)
                        {
                            Assert.Equal((flags & 0x40) != 0, AttackMarker(script, age));
                            Assert.Equal((flags & 0x80) != 0, Terminal(script, age));
                        }
                        age = advance(script, age);
                    }
                    address += 3;
                    if ((flags & 0x80) == 0) continue;

                    address += unchecked((short)rom.Number(address, 2));
                    elapsed = 0;
                    for (int step = start; step < address; step += 3)
                        elapsed += rom.Number(step);
                    Assert.Equal(elapsed, age);
                    wraps++;
                }
            }
        }
    }

    [Theory]
    [InlineData(13, 14, 15, 24, 24)]
    [InlineData(14, 14, 15, 33, 33)]
    [InlineData(15, 6, 15, 38, 39)]
    [InlineData(16, 3, 14, 42, 43)]
    public void AttackMarkerSpansTheReleaseOrBothClawPoses(int script, int first, int last, int startPose, int endPose)
    {
        Assert.False(AttackMarker(script, first - 1));
        Assert.Equal(startPose, Pose(script, first));
        for (int age = first; age <= last; age++)
            Assert.True(AttackMarker(script, age));
        Assert.Equal(endPose, Pose(script, last));
        Assert.False(AttackMarker(script, last + 1));
    }

    [Theory]
    [InlineData(3, 6, 6)]
    [InlineData(7, 12, 14)]
    public void SamePoseCanAcquireTheTerminalFlag(int script, int boundary, int pose)
    {
        Assert.Equal(pose, Pose(script, boundary - 1));
        Assert.False(Terminal(script, boundary - 1));
        Assert.Equal(pose, Pose(script, boundary));
        Assert.True(Terminal(script, boundary));
    }

    [Theory]
    [InlineData(1, 216, 0)]
    [InlineData(2, 305, 0)]
    [InlineData(12, 265, 0)]
    [InlineData(13, 26, 0)]
    [InlineData(14, 26, 0)]
    [InlineData(15, 291, 0)]
    [InlineData(16, 270, 15)]
    [InlineData(17, 269, 14)]
    public void BackEdgeRestartsAtTheNativeStep(int script, int duration, int restart)
    {
        int age = 0;
        for (int i = 1; i < duration; i++)
            Assert.Equal(i, age = Advance(script, age));
        Assert.True(Terminal(script, age));
        Assert.Equal(restart, Advance(script, age));
    }

    [Fact]
    public void RayCyclesThroughThreePosesEverySixUpdates()
    {
        int age = 0;
        for (int update = 0; update < 18; update++)
        {
            Assert.Equal(update / 2 % 3, ProjectilePose(1, age));
            age = AdvanceProjectile(1, age);
        }
        Assert.Equal(0, age);
    }
}
