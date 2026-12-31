using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X3.MaohControl.Phase;
using Section = XSharp.Bosses.X3.MaohArmControl.Phase;

namespace XSharp.Tests;

public sealed class MaohControlTests
{
    private static readonly Vector Pilot = new(6912, 383);

    // B362, $02:E923 tests both the event latch and X before the first decrement.
    private static MaohControl Rise()
    {
        var c = new MaohControl();
        static byte NoRandom() => throw new InvalidOperationException();
        Assert.False(c.Advance(Pilot, 6784, 3648, false, 0, NoRandom).Shake);
        Assert.False(c.Advance((6909, 383), 6784, 3648, true, 0, NoRandom).Shake);
        Assert.Equal(Phase.Waiting, c.State);
        Assert.True(c.Advance((6910, 383), 6784, 3648, true, 0, NoRandom).Shake);
        Assert.Equal(new Vector(6976, 472), c.Origin);
        for (int t = 811; t <= 1034; t++)
        {
            var s = c.Advance(Pilot, 6784, 3648, true, (byte)t, NoRandom);
            Assert.Equal(t < 968 ? Phase.Rising : t < 1034 ? Phase.Filling : Phase.Choosing, c.State);
            Assert.Equal(System.Math.Max(315, 1282 - t), c.Y);
            Assert.Equal(System.Math.Clamp((t - 968) / 2, 0, 32), c.Fill);
            Assert.Equal(t == 1034, s.Start);
            Assert.Equal(t is >= 970 and <= 1032 && (t & 1) == 0, s.Cue == 0x15);
        }
        return c;
    }

    [Fact]
    public void TwoOscillationsForceAThirdDrawWithoutSkippingTheFirst()
    {
        var body = Rise();
        var draws = new Queue<byte>([0, 0, 0, 1, 0]);
        for (int t = 1035; t < 1291; t++)
        {
            body.Advance(Pilot, 6784, 3648, true, (byte)t, draws.Dequeue);
            Assert.Equal(t is 1162 or 1290 ? Phase.Choosing : Phase.Oscillating, body.State);
            Assert.Equal(315, body.Y + body.Lift);
            switch (t)
            {
                case 1036: Assert.Equal((314, 95), (body.Y, body.Timer)); break;
                case 1066: Assert.Equal((299, 65), (body.Y, body.Timer)); break;
                case 1091: Assert.Equal((313, 40), (body.Y, body.Timer)); break;
                case 1161: Assert.Equal((314, 0), (body.Y, body.Timer)); break;
                case 1162: Assert.Equal((315, 0), (body.Y, body.Timer)); break;
            }
        }
        body.Advance(Pilot, 6784, 3648, true, 0, draws.Dequeue);
        Assert.Empty(draws);
        Assert.Equal((Phase.Vertical, 1, 0), (body.State, body.Arm, body.Oscillations));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AttackProjectionContactHoldAndReturn(bool vertical)
    {
        var body = Rise();
        var draws = new Queue<byte>(vertical ? [1, 1, 0] : [1, 0]);
        var parts = Enumerable.Range(0, 8).Select(i => new MaohArmControl()).ToArray();
        int side = vertical ? 1 : 0;
        int[] order = [1, 0, 2, 3, 4, 5, 6, 7];
        int[] moves = [1048, 1050, 1052, 1054, 1056, 1057, 1059, 1061, 1063];
        var leader = parts[side];
        static CollisionData Floor(int x, int y) => y >= 400 ? (CollisionData)0x3B : CollisionData.NONE;
        for (int t = 1035; t <= 1130; t++)
        {
            // Each visit reads the preceding camera and BG2 words before the actor pass.
            int camera = vertical ? 0 : moves.Count(v => v < t);
            body.Advance(Pilot, 6784 + camera, 3648 + camera / 2, true, (byte)t, draws.Dequeue);
            foreach (int i in order)
            {
                var action = parts[i].Advance(i, body, Floor);
                Assert.Equal(i != side ? MaohArmControl.Step.None : t switch
                {
                    1052 => MaohArmControl.Step.Impact,
                    1053 => MaohArmControl.Step.Break,
                    _ => MaohArmControl.Step.None
                }, action);
                Assert.Equal(i < 2 || (i & 1) == side && t <= 1129, parts[i].Visible);
            }
            Assert.Equal(t < 1052 ? Section.Outbound : t < 1112 ? Section.Holding :
                t < 1129 ? Section.Returning : Section.Resting, leader.State);
            if (t == 1035)
            {
                Assert.Equal(vertical ? Phase.Vertical : Phase.Aiming, body.State);
                Assert.Equal(vertical ? (0, 1024) : (248, 992),
                    ((leader.Velocity.X * 256).Floor(), (leader.Velocity.Y * 256).Floor()));
                Assert.Empty(draws);
            }
            if (t == 1052)
            {
                Assert.Equal(new Vector(vertical ? 7056 : 6913, 383), leader.Origin.RoundToFloor());
                Assert.Equal((17, 60, (byte)4), (leader.Age, leader.Timer, leader.Contact));
                Assert.Equal(vertical ? new[] { 366, 349, 332 } : [364, 347, 331],
                    new[] { 2, 4, 6 }.Select(i => parts[i + side].Origin.Y.Floor()).ToArray());
            }
            if (t == 1129)
            {
                Assert.Equal(new Vector(vertical ? 7056 : 6901, vertical ? 315 : 318), leader.Origin.RoundToFloor());
                Assert.Equal(-1, body.Arm);
            }
        }
        Assert.Equal(Phase.Choosing, body.State);
        Assert.Equal(new Vector(vertical ? 7056 : 6901, 315), leader.Origin.RoundToFloor());
    }

    [Fact]
    public void RepeatedImpactsReadBothRowsBeforeChangingTheScene()
    {
        int[] centers = [7057, 6914, 6969, 6914, 6933, 6901, 7056, 6896, 6806, 6896];
        int[] changes = [8, 8, 6, 0, 2, 3, 0, 0, 8, 0];
        var floor = new Dictionary<(int, int), int>();
        foreach (int step in Enumerable.Range(0, centers.Length))
        {
            int count = 0, reads = 0, writes = 0;
            int Read(int x, int y)
            {
                var tile = (x >> 4, y >> 4);
                return floor.GetValueOrDefault(tile, y < 400 ? 292 : 295 - (tile.Item1 & 1));
            }
            MaohFloor.Break(centers[step], 383,
                (x, y) => { Assert.Equal(0, writes); reads++; return Read(x, y); },
                (x, y, value) =>
                {
                    Assert.Equal(10, reads);
                    if (value != Read(x, y)) count++;
                    floor[(x >> 4, y >> 4)] = value;
                    writes++;
                });
            Assert.Equal((10, changes[step]), (writes, count));
        }
    }

    [Fact]
    public void ReceiversDistinguishTheEyeFlashAndFists()
    {
        Assert.Equal(2, MaohControl.Response(16, 0));
        Assert.Equal(0, MaohControl.Response(1, 0));
        Assert.Equal(128, MaohControl.Response(1, 4));
        Assert.Equal(128, MaohControl.Response(13, 0));
        Assert.Equal(0, MaohControl.Response(13, 8));
        Assert.Equal(0, MaohControl.Response(16, 38));
    }
}
