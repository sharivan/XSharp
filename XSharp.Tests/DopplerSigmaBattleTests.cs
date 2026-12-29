using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaOpeningTests
{
    [Theory]
    [InlineData(1900, -97, false, 0)]
    [InlineData(1900, -96, false, 2)]
    [InlineData(1900, -33, false, 2)]
    [InlineData(1900, -32, false, 1)]
    [InlineData(1900, 31, false, 1)]
    [InlineData(1900, 32, false, 3)]
    [InlineData(1900, 95, false, 3)]
    [InlineData(1900, 96, false, 0)]
    [InlineData(1900, -96, true, 3)]
    [InlineData(1900, 95, true, 2)]
    [InlineData(0x080C, -64, false, 3)]
    [InlineData(0x07CC, 64, false, 2)]
    [InlineData(0x000C, -64, false, 3)]
    [InlineData(0xFFCC, 64, false, 2)]
    public void TheApexUsesAWordWindowButOnlyTheLowBytesSelectTheSide(int x, int dx, bool right, int expected) =>
        Assert.Equal(expected, DopplerSigmaBattle.AirAim(x, (x + dx) & 65535, right));

    [Fact]
    public void TheNextAttackUsesTheSignOfTheHpComparison()
    {
        Assert.Equal(6, DopplerSigmaBattle.AfterLanding(15));
        Assert.Equal(2, DopplerSigmaBattle.AfterLanding(16));
        Assert.Equal(2, DopplerSigmaBattle.AfterLanding(0x8F));
        Assert.Equal(6, DopplerSigmaBattle.AfterLanding(0x90));
    }

    [SigmaBank]
    public void CapSpendsOnlyAdmittedGroundShotsAndNeverMovesDuringTheVolley()
    {
        var read = Reader(false);
        foreach (int denied in new[] { 0, 1, 7 })
        {
            var c = new DopplerSigmaBattle();
            Vector start = (2000, 2720);
            c.Start(start, false, read);
            var attempts = new List<(int, int)>();
            int t = 0;
            for (t = 1; t <= 258; t++)
            {
                c.AdvanceCap((1856, 2735), 32, null!, read, (kind, index) =>
                {
                    Assert.Equal(2, kind);
                    attempts.Add((t, index));
                    return attempts.Count > denied;
                });
                Assert.Equal(start, c.Origin);
                if (t > 60 && c.Action == 0) break;
            }
            Assert.Equal(denied switch { 0 => 229, 1 => 258, _ => 259 }, t);
            Assert.Equal(denied == 0 ? 6 : 7, attempts.Count);
            for (int i = 0; i < attempts.Count; i++)
                Assert.Equal((72 + i * 29, 5 - System.Math.Max(i - denied, 0)), attempts[i]);
        }
    }

    [SigmaBank]
    public void KaiserKeepsTwoLateralPassesAndTheBackwardPeriodicScanIndependent()
    {
        var c = new DopplerSigmaBattle { Feedback = 128 };
        var read = Reader(true);
        c.Start((1972, 2688), true, read);
        var transitions = new List<(int, int)>();
        var attempts = new List<(int, int, int)>();
        var landings = new List<int>();
        int before = 0;
        for (int t = 1; t <= 790; t++)
        {
            c.AdvanceKaiser(2735, 827 + t, () => 0, read, (kind, index) =>
            {
                attempts.Add((t, kind, index));
                return true;
            });
            int after = c.Action | (c.Step << 8);
            if (after != before) transitions.Add((t, after));
            before = after;
            if (t is >= 68 and <= 151)
                Assert.Equal((1972 - t + 67, 76 + t - 67), (c.Origin.X.Floor(), c.BackgroundX));
            if (t is >= 152 and <= 560)
                Assert.Equal((1888, 161), (c.Origin.X.Floor(), c.BackgroundX));
            if (t is >= 561 and <= 643)
                Assert.Equal((1888 + t - 560, 161 - t + 560), (c.Origin.X.Floor(), c.BackgroundX));
            if (t >= 644) Assert.Equal((1972, 76), (c.Origin.X.Floor(), c.BackgroundX));
            if (t is 1 or 175 or 494 or 667)
                Assert.Equal((8, 12, 1), (c.LeftPart, c.RightPart, c.CenterPart));
            if (t is 2 or 495)
                Assert.Equal((6, 9, 2), (c.LeftPart, c.RightPart, c.CenterPart));
            if (c.Landing)
            {
                landings.Add(t);
                Assert.Equal((0x5C0, 60), (c.VerticalSpeed, c.Timer));
            }
            if (t is >= 238 and <= 493) Assert.Equal((493 - t) & 255, c.Timer);
            if (t is 728 or 788 or 789)
                Assert.Equal(t == 789 ? (15, 120, 1) : (14, 788 - t, 0), (c.RightPart, c.Timer, c.Window));
        }
        Assert.Equal(new[] { 175, 667 }, landings);
        Assert.Equal(Enumerable.Range(0, 6).Select(i => (69 + 128 * i, 6, i % 4)), attempts.Where(a => a.Item2 == 6));
        Assert.Equal(Enumerable.Range(0, 4).Select(i => (237, 8, 3 - i)), attempts.Where(a => a.Item2 == 8));
        Assert.Equal(new (int, int)[] {
            (1, 0x0200), (2, 0x0400), (67, 0x0600), (152, 0x0A00), (175, 0x0C00),
            (235, 2), (236, 0x0202), (237, 0x0602), (493, 0),
            (494, 0x0200), (495, 0x0400), (560, 0x0800), (644, 0x0A00),
            (667, 0x0C00), (727, 4), (728, 0x0204), (789, 0x0404)
        }, transitions);
    }

    [SigmaBank]
    public void KaiserNeverInventsFeedbackAndOnlyThePeriodicCallerRetriesItsIndex()
    {
        var read = Reader(true);
        var c = new DopplerSigmaBattle();
        c.Start((1972, 2688), true, read);
        for (int t = 1; t < 26; t++) c.AdvanceKaiser(0, t, () => 0, read, (_, _) => false);
        Assert.Equal((0, 2), (c.Action, c.Step));

        foreach (int random in new[] { 0, 1 })
        {
            var k = new DopplerSigmaBattle { Feedback = 128 };
            k.PrepareKaiser(2);
            k.Start((1972, 2688), true, read);
            var attempts = new List<(int, int, int)>();
            for (int t = 1; t <= 320; t++)
                k.AdvanceKaiser(0, t == 237 ? 128 : 1, () => random, read, (kind, index) =>
                {
                    attempts.Add((t, kind, index));
                    return false;
                });
            Assert.Equal(2, k.Periodic);
            Assert.Equal(Enumerable.Range(0, 4).Select(i => (237 + random * 21 * i, 8, 3 - i)),
                attempts.Where(a => a.Item2 == 8));
            Assert.Equal((237, 6, 2), attempts[random == 0 ? 4 : 1]);
            Assert.Equal(random == 0 ? 2 : 0, k.Action);
        }
    }
}
