using XSharp.Bosses.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroBeeBladerTests
{
    [Theory]
    [InlineData(0, 2804, 368, 381, 6, 59)]
    [InlineData(1, 3444, 400, 358, 7, 53)]
    public void BothEncountersMatchTheRecordedFlightAndWreck(int clip, int x, int deck, int length, int stalls, int rounds)
    {
        // The native allocator retained the previous occupant's X fraction.
        var actor = new BeeBladerMotion(x * 256 + 192);
        int count = 0, held = 0, shots = 0, clock = -1, hits = 0;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "bee-blader.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            if (r[0] != clip)
                continue;
            if (count++ > 0)
            {
                if (clock == r[2])
                    held++;
                else
                {
                    var action = actor.Advance(r[3], r[2], r[4], 0, 0, deck, 592);
                    if (action == BeeBladerAction.Round)
                        shots++;
                    if (action == BeeBladerAction.BreakDeck)
                        hits++;
                }
            }

            clock = r[2];
            int[] actual = [(int)actor.Phase, actor.Step, actor.X, actor.Y, actor.Upward, actor.Health,
                actor.Recoil, actor.Image, actor.Active ? actor.Timer : 0,
                actor.Active ? actor.LockLeft : 0, actor.Active ? actor.LockLeft : 6912];
            Assert.True(r[5..].SequenceEqual(actual),
                $"Clip {clip}, frame {r[1]} expected {string.Join(',', r[5..])}, got {string.Join(',', actual)}");
        }

        Assert.Equal((length, stalls, rounds, 1), (count, held, shots, hits));
        Assert.False(actor.Active);
    }

    [Theory]
    [InlineData(0, 241, 61, 16, (int)BeeBladerAction.Round)]
    [InlineData(13, 241, 61, 16, (int)BeeBladerAction.Round)]
    [InlineData(14, 60, 2, 60, (int)BeeBladerAction.Missile)]
    [InlineData(20, 60, 2, 60, (int)BeeBladerAction.Missile)]
    [InlineData(21, 120, 2, 60, (int)BeeBladerAction.Deploy)]
    [InlineData(31, 120, 2, 60, (int)BeeBladerAction.Deploy)]
    public void AttackWindowsIncludeTheLastUpdate(int roll, int duration, int count, int delay, int expected)
    {
        var actor = new BeeBladerMotion(2804 << 8);
        BeeBladerAction Tick() => actor.Advance(2677, 0, 0, roll, 2, 368, 592);
        actor.Advance(2676, 0, 0, roll, 0, 368, 592);
        Assert.Equal(BeeBladerPhase.Waiting, actor.Phase);
        for (int i = 0; i < 30 && !actor.Choosing; i++)
            Tick();
        Assert.True(actor.Choosing);
        Assert.Equal(BeeBladerAction.None, Tick());
        int fired = 0;
        for (int i = 0; i < duration; i++)
        {
            var action = Tick();
            bool emit = count == 2 ? i == 0 || i == duration - 1 : i % 4 == 0;
            Assert.Equal(emit ? (BeeBladerAction)expected : BeeBladerAction.None, action);
            if (emit)
                fired++;
        }
        Assert.Equal(count, fired);
        Assert.Equal(BeeBladerPhase.Hover, actor.Phase);
        Assert.Equal(delay, actor.Timer);
    }

    [Fact]
    public void DeploymentRechecksPopulationAndAnIntactDeckEndsTheFallEarly()
    {
        var actor = new BeeBladerMotion(2804 << 8);
        BeeBladerAction Tick(int count, int damage = 0) => actor.Advance(2700, 1, damage, 31, count, 368, 592, true);
        for (int i = 0; i < 30 && actor.Phase != BeeBladerPhase.Deploy; i++)
            Tick(3);
        Assert.Equal(BeeBladerPhase.Deploy, actor.Phase);
        for (int i = 0; i < 119; i++)
            Assert.Equal(BeeBladerAction.None, Tick(3));
        Assert.Equal(BeeBladerAction.Deploy, Tick(2, 50));
        Assert.Equal(0, actor.Health);
        Assert.Equal(BeeBladerAction.Fall, Tick(0));
        var action = BeeBladerAction.None;
        for (int i = 0; i < 80 && action == BeeBladerAction.None; i++)
            action = Tick(0);
        Assert.Equal(BeeBladerAction.Finish, action);
        Assert.Equal(352, actor.Y >> 8);
        Assert.False(actor.Active);
    }
}
