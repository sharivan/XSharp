using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Levels;

namespace XSharp.Engine.Games;

[Flags]
public enum ArmorParts { None = 0, Helmet = 1, Body = 2, Arms = 4, Legs = 8 }
public enum PersistentItemKind { HeartTank, SubTank }

/// <summary>Common session state. It does not imply a campaign or stage progression.</summary>
public class SessionContext
{
    public int Lives { get; set; } = 2;
    public HashSet<string> CollectedItems { get; set; } = new(StringComparer.Ordinal);
    public ArmorParts Armor { get; set; }
    public Dictionary<string, int> WeaponEnergy { get; set; } = new(StringComparer.Ordinal);
    public string SelectedWeaponId { get; set; }
    public virtual void Validate()
    {
        if (Lives is < Consts.MIN_LIVES or > Consts.MAX_LIVES || CollectedItems == null || CollectedItems.Any(string.IsNullOrWhiteSpace) ||
            (Armor & ~(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs)) != 0 ||
            WeaponEnergy == null || WeaponEnergy.Any(entry => string.IsNullOrWhiteSpace(entry.Key) || entry.Value < 0) ||
            SelectedWeaponId != null && !WeaponEnergy.ContainsKey(SelectedWeaponId))
            throw new InvalidDataException("Invalid session state.");
    }
}

/// <summary>Optional campaign data, owned by a game rather than the engine/player.</summary>
public sealed class CampaignContext : SessionContext
{
    public HashSet<string> CompletedStages { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> HeartTanks { get; set; } = new(StringComparer.Ordinal);
    public HashSet<string> SubTanks { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, int> SubTankEnergy { get; set; } = new(StringComparer.Ordinal);
    public override void Validate()
    {
        base.Validate();
        if (CompletedStages == null || HeartTanks == null || SubTanks == null || SubTankEnergy == null ||
            CompletedStages.Concat(HeartTanks).Concat(SubTanks).Any(string.IsNullOrWhiteSpace) ||
            SubTankEnergy.Any(e => !SubTanks.Contains(e.Key) || e.Value is < 0 or > 32))
            throw new InvalidDataException("Invalid campaign progress.");
    }
}

/// <summary>Game/session policy independent of rendering, audio and ROM import.
/// Hosts choose a campaign, a single-stage demo, a level test session or a custom policy.</summary>
public abstract class GameManager
{
    private readonly Dictionary<string, LevelDefinition> levels;
    public string Id { get; }
    public LevelDefinition InitialLevel { get; }
    public ushort InitialCheckpoint { get; init; }
    public abstract SessionContext Context { get; }
    protected GameManager(string id, IEnumerable<LevelDefinition> definitions, string initialLevel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        Id = id; levels = definitions.ToDictionary(level => level.Id, StringComparer.Ordinal);
        InitialLevel = ResolveLevel(initialLevel);
    }
    public LevelDefinition ResolveLevel(string id) => levels.TryGetValue(id, out var level) ? level
        : id.StartsWith("file:", StringComparison.Ordinal) ? LevelDefinition.FromFile(id[5..])
        : throw new FileNotFoundException($"Level '{id}' is not registered with game manager '{Id}'.");
    public virtual void OnLevelLoaded(BaseEngine engine, LevelDefinition level) { }
    public virtual void OnPlayerSpawned(BaseEngine engine) { }
    public virtual void OnPlayerDeath(BaseEngine engine, Entities.Player player) => player.Lives--;
    /// <summary>Called after the player's exit teleport and fade have finished.
    /// Campaigns may override this to return to stage selection or advance the game.</summary>
    public virtual void OnPlayerTeleportCompleted(BaseEngine engine) => engine.ReloadLevel();
    public virtual void OnBossDefeated(BaseEngine engine, Entities.Player player)
    {
        if (engine.CurrentLevelDefinition != null) CompleteStage(engine.CurrentLevelDefinition.Id);
        player.StopMoving(); player.Invincible = true; player.InputLocked = true; player.FaceToScreenCenter();
        engine.PlayVictorySound(); engine.DoDelayedAction((int)(6.5 * 60), () => player.StartTeleporting(true));
    }
    public virtual void CompleteStage(string levelId) { }
    public virtual bool TryCollect(PersistentItemKind kind, string itemId) => Context.CollectedItems.Add(itemId);
    public bool WasCollected(string itemId) => Context.CollectedItems.Contains(itemId);
    public string CaptureState() => JsonSerializer.Serialize(new Snapshot(1, Id, Context is CampaignContext,
        JsonSerializer.SerializeToElement(Context, Context.GetType())));
    public void RestoreState(string json)
    {
        var snapshot = JsonSerializer.Deserialize<Snapshot>(json) ?? throw new InvalidDataException("Missing session state.");
        if (snapshot.Version != 1 || snapshot.ManagerId != Id || snapshot.Campaign != (Context is CampaignContext))
            throw new InvalidDataException("Session state belongs to another game manager or format.");
        // Resolve only the context type already owned by this registered manager.
        // The state document never selects or instantiates an arbitrary type.
        SessionContext restored = (SessionContext)snapshot.Context.Deserialize(Context.GetType());
        restored?.Validate();
        if (restored == null) throw new InvalidDataException("Missing session context.");
        RestoreContext(restored);
    }
    protected abstract void RestoreContext(SessionContext context);
    private sealed record Snapshot(int Version, string ManagerId, bool Campaign, JsonElement Context);
}

public class DemoGameManager : GameManager
{
    private SessionContext context = new();
    public override SessionContext Context => context;
    public DemoGameManager(string id, LevelDefinition level) : base(id, new[] { level }, level.Id) { }
    // A single-stage demo loops from checkpoint zero after the victory exit,
    // independently of the checkpoint reached (or selected for a test) before it.
    public override void OnPlayerTeleportCompleted(BaseEngine engine) => engine.LoadLevel(InitialLevel, 0);
    protected override void RestoreContext(SessionContext restored) => context = restored;
}

public sealed class LevelTestGameManager : GameManager
{
    private SessionContext context = new();
    public override SessionContext Context => context;
    public LevelTestGameManager(LevelDefinition level) : base("XSharp.LevelSandbox", new[] { level }, level.Id) { }
    public override void OnPlayerDeath(BaseEngine engine, Entities.Player player) { }
    protected override void RestoreContext(SessionContext restored) => context = restored;
}

public class CampaignGameManager : GameManager
{
    private CampaignContext context = new();
    public override CampaignContext Context => context;
    public CampaignGameManager(string id, IEnumerable<LevelDefinition> levels, string initialLevel) : base(id, levels, initialLevel) { }
    protected override void RestoreContext(SessionContext restored) => context = (CampaignContext)restored;
    public override void CompleteStage(string levelId) => context.CompletedStages.Add(levelId);
    public override void OnLevelLoaded(BaseEngine engine, LevelDefinition level)
        => engine.HealthCapacity = Consts.X_INITIAL_HEALT_CAPACITY + context.HeartTanks.Count * 2;
    public override bool TryCollect(PersistentItemKind kind, string itemId)
    {
        if (!base.TryCollect(kind, itemId)) return false;
        if (kind == PersistentItemKind.HeartTank) context.HeartTanks.Add(itemId);
        else { context.SubTanks.Add(itemId); context.SubTankEnergy.Add(itemId, 0); }
        return true;
    }
}
