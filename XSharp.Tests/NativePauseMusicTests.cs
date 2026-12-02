using XSharp.Engine.Menus;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePauseMusicTests
{
    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    public void MusicFadesToNativeHalfLevelAndResumesBeyondTheGraphicsTransition(int delay)
    {
        var envelope = new NativePauseMusicEnvelope();
        envelope.Reduce(delay);
        for (int i = 1; i < delay; i++)
        {
            envelope.Advance();
            Assert.Equal(1, envelope.Gain);
        }
        envelope.Advance();
        Assert.InRange(envelope.Snapshot.Level, 251, 253);
        for (int i = 0; i < 90; i++)
            envelope.Advance();
        Assert.Equal(102 / 254f, envelope.Gain);
        envelope.Resume();
        envelope.Advance();
        Assert.Equal(102 / 254f, envelope.Gain);
        envelope.Advance();
        Assert.True(envelope.Gain > 102 / 254f);
        for (int i = 0; i < 30; i++)
            envelope.Advance();
        Assert.True(envelope.Gain < 1);
        var copy = new NativePauseMusicEnvelope();
        copy.Restore(envelope.Snapshot);
        for (int i = 0; i < 90; i++)
        {
            envelope.Advance();
            copy.Advance();
            Assert.Equal(envelope.Snapshot, copy.Snapshot);
        }
        Assert.Equal(1, envelope.Gain);
        envelope.Reduce(0);
        envelope.Advance();
        envelope.Resume();
        float start = envelope.Gain;
        envelope.Advance();
        Assert.True(envelope.Gain <= start);
        float queued = envelope.Gain;
        envelope.Advance();
        Assert.True(envelope.Gain > queued);
        envelope.Reset();
        Assert.Equal(1, envelope.Gain);
        Assert.Throws<ArgumentException>(() => copy.Restore(new(256, 128, 0, 0)));
        Assert.Throws<ArgumentException>(() => copy.Restore(new(128, 128, 0, 120)));
    }
    [Theory]
    [InlineData("X1", 10)]
    [InlineData("X2", 11)]
    [InlineData("X3", 11)]
    public void DriverRateAndTargetsTrackFrameSampledNativeApuEnvelope(string game, int delay)
    {
        using var stream = typeof(NativePauseMusicTests).Assembly.GetManifestResourceStream($"Fixtures/{game.ToLowerInvariant()}-music-volume.csv")!;
        using var reader = new StreamReader(stream);
        _ = reader.ReadLine();
        var envelope = new NativePauseMusicEnvelope();
        envelope.Reduce(delay);
        int count = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            int frame = int.Parse(row[1]);
            if (row[0] == "closing" && frame == 0)
                envelope.Resume();
            else if (frame != 0)
                envelope.Advance();
            // APU ticks have an independent sub-frame phase. This host does not
            // emulate that clock; pin the native rate/targets and bound sampling.
            Assert.InRange(System.Math.Abs(envelope.Snapshot.Level - int.Parse(row[7])), 0, 4);
            Assert.Equal("255", row[6]); //The retained low byte supplies the curve's fractional input.
            count++;
            if (frame == 159)
                Assert.Equal(row[0] == "opening" ? 128 : 255, envelope.Snapshot.Level);
        }
        Assert.Equal(320, count);
    }
}
