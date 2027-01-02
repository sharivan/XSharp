using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using XSharp.Engine.Content;
using XSharp.Engine.Levels;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;

namespace XSharp.Engine.Games;

[Flags]
public enum ArmorParts
{
    None = 0, Helmet = 1, Body = 2, Arms = 4, Legs = 8
}
[Flags]
public enum RideArmorModels
{
    None = 0, Chimera = 1, Kangaroo = 2, Hawk = 4, Frog = 8
}
public enum PersistentItemKind
{
    HeartTank, SubTank
}
[Flags]
public enum X2ZeroParts
{
    None = 0, Head = 1, Body = 2, Legs = 4, All = Head | Body | Legs
}

// $1FB2 is shared with the pilot, saber and command gates. Only the
// three introduction latches belong to this history.
[Flags]
public enum X3BossIntroduction : byte
{
    None = 0, Bit = 0x04, Byte = 0x08, VileFortress = 0x10,
    All = Bit | Byte | VileFortress
}

/// <summary>Common session state. It does not imply a campaign or stage progression.</summary>
public class SessionContext : IJsonOnDeserializing, IJsonOnDeserialized
{
    // X2 $1FD9. Each of the eight rooms owns one bit.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public byte X2RematchMask { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public X3PoliceEncounter BitEncounter { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public X3PoliceEncounter ByteEncounter { get; set; }

    public bool FinishPoliceEncounter(X3Officer officer, int lethalColumn)
    {
        var encounter = officer switch
        {
            X3Officer.Bit => BitEncounter,
            X3Officer.Byte => ByteEncounter,
            _ => null
        };
        if (encounter?.Result != X3EncounterResult.Pending) return false;
        var finished = encounter with { Result = X3PoliceEncounter.ResultFor(officer, lethalColumn) };
        if (officer == X3Officer.Bit) BitEncounter = finished;
        else ByteEncounter = finished;
        return true;
    }

    /// <summary>Null before the X3 fortress encounter. False means Vile fled.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? VileDestroyed { get; set; }

    // X3 $00E0. Store the stage number, never an external path from a save.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VileReturnRoute? VileOrigin { get; set; }

    // Both bytes are local to Doppler III. Absent fields in existing
    // sessions mean no active selection and no completed rematch.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public byte DopplerPad { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public byte DopplerCompletionMask { get; set; }

    /// <summary>Host/test capacity override; zero keeps normal heart-tank progression.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int PlayerMaxHealthOverride { get; set; }
    /// <summary>X1 secret-technique ownership, independent of mixed armor equipment.</summary>
    public bool Hadouken { get; set; }
    public bool Shoryuken { get; set; }
    public bool ZSaber { get; set; }
    /// <summary>X3 $1FB2 bit 6. The saber bit alone does not set this flag.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool X3ZeroUnavailable { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public X3BossIntroduction X3BossIntroductions { get; set; }
    // Ordinary retries retain completed openings independently.
    // X3 does not assign either message a bit in the native $1FB2 history.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool X3SigmaIntroduced { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool X3KaiserIntroduced { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public ulong X3StageDialogues { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public string X3DialogueLevel { get; set; }

    /// <summary>X1 secret-capsule initialization attempts, including rejected visits, saturated
    /// independently of ownership. Retained across death/checkpoint reloads.</summary>
    public int HadoukenCapsuleVisits { get; set; }
    public int Lives { get; set; } = 2;
    public HashSet<string> CollectedItems { get; set; } = new(StringComparer.Ordinal);
    private ArmorParts armor;
    private bool restoringArmor;
    /// <summary>Legacy equipment mask. Assigning it resets source-specific equipment to profile defaults.</summary>
    public ArmorParts Armor
    {
        get => ArmorEquipment?.Parts ?? armor;
        set
        {
            armor = value;
            if (!restoringArmor)
                ArmorEquipment = null;
        }
    }
    /// <summary>Optional mixed loadout. Absent in older session snapshots.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ArmorLoadout ArmorEquipment
    {
        get; set;
    }
    // JSON object property order is not significant. The explicit loadout must
    // survive even if a consumer writes Armor after ArmorEquipment.
    void IJsonOnDeserializing.OnDeserializing()
    {
        restoringArmor = true;
    }

    void IJsonOnDeserialized.OnDeserialized()
    {
        restoringArmor = false;
    }

