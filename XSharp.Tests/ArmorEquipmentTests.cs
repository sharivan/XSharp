using Moq;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorEquipmentTests
{
    [Fact]
    public void StrictX1ProfileRequiresX1BootsAndCapsuleAcquisitionUnlocksDash()
    {
        var (engine, manager) = Host();
        engine.PlayerProfile = PlayerProfile.X1Strict;
        Assert.Equal(PlayerPhysicsProfile.MegaManXStrict, engine.PlayerPhysics);
        Assert.IsType<StrictMegaManXPhysicsProfile>(engine.PlayerPhysics);
        Assert.Equal(BusterProfile.X1Strict, engine.PlayerBuster);
        Assert.Equal(engine.PlayerPhysics, PlayerPhysicsProfile.FromName("x1-strict"));
        Assert.False(engine.CanPlayerDash);
        foreach (var game in new[] { OriginalGame.X2, OriginalGame.X3 })
        {
            engine.EquipArmor(ArmorParts.Legs, new(game));
            Assert.False(engine.CanPlayerDash);
        }
        engine.EquipArmor(ArmorLoadout.Empty);
        Assert.True(engine.TryAcquireArmorCapsule(OriginalGame.X1, ArmorParts.Legs));
        Assert.True(engine.CanPlayerDash);
        string acquired = manager.CaptureState();
        engine.EquipArmor(ArmorLoadout.Empty);
        Assert.False(engine.CanPlayerDash);
        manager.RestoreState(acquired);
        Assert.True(engine.CanPlayerDash);
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        serializer.WriteValue(typeof(PlayerProfile), engine.PlayerProfile);
        bytes.Position = 0;
        Assert.IsType<StrictMegaManXPlayerProfile>(serializer.ReadValue(typeof(PlayerProfile)));
    }

    [Theory]
    [InlineData("x1-strict", "x3", false)]
    [InlineData("x3", "x1-strict", true)]
    [InlineData("x1-strict", "x1", false)]
    [InlineData("x1", "x1-strict", true)]
    public void RestoringPlayerBundleAppliesSavedDashPolicyWithMixedBoots(string saved, string active, bool canDash)
    {
        var (engine, manager) = Host();
        engine.PlayerProfile = PlayerProfile.FromName(saved);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3, true));
        var equipment = engine.PlayerArmorEquipment;
        var session = manager.CaptureState();
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        serializer.WriteValue(typeof(PlayerProfile), engine.PlayerProfile);
        Assert.Equal(canDash, engine.CanPlayerDash);

        engine.PlayerProfile = PlayerProfile.FromName(active);
        Assert.NotEqual(canDash, engine.CanPlayerDash);
        engine.EquipArmor(ArmorLoadout.Empty);
        engine.PauseMenu = PauseMenuProfile.X2;

        bytes.Position = 0;
        RestorePlayerBundle(engine, (PlayerProfile) serializer.ReadValue(typeof(PlayerProfile)));
        manager.RestoreState(session);
        Assert.Equal(saved, engine.PlayerProfile.Name);
        Assert.Same(PauseMenuProfile.X2, engine.PauseMenu);
        Assert.Equal(equipment, engine.PlayerArmorEquipment);
        Assert.Equal(canDash, engine.CanPlayerDash);
        Assert.Equal(engine.PlayerProfile.Armor, engine.PlayerArmor);
    }

    [Fact]
    public void RestoringPlayerBundleKeepsIndependentArmorRulesForTheSamePlayer()
    {
        var (engine, _) = Host();
        engine.PlayerProfile = PlayerProfile.X3;
        var custom = ArmorProfile.X3 with { DashRequiresLegs = true, RequiredDashLegsGame = OriginalGame.X1 };
        engine.PlayerArmor = custom;
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));

        RestorePlayerBundle(engine, PlayerProfile.X3);

        Assert.Equal(custom, engine.PlayerArmor);
        Assert.False(engine.CanPlayerDash);
    }

    private static void RestorePlayerBundle(BaseEngine engine, PlayerProfile profile)
    {
        // BaseEngine.Deserialize reads the player before restoring the independent menu and session.
        typeof(BaseEngine).GetMethod("ApplyPlayerProfile", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, [profile, false]);
    }

    private static (BaseEngine Engine, DemoGameManager Manager) Host()
    {
        var engine = new Mock<BaseEngine>().Object;
        var manager = new DemoGameManager("armor-test", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        return (engine, manager);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void AnySourceBootsEnableX1DashWithoutGivingOtherParts(OriginalGame boots)
    {
        var (engine, _) = Host();
        engine.PlayerProfile = PlayerProfile.X1;
        Assert.False(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X1));
        Assert.False(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
        engine.EquipArmor(ArmorParts.Legs, new(boots));
        Assert.True(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
        Assert.Equal(boots, engine.PlayerArmorEquipment.Legs!.Game);
        Assert.Null(engine.PlayerArmorEquipment.Arms);
        engine.EquipArmor(ArmorParts.Legs, null);
        Assert.False(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
    }

    [Theory]
    [InlineData("custom")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void OtherBasePlayersKeepTheirUnarmoredGroundDash(string name)
    {
        var (engine, _) = Host();
        engine.PlayerProfile = PlayerProfile.FromName(name);
        Assert.True(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
    }

    [Fact]
    public void MixedLoadoutAndChipsRoundTripWhileLegacyMaskKeepsWorking()
    {
        var (engine, manager) = Host();
        engine.PlayerProfile = PlayerProfile.X1;
        string legacy = manager.CaptureState();
        Assert.DoesNotContain("ArmorEquipment", legacy);
        engine.EquipArmor(new()
        {
            Helmet = new(OriginalGame.X1),
            Body = new(OriginalGame.X3, true),
            Legs = new(OriginalGame.X2)
        });
        var expected = engine.PlayerArmorEquipment;
        string state = manager.CaptureState();
        engine.EquipArmor(ArmorLoadout.Empty);
        manager.RestoreState(state);
        Assert.Equal(expected, engine.PlayerArmorEquipment);
        Assert.Equal(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Legs, engine.PlayerArmorParts);
        // Existing C#/scripting callers can still assign the old mask.
        manager.Context.Armor = ArmorParts.Arms;
        Assert.Equal(new(OriginalGame.X1), engine.PlayerArmorEquipment.Arms);
        Assert.Null(engine.PlayerArmorEquipment.Body);
        manager.RestoreState(legacy);
        Assert.Equal(ArmorLoadout.Empty, engine.PlayerArmorEquipment);
    }

    [Fact]
    public void OptionalEquipmentDoesNotDependOnJsonPropertyOrderOrContextSubtype()
    {
        string source = JsonSerializer.Serialize(new
        {
            ArmorEquipment = new ArmorLoadout { Body = new(OriginalGame.X3, true) },
            Armor = ArmorParts.Body
        });
        var context = JsonSerializer.Deserialize<CampaignContext>(source)!;
        context.Validate();
        Assert.Equal(new(OriginalGame.X3, true), context.ArmorEquipment!.Body);
        Assert.Equal(ArmorParts.Body, context.Armor);
        context.Armor = ArmorParts.Helmet;
        Assert.Null(context.ArmorEquipment);
    }

    [Fact]
    public void GrantingAnotherPartPreservesTheSourcesAndChipOfExistingParts()
    {
        var (engine, _) = Host();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3, true));
        Assert.True(engine.TryGrantArmor(ArmorParts.Legs));
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
        Assert.Equal(new(OriginalGame.X2), engine.PlayerArmorEquipment.Legs);
        Assert.False(engine.TryGrantArmor(ArmorParts.Body));
    }

    [Fact]
    public void EnhancementRequiresTheMatchingX3PartAndIsIdempotent()
    {
        var (engine, _) = Host();
        Assert.False(engine.TryEnhanceArmor(ArmorParts.Body));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Assert.False(engine.TryEnhanceArmor(ArmorParts.Body));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        Assert.True(engine.TryEnhanceArmor(ArmorParts.Body));
        Assert.False(engine.TryEnhanceArmor(ArmorParts.Body));
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
    }

    [Theory]
    [InlineData("x1:enhanced")]
    [InlineData("x2:enhanced")]
    [InlineData("x4")]
    [InlineData("x3;echo injected")]
    public void InvalidEquipmentNeverChangesTheSession(string text)
    {
        var (engine, manager) = Host();
        var before = manager.CaptureState();
        Assert.Throws<ArgumentException>(() => engine.EquipArmor(ArmorParts.Body, ArmorPartEquipment.Parse(text)));
        Assert.Equal(before, manager.CaptureState());
        Assert.Throws<ArgumentException>(() => engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X1, true)));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.EquipArmor(ArmorParts.None, null));
        manager.Context.ArmorEquipment = new()
        {
            Legs = new(OriginalGame.X2, true)
        };
        Assert.Throws<InvalidDataException>(() => manager.RestoreState(manager.CaptureState()));
    }

    [Theory]
    [InlineData(1, 1, 1, 1)]
    [InlineData(2, 1, 1, 1)]
    [InlineData(3, 2, 2, 1)]
    [InlineData(4, 2, 3, 2)]
    [InlineData(5, 3, 4, 2)]
    [InlineData(6, 3, 4, 3)]
    [InlineData(8, 4, 6, 4)]
    public void SourceBodyRulesKeepTheirDifferentIntegerRounding(int hit, int x1, int x2, int x3)
    {
        var (engine, _) = Host();
        engine.PlayerProfile = PlayerProfile.X2;
        foreach (var (game, expected) in new[] { (OriginalGame.X1, x1), (OriginalGame.X2, x2), (OriginalGame.X3, x3) })
        {
            engine.EquipArmor(ArmorParts.Body, new(game));
            Assert.Equal(expected, engine.ApplyPlayerArmorDamage(hit));
            Assert.Equal(0, engine.ApplyPlayerArmorDamage(0));
        }
        engine.EquipArmor(ArmorParts.Body, null);
        Assert.Equal(hit, engine.ApplyPlayerArmorDamage(hit));
    }

    [Theory]
    [InlineData("XSHARP_PLAYER", "XSHARP_CVAR_PLAYER_PROFILE")]
    [InlineData("XSHARP_PHYSICS", "XSHARP_CVAR_PLAYER_PHYSICS")]
    [InlineData("XSHARP_BUSTER", "XSHARP_CVAR_PLAYER_BUSTER")]
    [InlineData("XSHARP_COMMON_AUDIO", "XSHARP_CVAR_COMMON_AUDIO")]
    [InlineData("XSHARP_PAUSE_MENU", "XSHARP_CVAR_PAUSE_MENU")]
    [InlineData("XSHARP_CVAR_PLAYER_PHYSICS", null)]
    public void InvalidLaunchProfileKeepsHostDefaultsAndValidEquipment(string invalid, string? alias)
    {
        string[] names = ["XSHARP_PLAYER", "XSHARP_PHYSICS", "XSHARP_BUSTER", "XSHARP_COMMON_AUDIO", "XSHARP_PAUSE_MENU",
            "XSHARP_CVAR_PLAYER_PROFILE", "XSHARP_CVAR_PLAYER_PHYSICS", "XSHARP_CVAR_PLAYER_BUSTER", "XSHARP_CVAR_COMMON_AUDIO", "XSHARP_CVAR_PAUSE_MENU"];
        var previous = names.ToDictionary(k => k, k => Environment.GetEnvironmentVariable(k));
        try
        {
            foreach (string name in names) Environment.SetEnvironmentVariable(name, null);
            bool badBundle = invalid == "XSHARP_PLAYER";
            if (!badBundle) Environment.SetEnvironmentVariable("XSHARP_PLAYER", "x1-strict");
            if (alias != null) Environment.SetEnvironmentVariable(alias, "x2");
            Environment.SetEnvironmentVariable(invalid, "bogus");

            var (engine, _) = Host();
            const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            if (invalid == "XSHARP_PHYSICS")
                Assert.False((bool)typeof(BaseEngine).GetField("explicitPlayerPhysics", hidden)!.GetValue(engine)!);
            var configure = typeof(BaseEngine).GetMethod("ConfigurePlayerProfileEnvironment", hidden)!;
            configure.Invoke(engine, null);
            Assert.Same(badBundle ? PlayerProfile.Custom : PlayerProfile.X1Strict, engine.PlayerProfile);
            Assert.Same(badBundle ? PlayerPhysicsProfile.Legacy : PlayerPhysicsProfile.MegaManXStrict, engine.PlayerPhysics);
            Assert.Same(badBundle ? BusterProfile.Custom : BusterProfile.X1Strict, engine.PlayerBuster);
            Assert.Same(badBundle ? CommonAudioProfile.Custom : CommonAudioProfile.X1, engine.CommonAudio);
            if (!badBundle) Assert.Same(PauseMenuProfile.X1, engine.PauseMenu);

            // Host defaults and armor convars are applied after the early profile pass.
            engine.ConsoleCheatsByDefault = true;
            var console = engine.Console;
            console.ApplyEnvironment(key => key == "XSHARP_ARMOR_BODY" ? "x3:enhanced" : null);
            configure.Invoke(engine, null);
            Assert.True(console.Cheats);
            Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
            typeof(BaseEngine).GetMethod("DrainEngineLogs", hidden)!.Invoke(engine, null);
            var warning = Assert.Single(console.Lines, line => line.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning);
            Assert.Contains(invalid + ":", warning.Text);
            Assert.Contains("bogus", warning.Text);
        }
        finally
        {
            foreach (var pair in previous) Environment.SetEnvironmentVariable(pair.Key, pair.Value);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StartupCheatOverridePreservesProfileArmorExceptExplicitSlots(bool cheatsByDefault)
    {
        var (engine, _) = Host();
        engine.ConsoleCheatsByDefault = cheatsByDefault;
        engine.RegisterAssetAssembly(typeof(ArmorEquipmentTests).Assembly);
        engine.ApplyPlayerProfileAsset("Profiles/Tests/mixed-armor-player.json");
        var console = engine.Console;
        Assert.Equal(cheatsByDefault, console.Cheats);

        console.ApplyEnvironment(name => name switch
        {
            "XSHARP_CVAR_SV_CHEATS" => "0",
            "XSHARP_ARMOR_LEGS" => "x1",
            _ => null
        });

        Assert.False(console.Cheats);
        Assert.Equal(new(OriginalGame.X1), engine.PlayerArmorEquipment.Helmet);
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
        Assert.Null(engine.PlayerArmorEquipment.Arms);
        Assert.Equal(new(OriginalGame.X1), engine.PlayerArmorEquipment.Legs);
        console.Enqueue("player_armor_body none");
        console.Flush();
        Assert.Equal("x3:enhanced", console.Variables["player_armor_body"].String);
    }

    [Fact]
    public void StartupCheatOverridePreservesSandboxArmorMaskWithoutSlotOverrides()
    {
        var (engine, manager) = Host();
        engine.ConsoleCheatsByDefault = true;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        manager.Context.Armor = ArmorParts.Legs | ArmorParts.Body;

        engine.Console.ApplyEnvironment(name => name == "XSHARP_CVAR_SV_CHEATS" ? "0" : null);

        Assert.False(engine.Console.Cheats);
        Assert.Equal(ArmorParts.Legs | ArmorParts.Body, engine.PlayerArmorParts);
        Assert.Null(manager.Context.ArmorEquipment);
        Assert.True(engine.CanPlayerDash);
    }

    [Fact]
    public void StartupCheatOverrideStillAllowsALiveCheatDisableToResetEquipment()
    {
        var (engine, _) = Host();
        engine.ConsoleCheatsByDefault = true;
        var console = engine.Console;
        console.ApplyEnvironment(name => name == "XSHARP_CVAR_SV_CHEATS" ? "0" : null);
        console.Enqueue("sv_cheats 1; player_armor_legs x2");
        console.Flush();
        Assert.True(console.Cheats);
        Assert.Equal(new(OriginalGame.X2), engine.PlayerArmorEquipment.Legs);

        console.Enqueue("sv_cheats 0");
        console.Flush();

        Assert.False(console.Cheats);
        Assert.Null(engine.PlayerArmorEquipment.Legs);
    }

    [Fact]
    public void ConsoleEquipmentIsCheatProtectedValidatedAndImportedBeforePlayback()
    {
        var (engine, _) = Host();
        var console = engine.Console;
        void Run(string commands)
        {
            console.Enqueue(commands);
            console.Flush();
        }
        Run("player_armor_legs x2");
        Assert.Null(engine.PlayerArmorEquipment.Legs);
        Run("sv_cheats 1;player_armor_legs x2;player_armor_body x3:enhanced");
        Assert.Equal(new(OriginalGame.X2), engine.PlayerArmorEquipment.Legs);
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
        Run("player_armor_body x2:enhanced");
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
        var events = new List<string>();
        console.CommandExecuted += (text, changes) => { if (changes) events.Add(text); };
        console.ApplyEnvironment(name => name == "XSHARP_ARMOR_ARMS" ? "x1" : null);
        Assert.Empty(events);
        Assert.Equal(new(OriginalGame.X1), engine.PlayerArmorEquipment.Arms);
        Run("player_armor_helmet x2");
        Assert.Contains("player_armor_helmet x2", events);
        console.Authorize = (_, changes) => changes ? "Playback is active." : null;
        Run("player_armor_arms none");
        Assert.Equal(new(OriginalGame.X1), engine.PlayerArmorEquipment.Arms);
    }

    [Theory]
    [InlineData("X1", OriginalGame.X1)]
    [InlineData("X2", OriginalGame.X2)]
    [InlineData("X3", OriginalGame.X3)]
    public void DataOnlyArmorAssetsSelectTheNativePolicy(string directory, OriginalGame game)
    {
        var (engine, _) = Host();
        engine.RegisterAssetAssembly(typeof(ArmorEquipmentTests).Assembly);
        var profile = engine.LoadArmorProfileAsset($"Profiles/Tests/{directory}/armor.json");
        Assert.Equal(game, profile.SourceGame);
        Assert.Equal(game == OriginalGame.X1, profile.DashRequiresLegs);
    }

    [Fact]
    public void RealPlayerProfileLoaderAppliesInitialEquipmentAndRejectsBadBundlesAtomically()
    {
        var (engine, manager) = Host();
        engine.RegisterAssetAssembly(typeof(ArmorEquipmentTests).Assembly);
        engine.ApplyPlayerProfileAsset("Profiles/Tests/mixed-armor-player.json");
        Assert.Equal("mixed-armor-test", engine.PlayerProfile.Name);
        Assert.Equal(new(OriginalGame.X1), engine.PlayerArmorEquipment.Helmet);
        Assert.Equal(new(OriginalGame.X3, true), engine.PlayerArmorEquipment.Body);
        Assert.Equal(new(OriginalGame.X2), engine.PlayerArmorEquipment.Legs);
        Assert.Null(engine.PlayerArmorEquipment.Arms);
        var player = engine.PlayerProfile;
        string state = manager.CaptureState();
        Assert.Throws<InvalidDataException>(() => engine.ApplyPlayerProfileAsset("Profiles/Tests/invalid-armor-player.json"));
        Assert.Equal(player, engine.PlayerProfile);
        Assert.Equal(state, manager.CaptureState());
    }
}

public sealed partial class LadderGapPhysicsTests
{
    public sealed class ArmorDashInput : Entity, IPlayerInputEffect
    {
        public void ReadPhysicalInput(Player player, Keys keys)
        {
        }
        public PlayerInputOverlay GetInputOverlay(Player player)
        {
            return new(Keys.NONE, Keys.DASH);
        }

        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }
    }

    [Fact]
    public void X1ActualDashInputGateIncludesForcedEdgesAndLetsNoclipUseItsSpeedBoost()
    {
        var manager = new DemoGameManager("dash-test", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerProfile = PlayerProfile.X1;
        var player = CapturePlayer();
        player.PushKeys(Keys.DASH);
        Assert.False(player.PressingDash);
        Assert.False(player.PressedDash);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(ArmorDashInput).AssemblyQualifiedName!] = new(typeof(ArmorDashInput))
        {
            Called = true
        };
        var effect = engine.Entities.Create<ArmorDashInput>().Target;
        effect.Alive = true;
        player.PushKeys(Keys.NONE);
        Assert.False(player.PressedDash);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        Assert.False(player.PressingDash);
        Assert.True(player.PressedDash);
        engine.EquipArmor(ArmorParts.Legs, null);
        Assert.False(player.PressedDash);
        player.NoClip = true;
        player.PushKeys(Keys.DASH);
        Assert.True(player.PressingDash);
        Assert.True(player.PressedDash);
    }
}
