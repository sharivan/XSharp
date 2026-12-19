using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Ball = XSharp.Enemies.X1.BallDeVoux;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Ball PlaceIntroBall(byte form)
    {
        Prepare(typeof(Ball));
        Floor();
        Target().NoClip = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var ball = engine.Entities.Create<Ball>().Target;
        ball.Subtype = form;
        ball.Origin = (192.75, 160.78125);
        ball.SpawnOnCameraColumn = true;
        ball.Spawn();
        ball.CreateResources();
        ball.NotifySpawn();
        ball.PostSpawn();
        ball.KillOnOffscreen = false;
        return ball;
    }

    private static void StepBall(Ball ball)
    {
        ball.PreThink();
        ball.DoFrame();
        ball.PostThink();
    }

    [Fact]
    public void PlacedBallDispatchesSetupBeforeItsFirstMovementAndFrameTransition()
    {
        // X1 USA 1.1, second Bee recording, $0E68. Relocate the floor to Y=192.
        var ball = PlaceIntroBall(0x80);
        var start = ball.Origin;
        StepBall(ball);
        Assert.Equal(start, ball.Origin);
        Assert.Equal(Vector.NULL_VECTOR, ball.Velocity);
        Assert.Equal(6, ball.Motion.Mode);
        Assert.Equal(12, ball.Motion.Animation.Remaining);
        Assert.Equal(0, ball.CurrentAnimation.CurrentFrame);

        for (int i = 1; i <= 11; i++)
        {
            StepBall(ball);
            Assert.Equal(start - (7, 10), ball.Origin);
            Assert.Equal(new Vector(-7, 0), ball.Velocity);
            Assert.Equal(12 - i, ball.Motion.Animation.Remaining);
            Assert.Equal(0, ball.CurrentAnimation.CurrentFrame);
        }
        StepBall(ball);
        Assert.Equal(start - (13, 10), ball.Origin);
        Assert.Equal(new Vector(-6, 0), ball.Velocity);
        Assert.Equal(12, ball.Motion.Animation.Remaining);
        Assert.Equal(1, ball.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void PlacedFallingBallWaitsForTheFirstFallDispatchToApplyGravity()
    {
        var ball = PlaceIntroBall(0);
        var start = ball.Origin;
        StepBall(ball);
        Assert.Equal(2, ball.Motion.Mode);
        Assert.Equal(start, ball.Origin);
        Assert.Equal(0, ball.Motion.Upward);
        StepBall(ball);
        Assert.Equal(start + (0, 0.1875), ball.Origin);
        Assert.Equal(-48, ball.Motion.Upward);
    }

    [Fact]
    public void PlacedBallTestsTheUpdatedWeaponAfterPreviousViewportSubmission()
    {
        var ball = PlaceIntroBall(0x80);
        PrepareEnemyExplosion();
        var probe = typeof(BallContactProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[probe.AssemblyQualifiedName!] =
            new PrecacheAction(probe) { Called = true };
        var shot = engine.Entities.Create<BallContactProbe>().Target;
        shot.Arm(engine.Player);
        shot.Origin = ball.Origin;
        StepBall(ball);
        Assert.Equal(4, ball.Health.Floor());
        Assert.Equal(0, shot.Hits);

        shot.Origin = (32, 16);
        for (int i = 0; i < 12; i++)
            StepBall(ball);

        // The second placement loses two HP to each of two normal shots.
        shot.Origin = ball.Origin - (13.5, 0);
        StepBall(ball);
        Assert.Equal(4, ball.Health.Floor());
        shot.Origin += (6.25, 0);
        StepBall(ball);
        Assert.Equal(2, ball.Health.Floor());
        Assert.Equal(1, shot.Hits);

        shot.Origin = ball.Origin + (-34, 6);
        for (int i = 0; i < 4; i++)
        {
            StepBall(ball);
            Assert.False(ball.MarkedToRemove);
            shot.Origin += (6.25, 0);
        }
        // $84:A384 draws $94 from this seed. One update later the draw
        // would be $A2, spawning a spurious small health recovery.
        engine.RNG.UpdateSeed(0x8FE5);
        StepBall(ball);
        Assert.True(ball.MarkedToRemove);
        Assert.Equal(2, shot.Hits);
        Assert.Equal(0xAF94, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<Item>());
    }

    private sealed class BallContactProbe : Weapon, INativeWeaponAttack
    {
        public int Hits { get; private set; }
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => 0;

        internal void Arm(Player player)
        {
            Shooter = player;
            Damage = 1;
            Alive = true;
        }

        protected override Box GetHitbox() => new(-2, -2, 4, 4);
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Hits++;
    }
}