    /// <summary>Acquired X3 Ride Armor models, independent of the equipped player armor.</summary>
    public RideArmorModels RideArmors
    {
        get; set;
    }
    public Dictionary<string, int> WeaponEnergy { get; set; } = new(StringComparer.Ordinal);
    public string SelectedWeaponId
    {
        get; set;
    }
    public const int SubTankCapacity = 14;

    public HashSet<string> HeartTanks { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> SubTanks { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, int> SubTankEnergy { get; set; } = new(StringComparer.Ordinal);
    public List<string> SubTankOrder { get; set; } = [];
    public SubTankTransfer? ActiveSubTank
    {
        get; set;
    }
    public NativeX1ReserveContext NativeX1Reserves
    {
        get; set;
    }

    internal IEnumerable<string> OrderedSubTanks()
    {
        return SubTankOrder
        .Concat(SubTankEnergy.Keys).Concat(SubTanks).Where(SubTanks.Contains).Distinct(StringComparer.Ordinal);
    }

    public int GetSubTankEnergy(string id)
    {
        return System.Math.Clamp(SubTankEnergy.GetValueOrDefault(id), 0, SubTankCapacity);
    }

    internal void NormalizeSubTanks()
    {
        SubTankOrder = OrderedSubTanks().ToList();
        foreach (string id in SubTankOrder)
            SubTankEnergy[id] = GetSubTankEnergy(id);
    }

    public virtual void Validate()
    {
        try
        {
            ArmorEquipment?.Validate();
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid armor equipment.", error); }
        BitEncounter?.Validate();
        ByteEncounter?.Validate();
        if ((X3BossIntroductions & ~X3BossIntroduction.All) != 0)
            throw new InvalidDataException("Invalid X3 introduction history.");
        if (VileOrigin is { IsValid: false })
            throw new InvalidDataException("Invalid Vile fortress return route.");
        if (DopplerPad > 8 || DopplerPad != 0 && (DopplerCompletionMask & (1 << (DopplerPad - 1))) != 0)
            throw new InvalidDataException("Invalid Doppler rematch state.");
        if (PlayerMaxHealthOverride is < 0 or > 255 || HadoukenCapsuleVisits is < 0 or > 5 || Lives is < Consts.MIN_LIVES or > Consts.MAX_LIVES || CollectedItems == null || CollectedItems.Any(string.IsNullOrWhiteSpace) ||
            (Armor & ~(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs)) != 0 ||
            (armor & ~(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs)) != 0 ||
            (RideArmors & ~(RideArmorModels.Chimera | RideArmorModels.Kangaroo | RideArmorModels.Hawk | RideArmorModels.Frog)) != 0 ||
            WeaponEnergy == null || WeaponEnergy.Any(entry => string.IsNullOrWhiteSpace(entry.Key) || entry.Value < 0) ||
            SelectedWeaponId != null && !WeaponEnergy.ContainsKey(SelectedWeaponId))
            throw new InvalidDataException("Invalid session state.");
        if (HeartTanks == null || SubTanks == null || SubTankEnergy == null ||
            HeartTanks.Concat(SubTanks).Any(string.IsNullOrWhiteSpace) ||
            SubTankEnergy.Any(e => !SubTanks.Contains(e.Key) || e.Value is < 0 or > 32) ||
            SubTankOrder == null || SubTankOrder.Any(id => !SubTanks.Contains(id)) ||
            SubTankOrder.Distinct(StringComparer.Ordinal).Count() != SubTankOrder.Count ||
            ActiveSubTank is { } transfer && !transfer.IsValid(this))
            throw new InvalidDataException("Invalid player inventory.");
        NativeX1Reserves?.Validate(this);
    }
}

/// <summary>Optional native X1 reserve bytes and stable slot identities, including empty-byte underflow.</summary>
public sealed record NativeX1ReserveContext(ImmutableArray<string> SlotIds, X1ReserveBank.State Bank)
{
    internal NativeX1ReserveContext Synchronize(SessionContext campaign)
    {
        if (SlotIds.IsDefault || SlotIds.Length != 4 || Bank == null)
            throw new InvalidDataException("Invalid native X1 reserve context.");
        var bank = new X1ReserveBank();
        bank.Restore(Bank);
        if (bank.Active)
            return this;
        bool changed = false;
        for (int slot = 0; slot < 4; slot++)
        {
            bool owned = campaign.SubTanks.Contains(SlotIds[slot]);
            int raw = bank.Raw(slot);
            if (owned && ((raw & 128) == 0 || System.Math.Min(14, raw & 15) != campaign.GetSubTankEnergy(SlotIds[slot])))
            {
                bank.SetRaw(slot, 128 | campaign.GetSubTankEnergy(SlotIds[slot]));
                changed = true;
            }
            else if (!owned && (raw & 128) != 0)
            {
                bank.SetRaw(slot, 0);
                changed = true;
            }
        }
        if (!changed)
            return this;
        bank.OpenMenu();
        return this with
        {
            Bank = bank.Snapshot
        };
    }
    internal void Validate(SessionContext campaign)
    {
        if (SlotIds.IsDefault || SlotIds.Length != 4 || SlotIds.Any(string.IsNullOrWhiteSpace) || SlotIds.Distinct(StringComparer.Ordinal).Count() != 4)
            throw new InvalidDataException("Invalid native X1 reserve slot identities.");
        var bank = new X1ReserveBank();
        try
        {
            bank.Restore(Bank);
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid native X1 reserve bank.", error); }
        for (int slot = 0; slot < 4; slot++)
            if (((bank.Raw(slot) & 128) != 0) != campaign.SubTanks.Contains(SlotIds[slot]) ||
                (bank.Raw(slot) & 128) != 0 && campaign.GetSubTankEnergy(SlotIds[slot]) != System.Math.Min(14, bank.Raw(slot) & 15))
                throw new InvalidDataException("Native X1 reserves disagree with player inventory.");
        if (bank.Active && campaign.ActiveSubTank != null)
            throw new InvalidDataException("Conflicting reserve transfers.");
    }
}

/// <summary>Optional campaign data, owned by a game rather than the engine/player.</summary>
public sealed class CampaignContext : SessionContext
{
    /// <summary>Source-game Maverick stages1..8, distinct from authored level
    /// names. Fortress stages and minibosses cannot satisfy this inventory gate.</summary>
    public Dictionary<OriginalGame, HashSet<int>> DefeatedMavericks { get; set; } = new();
    public HashSet<string> CompletedStages { get; set; } = new(StringComparer.Ordinal);
    /// <summary>Original stage-context variant (X2 $1FAE / X3 $1FAF), independent of checkpoint.</summary>
    public byte NativeStageVariant
    {
        get; set;
    }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public X2HunterRooms X2HunterRooms { get; set; }

    /// <summary>X2's native heart placements ($1FD3).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public byte X2HeartTankMask { get; set; }
    /// <summary>X2's native reserve placements ($1FD0 bits 4..7), independent of meter order.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public byte X2SubTankMask { get; set; }

    /// <summary>X2's recovered Zero parts ($1FD6/$1FD7/$1FD8 bit 7). This does not enable Zero as a playable character.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public X2ZeroParts ZeroParts
    {
        get; set;
    }

    public override void Validate()
    {
        base.Validate();
        if ((X2SubTankMask & 15) != 0)
            throw new InvalidDataException("Invalid X2 reserve placement mask.");
        if (!X2HunterRooms.Valid)
            throw new InvalidDataException("Invalid X2 Hunter room assignment.");
        if (DefeatedMavericks == null || DefeatedMavericks.Any(entry => !Enum.IsDefined(entry.Key) || entry.Value == null ||
            entry.Value.Any(stage => stage is < 1 or > 8)) ||
            (ZeroParts & ~X2ZeroParts.All) != 0 || CompletedStages == null || CompletedStages.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException("Invalid campaign progress.");
    }

}

/// <summary>A reserve transfer in progress while the game is paused.</summary>
public sealed record SubTankTransfer(string TankId, OriginalGame Game, bool Full, int Remaining, int TicksUntilStep)
{
    /// <summary>Zero retains the custom reserve policy. Native X1 captures its original activation result.</summary>
    public int NativeHealthPerStep
    {
        get; init;
    }
    internal int Cadence => Game == OriginalGame.X1 ? 4 : 2;
    internal int HealthPerStep => NativeHealthPerStep != 0 ? NativeHealthPerStep : Game == OriginalGame.X1 && Full ? 2 : 1;

    internal bool IsValid(SessionContext context)
    {
        if (TankId == null || !context.SubTanks.Contains(TankId) || !Enum.IsDefined(Game) ||
            NativeHealthPerStep is < 0 or > 2 || NativeHealthPerStep != 0 && Game != OriginalGame.X1 ||
            TicksUntilStep < 1 || TicksUntilStep > Cadence || Remaining is < 1 or > SessionContext.SubTankCapacity * 2)
            return false;

        int units = context.GetSubTankEnergy(TankId);
        return Full && Game != OriginalGame.X1 ? Remaining / 2 == units :
            Remaining == units && (Full || units < SessionContext.SubTankCapacity);
    }
}

/// <summary>Game/session policy independent of rendering, audio and ROM import.
/// Hosts choose a campaign, a single-stage demo, a level test session or a custom policy.</summary>
public abstract class GameManager
{
    private readonly Dictionary<string, LevelDefinition> levels;
    public string Id
    {
        get;
    }
    public LevelDefinition InitialLevel
    {
        get;
    }
    public ushort InitialCheckpoint
    {
        get; init;
    }
    /// <summary>Show the X1 Intro password before handing the destination back to the host.
    /// Demo and level-test sessions normally return immediately.</summary>
    public bool ShowX1IntroPassword { get; init; }

    public abstract SessionContext Context
    {
        get;
    }
    protected GameManager(string id, IEnumerable<LevelDefinition> definitions, string initialLevel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        Id = id;
        levels = definitions.ToDictionary(level => level.Id, StringComparer.Ordinal);
        InitialLevel = ResolveLevel(initialLevel);
    }
    public LevelDefinition ResolveLevel(string id)
    {
        return levels.TryGetValue(id, out var level) ? level
        : id.StartsWith("file:", StringComparison.Ordinal) ? LevelDefinition.FromFile(id[5..])
        : throw new FileNotFoundException($"Level '{id}' is not registered with game manager '{Id}'.");
    }

    public virtual void OnLevelLoaded(BaseEngine engine, LevelDefinition level)
    {
        if (Context.X3DialogueLevel != null && Context.X3DialogueLevel != level.Id &&
            Context.VileOrigin == null && engine.Demo.ImportedStart == null)
            ResetSigmaOpenings(engine);
        engine.HealthCapacity = Context.PlayerMaxHealthOverride > 0 ? Context.PlayerMaxHealthOverride :
            Consts.X_INITIAL_HEALT_CAPACITY + Context.HeartTanks.Count * 2;
    }

    public virtual void OnPlayerSpawned(BaseEngine engine)
    {
    }
    public virtual void OnPlayerDeath(BaseEngine engine, Entities.Player player)
    {
        player.Lives--;
    }

    // Session-only preference. The X3 USA program requests both windows
    // unconditionally, so imported BK2 playback ignores this history.
    protected virtual bool RememberSigmaOpenings => false;

    public bool HasSeenX3SigmaOpening(BaseEngine engine, bool kaiser) =>
        RememberSigmaOpenings && engine.Demo.ImportedStart == null &&
        (kaiser ? Context.X3KaiserIntroduced : Context.X3SigmaIntroduced);

    public void CompleteX3SigmaOpening(BaseEngine engine, bool kaiser)
    {
        if (!RememberSigmaOpenings || engine.Demo.ImportedStart != null) return;
        if (kaiser) Context.X3KaiserIntroduced = true;
        else Context.X3SigmaIntroduced = true;
    }

    // Only scripted encounter messages. Capsules, branching text, imported
    // movies and Sigma's independent completion markers have other lifetimes.
    private ulong DialogueBit(BaseEngine engine, byte id) =>
        RememberSigmaOpenings && engine.Demo.ImportedStart == null &&
        id is >= 0x1A and <= 0x1E or 0x31 or 0x34 or 0x3B or 0x3C or >= 0x4A and <= 0x4C
            ? 1UL << (id - 0x10) : 0;

    internal bool HasSeenX3Dialogue(BaseEngine engine, byte id) =>
        (Context.X3StageDialogues & DialogueBit(engine, id)) != 0;

    internal void CompleteX3Dialogue(BaseEngine engine, byte id)
    {
        ulong bit = DialogueBit(engine, id);
        if (bit == 0) return;
        Context.X3StageDialogues |= bit;
        Context.X3DialogueLevel ??= engine.CurrentLevelDefinition?.Id;
    }

    protected void ResetSigmaOpenings(BaseEngine engine)
    {
        if (engine.Demo.ImportedStart != null) return;
        Context.X3StageDialogues = 0;
        Context.X3DialogueLevel = null;
        Context.X3SigmaIntroduced = Context.X3KaiserIntroduced = false;
    }

    /// <summary>Authored games own stage exit eligibility. Test/demo sessions have no stage-selection destination.</summary>
    public virtual bool CanExitLevel(BaseEngine engine)
    {
        return false;
    }

    public virtual void ExitLevel(BaseEngine engine)
    {
        if (!CanExitLevel(engine) || engine.Player is not { } player)
            return;
        player.StopMoving();
        player.Invincible = true;
        player.InputLocked = true;
        player.StartTeleporting(true);
    }
    /// <summary>Called after the player's exit teleport and fade have finished.
    /// Campaigns may override this to return to stage selection or advance the game.</summary>
    public virtual void OnPlayerTeleportCompleted(BaseEngine engine)
    {
        engine.ReloadLevel();
    }

    /// <summary>The native pause exit has completed its confirmation and black-screen wait.
    /// Route to the game's destination directly; no player teleport or stage update occurs here.</summary>
    public virtual void OnNativePauseMenuExit(BaseEngine engine)
    {
        OnPlayerTeleportCompleted(engine);
    }

    public virtual void OnBossDefeated(BaseEngine engine, Entities.Player player)
    {
        if (engine.CurrentLevelDefinition != null)
            CompleteStage(engine.CurrentLevelDefinition.Id);
        engine.BeginBossVictory(player);
    }
    public virtual void CompleteStage(string levelId)
    {
    }
    public virtual bool TryCollect(PersistentItemKind kind, string itemId)
    {
        if (!Context.CollectedItems.Add(itemId))
            return false;
        var context = Context;
        if (kind == PersistentItemKind.HeartTank)
            context.HeartTanks.Add(itemId);
        else if (context.SubTanks.Add(itemId))
        {
            // Old sessions may have reserve data without an explicit acquisition order.
            context.NormalizeSubTanks();
            if (context.NativeX1Reserves is { } native)
            {
                var bank = new X1ReserveBank();
                bank.Restore(native.Bank);
                int slot = Enumerable.Range(0, 4).FirstOrDefault(index => (bank.Raw(index) & 128) == 0, -1);
                if (slot >= 0)
                {
                    bank.SetRaw(slot, 128);
                    context.NativeX1Reserves = native with
                    {
                        SlotIds = native.SlotIds.SetItem(slot, itemId),
                        Bank = bank.Snapshot
                    };
                }
            }
        }
        return true;
    }
    public bool WasCollected(string itemId)
    {
        return Context.CollectedItems.Contains(itemId);
    }

    /// <summary>Native reward ownership survives equipment changes and level reloads.
    /// Authoring EquipArmor calls do not implicitly collect a capsule.</summary>
    public bool OwnsArmorUpgrade(OriginalGame game, ArmorParts slot, bool enhanced = false)
    {
        return Context.CollectedItems.Contains(ArmorUpgradeKey(game, slot, enhanced));
    }

    /// <summary>Record a reward already admitted by the engine's capsule policy.
    /// Reuses the existing session collection state and version-one save format.</summary>
    internal bool RecordArmorUpgrade(OriginalGame game, ArmorParts slot, bool enhanced)
    {
        if (!Context.CollectedItems.Add(ArmorUpgradeKey(game, slot, enhanced)))
            return false;
        // A native chip implies ownership of its underlying normal part, even
        // when that part was supplied by a startup/test configuration.
        if (enhanced)
            Context.CollectedItems.Add(ArmorUpgradeKey(game, slot, false));
        return true;
    }

    /// <summary>Explicit developer reset; ordinary unequipping never calls this.</summary>
    internal void ForgetArmorUpgrade(OriginalGame game, ArmorParts slot)
    {
        Context.CollectedItems.Remove(ArmorUpgradeKey(game, slot, false));
        if (game == OriginalGame.X3) Context.CollectedItems.Remove(ArmorUpgradeKey(game, slot, true));
    }

    private static string ArmorUpgradeKey(OriginalGame game, ArmorParts slot, bool enhanced)
    {
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (slot is not (ArmorParts.Helmet or ArmorParts.Body or ArmorParts.Arms or ArmorParts.Legs))
            throw new ArgumentOutOfRangeException(nameof(slot), "Select one armor slot.");
        if (enhanced && game != OriginalGame.X3)
            throw new ArgumentException("Only X3 parts have enhancement chips.", nameof(enhanced));
        return $"@armor-upgrade/{game}/{slot}/{(enhanced ? "enhanced" : "normal")}";
    }
    public string CaptureState()
    {
        if (Context.NativeX1Reserves is { } native)
            Context.NativeX1Reserves = native.Synchronize(Context);
        return JsonSerializer.Serialize(new Snapshot(1, Id, Context is CampaignContext,
            JsonSerializer.SerializeToElement(Context, Context.GetType())));
    }
    public void RestoreState(string json)
    {
        var snapshot = JsonSerializer.Deserialize<Snapshot>(json) ?? throw new InvalidDataException("Missing session state.");
        if (snapshot.Version != 1 || snapshot.ManagerId != Id || snapshot.Campaign != (Context is CampaignContext))
            throw new InvalidDataException("Session state belongs to another game manager or format.");
        // Resolve only the context type already owned by this registered manager.
        // The state document never selects or instantiates an arbitrary type.
        SessionContext restored = (SessionContext) snapshot.Context.Deserialize(Context.GetType());
        restored?.Validate();
        if (restored == null)
            throw new InvalidDataException("Missing session context.");
        restored.NormalizeSubTanks();
        RestoreContext(restored);
    }
    protected abstract void RestoreContext(SessionContext context);
    private sealed record Snapshot(int Version, string ManagerId, bool Campaign, JsonElement Context);

    public virtual bool HasDefeatedAllMavericks(OriginalGame game) => false;
}

public class DemoGameManager : GameManager
{
    private SessionContext context = new();
    public override SessionContext Context => context;
    public DemoGameManager(string id, LevelDefinition level) : base(id, new[] { level }, level.Id) { }
    // A single-stage demo loops from checkpoint zero after the victory exit,
    // independently of the checkpoint reached (or selected for a test) before it.
    public override void OnPlayerTeleportCompleted(BaseEngine engine)
    {
        engine.LoadLevel(InitialLevel, 0);
    }

    protected override void RestoreContext(SessionContext restored)
    {
        context = restored;
    }
}

public sealed class LevelTestGameManager : GameManager
{
    protected override bool RememberSigmaOpenings => true;

    private sealed class SandboxContext : SessionContext
    {
        // A save between the defeat signal and the exit teleport must carry
        // the restart reward, even when the destination is the same level.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool RefillAfterVictory { get; set; }
    }

    private SandboxContext context = new();
    private string stageId;
    public override SessionContext Context => context;
    public LevelTestGameManager(LevelDefinition level) : base("XSharp.LevelSandbox", new[] { level }, level.Id) { }

    public override void CompleteStage(string levelId)
    {
        if (levelId == stageId)
            context.RefillAfterVictory = true;
    }

    public override void OnLevelLoaded(BaseEngine engine, LevelDefinition level)
    {
        base.OnLevelLoaded(engine, level);
        // A transporter borrows a different map and returns to the same
        // stage without starting a new life.
        if (Context.VileOrigin != null) return;

        // A checkpoint retry selects the buster before the new HUD and
        // player are created, but retains all ammunition already spent.
        if (stageId != null || context.RefillAfterVictory)
            Context.SelectedWeaponId = null;
        if (context.RefillAfterVictory || stageId != null && stageId != level.Id)
        {
            // Level tests do not spend lives. A completed run or a stage
            // selection starts a fresh encounter, a checkpoint reload does not.
            ResetSigmaOpenings(engine);
            foreach (var weapon in engine.UnlockedSpecialWeapons)
                if (weapon.ArmorAbility == null)
                    Context.WeaponEnergy[weapon.Id] = weapon.EnergyCapacity;
            context.RefillAfterVictory = false;
        }
        stageId = level.Id;
    }

    public override void OnPlayerTeleportCompleted(BaseEngine engine)
    {
        // The sandbox selector can replace the launch map during the session.
        engine.ReloadLevel(engine.CurrentStage, 0);
    }

    public override void OnPlayerDeath(BaseEngine engine, Entities.Player player)
    {
    }
    protected override void RestoreContext(SessionContext restored)
    {
        context = (SandboxContext)restored;
    }
}

public class CampaignGameManager : GameManager
{
    private CampaignContext context = new();
    private X2TankPlacements x2Tanks;
    public override CampaignContext Context => context;
    /// <summary>Registered authored stage-selection destination. Without one, Escape is unavailable.</summary>
    public string StageSelectionLevelId
    {
        get; init;
    }
    /// <summary>Opt into the original acquired-weapon/variant gate for this campaign.
    /// Null uses completed authored level identities instead of assuming native stage numbers.</summary>
    public OriginalGame? NativeExitGame
    {
        get; init;
    }
    protected override bool RememberSigmaOpenings => true;

    public CampaignGameManager(string id, IEnumerable<LevelDefinition> levels, string initialLevel) : base(id, levels, initialLevel) { }

    public override void OnPlayerDeath(BaseEngine engine, Entities.Player player)
    {
        // Consuming the last reserve still grants another attempt.
        if (player.Lives == Consts.MIN_LIVES)
            ResetSigmaOpenings(engine);
        base.OnPlayerDeath(engine, player);
    }

    public override bool CanExitLevel(BaseEngine engine)
    {
        if (string.IsNullOrWhiteSpace(StageSelectionLevelId) || engine.CurrentLevelDefinition == null)
            return false;
        if (NativeExitGame is not { } game)
            return context.CompletedStages.Contains(engine.CurrentLevelDefinition.Id);
        return engine.CurrentGame == game && NativeStageExitRules.CanExit(game.ToString(), engine.CurrentLevel,
            context.NativeStageVariant, engine.HasNativeStageExitWeapon(game, engine.CurrentLevel));
    }
    public override void OnPlayerTeleportCompleted(BaseEngine engine)
    {
        if (engine.IntroPasswordScreen is { Finished: true } && StageSelectionLevelId != null)
            engine.LoadLevel(ResolveLevel(StageSelectionLevelId), 0);
        else
            base.OnPlayerTeleportCompleted(engine);
    }

    public override void OnNativePauseMenuExit(BaseEngine engine)
    {
        if (StageSelectionLevelId != null)
            engine.LoadLevel(ResolveLevel(StageSelectionLevelId), 0);
    }
    protected override void RestoreContext(SessionContext restored)
    {
        context = (CampaignContext) restored;
        x2Tanks?.Restore(context);
    }
    public override bool TryCollect(PersistentItemKind kind, string itemId)
    {
        if (!base.TryCollect(kind, itemId))
            return false;
        x2Tanks?.Collected(context, kind, itemId);
        return true;
    }
    public override void CompleteStage(string levelId)
    {
        context.CompletedStages.Add(levelId);
    }

    public override void OnLevelLoaded(BaseEngine engine, LevelDefinition level)
    {
        // Resolve configuration during loading, never for the first time on an Escape press.
        if (StageSelectionLevelId != null)
            _ = ResolveLevel(StageSelectionLevelId);
        x2Tanks = engine.CurrentLevelPackage is { Game: OriginalGame.X2, NativeControllersEnabled: true } package
            ? new X2TankPlacements(package, level.Id) : null;
        x2Tanks?.Restore(context);
        base.OnLevelLoaded(engine, level);
    }

    /// <summary>Optional source-game identity for original stage progression.
    /// NativeExitGame remains the fallback for existing native campaigns.</summary>
    public OriginalGame? SourceGame { get; init; }

    public bool RecordMaverickDefeat(OriginalGame game, int stage)
    {
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (stage is < 1 or > 8)
            throw new ArgumentOutOfRangeException(nameof(stage), "Original Maverick stages are1..8.");
        if (!context.DefeatedMavericks.TryGetValue(game, out var stages))
            context.DefeatedMavericks.Add(game, stages = new());
        return stages.Add(stage);
    }

    public override bool HasDefeatedAllMavericks(OriginalGame game)
    {
        return context.DefeatedMavericks.TryGetValue(game, out var stages) &&
            Enumerable.Range(1, 8).All(stages.Contains);
    }

    public override void OnBossDefeated(BaseEngine engine, Entities.Player player)
    {
        if (engine.X2FinalStage)
        {
            // $2A:D766 returns to $00:990E with $1FAE = 5. Map 05 is
            // shared, but this clear belongs to the fortress route.
            context.NativeStageVariant = 5;
            engine.BeginBossVictory(player);
            return;
        }
        if ((SourceGame ?? NativeExitGame) == engine.CurrentGame && engine.CurrentLevel is >= 1 and <= 8)
            RecordMaverickDefeat(engine.CurrentGame, engine.CurrentLevel);
        base.OnBossDefeated(engine, player);
    }

}
