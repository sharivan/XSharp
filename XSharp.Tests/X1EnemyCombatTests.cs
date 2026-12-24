using System.Reflection;
using System.Security.Cryptography;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.DigLabour;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Enemies.Hoganmer;
using XSharp.Engine.Entities.Enemies.MegaTortoise;
using XSharp.Engine.Entities.Enemies.MetallC15;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public class X1EnemyCombatTests
{
    private static readonly MethodInfo DamageHook = typeof(Enemy).GetMethod("OnTakeDamage", BindingFlags.Instance | BindingFlags.NonPublic)!;

    // The USA ROM initializer writes A9 <health> 85 27 at each listed file offset.
    public static IEnumerable<object[]> Initializers =>
    [
        [typeof(Hoganmer), 8, 3, 0x1AE99, 3],
        [typeof(GunVolt), 16, 3, 0x15A41, 3],
        [typeof(BombBeen), 2, 2, 0x11F8E, 3],
        [typeof(Flammingle), 8, 3, 0x0C03A, 3],
        [typeof(MegaTortoise), 16, 4, 0x3EC63, 3],
        [typeof(MetallC15), 2, 2, 0x1C3D9, 3],
        [typeof(TurnCannon), 5, 3, 0x39991, 3],
        [typeof(RushRoader), 6, 2, 0x40F64, 3],
        [typeof(Jamminger), 2, 1, 0x1DDBD, 3],
        [typeof(DigLabour), 8, 3, 0x1CE77, 1],
        [typeof(Tombot), 1, 2, 0x1E4A6, 1],
        [typeof(SnowShooter), 8, 3, 0x3DF0D, 1]
    ];

    public static IEnumerable<object[]> Stats => Initializers.Select(data => data[..3]);

    public static IEnumerable<object[]> BusterCases => Initializers.SelectMany(initializer =>
        new[] { ("lemon", 2, 1), ("dash", 4, 2), ("semi", 4, 2), ("charged", 6, 4) }
            .Select(shot => new object[] { initializer[0], shot.Item1, shot.Item2,
                (int) initializer[4] == 3 ? shot.Item3 : shot.Item1 == "charged" ? 5 : shot.Item2 }));

    public static IEnumerable<object[]> CommonReceivers =>
        new[]{typeof(DigLabour),typeof(Tombot),typeof(SnowShooter),typeof(XSharp.Engine.Entities.Enemies.RayBit.RayBit)}
        .SelectMany(type=>new[]{("lemon",2),("dash",4),("semi",4),("charged",5)}
            .Select(shot=>new object[]{type,shot.Item1,shot.Item2}));

    [Theory]
    [MemberData(nameof(CommonReceivers))]
    public void CommonReceiversResolveTheIncomingX1ColumnAndPreserveCustomDamage(Type type,string shot,int expected)
    {
        var enemy=(Enemy)Activator.CreateInstance(type)!;
        Assert.Equal((FixedSingle)expected,TakeDamage(enemy,Shot(shot),1).damage);
        Assert.Equal((FixedSingle)7,TakeDamage(enemy,new OtherWeapon(),7).damage);
        Assert.Equal(FixedSingle.ZERO,TakeDamage(enemy,Shot(shot),0).damage);
    }

    private sealed class SpikyDamageProbe : Spiky
    {
        public SpikyDamageProbe()
        {
            SetupStateArray<SpikyState>();
            State=SpikyState.WHEELING;
        }
        public void NotifyDamage()=>base.OnDamaged(null,1);
    }

    [Theory]
    [InlineData("lemon",1)]
    [InlineData("semi",2)]
    [InlineData("charged",4)]
    public void SpikyDepletesItsTwoHpShellBeforeEnteringTheOneHpBareWheel(string shot,int damage)
    {
        Assert.Equal(2,Spiky.HEALTH);
        var enemy=new SpikyDamageProbe{Health=Spiky.HEALTH};
        var weapon=Shot(shot);weapon.Damage=damage;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(enemy,true);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(weapon,true);
        weapon.Hit(enemy);
        if(damage==1)
        {
            Assert.Equal(1,enemy.Health.Floor());
            Assert.Equal(SpikyState.WHEELING,enemy.State);
            weapon.Hit(enemy);
        }
        Assert.True(enemy.Alive);
        Assert.Equal(1,enemy.Health.Floor());
        Assert.Equal(SpikyState.SKIDDING,enemy.State);
        enemy.Health=0;enemy.NotifyDamage();
        Assert.Equal(FixedSingle.ZERO,enemy.Health); // No second shell/reset for the bare wheel.
    }

    private sealed class QuietLemon : BusterLemon
    {
        public BusterProfile ShotProfile { get; init; } = BusterProfile.X1;
        public override BusterProfile Profile => ShotProfile;
        public int Reflections
        {
            get; private set;
        }
        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
        }
        public override void Reflect()
        {
            Reflections++;
        }
    }

    private sealed class QuietSemi : BusterSemiCharged
    {
        public BusterProfile ShotProfile { get; init; } = BusterProfile.X1;
        public override BusterProfile Profile => ShotProfile;
        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
        }
    }

    private sealed class QuietCharged : BusterCharged
    {
        public BusterProfile ShotProfile { get; init; } = BusterProfile.X1;
        public override BusterProfile Profile => ShotProfile;
        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
        }
    }

    private sealed class OtherWeapon : Weapon
    {
        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
        }
    }

    private sealed class UnreviewedEnemy : Enemy
    {
    }

    private static Weapon Shot(string kind, BusterProfile profile = null)
    {
        profile ??= BusterProfile.X1;
        Weapon result = kind switch
        {
            "lemon" or "dash" => new QuietLemon { ShotProfile = profile },
            "semi" => new QuietSemi { ShotProfile = profile },
            "charged" => new QuietCharged { ShotProfile = profile },
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        if (kind == "dash")
            typeof(BusterLemon).GetProperty(nameof(BusterLemon.DashLemon))!.SetValue(result, true);
        return result;
    }

    private static (bool accepted, FixedSingle damage) TakeDamage(Enemy enemy, Sprite attacker, FixedSingle input)
    {
        object[] arguments = [attacker, input];
        bool accepted = (bool) DamageHook.Invoke(enemy, arguments)!;
        return (accepted, (FixedSingle) arguments[1]);
    }

    public static IEnumerable<object[]> PenguinBusterProfiles =>
        from receiver in new[] { typeof(Jamminger), typeof(Flammingle), typeof(FlammingleShot) }
        from profile in new[] { ("x1-strict", 1, 2, 2, 4), ("x2", 3, 5, 5, 8), ("x3", 3, 5, 5, 8), ("custom", 7, 14, 11, 17) }
        from shot in new[] { ("lemon", profile.Item2), ("dash", profile.Item3), ("semi", profile.Item4), ("charged", profile.Item5) }
        select new object[] { receiver, profile.Item1, shot.Item1, shot.Item2 };

    [Theory]
    [MemberData(nameof(PenguinBusterProfiles))]
    public void PenguinBusterDamageUsesTheX1RowOnlyForX1Shots(Type type, string profile, string kind, int expected)
    {
        var enemy = (Enemy) Activator.CreateInstance(type)!;
        var shot = Shot(kind, profile == "custom"
            ? new CustomBusterProfile { LemonDamage = 7, SemiChargedDamage = 11, ChargedDamage = 17 }
            : BusterProfile.FromName(profile));
        Assert.Equal((FixedSingle) expected, shot.BaseDamage);

        var hit = TakeDamage(enemy, shot, shot.BaseDamage);
        Assert.True(hit.accepted);
        Assert.Equal((FixedSingle) expected, hit.damage);
        Assert.Equal((FixedSingle) (profile == "x1-strict" ? expected : 99), TakeDamage(enemy, shot, 99).damage);
        Assert.Equal(FixedSingle.ZERO, TakeDamage(enemy, shot, 0).damage);

        enemy.Invincible = true;
        var rejected = TakeDamage(enemy, shot, shot.BaseDamage);
        Assert.False(rejected.accepted);
        Assert.Equal(FixedSingle.ZERO, rejected.damage);
    }

    [Fact]
    public void PenguinLemonReceiverKeepsLegacyFlameHealthScaling()
    {
        // The body and Jamminger are already included in LegacyHealthMigrationPreservesFractionAlreadyLost.
        var flame = new FlammingleShot { Health = 3 };
        typeof(Enemy).GetMethod("RestoreLegacyCombatStats", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(flame, null);
        Assert.Equal((FixedSingle) 1.5, flame.Health);
    }

    [Theory]
    [MemberData(nameof(Stats))]
    public void CombatStatsMatchOriginalInitializer(Type type, int health, int contact)
    {
        Assert.Equal(health, type.GetField("HEALTH")!.GetRawConstantValue());
        Assert.Equal((FixedSingle) contact, type.GetField("CONTACT_DAMAGE")!.GetValue(null));
    }

    [Theory]
    [MemberData(nameof(BusterCases))]
    public void ReviewedEnemiesUseOriginalBusterDamageTable(Type type, string shot, int input, int expected)
    {
        var enemy = (Enemy) Activator.CreateInstance(type)!;
        var result = TakeDamage(enemy, Shot(shot), input);
        Assert.True(result.accepted);
        Assert.Equal((FixedSingle) expected, result.damage);
    }

    [Theory]
    [InlineData("lemon", 1)]
    [InlineData("dash", 2)]
    [InlineData("semi", 2)]
    [InlineData("charged", 4)]
    public void NormalWeaponHitEntryPointSubtractsOriginalDamage(string kind, int expected)
    {
        var enemy = new GunVolt { Health = 16 };
        var weapon = Shot(kind);
        weapon.Damage = 99;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(enemy, true);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(weapon, true);
        FixedSingle reported = -1;
        enemy.TakeDamageEvent += (_, _, amount) => reported = amount;
        weapon.Hit(enemy);
        Assert.Equal((FixedSingle) (16 - expected), enemy.Health);
        Assert.Equal((FixedSingle) expected, reported);
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X1.BattonM501), "lemon", 2)]
    [InlineData(typeof(XSharp.Enemies.X1.BattonBone), "lemon", 2)]
    [InlineData(typeof(XSharp.Enemies.X1.BattonM501), "dash", 4)]
    [InlineData(typeof(XSharp.Enemies.X1.BattonBone), "semi", 4)]
    [InlineData(typeof(XSharp.Enemies.X1.BattonM501), "charged", 5)]
    public void BattonsUseTheirNativeReceiverRowInsteadOfTheBusterFallback(Type type, string shot, int expected)
    {
        var enemy = (Enemy)Activator.CreateInstance(type)!;
        var weapon = Shot(shot);
        var result = TakeDamage(enemy, weapon, 1);
        Assert.True(result.accepted);
        Assert.Equal((FixedSingle)expected, result.damage);
        Assert.Equal((FixedSingle)1, TakeDamage(enemy, new OtherWeapon(), 1).damage);
        Assert.Equal(FixedSingle.ZERO, TakeDamage(enemy, weapon, 0).damage);
        enemy.Invincible = true;
        Assert.False(TakeDamage(enemy, weapon, 1).accepted);
    }

    [Fact]
    public void OtherWeaponsKeepTheirSuppliedDamage()
    {
        var result = TakeDamage(new GunVolt(), new OtherWeapon(), FixedSingle.FromSubpixels(896));
        Assert.True(result.accepted);
        Assert.Equal(FixedSingle.FromSubpixels(896), result.damage);
    }

    [Fact]
    public void UnreviewedEnemyKeepsExistingDamageContract()
    {
        Assert.Equal((FixedSingle) 6, TakeDamage(new UnreviewedEnemy(), Shot("charged"), 6).damage);
    }

    [Fact]
    public void DisabledShotDoesNotRegainDamage()
    {
        Assert.Equal(FixedSingle.ZERO, TakeDamage(new GunVolt(), Shot("charged"), 0).damage);
    }

    [Fact]
    public void InvincibilityStillRejectsHitAndClearsDamage()
    {
        var result = TakeDamage(new GunVolt { Invincible = true }, Shot("charged"), 6);
        Assert.False(result.accepted);
        Assert.Equal(FixedSingle.ZERO, result.damage);
    }

    [Fact]
    public void HiddenMetallStillReflectsTheShot()
    {
        var weapon = new QuietLemon();
        var result = TakeDamage(new MetallC15 { HitResponse = HitResponse.REFLECT }, weapon, 2);
        Assert.False(result.accepted);
        Assert.Equal(FixedSingle.ZERO, result.damage);
        Assert.Equal(1, weapon.Reflections);
    }

    [Fact]
    public void IgnoredShotsStayIgnored()
    {
        var result = TakeDamage(new GunVolt { HitResponse = HitResponse.IGNORE }, Shot("charged"), 6);
        Assert.False(result.accepted);
    }

    [Theory]
    [MemberData(nameof(Stats))]
    public void LegacyHealthMigrationPreservesFractionAlreadyLost(Type type, int maximum, int contact)
    {
        var enemy = (Enemy) Activator.CreateInstance(type)!;
        double scale = type == typeof(MetallC15) ? 2 : type == typeof(DigLabour) || type == typeof(SnowShooter) ? 1 : 0.5;
        enemy.Health = (FixedSingle) (maximum / scale * 0.75);
        enemy.ContactDamage = type == typeof(Jamminger) || type == typeof(DigLabour) ? 2 : contact;
        typeof(Enemy).GetMethod("RestoreLegacyCombatStats", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(enemy, null);
        Assert.Equal((FixedSingle) (maximum * 0.75), enemy.Health);
        Assert.Equal((FixedSingle) contact, enemy.ContactDamage);
        // The native contact value is independent of remaining health.
        Assert.Equal((FixedSingle) contact, type.GetField("CONTACT_DAMAGE")!.GetValue(null));
    }

    [Fact]
    public void LegacyMigrationKeepsUnreviewedEnemyHealth()
    {
        var enemy = new UnreviewedEnemy { Health = 7 };
        typeof(Enemy).GetMethod("RestoreLegacyCombatStats", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(enemy, null);
        Assert.Equal((FixedSingle) 7, enemy.Health);
    }

    [SourceRomFact]
    public void OriginalRomConfirmsHealthAndDamageLookup()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(SHA1.HashData(rom)));
        foreach (var initializer in Initializers)
        {
            int offset = (int) initializer[3];
            Assert.Equal(new byte[] { 0xA9, (byte) (int) initializer[1], 0x85, 0x27 }, rom[offset..(offset + 4)]);
            var type = (Type) initializer[0];
            int contactOffset = type == typeof(GunVolt) || type == typeof(MegaTortoise) || type == typeof(RushRoader)
                ? offset - 4 : (int) initializer[4] == 1 ? offset + 8 : offset + 4;
            Assert.Equal(new byte[] { 0xA9, (byte) (int) initializer[2], 0x85, 0x26 }, rom[contactOffset..(contactOffset + 4)]);
        }
        Assert.Equal(new byte[] { 0xA9, 2, 0x85, 0x27 }, rom[0x3A13C..0x3A140]);
        Assert.Equal(new byte[] { 0xA9, 1, 0x85, 0x28 }, rom[0x3A1D4..0x3A1D8]);
        Assert.Equal(new byte[] { 0x46, 0 }, rom[0x36F39..0x36F3B]);
        Assert.Equal(XSharp.Enemies.X1.BattonControl.NativeDamageTable.ToArray(), rom[0x36F7D..0x36F9B]);
        // 84:9E1E loads the table selector, and 86:EF37 supplies table 3's offset A0.
        Assert.Equal(new byte[] { 0xA5, 0x28, 0x29, 0xFF, 0, 0x0A, 0xA8, 0xB9, 0x37, 0xEF }, rom[0x21E1E..0x21E28]);
        Assert.Equal(new byte[] { 0xA0, 0 }, rom[0x36F3D..0x36F3F]);
        Assert.Equal(new byte[] { 1, 2, 4, 4, 32, 4, 2 }, rom[0x36FD7..0x36FDE]);
        Assert.Equal(new byte[] { 0xA9, 1, 0x85, 0x26 }, rom[0x1DDC1..0x1DDC5]);
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to a headerless Mega Man X USA ROM for source checks.";
        }
    }
}
