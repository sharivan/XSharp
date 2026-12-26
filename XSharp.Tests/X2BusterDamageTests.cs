using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BusterDamageTests
{
    [Fact]
    public void BuiltInAndPackagedProfilesMatchThePinnedCommonDamageRow()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "X2", "buster-damage-source.json")));
        byte[] row = Convert.FromHexString(source.RootElement.GetProperty("commonRowHex").GetString()!);
        using var asset = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "X2", "buster-profile.json")));
        var damage = asset.RootElement.GetProperty("damage");
        var profile = BusterProfile.X2;
        Assert.Equal((FixedSingle) row[0], profile.LemonDamage);
        Assert.Equal((FixedSingle) row[1], profile.SemiChargedDamage);
        Assert.Equal((FixedSingle) row[3], profile.ChargedDamage);
        Assert.Equal((FixedSingle) row[6], profile.GetDamage(PlayerWeaponKind.Lemon, true));
        Assert.Equal(row[0], damage.GetProperty("lemon").GetInt32());
        Assert.Equal(row[1], damage.GetProperty("semiCharged").GetInt32());
        Assert.Equal(row[3], damage.GetProperty("charged").GetInt32());
        Assert.NotEqual(profile.LemonDamage * 2, profile.GetDamage(PlayerWeaponKind.Lemon, true));
    }

    [Fact]
    public void CommonCustomDamageAndItsDashMultiplierRemainConfigurable()
    {
        var custom = new CustomBusterProfile { LemonDamage = 7, SemiChargedDamage = 9, ChargedDamage = 11 };
        Assert.Equal((FixedSingle) 14, custom.GetDamage(PlayerWeaponKind.Lemon, true));
        Assert.Equal((FixedSingle) 9, custom.GetDamage(PlayerWeaponKind.SemiCharged));
        Assert.Equal((FixedSingle) 11, custom.GetDamage(PlayerWeaponKind.Charged));
        Assert.Throws<ArgumentOutOfRangeException>(() => custom.GetDamage((PlayerWeaponKind) 255));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void TheActualAssetLoaderRetainsX2DamageAndTheDashException()
    {
        engine.RegisterAssetAssembly(typeof(X2BusterDamageTests).Assembly);
        var loaded = engine.LoadBusterProfileAsset("Profiles/Tests/X2/buster.json");
        Assert.IsType<MegaManX2BusterProfile>(loaded);
        Assert.Equal((FixedSingle) 3, loaded.GetDamage(PlayerWeaponKind.Lemon));
        Assert.Equal((FixedSingle) 5, loaded.GetDamage(PlayerWeaponKind.Lemon, true));
        Assert.Equal((FixedSingle) 5, loaded.GetDamage(PlayerWeaponKind.SemiCharged));
        Assert.Equal((FixedSingle) 8, loaded.GetDamage(PlayerWeaponKind.Charged));
    }
    [Theory]
    [InlineData(PlayerWeaponKind.Lemon, false, 3)]
    [InlineData(PlayerWeaponKind.Lemon, true, 5)]
    [InlineData(PlayerWeaponKind.SemiCharged, false, 5)]
    [InlineData(PlayerWeaponKind.Charged, false, 8)]
    public void X2ProfileAppliesTheOriginalCommonDamageThroughActualWeaponHits(PlayerWeaponKind kind, bool dash, int expected)
    {
        engine.PlayerBuster = BusterProfile.X2;
        PrepareBusterSheet();
        Prepare(typeof(CroakerHopper));
        var owner = Target();
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var victim = Spawn(typeof(CroakerHopper));
        victim.Health = 32;
        Weapon shot = kind switch
        {
            PlayerWeaponKind.Lemon => engine.ShootLemon(owner, (120, 100), dash).Target,
            PlayerWeaponKind.SemiCharged => engine.ShootSemiCharged(owner, (120, 100)).Target,
            _ => engine.ShootCharged(owner, (120, 100)).Target
        };
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        if (kind == PlayerWeaponKind.Charged)
        {
            // $01:8AFD returns before ID 03 publishes its first attack box.
            // The next dispatch at $01:8B26 starts the damaging firing pose.
            var charge = Assert.IsType<X2StoredBuster>(shot);
            Assert.Equal((FixedSingle) expected, charge.BaseDamage);
            Assert.False(charge.OriginalState.CanDamage);
            Assert.False(charge.Visible);
            Assert.Equal((FixedSingle) 0, charge.Damage);
            charge.Hit(victim);
            Assert.Equal((FixedSingle) 32, victim.Health);

            charge.CheckTouchingEntities = false;
            typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            charge.PreThink();
            charge.DoFrame();
            charge.PostThink();
            Assert.True(charge.OriginalState.CanDamage);
            Assert.True(charge.Visible);
        }
        Assert.Equal((FixedSingle) expected, shot.Damage);
        shot.Hit(victim);
        Assert.Equal((FixedSingle) (32 - expected), victim.Health);
    }

    [Theory]
    [InlineData(0, false, 3)]
    [InlineData(1, false, 5)]
    [InlineData(3, false, 8)]
    [InlineData(6, false, 5)]
    [InlineData(0, true, 7)]
    [InlineData(1, true, 9)]
    [InlineData(3, true, 11)]
    [InlineData(6, true, 14)]
    public void OptionalNativeProjectileUsesTheSelectedProfileInsteadOfHardcodedDamage(int id, bool custom, int expected)
    {
        engine.PlayerBuster = custom ? new CustomBusterProfile { LemonDamage = 7, SemiChargedDamage = 9, ChargedDamage = 11 } : BusterProfile.X2;
        PrepareBusterSheet();
        var owner = Target();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(NativeBuster).AssemblyQualifiedName!] = new PrecacheAction(typeof(NativeBuster)) { Called = true };
        var shot = engine.Entities.Create<NativeBuster>(new
        {
            PlayerOwner = owner,
            WeaponId = (byte) id,
            PoseIndex = (byte) 0,
            FacingRight = true
        }).Target;
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int i = 0; i < 3 && shot.Damage == 0; i++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.Equal((FixedSingle) expected, shot.Damage);
    }
}
