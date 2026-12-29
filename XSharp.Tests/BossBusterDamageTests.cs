using XSharp.Bosses.X2;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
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
    [Theory]
    [InlineData(typeof(WireSponge), "x2")]
    [InlineData(typeof(WireSponge), "x3")]
    [InlineData(typeof(WireSponge), "x1")]
    [InlineData(typeof(WireSponge), "custom")]
    [InlineData(typeof(BlizzardBuffalo), "x3")]
    [InlineData(typeof(BlizzardBuffalo), "x2")]
    [InlineData(typeof(BlizzardBuffalo), "x1")]
    [InlineData(typeof(BlizzardBuffalo), "custom")]
    [InlineData(typeof(OrdinaryBoss), "x1", 2, 3)]
    [InlineData(typeof(JediSigma), "x1", 1, 1)]
    [InlineData(typeof(NeoSigma), "x2", 2, 2)]
    public void BasicBusterChargesDebitTheExposedBossOnce(Type type, string profile, int green = 1, int full = 2)
    {
        engine.PlayerBuster = BusterProfile.FromName(profile);
        PrepareBusterSheet();
        PrepareSlidameDestruction();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Big Hit"] = 0;
        var player = Target();
        player.Direction = Direction.RIGHT;
        engine.Camera.SetOrigin((128, 128), false);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, player.Origin);
        foreach (var (kind, expected) in new[]
        {
            (PlayerWeaponKind.Lemon, 1), (PlayerWeaponKind.SemiCharged, green), (PlayerWeaponKind.Charged, full)
        })
        {
            // Use a fresh exposed receiver for each column. A surviving hit changes its damage row.
            Boss boss = PelletTarget(type);
            if (boss is WireSponge sponge)
                typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(sponge.Control, WireSpongeControl.Phase.Choose);
            if (boss is BlizzardBuffalo buffalo)
                typeof(BlizzardBuffaloControl).GetProperty(nameof(BlizzardBuffaloControl.Receiver))!.SetValue(buffalo.Control, 0x13);

            Weapon shot = kind switch
            {
                PlayerWeaponKind.Lemon => engine.ShootLemon(player, (120, 100), false).Target,
                PlayerWeaponKind.SemiCharged => engine.ShootSemiCharged(player, (120, 100)).Target,
                _ => engine.ShootCharged(player, (120, 100)).Target
            };
            StartArmWeapon(shot);
            for (int tick = 0; tick < 3 && shot.Damage == 0; tick++)
            {
                // A native full charge has a short muzzle phase before it can hit.
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
                shot.PreThink();
                shot.DoFrame();
                shot.PostThink();
            }
            Assert.Equal(engine.PlayerBuster.GetDamage(kind), shot.Damage);
            var hits = new List<FixedSingle>();
            shot.HurtEvent += (_, victim, damage) =>
            {
                Assert.Same(boss, victim);
                hits.Add(damage);
            };
            shot.Hit(boss);
            shot.Hit(boss);
            Assert.Equal((FixedSingle)expected, Assert.Single(hits));
            Assert.Equal((FixedSingle)(32 - expected), boss.Health);
        }
    }

    [Theory]
    [InlineData(typeof(MagnaCentipede))]
    [InlineData(typeof(CrystalSnail))]
    [InlineData(typeof(BubbleCrab))]
    [InlineData(typeof(WireSponge))]
    [InlineData(typeof(OverdriveOstrich))]
    [InlineData(typeof(FlameStag))]
    [InlineData(typeof(WheelGator))]
    [InlineData(typeof(MorphMoth))]
    [InlineData(typeof(BlastHornet), 0x12)]
    [InlineData(typeof(BlizzardBuffalo), 0x13)]
    [InlineData(typeof(GravityBeetle), 0x14)]
    [InlineData(typeof(ToxicSeahorse), 0x15)]
    [InlineData(typeof(VoltCatfish), 0x16)]
    [InlineData(typeof(CrushCrawfish), 0x17)]
    [InlineData(typeof(TunnelRhino), 0x18)]
    [InlineData(typeof(NeonTiger), 0x19)]
    public void BasicBusterBothAdaptersUseTheExposedMaverickRow(Type type, int x3Receiver = 0)
    {
        // X2 $06:F3A4 and X3 $06:E4A5. NativeBuster implements IBusterAttack
        // independently of BusterWeapon and must also honor a foreign target.
        var boss = PelletTarget(type);
        if (boss is FlameStag stag)
            typeof(FlameStagControl).GetProperty(nameof(FlameStagControl.WeaponDamageRow))!.SetValue(stag.Control, 14);
        if (x3Receiver != 0)
        {
            var control = type.GetProperty("Control")!.GetValue(boss)!;
            var receiver = control.GetType().GetProperty("Receiver")!;
            receiver.SetValue(control, Convert.ChangeType(x3Receiver, receiver.PropertyType));
        }
        foreach (byte column in new byte[] { 0, 1, 3 })
        foreach (Weapon shot in new Weapon[] { new NativeBuster { WeaponId = column }, new NativeX3Buster { WeaponId = column } })
        {
            engine.PlayerBuster = shot is NativeBuster ? BusterProfile.X2 : BusterProfile.X3;
            Assert.Equal((FixedSingle)(column == 3 ? 2 : 1), boss.ResolvePersistentWeaponDamage(shot, 17));
            Assert.Equal((FixedSingle)0, boss.ResolvePersistentWeaponDamage(shot, 0));
        }
    }

    [Theory]
    [InlineData(typeof(NeoSigma), 1, 2, 2, 1)]
    [InlineData(typeof(VileMkII), 1, 2, 3, 1)]
    [InlineData(typeof(VileMkII), 1, 1, 2, 1, true)]
    [InlineData(typeof(Mechaniloid), 3, 5, 8, 5)]
    public void BasicBusterKeepsExceptionalChargeRows(Type type, int normal, int green, int full, int dash, bool pilot = false)
    {
        var boss = PelletTarget(type);
        if (boss is VileMkII vile)
            typeof(VileMkIIControl).GetProperty(nameof(VileMkIIControl.Pilot))!.SetValue(vile.Control, pilot);
        foreach (var profile in new[] { BusterProfile.X2, BusterProfile.X3, BusterProfile.Custom })
        {
            engine.PlayerBuster = profile;
            Assert.Equal((FixedSingle)normal, boss.ResolvePersistentWeaponDamage(new BusterLemon(), 17));
            Assert.Equal((FixedSingle)green, boss.ResolvePersistentWeaponDamage(new BusterSemiCharged(), 17));
            Assert.Equal((FixedSingle)full, boss.ResolvePersistentWeaponDamage(new BusterCharged(), 17));
            Assert.Equal((FixedSingle)dash, boss.ResolvePersistentWeaponDamage(new BusterLemon { DashLemon = true }, 17));
        }
    }
}
