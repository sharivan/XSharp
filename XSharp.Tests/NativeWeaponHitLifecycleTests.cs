using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(typeof(XSharp.Enemies.X1.BattonBone))]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08))]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunner))]
    public void AcceptedWeaponHitNotifiesOnceBeforeDamageAndRequestsOneNativeImpact(Type type)
    {
        Prepare(type);
        var enemy = Spawn(type);
        enemy.Health = 10;
        enemy.HitResponse = HitResponse.ACCEPT;
        enemy.Invincible = false;
        var weapon = HitNotificationProbe();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        weapon.Hit(enemy);
        Assert.Equal((FixedSingle) 9, enemy.Health);
        Assert.Equal(1, weapon.HitNotifications);
        Assert.Equal(1, weapon.AcceptedCallbacks);
        Assert.Equal((FixedSingle) 10, weapon.HealthSeenAtNotification);
        Assert.Equal("Nonlethal weapon damage", Assert.Single(requests).Action);
    }

    [Fact]
    public void InvulnerableContactStillNotifiesTheProjectileOnceWithoutDamageOrImpactCue()
    {
        Prepare(typeof(XSharp.Enemies.X2.DiskBoy08));
        var enemy = Spawn(typeof(XSharp.Enemies.X2.DiskBoy08));
        enemy.Health = 10;
        enemy.HitResponse = HitResponse.ACCEPT;
        enemy.Invincible = true;
        var weapon = HitNotificationProbe();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        weapon.Hit(enemy);
        Assert.Equal((FixedSingle) 10, enemy.Health);
        Assert.Equal(1, weapon.HitNotifications);
        Assert.Equal(0, weapon.AcceptedCallbacks);
        Assert.Empty(requests);
    }

    private HitNotificationWeapon HitNotificationProbe()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Weapon), typeof(HitNotificationWeapon) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        HitNotificationWeapon weapon = engine.Entities.Create<HitNotificationWeapon>();
        weapon.Alive = true;
        weapon.Damage = 1;
        return weapon;
    }

    private sealed class HitNotificationWeapon : Weapon
    {
        public HitNotificationWeapon()
        {
        }
        public int HitNotifications
        {
            get; private set;
        }
        public int AcceptedCallbacks
        {
            get; private set;
        }
        public FixedSingle HealthSeenAtNotification
        {
            get; private set;
        }
        protected override Box GetHitbox()
        {
            return new(-4, -4, 8, 8);
        }

        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
            HitNotifications++;
            HealthSeenAtNotification = enemy.Health;
            // Headless observation uses the real native routing without requiring legacy output assets.
            enemy.PlayNativeDamageSound(this, damage);
        }
        protected override void OnHurt(Sprite victim, FixedSingle damage)
        {
            AcceptedCallbacks++;
            base.OnHurt(victim, damage);
        }
    }
}
