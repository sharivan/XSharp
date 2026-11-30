using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class HangedReploidMotionTests
{
    [Fact]
    public void NormalReleaseAndHopCycleMatchesOriginalStageCapture()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        var rows = File.ReadLines(Path.Combine(root, "hanged-reploid-opening.csv")).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[4] == 2).ToArray();
        var map = File.ReadLines(Path.Combine(root, "hanged-reploid-maps.txt")).Select(Convert.FromHexString).ToArray();
        var cues = File.ReadLines(Path.Combine(root, "hanged-reploid-opening-cues.csv")).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).ToDictionary(row => row[0], row => row[3]);
        var motion = new HangedReploidMotion((FixedSingle.FromSubpixels(rows[0][7]), FixedSingle.FromSubpixels(rows[0][8])));
        int previousTick = rows[0][23];
        foreach (var row in rows)
        {
            byte cue = 0;
            int steps = unchecked((byte) (row[23] - previousTick));
            Assert.InRange(steps, 0, 1);
            if (steps != 0)
                cue = motion.Advance(row[19], point =>
            {
                int x = (point.X.Floor() - 320) >> 4, y = (point.Y.Floor() - 832) >> 4;
                return x >= 0 && x < 16 && y >= 0 && y < 12 ? (CollisionData) map[y][x] : CollisionData.NONE;
            });
            int[] expected = [row[7], row[8], row[5], row[6], row[9], row[10], row[12] & 127, row[13], row[14], row[15] & 127, row[16], row[17] & 64, row[25], row[26], cues.GetValueOrDefault(row[0])];
            int[] actual = [Raw(motion.Origin.X),Raw(motion.Origin.Y),motion.State,motion.Step,
                unchecked((ushort)Raw(motion.Velocity.X)),unchecked((ushort)-Raw(motion.Velocity.Y)),motion.Health,
                motion.Animation.ScriptAddress,motion.Animation.Remaining,motion.Animation.Frame,motion.Animation.Flags,
                motion.Facing==Direction.RIGHT?64:0,motion.Hop,motion.Wait,cue];
            Assert.True(expected.SequenceEqual(actual), $"Frame {row[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            previousTick = row[23];
        }
        Assert.Equal(1013, rows.Length);
    }
    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> 8;
    }
}
