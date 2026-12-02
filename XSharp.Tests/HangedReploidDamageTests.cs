using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class HangedReploidDamageTests
{
    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> 8;
    }

    private static int[][] Read(string name)
    {
        return File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", name))
            .Skip(1).Where(s => s.Length > 0).Select(s => s.Split(',').Select(int.Parse).ToArray()).ToArray();
    }

    [Fact]
    public void SurvivingHeadMatchesOriginalWeaponHitAndAttackCapture()
    {
        var rows = Read("hanged-reploid-head-actors.csv").Where(r => r[2] == 17 && r[3] == 2).ToArray();
        var hits = Read("hanged-reploid-head-zones.csv").ToDictionary(r => r[0]);
        var motion = new HangedReploidMotion((FixedSingle.FromSubpixels(rows[0][6]), FixedSingle.FromSubpixels(rows[0][7])));
        int previous = rows[0][18], shots = 0, explosions = 0, fragments = 0;
        foreach (var r in rows)
        {
            int delta = unchecked((byte) (r[18] - previous));
            Assert.InRange(delta, 0, 1);
            if (delta != 0)
            {
                if (hits.TryGetValue(r[0], out var hit))
                    motion.QueueHit(hit[4] switch
                    {
                        0 => HangedReploidHitZone.Support,
                        2 => HangedReploidHitZone.Head,
                        4 => HangedReploidHitZone.Body,
                        _ => throw new Exception("Unexpected native zone")
                    });
                motion.Advance(r[16], _ => CollisionData.NONE);
                shots += motion.Events.HasFlag(HangedReploidEvents.Shot) ? 1 : 0;
                explosions += motion.Events.HasFlag(HangedReploidEvents.Explosion) ? 1 : 0;
                fragments += motion.Events.HasFlag(HangedReploidEvents.Fragments) ? 1 : 0;
            }
            int[] expected = [r[6], r[7], r[4], r[5], r[8], r[9], r[10] & 127, r[11], r[12], r[13] & 127, r[14], r[15] & 64];
            int[] actual = [Raw(motion.Origin.X),Raw(motion.Origin.Y),motion.State,motion.Step,unchecked((ushort)Raw(motion.Velocity.X)),
                unchecked((ushort)-Raw(motion.Velocity.Y)),motion.Health,motion.Animation.ScriptAddress,motion.Animation.Remaining,
                motion.Animation.Frame,motion.Animation.Flags,motion.Facing==Direction.RIGHT?64:0];
            Assert.True(expected.SequenceEqual(actual), $"Frame {r[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
            previous = r[18];
        }
        Assert.Equal(733, rows.Length);
        Assert.Equal(12, shots);
        Assert.Equal(1, explosions);
        Assert.Equal(1, fragments);
    }

    [Theory]
    [InlineData(-34, 1)]
    [InlineData(-13, 2)]
    [InlineData(4, 3)]
    public void NativeDamageRegionsSelectSupportHeadAndBody(int y, int expected)
    {
        Assert.Equal((HangedReploidHitZone) expected, HangedReploid.SelectHitZone(new(-1, y - 1, 2, 2), Vector.NULL_VECTOR, 2, 0));
    }

    [Fact]
    public void TheThreeDamageRegionsHaveDifferentReactionsAndHeadFacesBothSides()
    {
        foreach (var zone in new[] { HangedReploidHitZone.Support, HangedReploidHitZone.Head, HangedReploidHitZone.Body })
        {
            var motion = new HangedReploidMotion((100, 100));
            motion.Advance(0, _ => 0);
            motion.QueueHit(zone);
            motion.Advance(0, _ => 0);
            Assert.Equal(zone switch
            {
                HangedReploidHitZone.Support => 4,
                HangedReploidHitZone.Head => 6,
                _ => 8
            }, motion.State);
            if (zone != HangedReploidHitZone.Body)
                continue;
            for (int i = 0; i < 80; i++)
                motion.Advance(140, _ => 0);
            Assert.Equal(Direction.RIGHT, motion.Facing);
            for (int i = 0; i < 80; i++)
                motion.Advance(60, _ => 0);
            Assert.Equal(Direction.LEFT, motion.Facing);
        }
    }

    [Fact]
    public void ProjectileMatchesNativeFlightImpactAndAnimationRecords()
    {
        var groups = Read("hanged-reploid-head-actors.csv").Where(r => r[2] == 3 && r[3] == 2).GroupBy(r => r[1]);
        int compared = 0, impacts = 0;
        foreach (var group in groups)
        {
            HangedReploidProjectileMotion? motion = null;
            int previous = 0;
            foreach (var r in group)
            {
                // Reused native slots begin another shot at state zero.
                if (motion == null || motion.Burst && r[4] == 0)
                {
                    var facing = (r[15] & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
                    motion = new((FixedSingle.FromSubpixels(r[6]) - 5 * facing.GetHorizontalSignal(), FixedSingle.FromSubpixels(r[7]) + 5), facing);
                    previous = r[18];
                }
                int delta = unchecked((byte) (r[18] - previous));
                Assert.InRange(delta, 0, 1);
                if (delta != 0 && motion.Advance(!motion.Burst && r[4] == 2 ? Direction.DOWN : Direction.NONE))
                    impacts++;
                int[] expected = [r[6], r[7], r[4], r[11], r[12], r[13] & 127, r[14]];
                int[] actual = [Raw(motion.Origin.X),Raw(motion.Origin.Y),motion.Burst?2:0,motion.Animation.ScriptAddress,
                    motion.Animation.Remaining,motion.Animation.Frame,motion.Animation.Flags];
                Assert.True(expected.SequenceEqual(actual), $"Projectile frame {r[0]} expected [{string.Join(',', expected)}], actual [{string.Join(',', actual)}]");
                compared++;
                previous = r[18];
            }
        }
        Assert.Equal(570, compared);
        Assert.Equal(12, impacts);
    }
}
