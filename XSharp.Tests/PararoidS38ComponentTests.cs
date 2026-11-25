using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidS38ComponentTests
{
    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void DecorativeActionsMatchNativeComponents(byte subtype)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-s38-components.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        var chassis = rows.Where(row => row[3] == 20 && row[4] == 2).ToDictionary(row => row[0]);
        PararoidS38ComponentMotion? motion = null;
        int previousPose = 2, previousTick = -1, previousFrame = -1, samples = 0, lifetimes = 0;
        foreach (var row in rows.Where(row => row[3] == 21 && row[4] == subtype && row[5] == 2))
        {
            var parent = chassis[row[0]];
            int pose = parent[19];
            if (motion == null || row[0] != previousFrame + 1)
            {
                // Destruction removes the old actor. Reassembly allocates a fresh component.
                motion = new(subtype, (FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])));
                previousPose = 2;
                previousTick = -1;
                lifetimes++;
            }
            int cursor = ((row[21] - 4) & 15) / 4;
            if (previousTick != row[1])
                motion.Advance((row[22 + cursor * 2], row[23 + cursor * 2]), (byte)pose, pose != previousPose);
            int[] expected = [row[8], row[9], row[6], row[14], row[15], row[16] & 127, row[17]];
            int[] actual = [motion.Origin.X.RawValue >> 8, motion.Origin.Y.RawValue >> 8,
                motion.State, motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame, motion.Animation.Flags];
            Assert.True(expected.SequenceEqual(actual),
                $"Frame {row[0]} subtype {subtype}: expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            previousPose = pose;
            previousTick = row[1];
            previousFrame = row[0];
            samples++;
        }
        Assert.Equal(578, samples);
        Assert.Equal(2, lifetimes);
    }
}
