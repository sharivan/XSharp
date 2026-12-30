using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // $06:BA32 and $06:BAEE. Keep the shot already in flight. Only
    // the receiver owns a turn in this controlled overlap.
    private sealed class X3ReceiverProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex { get; private set; }
        internal bool Reflected { get; private set; }
        internal int Hits { get; private set; }
        internal FixedSingle? ImpactDamage { get; private set; }

        internal void Arm(Player player, byte column, Vector origin)
        {
            Shooter = player;
            Origin = origin;
            NativeWeaponIndex = column;
            Direction = DefaultDirection;
            Damage = 1;
            Alive = true;
        }

        protected override Box GetHitbox() => NativeWeaponIndex switch
        {
            0x0E => new(-4, -7, 18, 14),
            0x17 => new(-4, -12, 8, 12),
            _ => new(-1, -1, 2, 2)
        };

        public override bool CanHit(Enemy enemy) =>
            Damage > 0 && X3BusterControl.Intersects(Hitbox, enemy.Hitbox);

        public override void Reflect() { Reflected = true; Damage = 0; }
        protected override void OnHit(Enemy enemy, FixedSingle damage) { Hits++; ImpactDamage = damage; Damage = 0; }
    }

    private X3ReceiverProbe AimAtX3Receiver(Enemy receiver, int column, int dx, int dy)
    {
        var type = typeof(X3ReceiverProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var shot = engine.Entities.Create<X3ReceiverProbe>().Target;
        shot.Arm(engine.Player, (byte)column, receiver.Origin + (dx, dy));
        return shot;
    }

    private HammaHamma HammaReceiver(bool left, bool floor)
    {
        Prepare(typeof(HammaHamma));
        Target().Origin = (left ? 20 : 180, 100);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var actor = engine.Entities.Create<HammaHamma>(new
        {
            Origin = new Vector(100, 100), BreaksFloorOnDefeat = floor
        }).Target;
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        actor.KillOnOffscreen = false;
        return actor;
    }

    // $07:F272 scans $C3B9 first. Only the later $C3C3 scan can
    // reflect these shots. Equality counts on both axes.
    [Theory]
    [InlineData(false, false, 14, 4, 0, 2, false)]
    [InlineData(true, false, 14, -4, 0, 2, false)]
    [InlineData(false, false, 23, 4, 0, 6, false)]
    [InlineData(true, false, 23, -4, 0, 6, false)]
    [InlineData(false, true, 14, 4, 0, 1, false)]
    [InlineData(true, true, 23, -4, 0, 1, false)]
    [InlineData(true, false, 14, -31, 0, 2, false)]
    [InlineData(true, false, 14, -32, 0, 0, false)]
    [InlineData(false, false, 14, 21, 0, 2, false)]
    [InlineData(false, false, 14, 22, 0, 0, false)]
    [InlineData(true, false, 23, -21, 0, 6, false)]
    [InlineData(true, false, 23, -22, 0, 0, false)]
    [InlineData(false, false, 23, 21, 0, 6, false)]
    [InlineData(false, false, 23, 22, 0, 0, false)]
    [InlineData(true, false, 14, 0, -23, 2, false)]
    [InlineData(true, false, 14, 0, -24, 0, true)]
    [InlineData(true, false, 14, 0, -38, 0, true)]
    [InlineData(true, false, 14, 0, -39, 0, false)]
    [InlineData(true, false, 23, 0, -16, 6, false)]
    [InlineData(true, false, 23, 0, -17, 0, true)]
    [InlineData(true, false, 23, 0, -31, 0, true)]
    [InlineData(true, false, 23, 0, -32, 0, false)]
    [InlineData(true, false, 14, -36, -28, 0, true)]
    [InlineData(true, false, 14, -37, -28, 0, false)]
    [InlineData(false, false, 14, -20, -28, 0, true)]
    [InlineData(false, false, 14, -21, -28, 0, false)]
    [InlineData(true, true, 23, -26, -28, 0, true)]
    [InlineData(true, true, 23, -27, -28, 0, false)]
    [InlineData(false, true, 23, -10, -28, 0, true)]
    [InlineData(false, true, 23, -11, -28, 0, false)]
    [InlineData(false, false, 14, 26, -28, 0, true)]
    [InlineData(false, false, 14, 27, -28, 0, false)]
    [InlineData(true, false, 23, 10, -28, 0, true)]
    [InlineData(true, false, 23, 11, -28, 0, false)]
    public void HammaHammaScansAnUpperRegionInsteadOfBlockingShotsFromTheFront(
        bool left, bool floor, int column, int dx, int dy, int damage, bool reflect)
    {
        var actor = HammaReceiver(left, floor);
        var shot = AimAtX3Receiver(actor, column, dx, dy);
        AdvanceHammaHamma(actor, 1);
        Assert.Equal(reflect, shot.Reflected);
        Assert.Equal(damage > 0 ? 1 : 0, shot.Hits);
        Assert.Equal((FixedSingle)(31 - damage), actor.Health);
        Assert.Equal(new Box(-17, -16, 34, 32) + actor.Origin, actor.Hitbox);
    }

    [Theory]
    [InlineData(8, false, 2, true, 0)]
    [InlineData(8, true, 2, true, 0)]
    [InlineData(10, false, 9, false, 1)]
    [InlineData(10, true, 9, false, 1)]
    [InlineData(14, false, 2, false, 0)]
    [InlineData(14, true, 2, false, 0)]
    public void TheSecondScanRestartsAtTheFirstSlotUnlessThePrimaryHitHoldsTheBody(
        int column, bool upperFirst, int damage, bool reflected, int upperHits)
    {
        var actor = HammaReceiver(left: false, floor: false);
        X3ReceiverProbe Upper() => AimAtX3Receiver(actor, column == 10 ? 8 : 10, 0, -30);
        var upper = upperFirst ? Upper() : null;
        var center = AimAtX3Receiver(actor, column, 0, 0);
        upper ??= Upper();
        AdvanceHammaHamma(actor, 1);
        Assert.Equal(1, center.Hits);
        Assert.Equal((FixedSingle)(31 - damage), actor.Health);
        Assert.Equal(reflected, upper.Reflected);
        Assert.Equal(upperHits, upper.Hits);
    }

    [Fact]
    public void ThePostUpdateWindupSuppressesTheUpperRegion()
    {
        var actor = HammaReceiver(left: false, floor: false);
        AdvanceHammaHamma(actor, 100);
        var top = AimAtX3Receiver(actor, 14, 0, -28);
        AdvanceHammaHamma(actor, 1);
        Assert.False(top.Reflected);
        Assert.Equal(0, top.Hits);
        Assert.Equal((FixedSingle)31, actor.Health);
    }

    [Theory]
    [InlineData(false, 14, -14, true, 0)]
    [InlineData(true, 14, -14, true, 0)]
    [InlineData(false, 23, -14, true, 0)]
    [InlineData(true, 23, -14, true, 0)]
    [InlineData(false, 14, 10, false, 2)]
    [InlineData(true, 14, 10, false, 2)]
    [InlineData(false, 23, 10, false, 6)]
    [InlineData(true, 23, 10, false, 6)]
    public void ALinkedMaceIntervenesBeforeTheBodyOnlyInsideItsOwnRegion(
        bool left, int column, int dy, bool reflected, int damage)
    {
        engine.Camera.SetOrigin((128, 112), false);
        EnableX3ProjectileSlots();
        var actor = HammaReceiver(left, floor: false);
        AdvanceHammaHamma(actor, 108);
        CompleteSpawns();
        var mace = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        var shot = AimAtX3Receiver(actor, column, 0, dy);
        // $08:C761 initializes the newly assigned slot before the
        // first active $08:C803 pass. Setup never reflects the shot.
        AdvanceHammaHamma(mace, 1);
        Assert.Equal(0, mace.ControllerAge);
        Assert.False(shot.Reflected);
        AdvanceHammaHamma(mace, 1);
        Assert.Equal(1, mace.ControllerAge);
        Assert.Equal(reflected, shot.Reflected);
        AdvanceHammaHamma(actor, 1);
        Assert.Equal(damage > 0 ? 1 : 0, shot.Hits);
        Assert.Equal((FixedSingle)(31 - damage), actor.Health);
    }
}
