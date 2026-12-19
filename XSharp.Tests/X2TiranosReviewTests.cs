using XSharp.Enemies.X2;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X2TiranosReviewTests
{
    private static bool Floor(int x, int y) => y >= 192;

    private static TiranosMotion Land()
    {
        var motion = new TiranosMotion((100, 179), Direction.RIGHT);
        Assert.False(motion.Advance(null, Floor, 0));
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(100, 179), motion.Origin.RoundToFloor());
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(384), 0), motion.Velocity);
        Assert.Equal(0, motion.Frame);
        return motion;
    }

    [Fact]
    public void OneEighthGravityDoesNotClampDownwardVelocityAtTheUpwardLimit()
    {
        var motion = new TiranosMotion((100, 100), Direction.LEFT);
        for (int tick = 1; tick <= 64; tick++)
        {
            motion.Advance(null, (_, _) => false, 0);
            Assert.Equal(FixedSingle.FromSubpixels(tick * 32), motion.Velocity.Y);
        }
        var before = motion.Origin;
        motion.Advance(null, (_, _) => false, 0);
        Assert.Equal(before + (0, FixedSingle.FromSubpixels(2080)), motion.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(2080)), motion.Velocity);
        Assert.Equal(TiranosPhase.Fall, motion.Phase);
    }

    [Theory]
    [InlineData(164, true)]
    [InlineData(165, false)]
    [InlineData(38, true)]
    [InlineData(37, false)]
    public void PatrolTestsStrictRangeAfterMovement(int playerX, bool near)
    {
        var motion = Land();
        motion.Advance((playerX, 179), Floor, 0);
        Assert.Equal(101, motion.Origin.X.Floor());
        Assert.Equal(near ? TiranosPhase.Stop : TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(1, motion.Frame);
    }

    [Fact]
    public void MissingSupportTurnsOnTheFinalPoseAndResumesAtTheOldSpeed()
    {
        var motion = Land();
        motion.Advance(null, (x, y) => x < 109 && y >= 192, 0);
        Assert.Equal(TiranosPhase.Turn, motion.Phase);
        Assert.Equal(0, motion.Frame);
        var stopped = motion.Origin;
        for (int i = 1; i <= 23; i++)
        {
            motion.Advance(null, Floor, 0);
            Assert.Equal(Direction.RIGHT, motion.Facing);
        }
        Assert.Equal(5, motion.Frame);
        motion.Advance(null, Floor, 0);
        Assert.Equal(Direction.LEFT, motion.Facing);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-384), 0), motion.Velocity);
        Assert.Equal(stopped, motion.Origin);
    }

    [Fact]
    public void LosingTheStandingProbeCancelsPreparationAndRestoresWalkingAfterLanding()
    {
        var motion = Land();
        motion.Advance((132, 179), Floor, 0);
        motion.Advance((132, 179), (_, _) => false, 0);
        Assert.Equal(TiranosPhase.Drop, motion.Phase);
        motion.Advance((132, 179), (_, _) => false, 0);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(32)), motion.Velocity);
        motion.Advance((132, 179), Floor, 0);
        Assert.Equal(TiranosPhase.Resume, motion.Phase);
        motion.Advance((132, 179), Floor, 0);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(384), 0), motion.Velocity);
    }

    [Theory]
    [InlineData(157, false)]
    [InlineData(158, true)]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void StoppedBodyRequiresVerticalSeparationBelowTwentyTwo(int playerY, bool attack)
    {
        var motion = Land();
        motion.Advance((132, playerY), Floor, 0);
        motion.Advance((132, playerY), Floor, 0);
        Assert.Equal(attack ? TiranosPhase.Prepare : TiranosPhase.Watch, motion.Phase);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(0, motion.Frame);
    }

    [Fact]
    public void TargetTurnIsTemporaryAndPatrolResumesInItsSavedDirection()
    {
        var motion = Land();
        motion.Advance((90, 150), Floor, 0);
        motion.Advance((90, 150), Floor, 0);
        Assert.Equal(TiranosPhase.FaceTarget, motion.Phase);
        for (int i = 0; i < 24; i++)
            motion.Advance((90, 150), Floor, 0);
        Assert.Equal(TiranosPhase.Watch, motion.Phase);
        Assert.Equal(Direction.LEFT, motion.Facing);
        motion.Advance((37, 150), Floor, 0);
        Assert.Equal(TiranosPhase.Resume, motion.Phase);
        for (int i = 0; i < 24; i++)
            motion.Advance((37, 150), Floor, 0);
        Assert.Equal(Direction.RIGHT, motion.Facing);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(384), 0), motion.Velocity);
    }

    [Fact]
    public void ShotRequestsFollowTheTwoTerminalPoseFlagsAndRespectTheOwnerLimit()
    {
        var motion = Land();
        var requests = new List<int>();
        for (int tick = 2; tick <= 61; tick++)
        {
            if (motion.Advance((132, 179), Floor, 0))
                requests.Add(tick);
            if (tick == 4) Assert.Equal(11, motion.Frame);
            if (tick == 24) Assert.Equal(0, motion.Frame);
            if (tick == 25) Assert.Equal(6, motion.Frame);
        }
        Assert.Equal(new[] { 25, 37, 49 }, requests);
        Assert.Equal(TiranosPhase.Watch, motion.Phase);

        motion = Land();
        for (int tick = 2; tick <= 30; tick++)
            Assert.False(motion.Advance((132, 179), Floor, 3));
        Assert.True(motion.Advance((132, 179), Floor, 2));
        Assert.Equal(6, motion.Frame);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(64, true)]
    [InlineData(128, false)]
    [InlineData(192, true)]
    public void TiranosImportsHorizontalFacingIndependentlyOfTheOtherPlacementBits(int placement, bool right)
    {
        var definition = Prepare(typeof(Tiranos));
        var body = (Tiranos) ContentEnemyRegistration.Create(engine, definition, (ushort) placement, (100, 100));
        Assert.Equal(right, body.StartFacingRight);
        Assert.Equal((ushort) 0, body.Subtype);
    }

    [Fact]
    public void TiranosCountsPendingShotsAndReusesTheSlotOfARemovedProjectile()
    {
        Prepare(typeof(Tiranos));
        var body = (Tiranos) Spawn(typeof(Tiranos));
        var fire = typeof(ContentEnemy).GetMethod("Fire",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        for (int i = 0; i < 4; i++)
            fire.Invoke(body, [new Vector(200, 100)]);
        var initial = engine.Entities.OfType<TiranosProjectile>().ToArray();
        Assert.Equal(3, initial.Length);
        var first = initial[0];
        first.NotifySpawn();
        first.PostSpawn();
        Assert.Equal(new Vector(-3, 0), first.Velocity);
        first.Kill();
        fire.Invoke(body, [new Vector(200, 100)]);
        Assert.Equal(3, engine.Entities.OfType<TiranosProjectile>().Count(shot => !shot.MarkedToRemove));
    }

    [Fact]
    public void TiranosLandsAndLaunchesAHorizontalShotThatExpiresOnItsOwnTimer()
    {
        var definition = Prepare(typeof(Tiranos));
        Floor();
        var player = Target();
        player.Origin = (132, 179);
        var body = (Tiranos) Spawn(typeof(Tiranos));
        Assert.False(body.UsesGenericController);
        Assert.Equal(10, definition.Profile.Health);
        Assert.Equal(2, definition.Profile.Damage);
        for (int tick = 0; tick < 120 && !engine.Entities.OfType<TiranosProjectile>().Any(); tick++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        var shot = Assert.Single(engine.Entities.OfType<TiranosProjectile>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Same(body, shot.Source.Target);
        Assert.Equal(body.Origin.RoundToFloor() + (0, 2), shot.Origin);
        Assert.Equal(new Vector(3, 0), shot.Velocity);
        Assert.Equal(0x1C, shot.NativeProjectileId);
        Assert.Equal((FixedSingle) 2, shot.ContactDamage);
        var start = shot.Origin;
        for (int tick = 1; tick <= 59; tick++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(start + (3 * tick, 0), shot.Origin);
            Assert.Equal(tick == 59, shot.MarkedToRemove);
        }
    }
}
