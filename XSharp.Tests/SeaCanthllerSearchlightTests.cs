using System.Globalization;
using XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class SeaCanthllerSearchlightTests
{
    [Fact]
    public void SearchlightReplaysSweepDamageAudioAndReleaseWithNativeInputs()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "sea-canthller-searchlight.csv");
        SeaCanthllerSearchlightControl? control = null;
        int lastCapture = -1, count = 0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            var row = line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray();
            if (row[0] != lastCapture)
            {
                lastCapture = row[0];
                control = new();
            }
            int frame = row[1];
            Assert.True(row[3] == control!.Phase, $"Frame {frame}: expected phase {row[3]}, actual {control.Phase}.");
            Assert.True(row[5] == control.Reversals,
                $"Frame {frame}: expected {row[5]} reversals, actual {control.Reversals}.");
            if (row[3] is 2 or 4)
                Assert.True(row[4] == (control.Heading << 8 | (control.Turn & 255)),
                    $"Frame {frame}: expected angle/step {row[4]:X4}, actual {control.Heading:X2}/{control.Turn:X2}.");
            int draws = 0;
            var update = control.Advance((row[6], row[7]), (row[8], row[9]), (row[10], row[11]), (0, 0),
                (byte) row[2], row[14] >= 128 || row[15] != 0 || row[16] != 0, row[12] > 0, row[13] != 0,
                () => { draws++; return 0; });
            var expected = (row[17], row[18] != 0, row[19], row[20]);
            var actual = ((int) update.Sound, update.Hit, update.Command is byte value ? value : -1, draws);
            Assert.True(expected == actual, $"Capture {lastCapture}, frame {frame}: expected {expected}, actual {actual}.");
            count++;
        }
        Assert.Equal(976, count);
    }

    public static TheoryData<bool, int, int, bool> SweepEdges
    {
        get
        {
            var cases = new TheoryData<bool, int, int, bool>();
            foreach (bool left in new[] { false, true })
            {
                cases.Add(left, 0, 100, false);
                cases.Add(left, 1, 100, true);
                cases.Add(left, 256, 100, true);
                cases.Add(left, 257, 100, false);
                cases.Add(left, 100, 0, false);
                cases.Add(left, 100, 1, true);
                cases.Add(left, 100, 224, true);
                cases.Add(left, 100, 225, false);
                cases.Add(left, 1, 1, true);
                cases.Add(left, 256, 224, true);
            }
            return cases;
        }
    }

    [Theory]
    [MemberData(nameof(SweepEdges))]
    public void WideSweepGatesBothCueAndAcquisitionAtPartOrigin(bool left, int screenX, int screenY, bool inside)
    {
        // X2 USA $03:924F/$03:94E6. Both targets are in the beam on the trial update.
        var control = new SeaCanthllerSearchlightControl();
        // Visit zero initializes the sweep. The target above the beam lets it reach the other side.
        for (int visit = 0; visit <= (left ? 191 : 0); visit++)
            control.Advance((400, 400), (323, 379), (300, 300), (0, 0), (byte) visit, false, true, false, () => 0);

        int draws = 0;
        var update = control.Advance((400, 400), (left ? 323 : 523, 463), (400 - screenX, 400 - screenY), (0, 0),
            0, false, true, false, () => { draws++; return 0; });

        int drawHeading = left ? 32 : 223;
        Assert.Equal(inside ? new SeaCanthllerSearchlightControl.Update(0x73, Command: 0x40) : default, update);
        Assert.Equal(inside ? 4 : 2, control.Phase);
        Assert.Equal(inside ? (left ? 224 : 32) : drawHeading, control.Heading);
        Assert.Equal(inside ? (left ? -2 : 2) : -1, control.Turn);
        Assert.Equal(0, control.Reversals);
        Assert.True(control.Visible);
        Assert.False(control.Narrow);
        Assert.Equal(drawHeading, control.DrawHeading);
        Assert.Equal(0, draws);
    }

    [Fact]
    public void ReentryCanAcquireBetweenCuesAndNarrowContactContinuesOutside()
    {
        var control = new SeaCanthllerSearchlightControl();
        int draws = 0;
        SeaCanthllerSearchlightControl.Update Step(int playerX, int cameraX, byte tick) =>
            control.Advance((400, 400), (playerX, 463), (cameraX, 300), (0, 0), tick, false, true, false,
                () => { draws++; return 0; });

        Step(523, 400, 5);
        Assert.Equal(default(SeaCanthllerSearchlightControl.Update), Step(523, 400, 6));
        Assert.Equal(223, control.Heading);
        Assert.Equal(new SeaCanthllerSearchlightControl.Update(Command: 0x40), Step(523, 399, 7));
        Assert.Equal(222, control.DrawHeading);
        Assert.False(control.Narrow);
        Assert.Equal(0, draws);

        // $03:9331 samples the narrow beam even after the part leaves the viewport.
        Assert.Equal(new SeaCanthllerSearchlightControl.Update(0x2D, Hit: true), Step(323, 400, 8));
        Assert.Equal(4, control.Phase);
        Assert.True(control.Narrow);
        Assert.Equal(34, control.DrawHeading);
        Assert.Equal(1, draws);
    }
}
