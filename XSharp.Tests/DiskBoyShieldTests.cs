using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class DiskBoyShieldTests
{
    [Fact]
    public void BodyAndShieldMatchNativeChargedHitBreakReturnAndReattachmentTogether()
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        int[][] Read(string name) => File.ReadLines(Path.Combine(root, name)).Skip(1)
            .Select(s => s.Split(',').Where((_, i) => i != 1).Select(int.Parse).ToArray()).ToArray();
        var rows = Read("disk-boy-shield-actors.csv");
        var bodies = rows.Where(r => r[2] == 73 && r[3] == 2).ToArray();
        var shields = rows.Where(r => r[2] == 74 && r[3] == 2).ToDictionary(r => r[0]);
        var cues = File.ReadLines(Path.Combine(root, "disk-boy-shield-cues.csv")).Skip(1)
            .Select(s => s.Split(',').Select(int.Parse).ToArray()).GroupBy(r => r[0]).ToDictionary(g => g.Key, g => g.ToArray());
        var rng = File.ReadLines(Path.Combine(root, "disk-boy-shield-rng.csv")).Skip(1)
            .Select(s => s.Split(',').Select(int.Parse).ToArray()).ToDictionary(r => r[0]);
        var maps = File.ReadLines(Path.Combine(root, "disk-boy-maps.txt")).Select(Convert.FromHexString).ToArray();
        var first = bodies[0];
        var body = new DiskBoyMotion(Position(first), first[26]);
        var shield = new DiskBoyShieldMotion(Position(shields[first[0]]), Facing(first));
        int previous = first[25], breaks = 0, returns = 0;
        foreach (var r in bodies)
        {
            var sr = shields[r[0]];
            byte bodyCue = 0, shieldCue = 0;
            if (unchecked((byte) (r[25] - previous)) != 0)
            {
                bodyCue = body.Advance(r[26], (byte) r[28], (byte) r[29], () =>
                {
                    Assert.True(rng.ContainsKey(r[0]), $"Unexpected RNG at {r[0]}");
                    return (ushort) rng[r[0]][3];
                }, point =>
                {
                    int x = (point.X.Floor() - 640) >> 4, y = (point.Y.Floor() - 768) >> 4;
                    return x >= 0 && x < 10 && y >= 0 && y < 12 ? (XSharp.Engine.Collision.CollisionData) maps[y][x] : 0;
                });
                if (cues.GetValueOrDefault(r[0])?.Any(c => c[2] == 74 && c[3] == 0x3E) == true)
                    shield.QueueLethalHit();
                shieldCue = shield.Advance(new(body.Origin, body.Facing, body.Animation.Flags, body.ShieldCondition, body.ShieldVisible, true));
                if (shield.OwnerConditionWrite is { } changed)
                {
                    body.ShieldCondition = changed;
                    if (changed == 0)
                        breaks++;
                    if (changed == 128)
                        returns++;
                }
            }
            int[] expected = [r[4],r[5],r[12],r[13],r[14]&127,r[15],r[21],r[22],r[23]&255,
                sr[6],sr[7],sr[4],sr[5],sr[9],sr[11]&127,sr[12],sr[13],sr[14]&127,sr[15]];
            int[] actual = [body.State,body.Step,body.Animation.ScriptAddress,body.Animation.Remaining,body.Animation.Frame,
                body.Animation.Flags,body.Timer,body.ShieldCondition,body.ShieldVisible?1:0,Raw(shield.Origin.X),Raw(shield.Origin.Y),
                shield.State,shield.Step,unchecked((ushort)-Raw(shield.Velocity.Y)),shield.Health,shield.Animation.ScriptAddress,
                shield.Animation.Remaining,shield.Animation.Frame,shield.Animation.Flags];
            Assert.True(expected.SequenceEqual(actual), $"Break/return frame {r[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            if (shieldCue != 0)
                Assert.Equal(0x3E, shieldCue);
            if (bodyCue != 0)
                Assert.Contains(cues.GetValueOrDefault(r[0]) ?? [], c => c[2] == 73 && c[3] == bodyCue);
            previous = r[25];
        }
        Assert.Equal(702, bodies.Length);
        Assert.Equal(1, breaks);
        Assert.Equal(1, returns);
        Assert.Equal(1, body.ShieldCondition);
        Assert.Equal(0, shield.State);
    }
    [Fact]
    public void AttachedShieldPreservesItsOwnFractionsAndStopsFollowingWhileHidden()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "disk-boy-actors.csv"))
            .Skip(1).Select(s => s.Split(',').Where((_, i) => i != 1).Select(int.Parse).ToArray()).ToArray();
        var owners = rows.Where(r => r[2] == 73 && r[3] == 2).ToDictionary(r => r[0]);
        var shields = rows.Where(r => r[2] == 74 && r[3] == 2).ToArray();
        var first = shields[0];
        var model = new DiskBoyShieldMotion(Position(first), Facing(first));
        int previous = first[25];
        foreach (var r in shields)
        {
            int delta = unchecked((byte) (r[25] - previous));
            Assert.InRange(delta, 0, 1);
            var owner = owners[r[0]];
            if (delta != 0)
                Assert.Equal(0, model.Advance(new(Position(owner), Facing(owner), (byte) owner[15], (byte) owner[22], (owner[23] & 255) != 0, true)));
            int[] expected = [r[6], r[7], r[4], r[5], r[8], r[9], r[11] & 127, r[12], r[13], r[14] & 127, r[15], r[16] & 64];
            int[] actual = [Raw(model.Origin.X),Raw(model.Origin.Y),model.State,model.Step,0,unchecked((ushort)-Raw(model.Velocity.Y)),
                model.Health,model.Animation.ScriptAddress,model.Animation.Remaining,model.Animation.Frame,model.Animation.Flags,
                model.Facing==Direction.RIGHT?64:0];
            Assert.True(expected.SequenceEqual(actual), $"Shield frame {r[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            previous = r[25];
        }
        Assert.Equal(702, shields.Length);
    }
    private static Vector Position(int[] r)
    {
        return (FixedSingle.FromSubpixels(r[6]), FixedSingle.FromSubpixels(r[7]));
    }

    private static Direction Facing(int[] r)
    {
        return (r[16] & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
    }

    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> 8;
    }
}
