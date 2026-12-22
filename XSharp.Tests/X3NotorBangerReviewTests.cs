using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(1, true)]
    public void NotorBangerSmokeAndCannonUseIndependentSlots(int free, bool fullEffects)
    {
        var body = PrepareNotorBangerLaunch(80, 192);
        var pool = EnableX3ProjectileSlots(free);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (fullEffects)
            for (int i = 0; i < 40; i++) Assert.True(effects.TryAllocate(1000 + i, out _));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        TickNotorBanger(body);
        Assert.Equal(0x58, Assert.Single(cues).Command);
        Assert.Equal(0, pool.FreeCount);
        CompleteSpawns();
        if (fullEffects)
            Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        else
        {
            var puff = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
            var start = body.PixelOrigin + (16, -25);
            Assert.Equal(start, puff.Origin);
            for (int i = 0; i < 24; i++) TickNotorBanger(puff);
            Assert.Equal(start, puff.Origin);
            Assert.Equal(20, puff.CurrentAnimation.CurrentFrame);
            Assert.Equal(39, effects.FreeCount);
            TickNotorBanger(puff);
            Assert.Equal(40, effects.FreeCount);
        }
        if (free == 0)
        {
            Assert.Single(engine.Entities.OfType<ContentEnemy>());
            return;
        }
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        var id = Assert.IsAssignableFrom<INativeProjectileContact>(shot);
        Assert.Equal(2, id.NativeProjectileId);
        int sign = fullEffects ? -1 : 1;
        var origin = body.PixelOrigin + (16 * sign + 0.25, -24.25);
        Assert.Equal(-93, shot.ControllerPriority);
        TickNotorBanger(shot);
        Assert.False(shot.Visible);
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(new Vector(3 * sign, -3), shot.Velocity);
        TickNotorBanger(shot);
        Assert.True(shot.Visible);
        Assert.Equal(12, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(origin + (3 * sign, -2.75), shot.Origin);
    }

    [Fact]
    public void NotorBangerShotHidesOutsideDrawMarginButRetiresOnlyOutsideLifetimeMargin()
    {
        var body = PrepareNotorBangerLaunch(100);
        var pool = EnableX3ProjectileSlots(1);
        TickNotorBanger(body);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        TickNotorBanger(shot);
        var edge = engine.WorldCameraLeftTop + (317, 100);
        shot.Origin = edge;
        TickNotorBanger(shot);
        Assert.False(shot.Visible);
        Assert.Equal(edge + (3, -2.75), shot.Origin);
        TickNotorBanger(shot);
        Assert.Equal(edge + (3, -2.75), shot.Origin);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(0, pool.FreeCount);
        TickNotorBanger(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void NotorBangerShotUsesReceiver02AndDefersExplosionThenReleasesOnTheNextPass()
    {
        var body = PrepareNotorBangerLaunch(100);
        var pool = EnableX3ProjectileSlots(1);
        PrepareVictoroidEffects();
        TickNotorBanger(body);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        TickNotorBanger(shot);
        TickNotorBanger(shot);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.Equal((FixedSingle) 9, shot.ResolvePersistentWeaponDamage(new Receiver02Shot(
            XSharp.Engine.Content.OriginalGame.X3, 3, true), 1));
        body.Hurt(shot, 1);
        Assert.Empty(cues);
        Assert.False(shot.MarkedToRemove);
        TickNotorBanger(shot);
        Assert.Equal(0x23, Assert.Single(cues).Command);
        Assert.Equal(0, pool.FreeCount);
        TickNotorBanger(shot);
        Assert.Single(cues);
        Assert.Equal(1, pool.FreeCount);
    }

    private static void TickNotorBanger(Sprite actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private NotorBanger PrepareNotorBangerLaunch(int dx, int actorFraction = 0)
    {
        Prepare(typeof(NotorBanger));
        var shotType = typeof(NotorBanger).Assembly.GetType("XSharp.Enemies.X3.NotorBangerShot")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shotType.AssemblyQualifiedName!] =
            new PrecacheAction(shotType) { Called = true };
        Floor();
        var player = Target();
        var body = (NotorBanger) Spawn(typeof(NotorBanger));
        body.Origin = (100 + FixedSingle.FromSubpixels(actorFraction), 100);
        player.Origin = (100 + dx, 60);
        for (int i = 0; i < 120 && body.CurrentAnimation.CurrentFrame is not (8 or 10); i++)
            TickNotorBanger(body);
        Assert.True(body.CurrentAnimation.CurrentFrame is 8 or 10);
        Assert.Single(engine.Entities.OfType<ContentEnemy>());
        return body;
    }

    [Theory]
    [InlineData(-65, 0, Direction.LEFT, false)]
    [InlineData(-64, 0, Direction.LEFT, true)]
    [InlineData(-63, 0, Direction.LEFT, true)]
    [InlineData(0, 192, Direction.RIGHT, true)]
    [InlineData(63, 0, Direction.RIGHT, true)]
    [InlineData(64, 192, Direction.RIGHT, false)]
    [InlineData(64, 0, Direction.RIGHT, false)]
    public void X3NotorBangerAimsWithIntegerCoordinatesAndHalfOpenRange(int dx, int fraction, Direction facing, bool near)
    {
        var body = PrepareNotorBangerLaunch(dx, fraction);
        Assert.Equal(facing, body.Direction);
        Assert.Equal(near ? 10 : 8, body.CurrentAnimation.CurrentFrame);
        // The direction and distance were sampled in idle, before the windup.
        engine.Player.Origin = body.Origin + (facing == Direction.LEFT ? 96 : -96, -64);
        TickNotorBanger(body);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(facing, shot.Direction);
        int side = facing == Direction.RIGHT ? 1 : -1;
        var muzzle = body.Origin + (near ? 0 : 16 * side, near ? -30 : -25);
        Assert.Equal(muzzle, shot.Origin);
        TickNotorBanger(shot);
        var velocity = new Vector(FixedSingle.FromSubpixels(side * (near ? 160 : 768)),
            FixedSingle.FromSubpixels(64 - (near ? 1536 : 768)));
        Assert.Equal(velocity, shot.Velocity);
        Assert.Equal(muzzle + velocity, shot.Origin);
    }

    [Fact]
    public void X3NotorBangerSkipsFloorProbeOnlyOnTheShotUpdate()
    {
        var body = PrepareNotorBangerLaunch(80);
        body.Origin -= (0, 48);
        var unsupported = body.Origin;
        TickNotorBanger(body);
        Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        Assert.Equal(unsupported, body.Origin);
        Assert.Equal(8, body.CurrentAnimation.CurrentFrame);
        TickNotorBanger(body);
        Assert.Equal(7, body.CurrentAnimation.CurrentFrame);
        Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
    }

    [Theory]
    [InlineData(-65, 0, false)]
    [InlineData(-64, 0, true)]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, -65, false)]
    [InlineData(0, -64, true)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    public void X3NotorBangerShotChecksCameraBeforeMotionThenRetiresOnNextUpdate(int x, int y, bool inside)
    {
        var body = PrepareNotorBangerLaunch(80);
        TickNotorBanger(body);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        shot.NotifySpawn();
        shot.PostSpawn();
        engine.Camera.SetOrigin((384, 480), false);
        var start = new Vector(engine.Camera.Left + x, engine.Camera.Top + y);
        shot.Origin = start;
        TickNotorBanger(shot);
        Assert.False(shot.MarkedToRemove);
        if (inside)
        {
            Assert.Equal(start + new Vector(3, FixedSingle.FromSubpixels(-704)), shot.Origin);
            return;
        }
        Assert.Equal(start, shot.Origin);
        TickNotorBanger(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(start, shot.Origin);
    }
}
