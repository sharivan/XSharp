using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BusterDamageTests
{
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
    public void ActualX3BusterHitsUseTheOriginalCommonAndCompoundWeaponColumns(byte id, int damage)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        Prepare(typeof(NotorBanger));
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var victim = Spawn(typeof(NotorBanger));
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
        shot.Hit(victim);
        Assert.Equal((FixedSingle) (64 - damage), victim.Health);
    }
}
