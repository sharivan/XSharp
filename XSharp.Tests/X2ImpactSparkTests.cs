using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ImpactSparkTests
{
    [Fact]
    public void AllRecordedBusterContactFlashesAdvanceOnInitializationAndEndAtMarkerTimerOne()
    {
        int cases = 0, states = 0;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "buster-impact-sparks-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray());
        foreach (var group in rows.GroupBy(row => row[0]))
        {
            var animation = new NativeAnimation(23, 1);
            foreach (var row in group)
            {
                animation.Advance();
                Assert.False(animation.Marker && animation.Remaining == 1);
                Assert.Equal((row[6], row[7], row[8], row[9]), ((int) animation.Remaining, (int) animation.Flags, (int) animation.Frame, (int) animation.Address));
                states++;
            }
            animation.Advance();
            Assert.True(animation.Marker);
            Assert.Equal(1, animation.Remaining);
            cases++;
        }
        Assert.Equal(23, cases);
        Assert.Equal(161, states);
    }
}
