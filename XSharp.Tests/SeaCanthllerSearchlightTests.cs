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
}
