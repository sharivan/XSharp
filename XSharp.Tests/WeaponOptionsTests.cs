using Moq;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Games;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class WeaponOptionsTests
{
    [Theory]
    [InlineData(false, 16, BaseEngine.TornadoFangWeaponId)]
    [InlineData(false, 14, BaseEngine.FrostShieldWeaponId)]
    [InlineData(false, 12, null)]
    [InlineData(false, 15, null)]
    [InlineData(true, 16, null)]
    public void X3MovieRestoresOwnedWeaponsAndFractionalEnergy(bool loading, int selected, string? expected)
    {
        var engine = Engine();
        foreach (string id in new[] { BaseEngine.FrostShieldWeaponId, BaseEngine.TornadoFangWeaponId, "gravity_well" })
            engine.RegisterSpecialWeapon(new(id, id, 0x1C00, 256)
                { EnergyUnitsPerPoint = 256, SourceGame = OriginalGame.X3 }, _ => false);
        engine.TryUnlockWeapon("alpha");
        engine.TrySelectWeapon("alpha");
        byte[] ram = new byte[8192];
        ram[0xA0B] = (byte)selected;
        ram[0x1FC6] = 0x9C; // Bit 7 alone is not ownership.
        ram[0x1FC8] = 0x40; // Owned even at zero energy.
        ram[0x1FC9] = 0x80;
        ram[0x1FCA] = 0xD7;
        engine.RestoreX3WeaponInventory(ram, loading);
        Assert.Equal(new[] { BaseEngine.FrostShieldWeaponId, BaseEngine.TornadoFangWeaponId },
            engine.UnlockedSpecialWeapons.Select(w => w.Id));
        Assert.Equal(expected, engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(0, engine.GetWeaponEnergy(BaseEngine.FrostShieldWeaponId));
        Assert.Equal(0x1780, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3MovieReplacesRideArmorModelsIndependentlyOfEnhancementChips(bool loading)
    {
        var engine = Engine();
        var ram = new byte[8192];
        for (int flags = 255; flags >= 0; flags--)
        {
            ram[0x1FD7] = (byte)flags;
            engine.RestoreX3WeaponInventory(ram, loading);
            Assert.Equal((RideArmorModels)(flags & 15), engine.GameManager.Context.RideArmors);
        }
    }

    private static BaseEngine Engine()
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("weapon-options", new("test", () => new MemoryStream())));
        engine.ConsoleAutoConfig = false;
        engine.RegisterSpecialWeapon(new("alpha", "Alpha", 28, 1) { SourceGame = OriginalGame.X1 }, _ => false);
        engine.RegisterSpecialWeapon(new("beta", "Beta", 0x1C00, 0x100)
            { EnergyUnitsPerPoint = 256, InitialEnergy = 0, SourceGame = OriginalGame.X2 }, _ => false);
        engine.RegisterSpecialWeapon(new("gamma", "Armor test ability", 28, 0)
            { SourceGame = OriginalGame.X2, InitialEnergy = 0, ArmorAbility = new(OriginalGame.X2, ArmorParts.Body) }, _ => false);
        return engine;
    }

    [Fact]
    public void ProfileLoadoutResolvesAfterRegistrationAndOnlyOnFirstLoad()
    {
        var engine = Engine();
        engine.RegisterAssetAssembly(typeof(WeaponOptionsTests).Assembly);
        engine.ApplyPlayerProfileAsset("Profiles/Tests/mixed-weapon-player.json");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        engine.RegisterSpecialWeapon(new("late", "Late X2", 28, 1) { SourceGame = OriginalGame.X2 }, _ => false);
        engine.ApplyInitialWeaponOptions(_ => null);
        Assert.Equal("alpha,beta,late", engine.Console.Variables["player_weapons"].String);
        Assert.Equal("beta", engine.SelectedSpecialWeapon?.Id);
        engine.TrySetWeaponEnergy("beta", 123);
        engine.TrySelectWeapon("late");
        engine.ApplyInitialWeaponOptions(_ => null);
        Assert.Equal(123, engine.GetWeaponEnergy("beta"));
        Assert.Equal("late", engine.SelectedSpecialWeapon?.Id);
    }

    [Fact]
    public void ProfileLoadoutRejectsEmptyIdsBeforeChangingProfileAndHonorsStartupOverrides()
    {
        var engine = Engine();
        engine.RegisterAssetAssembly(typeof(WeaponOptionsTests).Assembly);
        engine.ApplyPlayerProfileAsset("Profiles/Tests/mixed-weapon-player.json");
        Assert.Throws<InvalidDataException>(() => engine.ApplyPlayerProfileAsset("Profiles/Tests/invalid-weapon-player.json"));
        Assert.Equal("mixed-weapon-test", engine.PlayerProfile.Name);
        engine.ApplyInitialWeaponOptions(key => key == "XSHARP_CVAR_PLAYER_WEAPONS" ? "x1" : null);
        Assert.Equal("alpha", Assert.Single(engine.UnlockedSpecialWeapons).Id);
        Assert.Null(engine.SelectedSpecialWeapon);
    }

    [Fact]
    public void RestoringSessionWithMissingWeaponKeepsAmmoWithoutReplayingConsoleGrants()
    {
        var source = Engine();
        source.RegisterSpecialWeapon(new("optional", "Optional", 28, 1), _ => false);
        Execute(source, "sv_cheats 1; weapon_give all; weapon_select optional; sv_weapon_preserve_charge 0");
        Assert.Equal("optional", source.SelectedSpecialWeapon?.Id);
        source.TrySetWeaponEnergy("optional", 11);
        source.TrySetWeaponEnergy("beta", 123);
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var snapshot = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", flags)!.Invoke(source, null);

        var target = Engine();
        target.GameManager.RestoreState(source.GameManager.CaptureState());
        typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", flags)!.Invoke(target, [snapshot]);
        Assert.Equal("buster", target.Console.Variables["player_weapon"].String);
        Assert.Equal("alpha,beta", target.Console.Variables["player_weapons"].String);
        Assert.Null(target.GameManager.Context.SelectedWeaponId);
        Assert.Contains(target.Console.Lines, line => line.Kind == ConsoleLineKind.Warning && line.Text.Contains("optional"));
        Assert.Equal(123, target.GetWeaponEnergy("beta"));
        Assert.Equal(11, target.GameManager.Context.WeaponEnergy["optional"]);
        Assert.False(target.PreserveChargeOnWeaponSwitch);
    }

    private static void RestoreSessionAndConsole(BaseEngine source, BaseEngine target)
    {
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var snapshot = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", flags)!.Invoke(source, null);
        // BaseEngine.Deserialize restores the session before applying the console snapshot.
        target.GameManager.RestoreState(source.GameManager.CaptureState());
        typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", flags)!.Invoke(target, [snapshot]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ArmorSnapshotKeepsLegacyMaskWithoutGrantingAnX2Ability(bool hostCheats)
    {
        var source = Engine();
        source.GameManager.Context.Armor = ArmorParts.Body;
        Assert.True(source.TryUnlockWeapon("beta"));
        Assert.True(source.TrySetWeaponEnergy("beta", 123));
        Assert.True(source.TrySelectWeapon("beta"));
        Assert.False(source.Console.Cheats);
        Assert.Equal(6, source.ApplyPlayerArmorDamage(6));

        var target = Engine();
        target.ConsoleCheatsByDefault = hostCheats;
        Assert.Equal(hostCheats, target.Console.Cheats);
        RestoreSessionAndConsole(source, target);

        Assert.False(target.Console.Cheats);
        Assert.Equal(ArmorParts.Body, target.PlayerArmorParts);
        Assert.Null(target.GameManager.Context.ArmorEquipment);
        Assert.Equal(6, target.ApplyPlayerArmorDamage(6));
        Assert.False(target.GameManager.Context.WeaponEnergy.ContainsKey("gamma"));
        Assert.Equal("beta", Assert.Single(target.UnlockedSpecialWeapons).Id);
        Assert.Equal("beta", target.SelectedSpecialWeapon?.Id);
        Assert.Equal(123, target.GetWeaponEnergy("beta"));
    }

    [Theory]
    [InlineData("player_armor_body")]
    [InlineData("XSHARP_ARMOR_BODY")]
    [InlineData("XSHARP_CVAR_PLAYER_ARMOR_BODY")]
    public void InvalidArmorBindingKeepsLegacyMaskWithoutGrantingAnX2Ability(string binding)
    {
        var engine = Engine();
        var manager = engine.GameManager;
        manager.Context.Armor = ArmorParts.Body;
        bool live = binding == "player_armor_body";
        if (live) Execute(engine, "sv_cheats 1");
        void SetBody(string value)
        {
            if (live) Execute(engine, $"{binding} {value}");
            else engine.Console.ApplyEnvironment(name => name == binding ? value : null);
        }

        // The untyped mask displays x2, but it does not confer X2 mechanics.
        Assert.Equal("x2", engine.Console.Variables["player_armor_body"].String);
        var before = manager.CaptureState();
        SetBody("x2:enhanced");

        var diagnostic = Assert.Single(engine.Console.Lines,
            line => line.Kind == (live ? ConsoleLineKind.Error : ConsoleLineKind.Warning));
        Assert.Contains("x3:enhanced", diagnostic.Text);
        if (!live) Assert.Contains(binding, diagnostic.Text);
        Assert.Equal(ArmorParts.Body, manager.Context.Armor);
        Assert.Null(manager.Context.ArmorEquipment);
        Assert.False(manager.Context.WeaponEnergy.ContainsKey("gamma"));
        Assert.Equal(6, engine.ApplyPlayerArmorDamage(6));
        Assert.Equal(before, manager.CaptureState());

        // An explicit, valid grant of the displayed value must still take effect.
        SetBody("x2");
        Assert.Equal(new ArmorPartEquipment(OriginalGame.X2), manager.Context.ArmorEquipment?.Body);
        Assert.Equal("gamma", Assert.Single(engine.UnlockedSpecialWeapons).Id);
        Assert.Equal(4, engine.ApplyPlayerArmorDamage(6));
    }

    [Fact]
    public void ArmorSnapshotKeepsSelectedAbilityWhenLoadingCheatsOffIntoACheatsOnHost()
    {
        var source = Engine();
        source.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        source.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3, true));
        Assert.True(source.TrySetWeaponEnergy("gamma", 7));
        Assert.True(source.TrySelectWeapon("gamma"));
        Assert.False(source.Console.Cheats);

        var target = Engine();
        target.ConsoleCheatsByDefault = true;
        Assert.True(target.Console.Cheats);
        RestoreSessionAndConsole(source, target);

        Assert.False(target.Console.Cheats);
        Assert.Equal(source.PlayerArmorEquipment, target.PlayerArmorEquipment);
        Assert.Equal("gamma", target.SelectedSpecialWeapon?.Id);
        Assert.Equal("gamma", target.Console.Variables["player_weapon"].String);
        Assert.Equal(7, target.GetWeaponEnergy("gamma"));
    }

    [Fact]
    public void ArmorSnapshotStandaloneConsoleStillRestoresEquipmentAndAppliesLiveCheatReset()
    {
        var engine = Engine();
        Execute(engine, "sv_cheats 1; player_armor_body x2; armor_ability_select gamma; armor_ability_energy gamma 7");
        Assert.Equal("gamma", engine.SelectedSpecialWeapon?.Id);
        string snapshot = engine.Console.CaptureState();
        Execute(engine, "player_armor_body none");
        Assert.Null(engine.SelectedSpecialWeapon);

        engine.Console.RestoreState(snapshot);

        Assert.Equal(new(OriginalGame.X2), engine.PlayerArmorEquipment.Body);
        Assert.Equal("gamma", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(7, engine.GetWeaponEnergy("gamma"));
        Execute(engine, "sv_cheats 0");
        Assert.Null(engine.PlayerArmorEquipment.Body);
        Assert.Null(engine.SelectedSpecialWeapon);
    }

    [Fact]
    public void SelectedWeaponVariableTracksLiveChangesAndRestoresAfterTheInventory()
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name switch
        {
            "XSHARP_CVAR_PLAYER_WEAPONS" => "all",
            "XSHARP_CVAR_PLAYER_WEAPON" => "beta",
            _ => null
        });
        Assert.Equal("beta", engine.SelectedSpecialWeapon?.Id);
        var selected = engine.Console.Variables["player_weapon"];
        Assert.Equal("beta", selected.String);
        Assert.False(engine.Console.Cheats);
        Execute(engine, "player_weapon alpha");
        Assert.Equal("alpha", engine.SelectedSpecialWeapon?.Id);
        Execute(engine, "player_weapon gamma");
        Assert.Equal("alpha", selected.String);
        Assert.False(engine.GameManager.Context.WeaponEnergy.ContainsKey("gamma"));
        string state = engine.Console.CaptureState();
        Execute(engine, "sv_cheats 1; player_weapons none");
        Assert.Equal("buster", selected.String);
        engine.Console.RestoreState(state);
        Assert.Equal("alpha", selected.String);
        Execute(engine, "weapon_select beta");
        Assert.Equal("beta", selected.String);
        Execute(engine, "set player_weapon buster");
        Assert.Null(engine.SelectedSpecialWeapon);
    }

    [Fact]
    public void SelectedWeaponVariableDefersToExistingLaunchNames()
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name switch
        {
            "XSHARP_WEAPONS" => "all",
            "XSHARP_WEAPON" => "alpha",
            "XSHARP_CVAR_PLAYER_WEAPON" => "beta",
            _ => null
        });
        Assert.Equal("alpha", engine.SelectedSpecialWeapon?.Id);
    }

    [Fact]
    public void InventoryVariableReplacesOnlyOrdinaryWeaponsAndPreservesTheirEnergy()
    {
        var engine = Engine();
        Execute(engine, "set player_weapons all");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Execute(engine, "sv_cheats 1; set player_weapons all; weapon_select beta; weapon_energy beta 2.5");
        var inventory = engine.Console.Variables["player_weapons"];
        Assert.Equal("alpha,beta", inventory.String);
        Execute(engine, "set player_weapons x2");
        Assert.Equal("beta", inventory.String);
        Assert.Equal(640, engine.GetWeaponEnergy("beta"));
        Assert.Equal("beta", engine.SelectedSpecialWeapon.Id);
        Execute(engine, "set player_weapons alpha,gamma");
        Assert.Equal("beta", inventory.String);
        Assert.Equal(640, engine.GetWeaponEnergy("beta"));
        Execute(engine, "set player_weapons x1");
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Equal("alpha", inventory.String);
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Execute(engine, "armor_ability_energy gamma 7; armor_ability_select gamma; set player_weapons none");
        Assert.Equal("none", inventory.String);
        Assert.Equal("gamma", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(7, engine.GetWeaponEnergy("gamma"));
    }

    [Fact]
    public void InventoryEnvironmentIsResolvedWithRegisteredContentBeforeStartupSelection()
    {
        var engine = Engine();
        engine.TryUnlockWeapon("alpha");
        engine.ApplyInitialWeaponOptions(name => name switch
        {
            "XSHARP_CVAR_PLAYER_WEAPONS" => "x2",
            "XSHARP_WEAPON" => "beta",
            _ => null
        });
        Assert.Equal("beta", engine.Console.Variables["player_weapons"].String);
        Assert.Equal("beta", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
        Assert.False(engine.Console.Cheats);
    }

    [Fact]
    public void RemovingTheRequestedStartupWeaponRejectsTheEntireChange()
    {
        var engine = Engine();
        engine.TryUnlockWeapon("alpha");
        engine.TrySelectWeapon("alpha");
        engine.TrySetWeaponEnergy("alpha", 9);
        engine.ApplyInitialWeaponOptions(name => name switch
        {
            "XSHARP_CVAR_PLAYER_WEAPONS" => "none",
            "XSHARP_WEAPONS" => "x2",
            "XSHARP_WEAPON" => "alpha",
            _ => null
        });
        Assert.Equal("alpha", engine.SelectedSpecialWeapon.Id);
        Assert.Equal("alpha", Assert.Single(engine.UnlockedSpecialWeapons).Id);
        Assert.Equal(9, engine.GetWeaponEnergy("alpha"));
        Assert.Single(engine.Console.Lines, line => line.Kind == ConsoleLineKind.Warning);
    }

    private static void Execute(BaseEngine engine, string command)
    {
        engine.Console.Enqueue(command); engine.Console.AdvanceFrame();
    }
    [Fact]
    public void ListingIsReadOnlyWhileGivingAndRefillingRequireCheats()
    {
        var engine = Engine();
        Execute(engine, "weapon_list; weapon_give all");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("alpha: Alpha; unowned"));
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("without sv_cheats 1"));
        Execute(engine, "sv_cheats 1; weapon_give all; weapon_select beta; weapon_energy beta 2.5");
        Assert.Equal(2, engine.UnlockedSpecialWeapons.Count());
        Assert.Equal(640, engine.GetWeaponEnergy("beta"));
        Assert.Equal("beta", engine.SelectedSpecialWeapon.Id);
        Execute(engine, "weapon_give beta; weapon_list");
        Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("beta: Beta; selected; energy 28/28"));
    }
    [Fact]
    public void UnknownConsoleIdsNeverGiveOtherWeaponsAsASideEffect()
    {
        var engine = Engine();
        Execute(engine, "sv_cheats 1; weapon_give alpha,unknown");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("Unknown weapon 'unknown'"));
    }
    [Fact]
    public void StartupGrantsAndSelectsAfterRegistrationWithoutNeedingLiveCheats()
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name == "XSHARP_WEAPONS" ? "alpha,beta,alpha" : name == "XSHARP_WEAPON" ? "beta" : null);
        Assert.False(engine.Console.Cheats);
        Assert.Equal(2, engine.UnlockedSpecialWeapons.Count());
        Assert.Equal("beta", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
        engine.TrySetWeaponEnergy("beta", 123);
        engine.ApplyInitialWeaponOptions(_ => "all");
        Assert.Equal(123, engine.GetWeaponEnergy("beta")); // map loads cannot refill startup stock.
    }
    [Theory]
    [InlineData("alpha,unknown", "alpha")]
    [InlineData("alpha", "beta")]
    [InlineData("all", "unknown")]
    public void InvalidStartupRequestsAreAtomicAndWarnOnlyOnce(string inventory, string selection)
    {
        var engine = Engine();
        string Read(string name) => name == "XSHARP_WEAPONS" ? inventory : name == "XSHARP_WEAPON" ? selection : null;
        engine.ApplyInitialWeaponOptions(Read);
        Assert.Empty(engine.UnlockedSpecialWeapons); Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Single(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning);
        engine.ApplyInitialWeaponOptions(Read);
        Assert.Single(engine.Console.Lines, l => l.Kind == ConsoleLineKind.Warning);
    }
    [Fact]
    public void AllIncludesOnlyRegisteredContentAndBusterSelectionKeepsExistingOwnership()
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name == "XSHARP_WEAPONS" ? "all" : name == "XSHARP_WEAPON" ? "buster" : null);
        Assert.Equal(2, engine.UnlockedSpecialWeapons.Count()); Assert.Null(engine.SelectedSpecialWeapon);
        string saved = engine.GameManager.CaptureState();
        engine.TrySelectWeapon("alpha"); engine.TrySetWeaponEnergy("beta", 0);
        engine.GameManager.RestoreState(saved);
        Assert.Null(engine.SelectedSpecialWeapon); Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
    }

    [Fact]
    public void ArmorAbilitiesComeFromPartsAndRetainTheirResourcesAcrossUnequipping()
    {
        var engine = Engine();
        Assert.False(engine.TryUnlockWeapon("gamma"));
        Execute(engine, "sv_cheats 1; weapon_give gamma; weapon_list; armor_ability_list");
        Assert.Empty(engine.UnlockedSpecialWeapons);
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("Equip its X2 Body"));
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains("requires X2 Body; disabled"));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Assert.Equal("gamma", Assert.Single(engine.UnlockedSpecialWeapons).Id);
        Assert.Equal(0, engine.GetWeaponEnergy("gamma"));
        Execute(engine, "armor_ability_energy gamma 7; armor_ability_select gamma; weapon_give all");
        Assert.Equal("gamma", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(7, engine.GetWeaponEnergy("gamma")); // all neither grants nor refills an armor resource.
        engine.EquipArmor(ArmorParts.Body, null);
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Null(engine.GameManager.Context.SelectedWeaponId);
        Assert.DoesNotContain(engine.UnlockedSpecialWeapons, d => d.Id == "gamma");
        Assert.False(engine.TrySelectWeapon("gamma"));
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        Assert.Equal(7, engine.GetWeaponEnergy("gamma"));
        Assert.True(engine.TrySelectWeapon("gamma"));
    }

    [Theory]
    [InlineData("x2", "beta", 1)]
    [InlineData("X1,x2,beta", "alpha", 2)]
    [InlineData("all", "alpha", 2)]
    public void GameGroupsAndAllGrantWeaponsWithoutGrantingArmor(string request, string selected, int count)
    {
        var engine = Engine();
        engine.ApplyInitialWeaponOptions(name => name == "XSHARP_WEAPONS" ? request : name == "XSHARP_WEAPON" ? selected : null);
        Assert.Equal(count, engine.UnlockedSpecialWeapons.Count());
        Assert.Equal(selected, engine.SelectedSpecialWeapon.Id);
        Assert.Equal(ArmorParts.None, engine.PlayerArmorParts);
        Assert.False(engine.GameManager.Context.WeaponEnergy.ContainsKey("gamma"));
    }

    [Fact]
    public void StartupCanSelectAnEquippedArmorAbilityWithoutGrantingItAsAWeapon()
    {
        var engine = Engine(); engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        engine.ApplyInitialWeaponOptions(name => name == "XSHARP_ARMOR_ABILITY" ? "gamma" : name == "XSHARP_WEAPONS" ? "beta" : null);
        Assert.Equal("gamma", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(0, engine.GetWeaponEnergy("gamma"));
        Assert.Equal(0x1C00, engine.GetWeaponEnergy("beta"));
    }
}
