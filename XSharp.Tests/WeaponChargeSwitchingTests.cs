using System.Reflection;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe ChargeSwitchPlayer(OriginalGame game, Action<bool> fired)
    {
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        engine.EquipArmor(ArmorParts.Arms, new(game));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("charge-switch", new("fixture", () => new MemoryStream())));
        engine.EquipArmor(ArmorParts.Arms, new(game));
        foreach (string id in new[] { "charge-a", "charge-b" })
        {
            engine.RegisterSpecialWeapon(new(id, id, 28, 0)
            { ChargeGame = game, ChargedShotCost = 0 },
                new(_ => { fired(false); return true; })
                { ChargedFire = _ => { fired(true); return true; } });
            Assert.True(engine.TryUnlockWeapon(id));
        }
        player.PushKeys(Keys.SHOT);
        player.PushKeys(Keys.SHOT);
        return player;
    }

    [Theory]
    [InlineData(OriginalGame.X2, 139, 6, false)]
    [InlineData(OriginalGame.X2, 140, 8, true)]
    [InlineData(OriginalGame.X2, 201, 10, true)]
    [InlineData(OriginalGame.X3, 139, 6, false)]
    [InlineData(OriginalGame.X3, 140, 8, true)]
    [InlineData(OriginalGame.X3, 201, 10, true)]
    public void SwitchingFromBusterPreservesTheChargeClockAndReleasesTheSelectedWeapon(
        OriginalGame game, byte counter, byte phase, bool charged)
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(game, shots.Add);
        byte stock = phase == 10 ? (byte)2 : phase == 8 ? (byte)1 : (byte)0;
        player.RestoreNativeBusterCharge(new(counter, phase, phase == 6 ? (byte)2 : (byte)1, 2, 4, stock, stock));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(counter, player.NativeBusterChargeState.Counter);
        Assert.Equal(phase, player.NativeBusterChargeState.Phase);
        byte expectedStock = game == OriginalGame.X2 ? stock : (byte)0;
        Assert.Equal(expectedStock, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(expectedStock, player.NativeBusterChargeState.SecondStored);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(new[] { charged }, shots);
        Assert.False(player.BusterChargeSoundActive);
    }

    [Theory]
    [InlineData(true, ArmorParts.Helmet)]
    [InlineData(false, ArmorParts.Helmet)]
    [InlineData(true, ArmorParts.Body)]
    [InlineData(false, ArmorParts.Body)]
    public void ArmorToolCarriesTheHeldX2ChargeOnlyWhenPreservationIsEnabled(bool preserve, ArmorParts part)
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X2, shots.Add);
        string tool = part == ArmorParts.Helmet ? BaseEngine.ItemTracerWeaponId : BaseEngine.GigaCrushWeaponId;
        engine.EquipArmor(part, new(OriginalGame.X2));
        int activations = 0;
        engine.RegisterSpecialWeapon(new(tool, tool, 1, 0)
        {
            SourceGame = OriginalGame.X2, ArmorAbility = new(OriginalGame.X2, part)
        }, _ => { activations++; return true; });
        engine.PreserveChargeOnWeaponSwitch = preserve;
        player.RestoreNativeBusterCharge(new(120, 6, 2, 2, 0));
        Assert.True(engine.TrySelectWeapon(tool));
        for (int i = 0; i < 20; i++) TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(preserve ? 140 : 19, player.NativeBusterChargeState.Counter);
        Assert.Equal(preserve ? 8 : 2, player.NativeBusterChargeState.Phase);
        Assert.True(engine.TrySelectWeapon("charge-a"));
        TickOnlyWeaponInput(player, Keys.NONE);
        if (preserve) Assert.Equal(new[] { true }, shots);
        else Assert.Empty(shots);
        Assert.Equal(0, activations);

        Assert.True(engine.TrySelectWeapon(tool));
        TickOnlyWeaponInput(player, Keys.SHOT);
        for (int i = 0; i < 150; i++) TickOnlyWeaponInput(player, Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(1, activations);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.False(player.BusterChargeSoundActive);
    }

    [Fact]
    public void InvalidAndUnchangedSelectionsNeverEraseCharge()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        var state = new SnesBusterChargeControl.State(50, 4, 4, 2, 0);
        player.RestoreNativeBusterCharge(state);
        Assert.False(engine.TrySelectWeapon("missing"));
        Assert.True(engine.TrySelectWeapon(null!));
        Assert.Equal(state, player.NativeBusterChargeState);
    }

    [Fact]
    public void SwitchingAnIdleX2CounterKeepsOnlyTheElapsedTime()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        var state = new SnesBusterChargeControl.State(150, 0, 0, 0, 0);
        player.RestoreNativeBusterCharge(state);
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(state, player.NativeBusterChargeState);
        Assert.False(player.BusterChargeSoundActive);
    }

    [Fact]
    public void SwitchingAnAlreadyStoredSecondBusterShotStillCancelsItsStock()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        player.RestoreNativeBusterCharge(new(200, 0, 1, 2, 4, 0, 2));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(new SnesBusterChargeControl.State(200, 0, 0, 0, 4), player.NativeBusterChargeState);
        Assert.False(player.BusterChargeSoundActive);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(0, 2, 0, 0, 4), player.NativeBusterChargeState);
    }

    [Fact]
    public void SwitchingBetweenSpecialWeaponsAndBackRestoresBusterStocksOnlyWhileStillCharging()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.True(engine.TrySelectWeapon("charge-b"));
        Assert.Equal((byte)150, player.NativeBusterChargeState.Counter);
        Assert.Equal((byte)1, player.NativeBusterChargeState.FirstStored);
        Assert.Equal((byte)1, player.NativeBusterChargeState.SecondStored);
        Assert.True(engine.TrySelectWeapon(null!));
        Assert.Equal((byte)150, player.NativeBusterChargeState.Counter);
        Assert.Equal((byte)1, player.NativeBusterChargeState.FirstStored);
        Assert.Equal((byte)1, player.NativeBusterChargeState.SecondStored);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.True(player.NativeArmFiringState.Active);
    }

    [Fact]
    public void ChargeCancellationCanBeSelectedAndSurvivesConsoleSnapshots()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X3, _ => { });
        Assert.Equal("1", engine.Console.Variables["sv_weapon_preserve_charge"].String);
        Assert.True(engine.Console.Variables["sv_weapon_preserve_charge"].AffectsSimulation);
        engine.Console.ExecuteRecorded("sv_weapon_preserve_charge 0");
        var capture = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var restore = typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", BindingFlags.Instance | BindingFlags.NonPublic)!;
        string saved = (string)capture.Invoke(engine, null)!;
        engine.Console.ExecuteRecorded("sv_weapon_preserve_charge 1");
        restore.Invoke(engine, [saved]);
        Assert.False(engine.PreserveChargeOnWeaponSwitch);
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(default, player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void RestoringAnAbsentSaberPreservesTheBusterAlreadyLoadedFromTheSnapshot(OriginalGame game)
    {
        var player = ChargeSwitchPlayer(game == OriginalGame.X1 ? OriginalGame.X2 : game, _ => { });
        // A previous session set the console value. Deserializing GameManager
        // has already applied the new inventory when console callbacks run.
        var console = ConsoleForTest();
        Execute(console, "sv_cheats 1");
        Execute(console, "player_z_saber 1");
        Assert.True(engine.PlayerHasZSaber);
        engine.PlayerHasZSaber = false;
        if (game == OriginalGame.X1)
        {
            engine.PlayerBuster = BusterProfile.X1Strict;
            engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
            player.RestoreX1BusterCharge(new(40, 4, 2, 2, 0, true));
        }
        else
        {
            player.RestoreNativeBusterCharge(new(201, 10, 1, 1, 4, 2, 2));
            player.RestoreNativeArmFallRemainder(true);
        }
        Assert.False(engine.PlayerHasZSaber);
        var x1 = player.X1BusterChargeState;
        var native = player.NativeBusterChargeState;
        var falling = player.NativeArmFallRemainder;
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var saved = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", hidden)!.Invoke(engine, null);
        typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", hidden)!.Invoke(engine, [saved]);
        Assert.Equal(x1, player.X1BusterChargeState);
        Assert.Equal(native, player.NativeBusterChargeState);
        Assert.Equal(falling, player.NativeArmFallRemainder);
    }

    [Fact]
    public void OnlyRemovingAnEquippedSaberCancelsThePendingCharge()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X3, _ => { });
        player.RestoreNativeBusterCharge(new(201, 10, 1, 1, 4, 2, 2));
        var charge = player.NativeBusterChargeState;
        engine.PlayerHasZSaber = false;
        Assert.Equal(charge, player.NativeBusterChargeState);
        engine.PlayerHasZSaber = true;
        player.RestoreNativeBusterCharge(new(201, 12, 1, 1, 8, 0, 0, 128));
        engine.PlayerHasZSaber = true;
        Assert.Equal((byte)128, player.NativeBusterChargeState.SaberStored);
        engine.PlayerHasZSaber = false;
        Assert.Equal(default, player.NativeBusterChargeState);
    }

    [Fact]
    public void PreservedSpecialChargeSurvivesRuntimeSnapshotAndFiresOnRelease()
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X2, shots.Add);
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        var expected = player.NativeBusterChargeState;
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", hidden)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", hidden)!;
        string json = (string)capture.Invoke(engine, null)!;
        restore.Invoke(engine, [null]);
        Assert.False(player.BusterChargeSoundActive);
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(new[] { true }, shots);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void MissingChargedWeaponRestoresStrictX1BusterAndKeepsAmmo(OriginalGame game)
    {
        static Probe SandboxPlayer(LadderGapPhysicsTests host)
        {
            host.engine.ConsoleAutoConfig = false;
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(host.engine,
                new LevelTestGameManager(new("fixture", () => new MemoryStream())));
            var player = host.PrepareNativeChargeHost();
            host.engine.PlayerProfile = PlayerProfile.X1Strict;
            return player;
        }

        const string id = "optional-weapon";
        var source = SandboxPlayer(this);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        engine.RegisterSpecialWeapon(new(id, "Optional", 28, 1)
            { ChargeGame = game, ChargedShotCost = 2 },
            new(_ => false) { ChargedFire = _ => false });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySetWeaponEnergy(id, 11));
        Assert.True(engine.TrySelectWeapon(id));
        TickOnlyWeaponInput(source, Keys.SHOT);
        TickOnlyWeaponInput(source, Keys.SHOT);
        if (game == OriginalGame.X1)
            Assert.NotEqual(default, source.X1BusterChargeState);
        else
        {
            Assert.Equal(game, source.NativeChargeGame);
            Assert.Equal(2, source.NativeBusterChargeState.Phase);
        }

        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        string session = engine.GameManager.CaptureState();
        var console = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", hidden)!.Invoke(engine, null);
        var charge = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", hidden)!.Invoke(engine, null);
        Assert.NotNull(charge);

        // BaseEngine.Deserialize restores the session and charge before the optional console snapshot.
        using var target = new LadderGapPhysicsTests();
        var restored = SandboxPlayer(target);
        target.engine.GameManager.RestoreState(session);
        Assert.Equal(id, target.engine.GameManager.Context.SelectedWeaponId);
        typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", hidden)!.Invoke(target.engine, [charge]);
        typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", hidden)!.Invoke(target.engine, [console]);

        Assert.Null(target.engine.GameManager.Context.SelectedWeaponId);
        Assert.Equal("buster", target.engine.Console.Variables["player_weapon"].String);
        Assert.Equal(11, target.engine.GameManager.Context.WeaponEnergy[id]);
        Assert.Single(target.engine.Console.Lines, line => line.Kind == ConsoleLineKind.Warning && line.Text.Contains(id));
        Assert.True(restored.UsesX1Charge);
        Assert.Equal(default, restored.X1BusterChargeState);
        Assert.Equal(default, restored.NativeBusterChargeState);
        Assert.False(restored.BusterChargeSoundActive);
    }

    [Fact]
    public void SameFamilySelectionKeepsTheParticleActorAndDoesNotRestartTheChargeCue()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        var effect = engine.StartChargingEffect(player).Target;
        typeof(Player).GetField("chargingEffect", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, engine.Entities.GetReferenceTo(effect));
        effect.CreateResources(); effect.NotifySpawn(); effect.PostSpawn();
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Same(effect, player.ChargingEffect);
        Assert.False(effect.MarkedToRemove);
        Assert.Empty(cues);
    }

    [Fact]
    public void MixedFamilySelectionRetiresOldParticlesBeforeStartingTheNewCue()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        engine.RegisterSpecialWeapon(new("cross-game", "Cross-game", 28, 0)
        { ChargeGame = OriginalGame.X3, ChargedShotCost = 0 },
            new(_ => true) { ChargedFire = _ => true });
        Assert.True(engine.TryUnlockWeapon("cross-game"));
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        var effect = engine.StartChargingEffect(player).Target;
        typeof(Player).GetField("chargingEffect", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, engine.Entities.GetReferenceTo(effect));
        effect.CreateResources(); effect.NotifySpawn(); effect.PostSpawn();
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cue =>
        {
            Assert.True(effect.MarkedToRemove);
            cues.Add(cue);
        };
        Assert.True(engine.TrySelectWeapon("cross-game"));
        Assert.True(effect.MarkedToRemove);
        Assert.False(effect.Visible);
        Assert.Null(player.ChargingEffect);
        Assert.Equal((byte)150, player.NativeBusterChargeState.Counter);
        Assert.Equal(OriginalGame.X3, Assert.Single(cues).Game);
    }

    [Fact]
    public void UnchargeableSelectionClearsProgressInsteadOfHidingAStoredCharge()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => { });
        engine.RegisterSpecialWeapon(new("ordinary-only", "Ordinary only", 28, 0), _ => true);
        engine.TryUnlockWeapon("ordinary-only");
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        Assert.True(engine.TrySelectWeapon("ordinary-only"));
        Assert.True(engine.TrySelectWeapon(null!));
        Assert.Equal(default, player.NativeBusterChargeState);
        Assert.False(player.BusterChargeSoundActive);
    }

    [Fact]
    public void MixedX1AndX2SelectionTranslatesClockTimeWithoutAdvancingTheWorld()
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X2, shots.Add);
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        player.RestoreX1BusterCharge(new(40, 4, 2, 2, 0, true));
        var origin = player.Origin;
        long frame = engine.FrameCounter;
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal((byte)139, player.NativeBusterChargeState.Counter);
        Assert.Equal((byte)6, player.NativeBusterChargeState.Phase);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(frame, engine.FrameCounter);
        TickOnlyWeaponInput(player, Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(new[] { true }, shots);
    }

    [Fact]
    public void MixedChargeCanReturnToTheStrictX1BusterWithoutMovingOrFiring()
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X2, shots.Add);
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        player.RestoreX1BusterCharge(new(40, 4, 2, 2, 0, true));
        var origin = player.Origin;
        long frame = engine.FrameCounter;
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.True(engine.TrySelectWeapon(null!));
        Assert.Equal((byte)40, player.X1BusterChargeState.Countdown);
        Assert.Equal((byte)4, player.X1BusterChargeState.Phase);
        Assert.Equal((byte)2, player.X1BusterChargeState.PaletteLevel);
        Assert.True(player.X1BusterChargeState.SoundActive);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(frame, engine.FrameCounter);
        Assert.Empty(shots);
    }

    [Theory]
    [InlineData("0", false)]
    [InlineData("1", true)]
    public void ChargeSwitchPolicyCanBeConfiguredAtStartupAndIsArchived(string value, bool expected)
    {
        engine.PreserveChargeOnWeaponSwitch = !expected;
        engine.Console.ApplyEnvironment(name => name == "XSHARP_CVAR_SV_WEAPON_PRESERVE_CHARGE" ? value : null);
        Assert.Equal(expected, engine.PreserveChargeOnWeaponSwitch);
        // Launch overrides follow the shared console policy: they must not
        // overwrite the user's archived preference until explicitly changed.
        Assert.Contains($"sv_weapon_preserve_charge \"{(expected ? "0" : "1")}\"", engine.Console.ExportConfig());
        engine.Console.ExecuteRecorded("sv_weapon_preserve_charge " + value);
        Assert.Contains($"sv_weapon_preserve_charge \"{value}\"", engine.Console.ExportConfig());
    }
}
