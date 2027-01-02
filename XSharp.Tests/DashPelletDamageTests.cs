using System;
using System.Collections.Generic;
using XSharp.Bosses.X2;
using XSharp.Bosses.X3;
using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class MeasuredPellet : BusterLemon
    {
        public bool Bounced { get; private set; }
        public void Arm(bool dash) { DashLemon = dash; Alive = true; }
        public override void Reflect() => Bounced = true;
        protected override void OnHit(Enemy enemy, FixedSingle damage) { }
    }

    private sealed class OrdinaryBoss : Boss { }

    private sealed class TimedEnemy : Enemy
    {
        public TimedEnemy() { Alive = true; Health = 32; }
        protected override bool OnBreak() => false;
        protected override void OnDamaged(Sprite attacker, FixedSingle damage) => MakeInvincible(12, blink: true);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void LethalContactClearsProtectionBeforeCallbacks(bool boss, bool priorHit)
    {
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Big Hit"] = 0;
        Enemy target = boss ? PelletTarget(typeof(OrdinaryBoss)) : new TimedEnemy();
        var shot = new MeasuredPellet();
        shot.Arm(false);
        if (priorHit)
        {
            shot.Hurt(target, 1);
            Assert.True(target.Invincible && target.Blinking);
        }
        int callbacks = 0;
        void Check(Sprite actor)
        {
            Assert.Equal((FixedSingle)0, actor.Health);
            Assert.False(actor.Invincible);
            Assert.False(actor.Blinking);
            callbacks++;
        }
        target.HealthChangedEvent += (actor, _) => Check(actor);
        shot.HurtEvent += (_, actor, _) => Check(actor);
        shot.HurtAfterAcceptedContact(target, target.Health);
        Check(target);
        Assert.Equal(3, callbacks);
    }

    private static Boss PelletTarget(Type type)
    {
        // Start immediately before a vulnerable weapon pass. Leave the actual
        // contact policy, health subtraction, hit notification and reflection intact.
        var boss = (Boss)Activator.CreateInstance(type)!;
        if (boss is Violen violen)
            typeof(ViolenControl).GetProperty(nameof(ViolenControl.Scanning))!.SetValue(violen.Control, true);
        if (boss is AgileFlyer flyer)
            typeof(AgileFlyerControl).GetProperty(nameof(AgileFlyerControl.Phase))!.SetValue(flyer.Control, AgileFlyerPhase.Active);
        if (boss is MorphMoth moth)
        {
            typeof(MorphMothControl).GetProperty(nameof(MorphMothControl.State))!.SetValue(moth.Control, MorphMothControl.Phase.StartSwing);
            typeof(MorphMothControl).GetProperty(nameof(MorphMothControl.WeaponDamageRow))!.SetValue(moth.Control, 0x16);
        }
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(boss, true);
        boss.Health = 32;
        return boss;
    }

    [Theory]
    [InlineData(typeof(OrdinaryBoss), 2)]
    [InlineData(typeof(Violen), 1)]
    [InlineData(typeof(MorphMoth), 1)]
    [InlineData(typeof(AgileFlyer), 1)]
    [InlineData(typeof(JediSigma), 1)]
    [InlineData(typeof(WolfSigma), 0)]
    [InlineData(typeof(NeoSigma), 1)]
    [InlineData(typeof(SigmaVirus), 0)]
    [InlineData(typeof(CapSigma), 1)]
    [InlineData(typeof(KaiserSigma), 0)]
    public void DashPelletUsesReceiverEvenWhenThePlayerProfileChanges(Type type, int dashDamage)
    {
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Big Hit"] = 0;
        foreach (var profile in new[] { BusterProfile.X1, BusterProfile.X2, BusterProfile.X3 })
        foreach (bool dash in new[] { false, true })
        {
            engine.PlayerBuster = profile;
            var boss = PelletTarget(type);
            var shot = new MeasuredPellet();
            shot.Arm(dash);
            int expected = dash ? dashDamage : System.Math.Min(1, dashDamage);
            shot.Hurt(boss, profile.GetDamage(PlayerWeaponKind.Lemon, dash));
            Assert.Equal((FixedSingle)(32 - expected), boss.Health);
            Assert.Equal(expected == 0, shot.Bounced);
            Assert.Equal(expected == 0 ? boss.SoundGame : (OriginalGame?)null, shot.ReflectionSoundGame);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void DashPelletBothNativeAdaptersUseTheTargetGameAndPreserveZero(byte id)
    {
        // This path also sees X2's independent Weapon, outside BusterWeapon.
        foreach (var shot in new Weapon[] { new NativeX3Buster { WeaponId = id }, new NativeBuster { WeaponId = id } })
        {
            engine.PlayerBuster = shot is NativeBuster ? BusterProfile.X2 : BusterProfile.X3;
            foreach (var type in new[] { typeof(OrdinaryBoss), typeof(Violen), typeof(MorphMoth), typeof(AgileFlyer),
                typeof(JediSigma), typeof(NeoSigma), typeof(CapSigma), typeof(WolfSigma), typeof(SigmaVirus), typeof(KaiserSigma) })
            {
                Boss boss = PelletTarget(type);
                int expected = boss is WolfSigma or SigmaVirus or KaiserSigma ? 0 : boss is OrdinaryBoss && id == 6 ? 2 : 1;
                Assert.Equal((FixedSingle)expected, boss.ResolvePersistentWeaponDamage(shot, 17));
                Assert.Equal((FixedSingle)0, boss.ResolvePersistentWeaponDamage(shot, 0));
            }
        }
    }

    [Fact]
    public void DashPelletX3KeepsMinibossRowsAndCommonEnemyDamage()
    {
        engine.PlayerBuster = BusterProfile.X3;
        foreach (byte id in new byte[] { 0, 6 })
        {
            var shot = new NativeX3Buster { WeaponId = id };
            var common = BusterProfile.X3.GetDamage(PlayerWeaponKind.Lemon, id == 6);
            Assert.Equal((FixedSingle)(id == 0 ? 3 : 5), common);
            foreach (Enemy miniboss in new Enemy[] { new Hotareeca(), new HellCrusher() })
                Assert.Equal((FixedSingle)1, miniboss.ResolvePersistentWeaponDamage(shot, common));
        }
    }

    [Theory]
    [InlineData(typeof(JediSigma), 1, 1)]
    [InlineData(typeof(WolfSigma), 0, 0)]
    [InlineData(typeof(NeoSigma), 2, 2)]
    [InlineData(typeof(SigmaVirus), 0, 1)]
    [InlineData(typeof(CapSigma), 1, 2)]
    [InlineData(typeof(KaiserSigma), 1, 2)]
    public void DashPelletSigmaKeepsTheAdjacentChargeResponses(Type type, int semi, int charged)
    {
        var boss = PelletTarget(type);
        Assert.Equal((FixedSingle)semi, boss.ResolvePersistentWeaponDamage(new BusterSemiCharged(), 17));
        Assert.Equal((FixedSingle)charged, boss.ResolvePersistentWeaponDamage(new BusterCharged(), 17));
    }

    [Theory]
    [InlineData(typeof(BlastHornet), 0x12)]
    [InlineData(typeof(BlizzardBuffalo), 0x13)]
    [InlineData(typeof(GravityBeetle), 0x14)]
    [InlineData(typeof(ToxicSeahorse), 0x15)]
    [InlineData(typeof(VoltCatfish), 0x16)]
    [InlineData(typeof(CrushCrawfish), 0x17)]
    [InlineData(typeof(TunnelRhino), 0x18)]
    [InlineData(typeof(NeonTiger), 0x19)]
    public void DashPelletAllEightX3ReceiversHaveTheSamePelletCost(Type type, int row)
    {
        var boss = (Boss)Activator.CreateInstance(type)!;
        var control = type.GetProperty("Control")!.GetValue(boss)!;
        var receiver = control.GetType().GetProperty("Receiver")!;
        receiver.SetValue(control, Convert.ChangeType(row, receiver.PropertyType));
        foreach (byte id in new byte[] { 0, 6 })
        {
            engine.PlayerBuster = BusterProfile.X3;
            var shot = new NativeX3Buster { WeaponId = id };
            Assert.Equal((FixedSingle)1, boss.ResolvePersistentWeaponDamage(shot, 17));
            engine.PlayerBuster = BusterProfile.X2;
            var other = new NativeBuster { WeaponId = id };
            Assert.Equal((FixedSingle)1, boss.ResolvePersistentWeaponDamage(other, 17));
        }
    }
}
