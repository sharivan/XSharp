using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

public sealed class X3RoomDefeatTests
{
    [Fact]
    public void PeriodicBurstsUseThePublishedPhaseBeforeTheFlashCompletes()
    {
        // $3F:E34A, task $00:96F6. These are periodic requests only.
        var expected = new List<(int Visit, int Radius)>();
        foreach (var (start, count, interval, radius) in new[]
        {
            (94, 4, 16, 8), (158, 7, 14, 16), (256, 7, 12, 24), (340, 25, 10, 32)
        })
            for (int i = 0; i < count; i++)
                expected.Add((start + i * interval, radius));

        var actual = new List<(int Visit, int Radius)>();
        int tick = 1, delay = 1;
        for (int visit = 1; visit <= 674; visit++)
        {
            var step = X3RoomDefeat.Advance(ref tick, ref delay, out int radius);
            Assert.Equal(visit switch
            {
                582 => X3RoomDefeat.Step.Hide,
                674 => X3RoomDefeat.Step.Done,
                _ => X3RoomDefeat.Step.Active
            }, step);
            if (radius > 0)
                actual.Add((visit, radius));
        }
        Assert.Equal(-1, tick);
        Assert.Equal(expected, actual);
    }
}
