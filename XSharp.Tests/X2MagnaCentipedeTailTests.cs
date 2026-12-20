using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;
using Phase = XSharp.Bosses.X2.MagnaCentipedeTailControl.Phase;

namespace XSharp.Tests;

public sealed class X2MagnaCentipedeTailTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void UsaSourceCoversAllocationDispatchAndOffsets()
    {
        var image = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        string Digest(int start, int end) => Convert.ToHexString(SHA256.HashData(image.Read(start, end - start)));
        Assert.Equal("B15524CC52BCCE0C3A5EC6DBE39D04CED43FFE6E909E7C7EA48448104C68F64B", Digest(0x04B452, 0x04B47E));
        Assert.Equal("4D65B854EDF47688E504DFCA6D43B0EFA0FEE0ECA4AB68AADE5E4F4E2FC0686A", Digest(0x04D018, 0x04D592));
        Assert.Equal("0059B2109AE7FD79ADEA7F56F3BEC086E2030C420EFC8AFF6BB89DF90FA6FEF7", Digest(0x06E082, 0x06E0B8));
        Assert.All(image.Read(0x06F456, 38), value => Assert.Equal(0x80, value));
    }

    [Theory]
    [InlineData(0, 2, 16)]
    [InlineData(1, 7, 18)]
    [InlineData(2, 11, 24)]
    [InlineData(3, 13, 30)]
    public void MirroredLaunchRetainsAngleAndPreviousDrawGate(int role, int x, int y)
    {
        var volley = new MagnaCentipedeTailVolley();
        volley.Begin(15, false);
        var shot = new MagnaCentipedeTailControl();
        shot.Begin(role, 600, 600, true, true, false, 512, 512);
        Assert.Equal((600 - x, 600 + y, 6, 128 * role), (shot.X, shot.Y, shot.Health, shot.Angle));
        shot.Advance(volley, 1, 600, 600, 620, 610, 0, 0);
        Assert.Equal((0, 1088, 128 * role + 4, 1), (shot.Health, shot.Speed, shot.Angle, shot.Age));
        Assert.False(shot.Visible);
        Assert.False(shot.Collision);
        Assert.Equal(((600 - x) * 256 + shot.Horizontal, (600 + y) * 256 + shot.Downward), (shot.X256, shot.Y256));
        shot.Advance(volley, 2, 600, 600, 620, 610, 0, 0);
        Assert.Equal((1, Phase.Outside), (shot.Health, shot.State));
    }

    [Theory]
    [InlineData(15, false, 3)]
    [InlineData(15, true, 7)]
    [InlineData(14, true, 6)]
    [InlineData(8, true, 0)]
    [InlineData(0, false, 0)]
    public void EveryAcceptedPartReturnsBeforeCompletion(int allocated, bool low, int ready)
    {
        var volley = new MagnaCentipedeTailVolley();
        volley.Begin(allocated, low);
        var parts = new List<MagnaCentipedeTailControl>();
        for (int role = 3; role >= 0; role--)
        {
            if ((allocated & (1 << role)) == 0) continue;
            var shot = new MagnaCentipedeTailControl();
            shot.Begin(role, 580, 620, false, false, low, 512, 512);
            parts.Add(shot);
        }
        int recalls = 0, rings = 0, rush = 0;
        bool restored = false;
        for (int frame = 1; frame < 700 && !volley.Complete; frame++)
        {
            foreach (var shot in parts)
            {
                var before = shot.State;
                shot.Advance(volley, frame, 580, 620, 660, 642, 512, 512);
                if (shot.Cue == 0x52) rings++;
                if (before == Phase.WaitForOthers && shot.State == Phase.Orbit)
                {
                    Assert.Equal(volley.Delay, shot.Delay);
                    Assert.InRange(shot.Delay, 60, 123);
                }
                if (before == Phase.Rush && shot.Cue == 0x53) rush++;
                if (before == Phase.Return && shot.Cue == 0x53) recalls++;
            }
            if (!restored && recalls > 0 && !volley.Complete)
            {
                volley = BossSnapshot.Restore(volley);
                parts = parts.Select(part => BossSnapshot.Restore(part)).ToList();
                restored = true;
            }
        }
        Assert.Equal(240, volley.Mask);
        Assert.Equal(ready, volley.Ready);
        Assert.Equal(parts.Count, recalls);
        Assert.Equal(parts.Count(p => (ready & (1 << p.Role)) != 0), rush);
        Assert.Equal(ready != 0, rings > 0);
        if (allocated == 15) Assert.True(restored);
    }

    [Fact]
    public void BreakingAFlyingPartCancelsContactAndFallsUntilOutside()
    {
        var volley = new MagnaCentipedeTailVolley();
        volley.Begin(15, false);
        var shot = new MagnaCentipedeTailControl();
        shot.Begin(1, 600, 600, false, false, false, 512, 512);
        shot.Break(1023);
        shot.Advance(volley, 1, 600, 600, 620, 610, 512, 512);
        Assert.Equal((511, -960, Phase.Broken), (shot.Horizontal, shot.Downward, shot.State));
        for (int i = 2; i < 100; i++)
        {
            shot.Advance(volley, i, 600, 600, 620, 610, 512, 512);
            Assert.False(shot.Collision);
        }
        Assert.Equal(Phase.Removed, shot.State);
    }
}
