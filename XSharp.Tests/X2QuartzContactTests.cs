using XSharp.Enemies.X2;
using XSharp.Engine;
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
    private sealed class X2ContactProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public bool UsesOriginalWeaponDamage => true;
        public byte NativeWeaponIndex { get; set; }
        internal int Reflections { get; private set; }
        internal int Hits { get; private set; }
        internal int LastDamage { get; private set; }

        internal void Arm(Player owner)
        {
            Shooter = owner;
            Damage = 1;
            Alive = true;
        }

        public override void Reflect() => Reflections++;

        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
            Hits++;
            LastDamage = damage.Floor();
        }

        protected override Box GetHitbox() => new(-4, -4, 8, 8);
    }

    private X2ContactProbe X2ContactBullet(Sprite receiver, int x, int y, byte column = 0)
    {
        var type = typeof(X2ContactProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var shot = engine.Entities.Create<X2ContactProbe>().Target;
        shot.NativeWeaponIndex = column;
        shot.Origin = receiver.PixelOrigin + (x, y);
        shot.Arm(engine.Player);
        return shot;
    }

    [Theory]
    [InlineData(-14, -8)]
    [InlineData(14, -8)]
    [InlineData(0, -20)]
    [InlineData(0, 12)]
    [InlineData(-14, 12)]
    [InlineData(14, -20)]
    public void MagnaQuartzCountsExactBusterEdgesAndCornersOnlyOnce(int x, int y)
    {
        var core = StartQuartz();
        var shot = X2ContactBullet(core, x, y);
        var contact = shot.Origin;
        shot.Origin = contact + (System.Math.Sign(x), x == 0 ? System.Math.Sign(y) : 0);
        shot.Hit(core);
        Assert.Equal((20, 0, 0), (core.Health.Floor(), core.HitTicks, shot.Hits));
        shot.Origin = contact;
        shot.Hit(core);
        Assert.Equal((19, 59, 1, 1), (core.Health.Floor(), core.HitTicks, shot.Hits, shot.LastDamage));
    }

    [Theory]
    [InlineData(-17, 0, 3, 59)]
    [InlineData(-17, 25, 0, 0)]
    [InlineData(-14, 0, 1, 59)]
    [InlineData(-29, 0, 1, 29)]
    public void MagnaQuartzFirstOuterWeaponSelectsTheRowForASecondScan(int bulletX, int wheelX,
        int damage, int remaining)
    {
        var core = StartQuartz();
        var bullet = X2ContactBullet(core, bulletX, 0);
        var wheel = X2ContactBullet(core, wheelX, 0, 10);
        StepCrystalRoom(core);
        Assert.Equal((20 - damage, remaining), (core.Health.Floor(), core.HitTicks));
        Assert.Equal(bulletX == -14 ? 1 : 0, bullet.Hits);
        Assert.Equal(bulletX == -14 || damage == 0 ? 0 : 1, wheel.Hits);
    }

    [Theory]
    [InlineData(0, 59)]
    [InlineData(10, 29)]
    public void MagnaQuartzChecksTheLastProtectedContactBeforeCountingDown(byte weapon, int ticks)
    {
        var core = StartQuartz();
        var shot = X2ContactBullet(core, 0, -4, weapon);
        StepCrystalRoom(core);
        Assert.Equal((19, ticks, 1), (core.Health.Floor(), core.HitTicks, shot.LastDamage));
        StepCrystalRoom(core, ticks - 1);
        Assert.Equal((19, 1), (core.Health.Floor(), core.HitTicks));
        StepCrystalRoom(core);
        Assert.Equal((19, 0, 0), (core.Health.Floor(), core.HitTicks, shot.LastDamage));
        StepCrystalRoom(core);
        Assert.Equal((18, ticks, 1), (core.Health.Floor(), core.HitTicks, shot.LastDamage));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MagnaQuartzSatelliteFirstReceivesAfterItsInitialSubmissionAndMovement(bool recycledLowerSlot)
    {
        var core = EnterQuartz();
        if (recycledLowerSlot)
        {
            var slots = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
            var earlier = new Scriver { Index = 600 };
            slots.ReleaseEnemySlot(core);
            Assert.True(slots.AllocateLinkedEnemy(earlier, out _));
            Assert.True(slots.AllocateEnemySlot(core));
            slots.ReleaseEnemySlot(earlier);
        }
        StepCrystalRoom(core, 2);
        var shot = X2ContactBullet(core, 2, 2);
        StepCrystalRoom(core);
        var drone = Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        Assert.Equal(recycledLowerSlot, drone.ControllerPriority < core.ControllerPriority);
        Assert.Equal(!recycledLowerSlot, drone.Visible);
        if (recycledLowerSlot)
        {
            Assert.Equal(core.PixelOrigin, drone.Origin);
            StepCrystalRoom(drone);
        }
        Assert.Equal((2994, 910, 0), (drone.PixelOrigin.X.Floor(), drone.PixelOrigin.Y.Floor(), shot.Reflections));
        // At X=3007 the shot is outside the old box. The new center
        // is 2997 with the drone facing right, exactly ten pixels away.
        shot.Origin = (3007, 913);
        Assert.False(shot.CanHit(drone));
        StepCrystalRoom(drone);
        Assert.Equal((2998, 913, 1), (drone.PixelOrigin.X.Floor(), drone.PixelOrigin.Y.Floor(), shot.Reflections));
        Assert.Equal(127, drone.Health.Floor());
        Assert.Equal(1, shot.Hits);
    }

    [Fact]
    public void MagnaQuartzSatelliteReflectsAtTheExactRadiusInBothDirections()
    {
        StartQuartz();
        var drone = Assert.Single(engine.Entities.OfType<QuartzSatellite>());
        var shot = X2ContactBullet(drone, 0, 0);
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        {
            drone.Direction = direction;
            int center = direction == Direction.LEFT ? 1 : -1;
            foreach (int sign in new[] { -1, 1 })
            {
                shot.Origin = drone.PixelOrigin + (center + 11 * sign, 0);
                Assert.False(shot.CanHit(drone));
                shot.Origin = drone.PixelOrigin + (center + 10 * sign, 0);
                Assert.True(shot.CanHit(drone));
                for (byte id = 0; id < 38; id++)
                {
                    shot.NativeWeaponIndex = id;
                    shot.Hit(drone);
                }
            }
        }
        Assert.Equal((127, 152, 0), (drone.Health.Floor(), shot.Reflections, shot.Hits));
    }
}
