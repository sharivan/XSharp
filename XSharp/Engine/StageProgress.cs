using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public StageVariant CurrentStageVariant => CurrentLevelDefinition?.Variant ?? StageVariant.Automatic;

    // $00:BFB8 selects 05 again. $00:9833 and $29:8000 distinguish
    // the return visit by $1FAE, independently of the weapon mask.
    public bool X2FinalStage => CurrentGame == OriginalGame.X2 && CurrentStage == 5 &&
        (CurrentStageVariant == StageVariant.X2Final || CurrentStageVariant == StageVariant.Automatic &&
            (Demo.ImportedStart is { Game: OriginalGame.X2 } start
                ? start.LowRam.Span[0x1FAE] == 4
                : GameManager?.Context is CampaignContext { NativeStageVariant: 4 }));

    // $29:BBBB tests the sign bits of all three inventory bytes.
    public bool X2RecoveredZero
    {
        get
        {
            if (CurrentGame != OriginalGame.X2) return false;
            if (Demo.ImportedStart is { Game: OriginalGame.X2 } start)
            {
                var ram = start.LowRam.Span;
                return (ram[0x1FD6] & ram[0x1FD7] & ram[0x1FD8] & 0x80) != 0;
            }
            return GameManager?.Context is CampaignContext { ZeroParts: X2ZeroParts.All };
        }
    }

    // Override only the dependency of the selected map. Other weapons and
    // the player's actual ammunition remain available to gameplay.
    internal bool HasStageWeapon(string weapon)
    {
        if (CurrentStageVariant != StageVariant.Automatic)
        {
            var required = (CurrentGame, CurrentStage, weapon) switch
            {
                (OriginalGame.X1, 2, "homing_torpedo") => StageVariant.OctopusDefeated,
                (OriginalGame.X1, 4, "shotgun_ice") => StageVariant.PenguinDefeated,
                (OriginalGame.X1, 6, "storm_tornado") => StageVariant.EagleDefeated,
                (OriginalGame.X3, 1, "gravity_well") => StageVariant.BeetleDefeated,
                (OriginalGame.X3, 3, "parasitic_bomb") => StageVariant.HornetDefeated,
                (OriginalGame.X3, 2 or 9, "triad_thunder") => StageVariant.CatfishDefeated,
                _ => StageVariant.Automatic
            };
            if (required != StageVariant.Automatic) return CurrentStageVariant == required;
        }
        // A movie's stage flags also apply when a weapon is not mounted in
        // this host. Ignore the local inventory and custom menu bindings.
        if (CurrentGame == OriginalGame.X3 && Demo.ImportedStart is { Game: OriginalGame.X3 } start)
        {
            int slot = System.Array.IndexOf(X3MenuWeaponIds, weapon, 0, 8) + 1;
            if (slot > 0) return start.HasX3Weapon(slot);
        }
        var session = GameManager?.Context;
        if (session?.WeaponEnergy.ContainsKey(weapon) == true) return true;

        // Campaign progress is independent of which weapon controllers the host mounted.
        // Use the native slots here, unaffected by custom pause-menu assignments.
        if (session is not CampaignContext campaign || Demo.ImportedStart != null ||
            !campaign.DefeatedMavericks.TryGetValue(CurrentGame, out var cleared)) return false;
        var ids = CurrentGame switch
        {
            OriginalGame.X1 => X1MenuWeaponIds,
            OriginalGame.X3 => X3MenuWeaponIds,
            _ => null
        };
        if (ids == null) return false;
        foreach (int stage in cleared)
        {
            int slot = Menus.NativeStageExitRules.RequiredWeaponSlot(CurrentGame.ToString(), stage);
            if (slot > 0 && ids[slot - 1] == weapon) return true;
        }
        return false;
    }

    // $00:9D0A..9D11 sets this on the nonzero-stage redirect.
    // It shares neither the story byte nor the saber's bit 7.
    public bool X3ZeroUnavailable => GameManager?.Context.X3ZeroUnavailable == true ||
        Demo.ImportedStart is { Game: OriginalGame.X3 } start && (start.LowRam.Span[0x1FB2] & 0x40) != 0;

    private byte ImportedProgress => Demo.ImportedStart is { Game: OriginalGame.X3 } start
        ? start.LowRam.Span[0x1FD8] : (byte)0;

    // Imported movies own the initial progress. Explicit F8 choices are
    // applied separately by ForStageVariant and VileStageAccessible.
    internal byte? X3StoryProgress => Demo.ImportedStart is { Game: OriginalGame.X3 } ? ImportedProgress :
        GameManager?.Context.VileDestroyed switch
        {
            true => 0x30,
            false => 0x20,
            // $00:C4E9 tests bit 4 before selecting the event stream.
            // A direct level test has no menu outcome to substitute.
            null when GameManager is CampaignGameManager campaign &&
                (campaign.SourceGame ?? campaign.NativeExitGame) == OriginalGame.X3 => 0,
            _ => null
        };

    internal bool BitAndByteDestroyed => CurrentStageVariant == StageVariant.BitAndByteDestroyed ||
        CurrentStageVariant == StageVariant.Automatic && (Demo.ImportedStart is { Game: OriginalGame.X3 }
            ? (ImportedProgress & 15) == 15 : BitDestroyed && ByteDestroyed);

    public bool BitDestroyed => CurrentStageVariant == StageVariant.BitAndByteDestroyed ||
        CurrentStageVariant == StageVariant.Automatic && (Demo.ImportedStart is { Game: OriginalGame.X3 }
            ? (ImportedProgress & 2) != 0 : GameManager?.Context.BitEncounter?.Result == X3EncounterResult.Destroyed);
    public bool ByteDestroyed => CurrentStageVariant == StageVariant.BitAndByteDestroyed ||
        CurrentStageVariant == StageVariant.Automatic && (Demo.ImportedStart is { Game: OriginalGame.X3 }
            ? (ImportedProgress & 12) == 12 : GameManager?.Context.ByteEncounter?.Result == X3EncounterResult.Destroyed);

    // The result controls the corridor and the two individual actors in
    // Godkarmachine's introduction. It must never rewrite a manual F8 choice.
    public bool TryEnterPoliceEncounter(X3Officer officer)
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage is < 1 or > 8 || GameManager == null) return false;
        var session = GameManager.Context;
        bool bit = officer == X3Officer.Bit;
        var previous = bit ? session.BitEncounter : session.ByteEncounter;
        int remembered = previous?.Stage ?? 0;
        bool resolved = previous is { Result: not X3EncounterResult.Pending };
        int acquired = 0;
        bool cleared;
        if (Demo.ImportedStart is { Game: OriginalGame.X3 } start)
        {
            var ram = start.LowRam.Span;
            for (int i = 0; i < 8; i++)
                if ((ram[0x1FBB + i * 2] | ram[0x1FBC + i * 2]) != 0) acquired++;
            int slot = Menus.NativeStageExitRules.RequiredWeaponSlot("X3", CurrentStage);
            cleared = ram[0x1FBA + 2 * slot] != 0;
            remembered = bit ? ram[0x1FD9] & 15 : ram[0x1FD9] >> 4;
            resolved = (ram[0x1FD8] & (bit ? 3 : 12)) != 0;
        }
        else
        {
            for (int stage = 1; stage <= 8; stage++)
                if (X3StageCleared(stage)) acquired++;
            cleared = X3StageCleared(CurrentStage);
        }
        if (!X3PoliceEncounter.CanEnter(officer, CurrentStage, acquired, cleared, remembered, resolved,
                () => (byte)RNG.NextValue())) return false;
        if (bit) session.BitEncounter = new(CurrentStage);
        else session.ByteEncounter = new(CurrentStage);
        return true;
    }

    internal bool StageObjectEnabled(ushort id) => (CurrentGame, CurrentStage, id) switch
    {
        (OriginalGame.X1, 4, 0x47) => !HasStageWeapon("shotgun_ice"),
        (OriginalGame.X3, 1, 0x0F) => !HasStageWeapon("gravity_well"),
        (OriginalGame.X3, 10, 0x45) => !BitAndByteDestroyed,
        (OriginalGame.X3, 10, 0x5A) => BitAndByteDestroyed,
        _ => true
    };

    private bool SkipX2VictoryPose()
    {
        // $08:B15B, B198 and B1C0 take the short path on the return
        // from the rematch hub after $2A:EFF7 selects variant four.
        if (X2FinalStage || CurrentStage == 12 && CurrentCheckpoint?.Point == 1) return true;
        // The native stage sets $1F39 during normal admission. Fortress
        // victories ignore the stage-weapon flag. A sandbox load may grant
        // every weapon without recording a single campaign clear.
        if (Demo.ImportedStart is { Game: OriginalGame.X2 } start)
        {
            var ram = start.LowRam.Span;
            return ram[0x1F39] == 0 || ram[0x1FAE] == 5 || CurrentStage <= 8 && ram[0x1FD4] != 0;
        }
        // $00:9700..970A sets $1FD4 unconditionally for the opening stage,
        // before looking up a weapon or asking the campaign about a repeat.
        if (CurrentStage == 0) return true;
        if (CurrentStage > 8 || GameManager?.Context is not CampaignContext campaign)
            return false;
        if (campaign.DefeatedMavericks.TryGetValue(OriginalGame.X2, out var cleared) && cleared.Contains(CurrentStage))
            return true;
        int slot = Menus.NativeStageExitRules.RequiredWeaponSlot("X2", CurrentStage);
        return slot > 0 && campaign.WeaponEnergy.ContainsKey(X2MenuWeaponIds[slot - 1]);
    }

    private bool CampaignClearedX3(int stage) => Demo.ImportedStart == null &&
        GameManager?.Context is CampaignContext campaign &&
        campaign.DefeatedMavericks.TryGetValue(OriginalGame.X3, out var cleared) && cleared.Contains(stage);

    private bool X3StageCleared(int stage) => CampaignClearedX3(stage) ||
        GameManager?.Context.WeaponEnergy.ContainsKey(X3MenuWeaponIds[Menus.NativeStageExitRules.RequiredWeaponSlot("X3", stage) - 1]) == true;

    /// <summary>Shared X3 access decision for transporters, the floor gate and explicit stage variants.</summary>
    public bool VileStageAccessible()
    {
        // Buffalo's power state is independent of the fortress gate.
        if (CurrentStage is 5 or 6 && CurrentStageVariant != StageVariant.Automatic)
            return CurrentStageVariant == StageVariant.VileAccessible;
        int acquired = 0;
        for (int stage = 1; stage <= 8; stage++)
            if (CampaignClearedX3(stage) || HasNativeStageExitWeapon(OriginalGame.X3, stage)) acquired++;
        return X3VerticalLiftControl.CanStart(true, acquired, (X3StoryProgress.GetValueOrDefault() & 0x30) != 0);
    }
}
