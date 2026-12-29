using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class IntroArmorShot : Weapon
    {
        public int Hits { get; private set; }
        public void Bind(Player player) => Shooter = player;
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Hits++;
        protected override Box GetHitbox() => new(-4, -4, 8, 8);
    }

    private IntroArmorShot PlaceIntroArmorShot(RoadAttackerPassenger actor, int dx)
    {
        foreach (var type in new[] { typeof(Weapon), typeof(IntroArmorShot) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<IntroArmorShot>().Target;
        shot.Bind(engine.Player);
        shot.Alive = true;
        shot.Origin = actor.Origin + new Vector(dx, -8);
        shot.Damage = 2;
        return shot;
    }

    private RoadAttackerPassenger PrepareIntroArmorScan(int health)
    {
        var actor = PrepareIntroArmorTarget();
        PrepareEnemyExplosion();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Player.AlignX1LogicClock(1);
        actor.Combat.Phase = 8; // Stationary preparation, so only recoil can move the armor.
        actor.Health = health;
        return actor;
    }

    [Theory]
    [InlineData(3, -1, 1, 512)]
    [InlineData(2, -1, 48, 512)]
    [InlineData(1, -1, 48, 256)]
    [InlineData(1, 1, 48, -256)]
    [InlineData(2, 1, 48, -512)]
    public void VileSurvivesTheWeaponScanAndRecoilsOnlyForHealthLost(int health, int dx, int remaining, int recoil)
    {
        var actor = PrepareIntroArmorScan(health);
        var combat = actor.Combat;
        var x = actor.Origin.X;
        var shot = PlaceIntroArmorShot(actor, dx);
        var carrier = new RoadAttackerCarrier();

        actor.AdvanceCombat(carrier, engine.Player, _ => 0);
        Assert.Equal(1, shot.Hits);
        shot.Damage = 0;
        for (int age = 0; age < 3; age++)
        {
            if (age != 0)
            {
                recoil -= System.Math.Sign(recoil) * 64;
                x += FixedSingle.FromSubpixels(recoil);
                actor.AdvanceCombat(carrier, engine.Player, _ => 0);
            }
            Assert.True(actor.Alive);
            Assert.False(actor.MarkedToRemove);
            Assert.Same(combat, actor.Combat);
            Assert.Equal(8, combat.Phase);
            Assert.Equal(remaining, actor.Health.Floor());
            Assert.Equal(recoil, combat.Recoil);
            Assert.Equal(x, actor.Origin.X);
            Assert.Equal(4 - age, actor.FlashCooldown);
        }
    }

    [Fact]
    public void VileAcceptsTheNextHitDuringTheFlashAfterTheHealthRewrite()
    {
        var actor = PrepareIntroArmorScan(1);
        var first = PlaceIntroArmorShot(actor, -1);
        var second = PlaceIntroArmorShot(actor, 1);
        var carrier = new RoadAttackerCarrier();
        actor.AdvanceCombat(carrier, engine.Player, _ => 0);
        Assert.Equal(1, first.Hits + second.Hits);
        Assert.Equal(48, actor.Health.Floor());
        (first.Hits == 1 ? first : second).Damage = 0;
        actor.AdvanceCombat(carrier, engine.Player, _ => 0);
        Assert.Equal(1, first.Hits);
        Assert.Equal(1, second.Hits);
        Assert.Equal(46, actor.Health.Floor());
        Assert.Equal(3, actor.FlashCooldown);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VileExplicitRemovalEndsTheCurrentWeaponPass(bool onRecovery)
    {
        var actor = PrepareIntroArmorScan(onRecovery ? 1 : 3);
        var shot = PlaceIntroArmorShot(actor, -1);
        if (onRecovery)
            actor.HealthChangedEvent += (source, hp) =>
            {
                if (hp == 48)
                    source.Kill();
            };
        else
            actor.TakeDamageEvent += (source, _, _) => source.Kill();
        var carrier = new RoadAttackerCarrier();

        actor.AdvanceCombat(carrier, engine.Player, _ => 0);
        Assert.True(actor.MarkedToRemove);
        Assert.Null(actor.Combat);
        actor.AdvanceCombat(carrier, engine.Player, _ => 0);
        Assert.Equal(1, shot.Hits);
    }

    [Theory]
    [InlineData(1, 48, 256)]
    [InlineData(7, 48, 1792)]
    [InlineData(16, 48, 1792)]
    [InlineData(17, 1, 1792)]
    public void VileRescueShotUsesTheSameEffectiveDamageAndStillStartsTheEscape(int health, int remaining, int recoil)
    {
        var actor = PrepareIntroArmorTarget();
        actor.Health = health;
        var combat = actor.Combat;
        combat.Position = new Vector(170, 414);
        combat.Phase = 0x1A;
        var rescue = new IntroRescueMotion(combat, (130, 417), 3, Vector.NULL_VECTOR);
        for (int tick = 0; tick < 300 && !rescue.HitThisUpdate; tick++)
            rescue.Advance(combat, _ => 0);
        Assert.True(rescue.HitThisUpdate);
        Assert.True(actor.SyncEscape(rescue));
        Assert.Equal(0x1C, combat.Phase);
        Assert.Equal(remaining, actor.Health.Floor());
        Assert.Equal(recoil, combat.Recoil);
        Assert.Equal(4, actor.FlashCooldown);
        rescue.Advance(combat, _ => 0);
        Assert.False(actor.SyncEscape(rescue));
        Assert.Equal(0x1C, combat.Phase);
        Assert.Equal(2, combat.Step);
        Assert.Equal(recoil - 64, combat.Recoil);
        Assert.Equal(3, actor.FlashCooldown);
    }

    [Fact]
    public void IntroCarrierRetainsTheSameMountedPassengerAfterADepletingHit()
    {
        var ram = CarrierRam(true);
        var carrier = PrepareCarrierImport(true);
        PreparePassenger();
        PrepareSupport();
        PrepareEnemyExplosion();
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        slots.Pool.RestoreVacantRecords(ram);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        for (int i = 0; i < 240 && !engine.Entities.OfType<RoadAttackerPassenger>().Any(); i++)
            AdvanceImportedCarrier(carrier);
        var actor = Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>());
        engine.spawnedEntities.Remove(actor);
        FinishSpawn(actor);
        Assert.True(slots.Pool.TryGetOwnedSlot(actor.Index, out var original));

        // Keep the admitted passenger and exercise the parked carrier's
        // own dispatch, independently of the touchdown terrain.
        carrier.Motion.Step = 14;
        var arrival = carrier.Motion.Passenger;
        arrival.Phase = 4;
        arrival.Position = actor.Origin = engine.Player.Origin + new Vector(64, -16);
        carrier.TrackEncounter(actor);
        actor.BeginCombat(arrival);
        var combat = actor.Combat;
        combat.Phase = 8;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Player.AlignX1LogicClock(1);
        actor.Health = 1;
        var shot = PlaceIntroArmorShot(actor, -1);
        AdvanceImportedCarrier(carrier);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(48, actor.Health.Floor());
        Assert.Equal(256, combat.Recoil);
        shot.Damage = 0;
        AdvanceImportedCarrier(carrier);
        Assert.False(carrier.MarkedToRemove);
        Assert.False(actor.MarkedToRemove);
        Assert.Same(combat, actor.Combat);
        Assert.Equal(192, combat.Recoil);
        Assert.True(slots.Pool.TryGetOwnedSlot(actor.Index, out var current));
        Assert.Equal(original.Address, current.Address);

        // Explicit teardown still releases the occupant normally.
        carrier.Kill();
        Assert.True(actor.MarkedToRemove);
        Assert.Null(actor.Combat);
    }
}
