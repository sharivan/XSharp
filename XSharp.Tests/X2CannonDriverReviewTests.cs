using System.Reflection;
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
    private sealed class CannonDriverContactTarget : Player
    {
        public List<int> Contacts { get; } = [];

        protected override Box GetHitbox() => new(-4, -4, 8, 8);

        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            Contacts.Add((int) damage);
            return false; // Observe the request without running the player's hurt animation.
        }
    }

    private sealed class CannonDriverWeaponProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; private set; }
        public bool Reflected { get; private set; }
        public bool Accepted { get; private set; }

        public void Aim(Player owner, Vector origin, byte index)
        {
            Shooter = owner;
            Origin = origin;
            NativeWeaponIndex = index;
            Damage = 1;
            Alive = true;
        }

        protected override Box GetHitbox() => new(-4, -4, 8, 8);
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Accepted = true;

        public override void Reflect()
        {
            Reflected = true;
            Damage = 0;
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2CannonDriverHeavyStopsAtFirstOverlappingWeaponEvenOnReflection(bool overlaps)
    {
        var shot = PrepareCannonDriverHeavy(out var target);
        target.Origin = (200, 100);
        var lemon = engine.Entities.Create<CannonDriverWeaponProbe>().Target;
        lemon.Aim(target, (overlaps ? 100 : 150, 100), 0);
        var charged = engine.Entities.Create<CannonDriverWeaponProbe>().Target;
        charged.Aim(target, shot.Origin, 3);

        var receive = CannonDriverReceiver(shot, "CheckWeapons");
        Assert.Equal(!overlaps, receive());
        Assert.Equal(overlaps, lemon.Reflected);
        Assert.Equal(!overlaps, charged.Accepted);
        Assert.Equal(overlaps ? 1 : 0, (int) shot.Health);
        if (overlaps)
        {
            Assert.True(receive());
            Assert.True(charged.Accepted);
            Assert.Equal(0, (int) shot.Health);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2CannonDriverHeavyBlastOnlyMakesContactIfItSurvivedTheWeaponPass(bool destroyed)
    {
        var shot = PrepareCannonDriverHeavy(out var target);
        var receive = CannonDriverReceiver(shot, "CheckWeapons");
        var contact = CannonDriverReceiver(shot, "CheckPlayer");
        shot.Motion.Advance(() => true);
        if (destroyed)
        {
            var charged = engine.Entities.Create<CannonDriverWeaponProbe>().Target;
            charged.Aim(target, shot.Origin, 3);
        }
        // The weapon hit skips contact on this update. The terrain-only case
        // uses an empty player context until the blast opens on the next one.
        shot.Motion.Advance(() => false, _ => destroyed ? (byte) 0 : (byte) 0x33,
            receive, () => false, () => false);
        Assert.Equal(4, shot.Motion.State);
        Assert.Equal(0, shot.Motion.Step);
        Assert.False(shot.Motion.RequestsExplosion);
        Assert.Equal(destroyed ? 0 : 1, (int) shot.Health);
        var position = shot.Motion.Origin;
        shot.Motion.Advance(() => false, _ => 0, receive, contact, () => false);
        Assert.True(shot.Motion.RequestsExplosion);
        Assert.Equal(1, shot.Motion.Step);
        Assert.Equal(position, shot.Origin);
        Assert.Equal(2, (int) shot.ContactDamage);
        if (destroyed)
            Assert.Empty(target.Contacts);
        else
            Assert.Equal(2, Assert.Single(target.Contacts));
    }

    private CannonDriverHeavyProjectile PrepareCannonDriverHeavy(out CannonDriverContactTarget target)
    {
        Prepare(typeof(CannonDriver));
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(CannonDriverHeavyProjectile), typeof(CannonDriverContactTarget),
                     typeof(Weapon), typeof(CannonDriverWeaponProbe) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        target = engine.Entities.Create<CannonDriverContactTarget>().Target;
        target.Alive = true;
        target.Health = 32;
        target.Origin = (100, 100);
        Set("player", engine.Entities.GetReferenceTo<Player>(target));
        var shot = engine.Entities.Create<CannonDriverHeavyProjectile>().Target;
        shot.Initialize(new(1, target.Origin, -640), Direction.LEFT, default, null, 0, 0, 0);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        // Supply the preceding draw result independently of the camera.
        typeof(CannonDriverHeavyProjectile).GetField("previouslyDrawn", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(shot, true);
        return shot;
    }

    private static Func<bool> CannonDriverReceiver(CannonDriverHeavyProjectile shot, string method) =>
        typeof(CannonDriverHeavyProjectile).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(shot);
}
