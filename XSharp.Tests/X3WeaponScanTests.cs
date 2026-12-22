using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // The X3 buster tests the current receiver box directly, including its edges.
    private sealed class TrackProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex { get; set; }
        public List<TrackProbe> Reflections { get; set; } = null!;

        internal void Arm(Player player, Vector position)
        {
            Shooter = player;
            Origin = position;
            Damage = 1;
            Alive = true;
        }

        protected override Box GetHitbox() => new(-1, -1, 2, 2);
        public override bool CanHit(Enemy enemy) => Damage > 0 && X3BusterControl.Intersects(Hitbox, enemy.Hitbox);
        public override void Reflect()
        {
            Reflections.Add(this);
            Damage = 0;
        }
    }

    private TrackProbe ArmTrackProbe(List<TrackProbe> log, Vector origin, byte column = 0)
    {
        var type = typeof(TrackProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<TrackProbe>().Target;
        shot.Reflections = log;
        shot.NativeWeaponIndex = column;
        shot.Arm(engine.Player, origin);
        return shot;
    }

    [Fact]
    public void HellCrusherTracksScanEachEndSeparatelyInDescriptorOrder()
    {
        var (body, tracks, _) = PrepareTrackRush();
        var log = new List<TrackProbe>();
        var center = body.BasePosition;
        var gap = ArmTrackProbe(log, center - (0, 2));
        var rear = ArmTrackProbe(log, center + (36, -2));
        var front = ArmTrackProbe(log, center + (-32, -12));
        var next = ArmTrackProbe(log, center + (-30, -10));
        StepGansekiCarrier(tracks);
        Assert.Equal(new[] { front, rear }, log);
        Assert.Equal(2, tracks.HitboxPartCount);
        Assert.Equal(94, tracks.Hitbox.Width.Floor());
        StepGansekiCarrier(tracks);
        Assert.Equal(new[] { front, rear, next }, log);
        Assert.Equal(1, gap.Damage.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3WeaponScanKeepsExtraShotsAfterNumberedSlotsWithoutCreatingAPool(bool numbered)
    {
        var body = PrepareHellCrusher();
        Assert.Null(SnesObjectPoolController.FindX3PlayerWeapons(engine));
        for (int i = 0; i < 10; i++)
            ArmNotorProbe(body.Hitbox.Center + (240, 0));
        var custom = ArmNotorProbe(body.Hitbox.Center);
        var other = ArmNotorProbe(body.Hitbox.Center);
        if (numbered)
            Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(other.Index, 8, out _));

        StepGansekiCarrier(body);
        Assert.Equal(numbered ? 0 : 1, custom.Hits);
        Assert.Equal(numbered ? 1 : 0, other.Hits);
        if (!numbered)
            Assert.Null(SnesObjectPoolController.FindX3PlayerWeapons(engine));
    }

    [Fact]
    public void HellCrusherReflectionPreventsASecondShotFromDealingDamageInTheSamePass()
    {
        var body = PrepareHellCrusher();
        var log = new List<TrackProbe>();
        var blocked = ArmTrackProbe(log, body.Hitbox.Center, 11);
        var lemon = ArmNotorProbe(body.Hitbox.Center);
        var hp = body.Health;
        StepGansekiCarrier(body);
        Assert.Same(blocked, Assert.Single(log));
        Assert.Equal(0, lemon.Hits);
        Assert.Equal(hp, body.Health);
        StepGansekiCarrier(body);
        Assert.Equal(1, lemon.Hits);
        Assert.Equal(hp - 1, body.Health);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeadGunnerPrioritizesUpperBoxThenNativeWeaponSlot(bool right)
    {
        var gun = SpawnHeadGunner(right);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        EnableX3ProjectileSlots();
        StepHeadGunner(gun, 2);
        var slots = engine.X3WeaponPool().Pool;
        var lower = ArmNotorProbe(gun.GetHitboxPart(1).Center);
        var older = ArmNotorProbe(gun.GetHitboxPart(0).Center);
        var newer = ArmNotorProbe(gun.GetHitboxPart(0).Center, 1);
        Assert.True(slots.TryAllocateAt(lower.Index, 0, out _));
        Assert.True(slots.TryAllocateAt(older.Index, 4, out _));
        Assert.True(slots.TryAllocateAt(newer.Index, 2, out _));
        var initial = gun.Health;
        StepHeadGunner(gun, 1);
        Assert.Equal(0, lower.Hits);
        Assert.Equal(0, older.Hits);
        Assert.Equal(1, newer.Hits);
        Assert.Equal(initial - 5, gun.Health);
        Assert.Equal(2, gun.HitboxPartCount);
    }

    [Fact]
    public void HangerterTestsGravityWellBeforeLaterShots()
    {
        Floor();
        var player = CreateX3ContactTarget();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var hanger = CreateHangerter(0);
        StepHangerter(hanger);
        var type = typeof(DrillFieldProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var field = engine.Entities.Create<DrillFieldProbe>().Target;
        field.Arm(player);
        field.FieldActive = true;
        var shot = ArmNotorProbe(hanger.Origin);
        StepHangerter(hanger);
        Assert.Equal(0, shot.Hits);
        field.FieldActive = false;
        StepHangerter(hanger);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(2, hanger.Health.Floor());
    }
}
