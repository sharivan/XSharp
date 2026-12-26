using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HangedReploidZoneTests
{
    // X2 USA, tools/parity/test_x2_bank01_reploid.py, head_overlap_samples.
    // ID $02, facing left, descriptor $06:B5EA at integer X=374.
    private static Box Shot(int y) => new(349, y - 9, 38, 18);

    private static HangedReploidMotion SurvivingHead(int step, int y = 872)
    {
        var motion = new HangedReploidMotion((373, y));
        motion.Advance(324, _ => CollisionData.NONE);
        motion.Advance(324, _ => CollisionData.NONE, checkHangingShots: origin =>
            motion.QueueHit(HangedReploid.SelectHitZone(Shot(y + 8), origin, motion.State, motion.Step)));
        Assert.Equal(8, motion.State);
        Assert.Equal(0, motion.Step);
        for (int i = 0; i < 80 && motion.Step != step; i++)
            motion.Advance(step == 8 ? 341 : 324, _ => CollisionData.NONE);
        Assert.Equal(step, motion.Step);
        Assert.Equal(new Vector(374, y), motion.Origin);
        return motion;
    }

    [Theory]
    [InlineData(0, 863)]
    [InlineData(6, 845)]
    [InlineData(8, 845)]
    public void HeadAndSupportMatchTheEntireNativeSweep(int step, int firstHead)
    {
        for (int y = 810; y <= 890; y++)
        {
            var motion = SurvivingHead(step);
            var expected = y is < 814 or > 873 ? HangedReploidHitZone.None
                : y < firstHead ? HangedReploidHitZone.Support : HangedReploidHitZone.Head;
            var zone = HangedReploid.SelectHitZone(Shot(y), motion.Origin, motion.State, motion.Step);
            Assert.True(zone == expected, $"Step {step}, Y={y}: expected {expected}, got {zone}.");
            motion.QueueHit(zone);
            motion.Advance(step == 8 ? 341 : 324, _ => CollisionData.NONE);

            bool direct = step != 0 && zone == HangedReploidHitZone.Head;
            int next = direct ? step : zone switch
            {
                HangedReploidHitZone.Support => 10,
                HangedReploidHitZone.Head => 12,
                _ => step == 0 ? 2 : step
            };
            Assert.Equal(direct ? 4 : 8, motion.State);
            Assert.Equal(next, motion.Step);
            Assert.False(motion.Released);
            Assert.Equal(zone == HangedReploidHitZone.None ? 1 : 0, motion.Health);
            Assert.Equal(direct || step == 0 ? HangedReploidEvents.Explosion : HangedReploidEvents.None, motion.Events);
            if (direct || step == 0)
                Assert.Equal(new Vector(374, step == 0 ? 884 : 872), motion.ExplosionOrigin);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    public void SeparateCandidatesObeyTheSameReceiverOrderRegardlessOfArrival(int step)
    {
        foreach (bool headFirst in new[] { false, true })
        {
            var motion = SurvivingHead(step);
            motion.QueueHit(headFirst ? HangedReploidHitZone.Head : HangedReploidHitZone.Support);
            motion.QueueHit(headFirst ? HangedReploidHitZone.Support : HangedReploidHitZone.Head);
            motion.Advance(step == 8 ? 341 : 324, _ => CollisionData.NONE);
            Assert.Equal(step is 6 or 8 ? 4 : 8, motion.State);
            Assert.Equal(step is 6 or 8 ? step : 10, motion.Step);
        }
    }

    [Theory]
    [InlineData(963)]
    [InlineData(964)]
    public void FallingHeadProbesBeforeMovingAndDefersItsBurst(int y)
    {
        var motion = SurvivingHead(0, y);
        motion.QueueHit(HangedReploidHitZone.Support);
        motion.Advance(324, _ => CollisionData.NONE);
        Assert.Equal(10, motion.Step);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(HangedReploidHitZone.None,
            HangedReploid.SelectHitZone(Shot(y - 34), motion.Origin, motion.State, motion.Step));

        static CollisionData Platform(Vector point) => point.Y >= 960 ? CollisionData.SOLID : CollisionData.NONE;
        motion.Advance(324, Platform);
        Assert.Equal(HangedReploidEvents.None, motion.Events);
        Assert.Equal(y == 964 ? 12 : 10, motion.Step);
        Assert.Equal(new Vector(374, y == 964 ? 967 : 963.25), motion.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(y == 964 ? 0 : 64), motion.Velocity.Y);
        if (y == 963)
            return;

        motion.Advance(324, _ => throw new InvalidOperationException("Burst cannot probe terrain."));
        Assert.Equal(4, motion.State);
        Assert.Equal(12, motion.Step);
        Assert.Equal(HangedReploidEvents.Explosion, motion.Events);
        Assert.Equal(new Vector(374, 967), motion.ExplosionOrigin);
        var animation = (motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame);
        motion.Advance(324, _ => throw new InvalidOperationException("Retirement cannot probe terrain."));
        Assert.Equal(HangedReploidEvents.Destroy, motion.Events);
        Assert.Equal(animation, (motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(8)]
    public void HangedReploidHeadDrawsRowZeroAtBurstAndRetiresOnTheNextVisit(int step)
    {
        Prepare(typeof(HangedReploid));
        PrepareDropSheet(typeof(SmallHealthRecover));
        var player = Target();
        var actor = (HangedReploid) Spawn(typeof(HangedReploid));
        CompleteDiskSpawns();
        var motion = Assert.Single(engine.Entities.OfType<HangedReploidControl>()).Motion;
        void Tick()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }

        player.Origin = (51, 100);
        Tick();
        Tick();
        Assert.Equal(2, motion.State);
        motion.QueueHit(HangedReploidHitZone.Body);
        Tick();
        Assert.Equal(8, motion.State);
        player.Origin = (step == 8 ? 68 : 51, 100);
        for (int i = 0; i < 80 && motion.Step != step; i++)
            Tick();
        Assert.Equal(step, motion.Step);
        engine.RNG.UpdateSeed(0x00D0);
        int draws = 0;
        engine.RNG.Advanced += (_, _) =>
        {
            Assert.Equal(2, engine.Entities.OfType<X2EnemyExplosion>().Count());
            draws++;
        };
        motion.QueueHit(HangedReploidHitZone.Head);
        Tick();
        if (step == 0)
        {
            Assert.Equal(12, motion.Step);
            Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
            Assert.Empty(engine.Entities.OfType<Item>());
            Assert.Equal(0x00D0, engine.RNG.Value);
            Tick();
        }
        Assert.False(actor.MarkedToRemove);
        Assert.False(actor.Released);
        Assert.Equal(0, actor.Health.Floor());
        Assert.Equal(1, draws);
        Assert.Equal(0x02D2, engine.RNG.Value);
        var drop = Assert.IsType<SmallHealthRecover>(Assert.Single(engine.Entities.OfType<Item>()));
        Assert.Equal(actor.PixelOrigin, drop.Origin);
        Tick();
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(1, draws);
        Assert.Equal(2, engine.Entities.OfType<X2EnemyExplosion>().Count());
        Assert.Single(engine.Entities.OfType<Item>());
    }
}
