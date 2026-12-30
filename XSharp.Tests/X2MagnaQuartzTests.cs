using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Box QuartzApproach = new(2560, 768, 1024, 224);
    private static readonly Box QuartzRoom = new(2816, 768, 256, 224);

    private MagnaQuartz EnterQuartz(int x = 2864, int cameraX = 2816, bool useBanks = false)
    {
        PrepareX2CameraPool(true);
        if (!useBanks)
        {
            PrepareFacingSprite<MagnaQuartz>(MagnaQuartz.SheetName, "Original", 25);
            PrepareFacingSprite<X2EnemyDebris>(MagnaQuartz.Chips, "Original", 25);
        }
        foreach (var type in new[] { typeof(QuartzSatellite), typeof(QuartzShot), typeof(QuartzTrail), typeof(QuartzProbe) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        PrepareEnemyExplosion();
        PrepareDropSheet(typeof(SmallHealthRecover));
        X2EncounterTerrain("06", QuartzRoom);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = QuartzApproach;
        engine.StageSize = (256, 224);
        engine.Camera.SetOrigin((cameraX + 128, 896), false);
        Target().Origin = (x, 932);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x53, engine, 0, (2992, 908), out var placed));
        var body = Assert.IsType<MagnaQuartz>(placed);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        engine.CompleteGameplaySpawns();
        return body;
    }

    private MagnaQuartz StartQuartz()
    {
        var actor = EnterQuartz();
        StepCrystalRoom(actor, 3);
        Assert.Equal(QuartzPhase.Active, actor.Phase);
        Assert.Equal(3, actor.ContactDamage.Floor());
        Assert.True(actor.AcceptShots);
        Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        return actor;
    }

    [Fact]
    public void MagnaQuartzWaitsForResourceReleaseThePlayerGateAndExactCameraConvergence()
    {
        var actor = EnterQuartz(2865, 2815);
        var loader = new Mock<IX2ObjectGraphicsTask>();
        engine.X2ObjectGraphicsTask = loader.Object;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        loader.Setup(t => t.IsActive(6)).Returns(true);
        StepCrystalRoom(actor);
        Assert.Equal(QuartzPhase.Load, actor.Phase);
        Assert.False(actor.Visible);
        loader.Setup(t => t.IsActive(6)).Returns(false);
        StepCrystalRoom(actor);
        Assert.Equal(QuartzPhase.Approach, actor.Phase);
        Assert.Equal(QuartzApproach, engine.CameraConstraintsBox);
        Assert.True(actor.Visible);
        Assert.Equal(20, actor.Health.Floor());
        Assert.False(actor.AcceptShots);
        engine.Player.Origin -= (1, 0);
        StepCrystalRoom(actor);
        Assert.Equal(QuartzRoom, engine.CameraConstraintsBox);
        Assert.Equal(QuartzPhase.Camera, actor.Phase);
        StepCrystalRoom(actor);
        Assert.Equal(QuartzPhase.Camera, actor.Phase);
        engine.Camera.SetOrigin((2945, 896), false);
        StepCrystalRoom(actor);
        Assert.Equal(QuartzPhase.Camera, actor.Phase);
        engine.Camera.SetOrigin((2944, 896), false);
        StepCrystalRoom(actor);
        Assert.Equal(QuartzPhase.Opening, actor.Phase);
        Assert.Empty(engine.Entities.OfType<QuartzSatellite>());
        StepCrystalRoom(actor);
        Assert.Equal(QuartzPhase.Active, actor.Phase);
        Assert.Equal(1279, actor.NextAttack);
        Assert.Equal(new Vector(2994.79296875, 910.828125), Assert.Single(engine.Entities.OfType<QuartzSatellite>()).Origin);
        Assert.False(engine.Player.InputLocked);
        actor.Kill();
        Assert.Equal(QuartzApproach, engine.CameraConstraintsBox);
        Assert.True(Assert.Single(engine.Entities.OfType<QuartzSatellite>()).MarkedToRemove);
    }

    [Fact]
    public void MagnaQuartzSweepsFiresFromTheLastHeadingAndLeavesStationaryTrails()
    {
        StartQuartz();
        var satellite = Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        Assert.Equal(2, satellite.ContactDamage.Floor());
        Assert.True(satellite.ReflectShots);
        StepCrystalRoom(satellite, 2);
        Assert.Equal(new Vector(3001.38671875, 915.265625), satellite.Origin);
        StepCrystalRoom(satellite, 72);
        Assert.Equal(QuartzFlight.Sweep, satellite.Phase);
        Assert.Equal(10, satellite.Heading);
        Assert.Equal(new Vector(2903.41015625, 847.26171875), satellite.Origin);
        StepCrystalRoom(satellite);
        Assert.Equal(QuartzFlight.Fire, satellite.Phase);
        Assert.Empty(engine.Entities.OfType<QuartzShot>());
        StepCrystalRoom(satellite);
        Assert.Equal(QuartzFlight.Hold, satellite.Phase);
        Assert.Equal(new Vector(2901.87890625, 850.9375), satellite.Origin);
        var shot = Assert.Single(engine.Entities.OfType<QuartzShot>());
        var muzzle = new Vector(2900, 856);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(0, shot.ContactDamage.Floor());
        StepCrystalRoom(shot, 20);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(0, shot.ContactsLeft);
        StepCrystalRoom(shot);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(4, shot.ContactsLeft);
        Assert.Equal(8, shot.CurrentAnimation.CurrentFrame);
        StepCrystalRoom(shot);
        Assert.Equal(muzzle + QuartzSatellite.VelocityForDirection(10), shot.Origin);
        Assert.Equal(2, shot.ContactDamage.Floor());
        var echo = Assert.Single(engine.Entities.OfType<QuartzTrail>(), t => t.Origin == muzzle);
        Assert.False(echo.CheckTouchingEntities);
        StepCrystalRoom(echo, 3);
        Assert.Equal(muzzle, echo.Origin);
        Assert.False(echo.MarkedToRemove);
        StepCrystalRoom(echo);
        Assert.True(echo.MarkedToRemove);
        StepCrystalRoom(satellite, 47);
        Assert.Equal(QuartzFlight.Hold, satellite.Phase);
        StepCrystalRoom(satellite);
        Assert.Equal(QuartzFlight.Travel, satellite.Phase);
        Assert.InRange(satellite.Waypoint.X.Floor() - engine.Camera.Left.Floor(), 16, 175);
        Assert.InRange(satellite.Waypoint.Y.Floor() - engine.Camera.Top.Floor(), 16, 111);
        for (int i = 0; i < 100 && satellite.Phase == QuartzFlight.Travel; i++) StepCrystalRoom(satellite);
        Assert.Equal(QuartzFlight.Hold, satellite.Phase);
        Assert.Equal(2, engine.Entities.OfType<QuartzShot>().Count());
    }

    [Fact]
    public void MagnaQuartzShotRetiresOnTheFourthContactAfterEmittingTheLastEcho()
    {
        StartQuartz();
        var satellite = Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        StepCrystalRoom(satellite, 76);
        var shot = Assert.Single(engine.Entities.OfType<QuartzShot>());
        StepCrystalRoom(shot, 21);
        int echoes = engine.Entities.OfType<QuartzTrail>().Count();
        for (int i = 0; i < 4; i++)
        {
            shot.Origin = (2896, i % 2 == 0 ? 954 : 789);
            var incoming = shot.Velocity;
            var point = shot.PixelOrigin;
            StepCrystalRoom(shot);
            Assert.Equal(3 - i, shot.ContactsLeft);
            Assert.Equal(new Vector(incoming.X, -incoming.Y), shot.Velocity);
            Assert.Equal(i == 3, shot.MarkedToRemove);
            Assert.Equal(++echoes, engine.Entities.OfType<QuartzTrail>().Count());
            Assert.Equal(point, engine.Entities.OfType<QuartzTrail>().Last().Origin);
        }
    }

    [Fact]
    public void MagnaQuartzFullProjectilePoolDoesNotDelayTheNextWaypoint()
    {
        StartQuartz();
        var satellite = Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        IX2ProjectileSlotSource slots = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        for (int i = 0; i < 8; i++) Assert.True(slots.ReserveProjectile(new Scriver { Index = 700 + i }, out _));
        StepCrystalRoom(satellite, 76);
        Assert.Empty(engine.Entities.OfType<QuartzShot>());
        Assert.Equal(QuartzFlight.Hold, satellite.Phase);
        StepCrystalRoom(satellite, 48);
        Assert.Equal(QuartzFlight.Travel, satellite.Phase);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MagnaQuartzMakesTwoIndependentAllocationAttemptsAndNeverRetries(bool full)
    {
        var actor = EnterQuartz();
        var pool = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        if (full)
            for (int i = 0; i < 14; i++) Assert.True(pool.AllocateLinkedEnemy(new Scriver { Index = 600 + i }, out _));
        StepCrystalRoom(actor, 1281);
        Assert.Equal(1, actor.NextAttack);
        Assert.Equal(full ? 0 : 1, engine.Entities.OfType<QuartzSatellite>().Count());
        StepCrystalRoom(actor);
        Assert.Equal(0, actor.NextAttack);
        Assert.Equal(full ? 0 : 2, engine.Entities.OfType<QuartzSatellite>().Count());
        StepCrystalRoom(actor, 8);
        Assert.Equal(0, actor.NextAttack);
        Assert.Equal(full ? 0 : 2, engine.Entities.OfType<QuartzSatellite>().Count());
        actor.Kill();
        Assert.Equal(QuartzApproach, engine.CameraConstraintsBox);
    }

    private sealed class QuartzProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage => true;
        internal int Reflections { get; private set; }
        public override void Reflect() => Reflections++;
        protected override void OnHit(Enemy enemy, FixedSingle damage) { }
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
    }

    [Fact]
    public void MagnaQuartzChecksTheTwoReceiversResistanceAndStrictCrackThreshold()
    {
        var body = StartQuartz();
        var probe = engine.Entities.Create<QuartzProbe>().Target;
        probe.Alive = true;
        probe.Damage = 1;
        probe.NativeWeaponIndex = 3;
        probe.Origin = body.PixelOrigin + (16, 0);
        probe.Hit(body);
        Assert.Equal(20, body.Health.Floor());
        probe.NativeWeaponIndex = 7;
        probe.Hit(body);
        Assert.Equal(1, probe.Reflections);
        probe.NativeWeaponIndex = 26;
        probe.Hit(body);
        Assert.Equal(15, body.Health.Floor());
        Assert.Equal(29, body.HitTicks);
        Assert.Equal(QuartzPhase.Reaction, body.Phase);
        probe.Hit(body);
        Assert.Equal(15, body.Health.Floor());
        StepCrystalRoom(body, 29);
        Assert.Equal(0, body.HitTicks);
        probe.Hit(body);
        Assert.Equal(10, body.Health.Floor());
        CrystalMap((2992, 896), 109);
        StepCrystalRoom(body, 32);
        Assert.Equal(QuartzPhase.Active, body.Phase);
        probe.NativeWeaponIndex = 3;
        probe.Origin = body.PixelOrigin + (0, -4);
        probe.Hit(body);
        Assert.Equal(8, body.Health.Floor());
        Assert.Equal(59, body.HitTicks);
        CrystalMap((2992, 896), 127);
        Assert.Equal(9, engine.Entities.OfType<X2EnemyDebris>().Count());
        probe.NativeWeaponIndex = 29;
        probe.Hit(body);
        Assert.Equal(7, body.Health.Floor());
        Assert.Equal(9, engine.Entities.OfType<X2EnemyDebris>().Count());
    }

    [Fact]
    public void MagnaQuartzReleasesTheRoomAndTheWaitingSatelliteOnlyAfterTheLastBlink()
    {
        var body = StartQuartz();
        var satellite = Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(600 + i, out _));
        body.Break();
        Assert.Equal(QuartzPhase.Defeat, body.Phase);
        Assert.Equal(0, satellite.Signal);
        CrystalMap((2992, 896), 127);
        StepCrystalRoom(body);
        Assert.Equal(1, satellite.Signal);
        StepCrystalRoom(satellite, 2);
        Assert.Equal(QuartzFlight.Wait, satellite.Phase);
        StepCrystalRoom(body, 119);
        Assert.Equal(QuartzPhase.Clear, body.Phase);
        Assert.Equal(QuartzRoom, engine.CameraConstraintsBox);
        Assert.Equal(1, satellite.Signal);
        engine.RNG.UpdateSeed(0);
        StepCrystalRoom(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(2, satellite.Signal);
        Assert.Equal(new Box(2816, 768, 768, 224), engine.CameraConstraintsBox);
        Assert.Single(engine.Entities.OfType<SmallHealthRecover>());
        for (int y = 848; y <= 944; y += 16)
        for (int x = 2960; x <= 3008; x += 16) CrystalMap((x, y), 0);
        var hover = satellite.Origin;
        StepCrystalRoom(satellite);
        Assert.Equal(QuartzFlight.Fall, satellite.Phase);
        Assert.Equal(hover, satellite.Origin);
        for (int i = 0; i < 60 && !satellite.MarkedToRemove; i++) StepCrystalRoom(satellite);
        Assert.True(satellite.MarkedToRemove);
    }
}
