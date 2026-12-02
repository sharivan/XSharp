using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class DiskBoyMotionTests
{
    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> 8;
    }

    private static int[][] Read(string file)
    {
        return File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", file))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
    }

    [Fact]
    public void BodyMatchesNativeWaitingThrowingAndVerticalHopCapture()
    {
        // Actor rows remove the textual pool column when retained in the fixture.
        var rows = Read("disk-boy-body.csv").Where(r => r[3] == 2).ToArray();
        var rng = Read("disk-boy-rng.csv").ToDictionary(r => r[0]);
        var cues = Read("disk-boy-cues.csv").ToDictionary(r => r[0], r => r[3]);
        var maps = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "disk-boy-maps.txt")).Select(Convert.FromHexString).ToArray();
        var model = new DiskBoyMotion((FixedSingle.FromSubpixels(rows[0][6]), FixedSingle.FromSubpixels(rows[0][7])), rows[0][26]);
        int previous = rows[0][25], draws = 0, throws = 0, landings = 0;
        foreach (var r in rows)
        {
            int delta = unchecked((byte) (r[25] - previous));
            Assert.InRange(delta, 0, 1);
            byte cue = 0;
            if (delta != 0)
            {
                cue = model.Advance(r[26], (byte) r[28], (byte) r[29], () =>
                {
                    draws++;
                    Assert.True(rng.TryGetValue(r[0], out _), $"Unexpected RNG draw at {r[0]}");
                    return (ushort) rng[r[0]][3];
                }, point =>
                {
                    int x = (point.X.Floor() - 640) >> 4, y = (point.Y.Floor() - 768) >> 4;
                    return x >= 0 && x < 10 && y >= 0 && y < 12 ? (CollisionData) maps[y][x] : CollisionData.NONE;
                });
            }
            if (cue == 0x3B)
                throws++;
            if (cue == 9)
                landings++;
            int[] expected = [r[6], r[7], r[4], r[5], r[8], r[9], r[12], r[13], r[14] & 127, r[15], r[16] & 64, r[20], r[21], r[22], r[23] & 255];
            int[] actual = [Raw(model.Origin.X),Raw(model.Origin.Y),model.State,model.Step,0,unchecked((ushort)-Raw(model.Velocity.Y)),
                model.Animation.ScriptAddress,model.Animation.Remaining,model.Animation.Frame,model.Animation.Flags,
                model.Facing==XSharp.Engine.Direction.RIGHT?64:0,model.ProximityBand,model.Timer,model.ShieldCondition,model.ShieldVisible?1:0];
            Assert.True(expected.SequenceEqual(actual), $"Frame {r[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            Assert.Equal(cues.GetValueOrDefault(r[0]), cue);
            previous = r[25];
        }
        Assert.Equal(702, rows.Length);
        Assert.Equal(5, draws);
        Assert.Equal(3, throws);
        Assert.Equal(2, landings);
    }

    [Fact]
    public void NativeActionThresholdsUseOneDrawOnlyWhenXIsNear()
    {
        int calls = 0;
        Assert.Equal(2, DiskBoyMotion.Choose(0, () => { calls++; return 15; }));
        Assert.Equal(0, calls);
        byte[][] expected = [
            [2,2,2,2,2,2,2,2,2,2,4,4,6,6,6,6],
            [2,2,4,4,4,4,6,6,6,6,6,6,6,6,6,6],
            [4,4,4,4,4,4,4,4,4,4,4,4,6,6,6,6]
        ];
        for (byte band = 1; band <= 3; band++)
            for (ushort roll = 0; roll < 16; roll++)
            {
                byte action = DiskBoyMotion.Choose(band, () => { calls++; return roll; });
                Assert.Equal(expected[band - 1][roll], action);
            }
        Assert.Equal(48, calls);
    }
}
