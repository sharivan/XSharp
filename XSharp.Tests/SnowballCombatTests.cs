using System.Reflection;
using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class SnowballAttack : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame { get; init; } = OriginalGame.X1;
        public byte NativeWeaponIndex { get; init; }
        public bool UsesOriginalWeaponDamage { get; init; } = true;
        protected override void OnHit(XSharp.Engine.Entities.Enemies.Enemy enemy, FixedSingle damage) { }
    }

    [Fact]
    public void SnowballSpawnsWithFourHpAndOneContactDamage()
    {
        var snow = PrepareSnowballAudioActor();
        Assert.Equal((FixedSingle)4, snow.Health);
        Assert.Equal((FixedSingle)1, snow.ContactDamage);
    }

    [Theory]
    [InlineData(SnowballState.SMALL, 1)]
    [InlineData(SnowballState.MEDIUM, 2)]
    [InlineData(SnowballState.BIG, 3)]
    public void SnowballContactDamageFollowsItsSizeWithoutRefillingHealth(SnowballState size, int damage)
    {
        var snow = PrepareSnowballAudioActor();
        snow.Health = 3;
        snow.State = size;
        Assert.Equal((FixedSingle)damage, snow.ContactDamage);
        Assert.Equal((FixedSingle)3, snow.Health);
    }

    public static IEnumerable<object[]> SnowballColumns => new byte[]
    { 1,2,4,4,32,4,2,3,2,4,1,1,2,2,2,4,3,0,4,1,4,6,6,8,4,5,10,127,16,1 }
        .Select((damage, index) => new object[] { (byte)index, (int)damage });

    [Theory]
    [MemberData(nameof(SnowballColumns))]
    public void SnowballUsesItsNativeResistanceColumnThroughWeaponHit(byte column, int damage)
    {
        var snow = PrepareSnowballAudioActor();
        snow.Health = 255;
        var attack = new SnowballAttack { NativeWeaponIndex = column, Damage = 99 };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attack, true);
        attack.Hit(snow);
        Assert.Equal((FixedSingle)(255-damage), snow.Health);
    }

    [Theory]
    [InlineData(OriginalGame.X2, true, 0, 7)]
    [InlineData(OriginalGame.X3, true, 0, 7)]
    [InlineData(OriginalGame.X1, false, 0, 7)]
    [InlineData(OriginalGame.X1, true, 255, 7)]
    public void SnowballPreservesCustomOtherGameAndUnknownAttackDamage(OriginalGame game, bool original, byte column, int damage)
    {
        var snow = PrepareSnowballAudioActor(); snow.Health = 100;
        var attack = new SnowballAttack { WeaponGame=game, UsesOriginalWeaponDamage=original, NativeWeaponIndex=column, Damage=damage };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attack, true);
        attack.Hit(snow);
        Assert.Equal((FixedSingle)(100-damage), snow.Health);
    }

    [Fact]
    public void SnowballDisabledWeaponDoesNotRegainNativeDamage()
    {
        var snow = PrepareSnowballAudioActor();
        var health = snow.Health;
        var attack = new SnowballAttack { NativeWeaponIndex=3, Damage=0 };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attack, true);
        attack.Hit(snow);
        Assert.Equal(health, snow.Health);
    }

    [Theory]
    [InlineData(0, 4)] // ordinary lemon
    [InlineData(6, 2)] // dash lemon
    [InlineData(1, 2)] // semi charge
    [InlineData(3, 1)] // ordinary full charge
    [InlineData(2, 1)] // upgraded wave
    public void SnowballBreaksAfterItsNativeBusterHitSequence(byte column, int hits)
    {
        var snow = PrepareSnowballAudioActor();
        var attack = new SnowballAttack { NativeWeaponIndex=column, Damage=99 };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attack, true);
        for (int hit=0; hit<hits; hit++)
        {
            Assert.False(snow.MarkedToRemove);
            attack.Hit(snow);
        }
        Assert.True(snow.MarkedToRemove);
    }

    [Fact]
    public void LegacySnowballCombatMigrationRetainsLostHealthAndRestoresSizeDamage()
    {
        var snow = PrepareSnowballAudioActor(); snow.State=SnowballState.BIG;
        snow.Health=6; snow.ContactDamage=2;
        typeof(XSharp.Engine.Entities.Enemies.Enemy).GetMethod("RestoreLegacyCombatStats", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(snow, null);
        Assert.Equal((FixedSingle)3, snow.Health);
        Assert.Equal((FixedSingle)3, snow.ContactDamage);
        Assert.Equal(SnowballState.BIG, snow.State);
    }

    [SnowballRomFact]
    public void OriginalRomConfirmsSnowballHpContactAndInheritedResistance()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(SHA1.HashData(rom)));
        Assert.Equal(new byte[] {0xA9,1,0x85,0x26,0xA9,4,0x85,0x27}, rom[0x3E060..0x3E068]);
        Assert.Equal(new byte[] {0xA9,3,0x85,0x28}, rom[0x10281..0x10285]);
        Assert.Equal(new byte[] {0xA9,2,0x85,0x26}, rom[0x3E0BB..0x3E0BF]);
        Assert.Equal(new byte[] {0xA9,3,0x85,0x26}, rom[0x3E0D7..0x3E0DB]);
        Assert.Equal(SnowballColumns.Select(row=>(byte)(int)row[1]), rom[0x36FD7..0x36FF5]);
        Assert.Equal(X1EnemyDamageData.Standard.ToArray(), rom[0x36FD7..0x36FF5]);
    }

    private sealed class SnowballRomFactAttribute : FactAttribute
    {
        public SnowballRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 for the pinned X1 ROM source check.";
        }
    }
}
