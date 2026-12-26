using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BusterDamageTests
{
    private sealed class Attack(OriginalGame game, byte column, bool native = true) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => native;
    }

    [Fact]
    public void CrablasterAndDischargeSelectX3RowTwoOnlyForNativeHits()
    {
        var body = new Crablaster();
        var ring = new CrablasterShot { Side = 0 };
        // Independent X3 USA $06:E55D values, including saber and shield.
        byte[] row = [3, 5, 30, 9, 18, 4, 5, 9, 2, 15, 9, 5, 0, 15, 2, 9, 9, 5, 15,
            30, 9, 0, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
        for (byte i = 0; i < row.Length; i++)
        {
            var hit = new Attack(OriginalGame.X3, i);
            Assert.Equal((FixedSingle)row[i], body.ResolvePersistentWeaponDamage(hit, 99));
            Assert.Equal((FixedSingle)row[i], ring.ResolvePersistentWeaponDamage(hit, 99));
            Assert.Equal((FixedSingle)0, body.ResolvePersistentWeaponDamage(hit, 0));
        }
        foreach (var hit in new[] { new Attack(OriginalGame.X2, 3), new Attack(OriginalGame.X3, 3, false), new Attack(OriginalGame.X3, 38) })
        {
            Assert.Equal((FixedSingle)7, body.ResolvePersistentWeaponDamage(hit, 7));
            Assert.Equal((FixedSingle)7, ring.ResolvePersistentWeaponDamage(hit, 7));
        }
    }

    [Fact]
    public void BuiltInAndAssetProfilesMatchTheOriginalDefaultReceiverRowAndDashException()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-buster-damage-source.json")));
        byte[] row = Convert.FromHexString(source.RootElement.GetProperty("commonRowHex").GetString()!);
        using var asset = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-buster-profile.json")));
        var damage = asset.RootElement.GetProperty("damage");
        foreach (var (kind, index, name) in new[] { (PlayerWeaponKind.Lemon, 0, "lemon"),
                     (PlayerWeaponKind.SemiCharged, 1, "semiCharged"), (PlayerWeaponKind.Charged, 3, "charged") })
        {
            Assert.Equal((FixedSingle) row[index], BusterProfile.X3.GetDamage(kind));
            Assert.Equal(row[index], damage.GetProperty(name).GetInt32());
        }
        Assert.Equal((FixedSingle) row[6], BusterProfile.X3.GetDamage(PlayerWeaponKind.Lemon, true));
        Assert.NotEqual(BusterProfile.X3.LemonDamage * 2, BusterProfile.X3.GetDamage(PlayerWeaponKind.Lemon, true));
        foreach (byte id in new byte[] { 29, 31, 32 })
            Assert.Equal(row[id], X3BusterDamageData.Common(id));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(3, 8)]
    [InlineData(6, 5)]
    [InlineData(29, 10)]
    [InlineData(31, 30)]
    [InlineData(32, 30)]
    [InlineData(3, 8, 9)]
    [InlineData(29, 10, 9)]
    [InlineData(31, 30, 18)]
    [InlineData(32, 30, 9)]
    public void ActualX3BusterHitsUseTheOriginalCommonAndCompoundWeaponColumns(byte id, int damage, int? crablasterDamage = null)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var targetType = crablasterDamage.HasValue ? typeof(Crablaster) : typeof(NotorBanger);
        Prepare(targetType);
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var victim = Spawn(targetType);
        victim.Health = 64;
        var owner = Target();
        BusterWeapon shot;
        if (id == 29)
            shot = engine.Entities.Create<X3ArmOrbWeapon>(new
            {
                PlayerOwner = owner,
                Origin = new XSharp.Math.Fixed.Geometry.Vector(128, 100)
            });
        else if (id is 31 or 32)
            shot = engine.Entities.Create<X3CrossShotWeapon>(new
            {
                PlayerOwner = owner,
                Variant = id == 31 ? (byte) 0 : (byte) 1,
                FacingRight = true,
                Origin = new XSharp.Math.Fixed.Geometry.Vector(128, 100)
            });
        else
            shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = owner,
                WeaponId = id,
                OverrideProfile = BusterProfile.X3,
                Origin = new XSharp.Math.Fixed.Geometry.Vector(128, 100)
            });
        shot.Spawn();
        StartArmWeapon(shot);
        for (int i = 0; i < 3 && shot.Damage == 0; i++)
        {
            shot.PreThink();
            shot.DoFrame();
        }
        Assert.Equal((FixedSingle) damage, shot.Damage);
        // $04:CF5C writes routine 6 without inhibiting the weapon. The next
        // receiver in the same tick can still test it before the shot updates.
        var first = Spawn(targetType);
        first.Health = 1;
        shot.Hit(first);
        Assert.True(first.Health <= 0);
        Assert.Equal((FixedSingle) damage, shot.Damage);
        shot.Hit(victim);
        // The projectile carries the common value. Notor Banger selects
        // receiver 03, which differs for full charge and the arm upgrade.
        int notorDamage = id switch { 3 or 29 or 32 => 9, 31 => 18, _ => damage };
        Assert.Equal((FixedSingle) (64 - (crablasterDamage ?? notorDamage)), victim.Health);
        Assert.Equal((FixedSingle) 0, shot.Damage);
        var last = Spawn(targetType);
        last.Health = 64;
        shot.Hit(last);
        Assert.Equal((FixedSingle) 64, last.Health);
    }
}
