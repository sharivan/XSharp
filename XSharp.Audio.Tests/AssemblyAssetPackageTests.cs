using System.Reflection;
using System.Text.Json;
using XSharp.Assets;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Fact]
    public void AssemblyPackagesContainOnlyDataAndCanSupplyAnyProfileResource()
    {
        var assembly = Assembly.Load("XSharp.AssetFixture");
        Assert.Empty(assembly.DefinedTypes);
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), a => a.Name!.StartsWith("XSharp"));
        var package = new AssemblyAssetPackage(assembly);
        using (var json = JsonDocument.Parse(package.Open("Profiles/fixture.json")))
            Assert.Equal(1, json.RootElement.GetProperty("schema").GetInt32());
        var mounts = new AssetPackageCollection();
        mounts.Add(package);
        Assert.True(mounts.Contains("Profiles/./fixture.json"));
        Assert.Throws<InvalidOperationException>(() => mounts.Add(package));
        Assert.Single(mounts.Packages);
        Assert.Throws<ArgumentException>(() => mounts.Open("../escape"));
        Assert.Throws<ArgumentException>(() => mounts.Open("C:/escape"));
        engine.RegisterAssetAssembly(assembly);
        var player = engine.LoadPlayerProfileAsset("Profiles/X1/player.json");
        Assert.Equal(PlayerPhysicsProfile.MegaManX, player.Physics);
        Assert.Equal(OriginalGame.X1, player.Buster.SourceGame);
        Assert.Equal(new XSharp.Engine.Players.NativeAudioCue(OriginalGame.X1, 0x29),
            player.Audio.ResolveCollection(XSharp.Engine.Players.CollectionAudioAction.HeartTank, OriginalGame.X3));
        foreach (var action in Enum.GetValues<CommonAudioAction>())
            Assert.Equal(CommonAudioProfile.X1.Resolve(action, OriginalGame.X3),
                player.Audio.Resolve(action, OriginalGame.X3));
        var defaults = new AssemblyAssetPackage(Assembly.Load("XSharp.Assets.Common"));
        Assert.DoesNotContain(typeof(BaseEngine).Assembly.GetManifestResourceNames(), n => n.EndsWith("Sprites.X.Weapons.png"));
        Assert.Empty(Assembly.Load("XSharp.Assets.Common").DefinedTypes);
        Assert.True(defaults.Contains("Sprites.X.Weapons.png"));
        using (var json = JsonDocument.Parse(engine.OpenAssetForPrecache("Profiles/fixture.json")))
            Assert.Equal(2, json.RootElement.GetProperty("palette").GetArrayLength());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        Assert.Throws<InvalidOperationException>(() => engine.RegisterAssetAssembly(assembly));
        Assert.Throws<InvalidOperationException>(() => engine.OpenAssetForPrecache("Profiles/fixture.json"));
    }

    [Fact]
    public void DataPackagesCanCustomizeCombatCollectionAndPhysicsIndependently()
    {
        engine.RegisterAssetAssembly(Assembly.Load("XSharp.AssetFixture"));
        var audio = engine.LoadCommonAudioProfileAsset("Profiles/Fixture/custom-common-audio.json");
        Assert.Equal(new NativeAudioCue(OriginalGame.X1, 2, "Fixture"),
            audio.Resolve(CommonAudioAction.EnemyDamage, OriginalGame.X2));
        Assert.Equal(new NativeAudioCue(OriginalGame.X3, 0x15),
            audio.ResolveCollection(CollectionAudioAction.HealthFill, OriginalGame.X1));
        Assert.Equal(new NativeAudioCue(OriginalGame.X2, 0x23),
            audio.Resolve(CommonAudioAction.EnemyExplosion, OriginalGame.X2));
        Assert.Equal(new NativeAudioCue(OriginalGame.X1, 0x28),
            audio.ResolveCollection(CollectionAudioAction.ExtraLife, OriginalGame.X1));

        var physics = engine.LoadPlayerPhysicsAsset("Profiles/Fixture/custom-physics.json");
        Assert.IsType<MegaManX2PhysicsProfile>(physics);
        Assert.Equal("fixture-movement", physics.Name);
        Assert.Equal(16385, physics.Gravity.RawValue);
        Assert.False(physics.AllowHeldDashGroundJumps);
        Assert.Null(physics.TopLadderDescendOffset);
        Assert.Equal(1, physics.AirMovementInputLatency);
        Assert.Equal(462848, physics.CollisionBox.Maxs.X.RawValue);
        Assert.Equal(PlayerPhysicsProfile.MegaManX2.UseOriginalLadderTiming, physics.UseOriginalLadderTiming);
        Assert.NotEqual(physics.Gravity, PlayerPhysicsProfile.MegaManX2.Gravity);
        Assert.NotNull(PlayerPhysicsProfile.MegaManX2.TopLadderDescendOffset);
    }

    [Fact]
    public void EquipmentDefinitionsCanBeMountedWithoutGameplayTypes()
    {
        engine.RegisterAssetAssembly(Assembly.Load("XSharp.AssetFixture"));
        var armor = engine.LoadArmorProfileAsset("Profiles/Fixture/custom-armor.json");
        Assert.True(armor.DashRequiresLegs);
        Assert.Equal(75, armor.BodyDamagePercent);
        Assert.Equal("fixtureArmor", armor.BodyPaletteName);

        var weapon = engine.LoadSpecialWeaponAsset("Profiles/Fixture/custom-weapon.json");
        Assert.Equal(new SpecialWeaponDefinition("fixture", "Fixture weapon", 9, 2), weapon);

        var menu = engine.LoadPauseMenuAsset("Profiles/Fixture/custom-pause.json");
        Assert.Equal("Fixture equipment", menu.Title);
        Assert.Equal(new XSharp.Graphics.Color(19, 26, 38, 255), menu.Panel);
        Assert.Equal(new PauseMenuProfile().ResumeLabel, menu.ResumeLabel);
    }

    [Fact]
    public void EquipmentBundleValidatesControllerBindingsBeforeApplyingAnySettings()
    {
        const string bundle = "Profiles/Fixture/custom-player.json";
        engine.RegisterAssetAssembly(Assembly.Load("XSharp.AssetFixture"));
        engine.PlayerProfile = PlayerProfile.X3;
        var oldArmor = engine.PlayerArmor; // The X3 player bundle now supplies its own armor policy.
        var oldMenu = new PauseMenuProfile { Title = "Previous" };
        engine.PauseMenu = oldMenu;

        Assert.Throws<InvalidOperationException>(() => engine.ApplyPlayerProfileAsset(bundle));
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
        Assert.Same(oldArmor, engine.PlayerArmor);
        Assert.Same(oldMenu, engine.PauseMenu);
        Assert.Equal("fixture-equipment", engine.LoadPlayerProfileAsset(bundle).Name);
        Assert.Same(PlayerProfile.X3, engine.PlayerProfile);

        var supplied = new List<SpecialWeaponDefinition>();
        engine.ApplyPlayerProfileAsset(bundle, definition =>
        {
            supplied.Add(definition);
            return new SpecialWeaponController(_ => true);
        });
        Assert.Equal("fixture-equipment", engine.PlayerProfile.Name);
        Assert.Equal(PlayerPhysicsProfile.MegaManX, engine.PlayerPhysics);
        Assert.True(engine.PlayerArmor.DashRequiresLegs);
        Assert.Equal(75, engine.PlayerArmor.BodyDamagePercent);
        Assert.Equal("Fixture equipment", engine.PauseMenu.Title);
        var weapon = Assert.Single(supplied);
        Assert.Equal(9, weapon.EnergyCapacity);
        Assert.Equal(2, weapon.ShotCost);

        engine.PauseMenu = oldMenu;
        Assert.Throws<InvalidOperationException>(() => engine.ApplyPlayerProfileAsset(bundle, _ => new(_ => true)));
        Assert.Same(oldMenu, engine.PauseMenu);
    }

    [Fact]
    public void NativeManifestLoopsAndThreeAudioFormatsLoadFromAnAssemblyWithoutLooseAssets()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-absent-assets-" + Guid.NewGuid().ToString("N"));
        Assert.False(Directory.Exists(root));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.False(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            engine.RegisterAssetAssembly(Assembly.Load("XSharp.AssetFixture"));
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
            for (byte id = 0; id < 3; id++)
            {
                Assert.True(engine.PlayNativeSound(OriginalGame.X1, id, "assembly fixture", "test", channelIndex: 1));
                var stream = channels[1].Stream;
                Assert.Equal(2000L * stream.Source.Stream.BlockAlign, stream.LoopPoint);
                Assert.Equal(id, stream.Source.Metadata.Id);
            }
            Assert.False(Directory.Exists(root));
            Assert.Null(channels[0].Stream.Source);
            Assert.Null(channels[3].Stream.Source);
        }
        finally { foreach (var c in channels) c.Dispose(); }
    }
}
