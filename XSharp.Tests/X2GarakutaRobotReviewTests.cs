using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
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
    [Fact]
    public void GarakutaRobotAppliesTheReviewedReceiverRowOnlyToPositiveNativeX2Damage()
    {
        Prepare(typeof(GarakutaRobot));
        var body = (GarakutaRobot) Spawn(typeof(GarakutaRobot));
        var shot = new GarakutaProbe();
        // Cannon Driver's retained packet independently includes X2's entire class 3 row.
        var reference = CannonDriver.Data.Art.OriginalAnimation;
        for (byte column = 0; column < 38; column++)
        {
            shot.NativeWeaponIndex = column;
            int response = reference.Read(0x06F4C8 + column, true);
            Assert.Equal((FixedSingle) (response == 0x80 ? 0 : response), body.ResolvePersistentWeaponDamage(shot, 99));
            Assert.Equal((FixedSingle) 0, body.ResolvePersistentWeaponDamage(shot, 0));
        }
        shot.NativeWeaponIndex = 38;
        Assert.Equal((FixedSingle) 99, body.ResolvePersistentWeaponDamage(shot, 99));
        shot.NativeWeaponIndex = 10;
        shot.UsesOriginalWeaponDamage = false;
        Assert.Equal((FixedSingle) 99, body.ResolvePersistentWeaponDamage(shot, 99));
        shot.UsesOriginalWeaponDamage = true;
        shot.WeaponGame = OriginalGame.X1;
        Assert.Equal((FixedSingle) 99, body.ResolvePersistentWeaponDamage(shot, 99));
        Assert.Equal((FixedSingle) 25, body.ResolvePersistentWeaponDamage(new X2SpinWheelWeapon(), 2));
        Assert.Equal((FixedSingle) 50, body.ResolvePersistentWeaponDamage(new X2SpinWheelWeapon { Charged = true }, 2));
    }

    [Theory]
    [InlineData(1, 90)]
    [InlineData(2, 75)]
    public void GarakutaRobotReflectsFromSecondAllocationUntilTheActualRebuild(int layer, int delay)
    {
        Prepare(typeof(GarakutaRobot));
        var body = (GarakutaRobot) Spawn(typeof(GarakutaRobot));
        var motion = Assert.Single(engine.Entities.OfType<GarakutaRobotControl>()).Motion;
        var type = typeof(GarakutaProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<GarakutaProbe>().Target;
        shot.Alive = true;
        shot.Damage = 1;
        shot.NativeWeaponIndex = 7;
        shot.Hit(body);
        Assert.Equal(1, shot.Reflections);
        Assert.Equal((FixedSingle) 6, body.Health);

        // Isolate the receiver from terrain, projectile allocation and arrival timing.
        void Step(bool available = true, bool arrived = false) =>
            motion.Advance(200, 1, _ => CollisionData.NONE, _ => available, () => arrived, () => { });
        Step();
        for (int i = 0; i < layer; i++)
            Assert.False(motion.BreakLayer());
        for (int i = 0; i <= delay; i++)
            Step();
        Step();
        Step(available: false);
        Assert.Equal(1, motion.SpawnIndex);
        var wheel = new X2SpinWheelWeapon();
        Assert.Equal((FixedSingle) 25, body.ResolvePersistentWeaponDamage(wheel, 2));
        Step();
        Assert.True(motion.Hidden);
        var healthBefore = body.Health;
        shot.NativeWeaponIndex = 0;
        shot.Hit(body);
        Assert.Equal(2, shot.Reflections);
        Assert.Equal(0, shot.Hits);
        Assert.Equal(healthBefore, body.Health);
        Assert.Equal((FixedSingle) 0, body.ResolvePersistentWeaponDamage(wheel, 2));
        Step(arrived: true);
        Assert.Equal(6, motion.Step);
        Assert.Equal((FixedSingle) 0, body.ResolvePersistentWeaponDamage(wheel, 2));
        Step();
        Assert.False(motion.Hidden);
        Assert.Equal((FixedSingle) 25, body.ResolvePersistentWeaponDamage(wheel, 2));
        shot.Hit(body);
        Assert.Equal(2, shot.Reflections);
        Assert.Equal(1, shot.Hits);
        Assert.Equal((FixedSingle) 3, body.Health);
    }

    private sealed class GarakutaProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame { get; set; } = OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage { get; set; } = true;
        public int Reflections, Hits;
        public override void Reflect() => Reflections++;
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Hits++;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }
}
