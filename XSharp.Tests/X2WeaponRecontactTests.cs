using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeaponRecontactTests
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class Receiver : Enemy
    {
        protected override Box GetHitbox() => new(-9, -9, 18, 18);
        public override bool PlayNativeDamageSound(XSharp.Engine.Entities.Sprite attacker, FixedSingle damage) => true;
    }

    private sealed class NoTerrain : IX2SpinWheelTerrain
    {
        public byte MaterialAt(Vector point) => throw new InvalidOperationException();
        public int SlopeAccelerationIndex(Vector point, short speed, bool right) => throw new InvalidOperationException();
        public X2SpinWheelContact Resolve(Vector origin, Vector velocity, bool falling) => throw new InvalidOperationException();
    }

    private static T Controller<T>(Weapon shot, string name) =>
        (T)shot.GetType().GetField(name, Instance)!.GetValue(shot)!;

    private static int Resolve(Enemy receiver, Weapon shot) =>
        (int)(FixedSingle)receiver.GetType().GetMethod("GetWeaponDamage", Instance)!
            .Invoke(receiver, [shot, shot.BaseDamage])!;

    [Theory]
    [InlineData(false, 1975, 1969, 25)]
    [InlineData(true, 1964, 1965, 50)]
    public void MovingPararoidArmorUsesClassThreeAtTheLastEligiblePixel(bool charged, int shotY,
        int armorY, int points)
    {
        var armor = new PararoidS38Armor { Health = 30, Origin = (4034, armorY) };
        armor.Direction = armor.DefaultDirection;
        var shot = new X2SpinWheelWeapon { Charged = charged, Damage = 2 };
        if (charged) Controller<X2ChargedSpinWheelControl>(shot, "charge").BeginFragment(3, (3930, 1964));
        int first = charged ? 4013 : 4010;
        shot.Origin = (first - 1, shotY);
        Assert.False(shot.CanHit(armor));
        for (int x = first; x <= first + 1; x++)
        {
            shot.Origin = (x, shotY);
            Assert.True(shot.CanHit(armor));
            Assert.Equal(points, Resolve(armor, shot));
        }
    }

    [Theory]
    [InlineData(false, 5, 25)]
    [InlineData(true, 10, 50)]
    public void WheelUsesTheTargetRowEvenOnItsFirstHiddenContact(bool charged, int first, int third)
    {
        var shot = new X2SpinWheelWeapon { Charged = charged };
        Assert.Equal(first, Resolve(new Tiranos(), shot));
        Assert.Equal(third, Resolve(new JellySeeker(), shot));
    }

    [Theory]
    [InlineData(false, 5)]
    [InlineData(true, 1)]
    public void BurnerUsesTheDryColumnForBothRowThreeReceivers(bool charged, int points)
    {
        var shot = new X2SpeedBurnerWeapon { Charged = charged };
        Assert.Equal(points, Resolve(new SoleSolar(), shot));
        Assert.Equal(points, Resolve(new JellySeeker(), shot));
    }

    [Fact]
    public void HiddenWaterBurnerStillHitsOnceWithItsOwnColumn()
    {
        var shot = new X2SpeedBurnerWeapon();
        var fire = Controller<X2SpeedBurnerControl>(shot, "fire");
        fire.Begin((1045, 1586), false, submerged: true);
        Assert.Equal(0x23, shot.NativeWeaponIndex);
        for (int age = 1; age <= 5; age++)
        {
            fire.Step(null!, 878, 1482, age + 4);
            Assert.False(fire.Visible);
            Assert.True(fire.CanDamage);
        }
        Assert.Equal(1025, fire.Origin.X.Floor());
        Assert.Equal(1, Resolve(new JellySeeker(), shot));
        shot.NotifyHit(new Receiver { Health = 4 }, 1);
        Assert.False(fire.CanDamage);
        fire.Step(null!, 878, 1482, 10);
        Assert.False(fire.Alive);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void BurnerContinuesToANeighborOnlyUntilANonlethalContact(bool charged, bool submerged)
    {
        var shot = new X2SpeedBurnerWeapon { Charged = charged, Damage = 2 };
        var fire = Controller<X2SpeedBurnerControl>(shot, "fire");
        if (charged) Controller<X2SpeedBurnerAuraControl>(shot, "aura").Begin(false);
        else fire.Begin((911, 944), false, submerged: submerged);
        int points = charged || submerged ? 1 : 5;
        shot.NotifyHit(new Receiver { Health = points }, points);
        Assert.True(shot.Damage > 0);
        if (!charged) Assert.Equal(6, fire.Snapshot.Routine);
        shot.NotifyHit(new Receiver { Health = points + 1 }, points);
        Assert.Equal(0, shot.Damage);
        if (!charged) Assert.Equal(8, fire.Snapshot.Routine);
    }

    [Theory]
    [InlineData(10, 10, true)]
    [InlineData(9, 10, true)]
    [InlineData(11, 10, false)]
    [InlineData(10, 0, false)]
    public void ChargedParentBurstsAfterALethalHit(int health, int damage, bool lethal)
    {
        var shot = new X2SpinWheelWeapon { Charged = true, Damage = 2 };
        var wheel = Controller<X2ChargedSpinWheelControl>(shot, "charge");
        wheel.Begin((488, 1901));
        wheel.Step(392, 1776, 1);
        Assert.False(wheel.Visible);
        Assert.True(wheel.CanDamage);
        shot.NotifyHit(new Receiver { Health = health }, damage);
        Assert.Equal(lethal, shot.Damage > 0);
        Assert.Equal(lethal, wheel.CanDamage);
        var copy = new X2ChargedSpinWheelControl();
        copy.Restore(wheel.Snapshot);
        for (int age = 2; age <= 14; age++)
        {
            wheel.Step(392, 1776, 1);
            copy.Step(392, 1776, 1);
            Assert.Equal(lethal, wheel.Alive);
            Assert.Equal(lethal && age == 14, wheel.BurstRequested);
            Assert.Equal(wheel.Snapshot, copy.Snapshot);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnotherReceiverCanOnlyConsumeTheSameWheelAfterALethalHit(bool charged)
    {
        var shot = new X2SpinWheelWeapon { Charged = charged, Damage = 2 };
        if (charged)
        {
            var control = Controller<X2ChargedSpinWheelControl>(shot, "charge");
            control.Begin((488, 1901));
            control.Step(392, 1776, 1);
        }
        else
        {
            var control = Controller<X2SpinWheelControl>(shot, "wheel");
            control.Begin((488, 1901), false);
            control.Step(new NoTerrain(), 392, 1776, 1);
        }
        shot.NotifyHit(new Receiver { Health = 5 }, 5);
        Assert.True(shot.Damage > 0);
        shot.NotifyHit(new Receiver { Health = 6 }, 5);
        Assert.Equal(0, shot.Damage);
    }

    [Fact]
    public void OrdinaryWheelReopensOnTheTenthDecrementAndKeepsTheImpactPhaseOnAKill()
    {
        var shot = new X2SpinWheelWeapon { Damage = 2 };
        var wheel = Controller<X2SpinWheelControl>(shot, "wheel");
        var terrain = new NoTerrain();
        wheel.Begin((488, 1901), false);
        for (int age = 1; age <= 13; age++)
        {
            wheel.Step(terrain, 392, 1776, age + 16);
            Assert.Equal(age is 1 or 12, wheel.CanDamage);
            if (wheel.CanDamage)
                shot.NotifyHit(new Receiver { Health = age == 1 ? 10 : 5 }, 5);
        }
        Assert.Equal(936, wheel.Snapshot.Speed);
        Assert.Equal(9, wheel.Snapshot.ImpactTimer);
    }
}
