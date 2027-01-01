using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Engine;
using System.Reflection;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    // The earlier interception probe raises the rotor one pixel before
    // testing offsets 33, 34 and 35 against the previous shield attachment.
    [InlineData(0, 32, false, true)]
    [InlineData(0, 33, false, true)]
    [InlineData(0, 34, false, false)]
    [InlineData(25, -7, false, true)]
    [InlineData(26, -7, false, false)]
    [InlineData(22, -9, false, true)]
    [InlineData(22, -10, false, false)]
    [InlineData(28, -3, false, false)]
    [InlineData(22, -7, false, true)]
    [InlineData(22, -7, true, true)]
    public void FrostShieldCanRemoveTheRotorAfterTheOwnerHasReadItsMode(
        int dx, int dy, bool lethalBeforeOwner, bool intercept)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(3);
        var body = (EarthCommander)Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(rotor, 2);
        Assert.Equal(0, rotor.ContactDamage.Floor());
        Assert.Equal(12, rotor.Health.Floor());
        if (lethalBeforeOwner) rotor.Break();
        TickEarthCommander(body);
        var sparks = engine.Entities.OfType<EarthCommanderArc>().Where(shot => shot.Rotating).ToArray();
        Assert.Equal(lethalBeforeOwner ? 2 : 0, sparks.Length);
        Assert.Equal(lethalBeforeOwner ? 3 : 2, body.ContactDamage.Floor());
        Assert.Equal(lethalBeforeOwner ? 0 : 2, pool.FreeCount);

        // The late shield pass receives the preceding attachment position.
        // A rotor with no player contact damage still supplies receiver three.
        var shield = new X3ChargedFrostShieldControl();
        var input = new X3ChargedFrostShieldControl.Input((100, 100), 13, true, 0, 0, 0);
        static X3FrostShieldControl.Terrain Air(Vector requested, Box _) => new(requested, 0);
        shield.Begin((126.25, 94.5), true);
        for (int i = 0; i < 44; i++) shield.Step(input, Air);
        Assert.Equal(360, shield.Timer);
        Assert.Equal(1, shield.ReceiverLock);
        Assert.False(shield.CanDamage);
        rotor.Origin = shield.Origin + (dx, dy);
        var projectile = (IEnemyProjectile)rotor;
        byte response = projectile.ShieldResponse ?? (byte)rotor.ContactDamage.Floor();
        shield.Step(input, Air, [new(rotor.Hitbox, response, projectile.ExcludeFromShieldScan)]);
        Assert.Equal(359, shield.Timer);
        Assert.Equal(0, shield.ReceiverLock);
        Assert.True(shield.CanDamage);
        Assert.Equal(intercept ? 0 : -1, shield.InterceptedSlot);
        Assert.Equal(3, response);
        if (intercept)
        {
            projectile.OnShieldIntercepted();
            rotor.Kill();
            Assert.True(rotor.MarkedToRemove);
        }
        Assert.Equal(lethalBeforeOwner ? 2 : 0,
            engine.Entities.OfType<EarthCommanderArc>().Count(shot => shot.Rotating));
    }

    [Theory]
    [InlineData(28, -3, false)]
    [InlineData(22, -7, true)]
    [InlineData(25, -7, true)]
    [InlineData(26, -7, false)]
    [InlineData(22, -9, true)]
    [InlineData(22, -10, false)]
    public void EarthCommanderReceivesTheShieldBeforeItsOwnerUsingThePreviousAttachment(int dx, int dy, bool hit)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        EnableX3ProjectileSlots(3);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var body = (EarthCommander)Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(rotor, 2);
        var (weapon, shield) = FreshShield();
        rotor.Origin = shield.Origin + (dx, dy);
        Assert.Equal(hit, X3BusterControl.Intersects(weapon.Hitbox, rotor.Hitbox));
        TickEarthCommander(rotor);
        Assert.Equal(hit ? 6 : 2, shield.Routine);
        Assert.Equal(hit ? 0 : 12, rotor.Health.Floor());
        Assert.False(rotor.MarkedToRemove);
        TickEarthCommander(body);
        Assert.Equal(hit ? 2 : 0, engine.Entities.OfType<EarthCommanderArc>().Count(shot => shot.Rotating));
        Assert.Equal(hit ? 3 : 2, body.ContactDamage.Floor());
    }


    private (X3FrostShieldWeapon Weapon, X3ChargedFrostShieldControl Shield) FreshShield()
    {
        var channel = new Mock<SoundChannel>(new object[] { 0f });
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0 });

        var player = Target();
        player.Origin = (70, 160);

        var type = typeof(X3FrostShieldWeapon);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var weapon = engine.Entities.Create<X3FrostShieldWeapon>().Target;
        weapon.PlayerOwner = player;
        weapon.Charged = weapon.Alive = true;
        var shield = (X3ChargedFrostShieldControl)type.GetField("charge", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(weapon)!;
        var input = new X3ChargedFrostShieldControl.Input((100, 100), 13, true, 0, 0, 0);
        static X3FrostShieldControl.Terrain Air(Vector requested, Box _) => new(requested, 0);
        shield.Begin((126.25, 94.5), true);
        // The receiver pass can hit only after the first late scan clears +$30.
        for (int i = 0; i < 45; i++) shield.Step(input, Air);
        Assert.True(shield.CanDamage);
        weapon.Origin = shield.Origin;
        weapon.Direction = Direction.RIGHT;
        weapon.Damage = weapon.BaseDamage;
        Assert.True(weapon.Damage > 0);
        return (weapon, shield);
    }

    [Theory]
    [InlineData(12, true)]
    [InlineData(15, true)]
    [InlineData(16, false)]
    [InlineData(19, false)]
    public void OnlyLethalShieldHitsLeaveTheNextReceiverEligibleInTheSamePass(int hp, bool lethal)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        EnableX3ProjectileSlots(3);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var first = (EarthCommander)Spawn(typeof(EarthCommander));
        var second = (EarthCommander)Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var (weapon, shield) = FreshShield();
        first.Health = hp;
        second.Health = 12;
        first.Origin = second.Origin = weapon.Origin;
        weapon.Hit(first);
        Assert.Equal(System.Math.Max(hp - 15, 0), first.Health.Floor());
        Assert.Equal(lethal ? 6 : 8, shield.Routine);
        Assert.Equal(lethal, weapon.CanHit(second));
        if (weapon.CanHit(second)) weapon.Hit(second);
        Assert.Equal(lethal ? 0 : 12, second.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DryReceiverReturnsKeepTheContactModeThroughRelease(bool loseSocket)
    {
        var shield = new X3ChargedFrostShieldControl();
        var input = new X3ChargedFrostShieldControl.Input((100, 100), 13, true, 0, 0, 0);
        static X3FrostShieldControl.Terrain Air(Vector requested, Box _) => new(requested, 0);
        shield.Begin((126.25, 94.5), true);
        for (int i = 0; i < 45; i++) shield.Step(input, Air);
        Assert.True(shield.CanDamage);
        int remaining = shield.Timer;
        shield.Contact();
        while (remaining > (loseSocket ? 124 : 1))
        {
            shield.Step(input, Air);
            Assert.Equal(6, shield.Routine);
            Assert.Equal(4, shield.Phase);
            Assert.True(shield.CanDamage);
            Assert.Equal(--remaining, shield.Timer);
            Assert.True(shield.InterceptionRequested);
            Assert.False(shield.ChildRequested);
        }
        shield.Step(input with { Image = loseSocket ? (byte)27 : (byte)13 }, Air);
        Assert.Equal(10, shield.Routine);
        Assert.Equal(!loseSocket, shield.ChildRequested);
        Assert.Equal(loseSocket ? 123 : 180, shield.Timer);
    }
}
