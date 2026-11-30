using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidS38FreeMotionTests
{
    [Fact]
    public void WaitActionRetainsItsPositionForFortyUpdatesWithoutDrawingRng()
    {
        var motion = new PararoidS38FreeMotion((128, 107), Direction.RIGHT, 9);
        static CollisionData Floor(Vector point) => point.Y >= 112 ? CollisionData.SOLID : CollisionData.NONE;
        static ushort UnexpectedDraw() => throw new InvalidOperationException("The wait action consumed RNG.");
        for (int i = 0; i < 160 && motion.Action != 0; i++)
            motion.Advance(128, (0, 0), UnexpectedDraw, Floor);
        Assert.Equal(0, motion.Action);
        motion.Advance(128, (0, 0), () => 0x0E00, Floor);
        Assert.Equal(10, motion.Action);
        var position = motion.Origin;
        for (int i = 0; i < 39; i++)
        {
            motion.Advance(128, (0, 0), UnexpectedDraw, Floor);
            Assert.Equal(10, motion.Action);
            Assert.Equal(position, motion.Origin);
        }
        motion.Advance(128, (0, 0), UnexpectedDraw, Floor);
        Assert.Equal(0, motion.Action);
        Assert.Equal(position, motion.Origin);
    }

    [Fact]
    public void DetachedJumpActionsMatchTheNativeCapture()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        var rows = File.ReadLines(Path.Combine(root, "pararoid-s38-free-body.csv")).Skip(1)
            .Select(line => line.Split(',')).ToArray();
        var map = File.ReadAllLines(Path.Combine(root, "pararoid-s38-second-junk-maps.txt"))
            .Select(Convert.FromHexString).ToArray();
        var first = rows[644];
        var randomCalls = File.ReadLines(Path.Combine(root, "pararoid-s38-free-body-rng.csv")).Skip(1)
            .Select(line => line.Split(',')).GroupBy(row => int.Parse(row[0]))
            .ToDictionary(group => group.Key, group => group.Select(row => ushort.Parse(row[2])).ToArray());
        var motion = new PararoidS38FreeMotion((FixedSingle.FromSubpixels(int.Parse(first[1])),
            FixedSingle.FromSubpixels(int.Parse(first[2]))), Direction.LEFT, 7);
        for (int i = 645; i <= 1195; i++)
        {
            var row = rows[i];
            int Get(int column) => int.Parse(row[column]);
            var draws = new Queue<ushort>(randomCalls.GetValueOrDefault(Get(0)) ?? []);
            motion.Advance(Get(18), (3840, 1792), () => draws.Dequeue(), point =>
            {
                int x = (point.X.Floor() - 3808) >> 4;
                int y = (point.Y.Floor() - 1776) >> 4;
                return (CollisionData) map[y][x];
            });
            int[] expected = [Get(1), Get(2), Get(4), Get(5), Get(7), Get(9), Get(10), Get(11), Get(12), Get(13) & 127, Get(14), Get(16) & 64, Get(22), Get(23)];
            int[] actual = [Raw(motion.Origin.X), Raw(motion.Origin.Y), motion.Action, motion.Step, motion.Gate,
                unchecked((ushort)Raw(motion.Velocity.X)), unchecked((ushort)-Raw(motion.Velocity.Y)),
                motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame, motion.Animation.Flags,
                motion.Facing == Direction.RIGHT ? 64 : 0, motion.Script, motion.Cursor];
            Assert.True(expected.SequenceEqual(actual),
                $"Frame {Get(0)} expected [{string.Join(", ", expected)}], actual [{string.Join(", ", actual)}]");
            Assert.Empty(draws);
        }
        Assert.True(motion.Rebuild);
        motion.Restart((4032, 2032), Direction.RIGHT);
        Assert.Equal(4, motion.Action);
        Assert.Equal(0, motion.Step);
        Assert.Equal(6, motion.Script);
        Assert.Equal(1, motion.Cursor);
    }

    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8);
    }
}
