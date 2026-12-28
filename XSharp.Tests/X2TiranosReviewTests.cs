using XSharp.Enemies.X2;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X2TiranosReviewTests
{
    private static CollisionData Tile(bool solid) => solid ? CollisionData.SOLID : CollisionData.NONE;
    private static CollisionData Floor(int x, int y) => Tile(y >= 192);

    private static TiranosMotion Land()
    {
        var motion = new TiranosMotion((100, 179), Direction.RIGHT);
        Assert.False(motion.Advance(null, Floor, 0));
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(100, 175.125), motion.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(384), 0), motion.Velocity);
        Assert.Equal(0, motion.Frame);
        return motion;
    }

    [Theory]
    [InlineData(0, 64)]
    [InlineData(64, 128)]
    public void PlacementLeavesTheFootAboveTheFloorAndCarriesTheSlotFraction(int initial, int landed)
    {
        static CollisionData Ground(int x, int y) => Tile(y >= 640);
        var motion = new TiranosMotion((768, 616 + FixedSingle.FromSubpixels(initial)), Direction.LEFT);
        for (int i = 0; i < 10; i++)
        {
            motion.Advance(null, Ground, 0);
            Assert.Equal(TiranosPhase.Fall, motion.Phase);
        }
        motion.Advance(null, Ground, 0);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(768, 623 + FixedSingle.FromSubpixels(landed)), motion.Origin);
        Assert.Equal(new Vector(-1.5, 0), motion.Velocity);
    }

    [Fact]
    public void OneEighthGravityDoesNotClampDownwardVelocityAtTheUpwardLimit()
    {
        var motion = new TiranosMotion((100, 100), Direction.LEFT);
        for (int tick = 1; tick <= 64; tick++)
        {
            motion.Advance(null, (_, _) => CollisionData.NONE, 0);
            Assert.Equal(FixedSingle.FromSubpixels(tick * 32), motion.Velocity.Y);
        }
        var before = motion.Origin;
        motion.Advance(null, (_, _) => CollisionData.NONE, 0);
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
        Assert.Equal(new Vector(near ? 101 : 101.5, 175.125), motion.Origin);
        Assert.Equal(near ? TiranosPhase.Stop : TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(1, motion.Frame);
    }

    [Theory]
    [InlineData(87)]
    [InlineData(113)]
    public void PlacementTestsTheCenterThenTheTwoThirteenPixelFeet(int supportedX)
    {
        var probes = new List<int>();
        var motion = new TiranosMotion((100, 176), Direction.RIGHT);
        motion.Advance(null, (x, y) =>
        {
            probes.Add(x);
            return Tile(y == 192 && x == supportedX);
        }, 0);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(100, 175.125), motion.Origin);
        Assert.Equal(supportedX == 87 ? new[] { 100, 87 } : new[] { 100, 87, 113 }, probes);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, -8)]
    [InlineData(true, 8)]
    public void PatrolClipsTheLeadingEdgeAndPreservesBothFractions(bool right, int offset)
    {
        // The leftward case follows the Gator Capsule body at Y=735.
        // $08:CF7D moves the probe out of the wall before the turn begins.
        int start = right ? 1106 : 1069;
        var motion = new TiranosMotion((start, 736), right ? Direction.RIGHT : Direction.LEFT);
        motion.Advance(null, (_, y) => Tile(y >= 752), 0);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        motion.Advance(null, (x, y) => Tile(y >= 752 || y == 735 + offset && (right ? x >= 1120 : x < 1056)), 0);
        Assert.Equal(TiranosPhase.Turn, motion.Phase);
        Assert.Equal(new Vector(start + 0.5, 735.125), motion.Origin);
        Assert.Equal(new Vector(right ? 1.5 : -1.5, 0), motion.Velocity);
    }

    [Fact]
    public void MissingSupportTurnsOnTheFinalPoseAndResumesAtTheOldSpeed()
    {
        var motion = Land();
        motion.Advance(null, (x, y) => Tile(x < 109 && y >= 192), 0);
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
    public void X2TiranosWatchUsesNonzeroMaterialAtTheSixPixelProbe()
    {
        var motion = Land();
        motion.Advance((132, 179), Floor, 0);
        motion.Advance((132, 179), (x, y) =>
            x == 107 && y == 199 ? CollisionData.TOP_LADDER : CollisionData.NONE, 0);
        Assert.Equal(TiranosPhase.Prepare, motion.Phase);
        Assert.False(CollisionData.TOP_LADDER.IsSolidBlock());
    }

    [Fact]
    public void LosingTheStandingProbeCancelsPreparationAndRestoresWalkingAfterLanding()
    {
        var motion = Land();
        motion.Advance((132, 179), Floor, 0);
        motion.Advance((132, 179), (_, _) => CollisionData.NONE, 0);
        Assert.Equal(TiranosPhase.Drop, motion.Phase);
        motion.Advance((132, 179), (_, _) => CollisionData.NONE, 0);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(32)), motion.Velocity);
        // $03:CA85 reuses the four-pixel depth enabled by the first
        // landing. The returned floor is already within that reach.
        motion.Advance((132, 179), Floor, 0);
        Assert.Equal(TiranosPhase.Resume, motion.Phase);
        Assert.Equal(new Vector(101, 175.5), motion.Origin);
        motion.Advance((132, 179), Floor, 0);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(384), 0), motion.Velocity);
    }

    [Fact]
    public void OnlyTheCenterFootAcceptsRampsAndTheLandingKeepsTheRecycledFraction()
    {
        var motion = new TiranosMotion((496, 1880.5), Direction.LEFT);
        static CollisionData Ramp(int x, int y) => y < 1904 ? CollisionData.NONE :
            (CollisionData)(x == 496 ? 8 : 12);
        for (int i = 1; i < 14; i++)
        {
            motion.Advance(null, Ramp, 0);
            Assert.Equal(TiranosPhase.Fall, motion.Phase);
        }
        motion.Advance(null, Ramp, 0);
        Assert.Equal(TiranosPhase.Patrol, motion.Phase);
        Assert.Equal(new Vector(496, 1891.625), motion.Origin);
    }

    [Theory]
    [InlineData(153, false)]
    [InlineData(154, true)]
    [InlineData(196, true)]
    [InlineData(197, false)]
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
