using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RideroidGReviewTests
{
    private static readonly Vector Origin = new(100, 100);

    [Theory]
    [InlineData(3, false)]
    [InlineData(4, true)]
    [InlineData(195, true)]
    [InlineData(196, false)]
    public void PilotChecksTheAsymmetricApproachBandBeforeCountingDown(int playerX, bool near)
    {
        var motion = new RideroidGMotion(false, false);
        void Tick() => motion.Advance(Origin, new Vector(playerX, 100), 3, false, true, false, false, false, () => 1);
        Tick();
        Assert.Equal(56, motion.Animation.Frame);
        Assert.Equal(near ? 60 : 0, motion.Timer);
        for (int i = 0; i < 59; i++)
            Tick();
        Assert.Equal(RideroidAction.Wait, motion.Action);
        Assert.Equal(near ? 1 : 0, motion.Timer);
        Tick();
        Assert.Equal(near ? RideroidAction.Board : RideroidAction.Wait, motion.Action);
        if (!near)
            return;
        Tick();
        Assert.Equal(59, motion.Animation.Frame);
        Assert.Equal(new Vector(1, FixedSingle.FromSubpixels(-0x4C0)), motion.Delta);
    }

    [Fact]
    public void WoundedPilotJumpsLeftAndOnlyBoardsOnALaterFloorContact()
    {
        var motion = new RideroidGMotion(false, true);
        void Tick(bool floor) => motion.Advance(Origin, Origin, 2, false, floor, false, false, false, () => 1);
        Tick(true);
        Assert.Equal(RideroidAction.Board, motion.Action);
        Tick(true);
        Assert.False(motion.Mounted);
        Assert.Equal(Direction.LEFT, motion.Facing);
        Assert.Equal(new Vector(-1, FixedSingle.FromSubpixels(-0x4C0)), motion.Delta);
        Tick(false);
        Assert.False(motion.Mounted);
        Tick(true);
        Assert.True(motion.Mounted);
        Assert.Equal(RideroidAction.Enter, motion.Action);
        Assert.Equal(new Vector(0, -8), motion.Delta);
        Tick(true);
        Assert.Equal(Direction.RIGHT, motion.Facing);
        Assert.Equal(26, motion.Animation.Frame);
    }

    [Fact]
    public void ArmorClaimOverridesBoardingAndTheSingleFrameMarkerControlsEachShot()
    {
        var motion = new RideroidGMotion(false, true);
        void Tick() => motion.Advance(Origin, new Vector(60, 100), 2, true, true, false, false, false, () => 1);
        Tick();
        Assert.Equal(RideroidAction.Shoot, motion.Action);
        var releases = new List<int>();
        for (int update = 1; update <= 119; update++)
        {
            Tick();
            if (motion.Fire)
                releases.Add(update);
            if (update == 18)
                Assert.Equal(0x40, motion.Animation.Flags);
            if (update == 19)
                Assert.Equal(58, motion.Animation.Frame);
            if (update == 40)
            {
                Assert.Equal(60, motion.Timer);
                Assert.Equal(56, motion.Animation.Frame);
            }
        }
        Assert.Equal(new[] { 19, 118 }, releases);
        Assert.Equal(Direction.LEFT, motion.Facing);
        Assert.False(motion.Mounted);
    }

    [Theory]
    [InlineData(153, 8)]
    [InlineData(154, 10)]
    [InlineData(212, 10)]
    [InlineData(213, 16)]
    public void WalkChecksReachAndDashAgainstTheMovedIntegerX(int target, int nextAction)
    {
        var motion = new RideroidGMotion(true, false);
        void Tick() => motion.Advance(Origin, new Vector(target, 100), 48, false, true, false, false, false, () => 1);
        Tick();
        Assert.Equal(RideroidAction.Walk, motion.Action);
        Tick();
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x178), 0), motion.Delta);
        Assert.Equal(nextAction, (int) motion.Action);
        if (motion.Action != RideroidAction.Dash)
            return;
        Tick();
        Assert.Equal(63, motion.Timer);
        Assert.Equal(new Vector(4, 0), motion.Delta);
        Assert.Equal(0x30, motion.Cue);
    }

    [Fact]
    public void FistReachTracksTheThreeDamageWindowsAndEndsBeforeRecovery()
    {
        var motion = new RideroidGMotion(true, false);
        void Tick() => motion.Advance(Origin, new Vector(126, 100), 48, false, true, false, false, false, () => 1);
        Tick();
        Tick();
        Assert.Equal(RideroidAction.Punch, motion.Action);
        Assert.Equal(2, motion.ContactDamage);
        for (int i = 0; i < 18; i++)
        {
            Tick();
            Assert.Equal(3, motion.ContactDamage);
            Assert.Equal(i < 3 ? 6 : i < 6 ? 35 : i < 12 ? 37 : 0, motion.FistOffset);
        }
        Assert.Equal(0, motion.Animation.Frame);
        Tick();
        Assert.Equal(RideroidAction.Pause, motion.Action);
    }

    [Fact]
    public void ZeroPauseRollWrapsAndAnAirPunchResumesFlightWithoutASecondImpulse()
    {
        var pause = new RideroidGMotion(true, false);
        pause.Advance(Origin, Origin, 48, false, true, false, false, false, () => 0);
        Assert.Equal(255, pause.Timer);
        Assert.Equal(RideroidAction.Pause, pause.Action);

        var motion = new RideroidGMotion(true, false);
        void Tick() => motion.Advance(Origin, new Vector(120, 76), 48, false, motion.Age < 2,
            false, false, false, () => 1);
        Tick();
        Tick();
        Tick();
        Assert.Equal(RideroidAction.AirPunch, motion.Action);
        Assert.Equal(Vector.NULL_VECTOR, motion.Delta);
        for (int i = 0; i < 18; i++)
            Tick();
        Assert.Equal(12, motion.Animation.Frame);
        Tick();
        Assert.Equal(RideroidAction.Fall, motion.Action);
        Tick();
        Assert.Equal(FixedSingle.FromSubpixels(-0x93), motion.Delta.Y);
        Assert.Equal(0, motion.Cue);
    }

    [Fact]
    public void AHighTargetForcesTheJumpAndTheCeilingStartsTheFall()
    {
        var motion = new RideroidGMotion(true, false);
        void Tick(bool floor, bool ceiling) => motion.Advance(Origin, new Vector(170, 76), 48, false,
            floor, ceiling, false, false, () => 1);
        Tick(true, false);
        Tick(true, false);
        Assert.Equal(RideroidAction.Jump, motion.Action);
        Tick(true, false);
        Assert.Equal(0x31, motion.Cue);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x178), FixedSingle.FromSubpixels(-0x513)), motion.Delta);
        Tick(false, true);
        Assert.Equal(RideroidAction.Fall, motion.Action);
        Tick(true, false);
        Assert.Equal(RideroidAction.Land, motion.Action);
        Tick(true, false);
        Assert.Equal(0x32, motion.Cue);
        Assert.Equal(13, motion.Animation.Frame);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 30)]
    public void X2RideroidGReviewLethalDamageWaitsForTheFinalExplosion(bool mounted, int delay)
    {
        Prepare(typeof(RideroidG));
        var explosion = new MemorySheet();
        explosion.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        var body = (RideroidG) engine.Entities.Create(typeof(RideroidG), new
        {
            Origin = new Vector(100, 100),
            StartsMounted = mounted
        }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(mounted ? 48 : 3, body.Health.Floor());
        Assert.Equal(mounted ? 84 : 100, body.Origin.Y.Floor());
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        body.Health = 0;
        for (int i = 0; i <= delay; i++)
        {
            Assert.False(body.MarkedToRemove);
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }

    [Fact]
    public void X2RideroidGReviewEmitsOnlyAfterArmorClaimAndScriptWindup()
    {
        Prepare(typeof(RideroidG));
        Prepare(typeof(RideroidBullet));
        var type = typeof(RideroidBullet);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        var body = (RideroidG) Spawn(typeof(RideroidG));
        Assert.False(body.UsesGenericController);
        Assert.Equal(3, body.Health.Floor());
        player.Origin = body.Origin + (40, 0);
        body.ArmorOccupied = true;
        void Tick()
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        for (int i = 0; i < 19; i++)
            Tick();
        Assert.Empty(engine.Entities.OfType<RideroidBullet>());
        Tick();
        var shot = Assert.Single(engine.Entities.OfType<RideroidBullet>());
        Assert.Equal(body.Origin + (19, -6), shot.Origin);
        Assert.Equal(Direction.RIGHT, shot.Facing);
        Tick();
        Assert.Single(engine.Entities.OfType<RideroidBullet>());
    }
}
