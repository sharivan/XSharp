using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;

namespace XSharp.Gameplay.X2;

/// <summary>
/// A campaign whose initial inventory and level can come from the X2 selector.
/// An already running host can install this manager at startup, then submit
/// the completed selection once. The host retains its own player profile.
/// </summary>
public sealed class X2StageCampaign : CampaignGameManager
{
    private int? firstSpawnLives;
    public X2SelectedStage? Selection { get; private set; }

    /// <summary>Current $1FD6..$1FD8, including room changes since the
    /// selection. The original handoff itself stays immutable.</summary>
    public X2HunterPositions Hunters
    {
        get
        {
            byte Slot(X2Hunter hunter) => (byte) (Context.X2HunterRooms[hunter] |
                ((Context.ZeroParts & X2HunterRooms.Part(hunter)) != 0 ? 128 : 0));
            return new(Slot(X2Hunter.Agile), Slot(X2Hunter.Serges), Slot(X2Hunter.Violen));
        }
    }

    public X2StageCampaign(string id, IEnumerable<LevelDefinition> levels, string initialLevel)
        : base(id, levels, initialLevel)
    {
        SourceGame = OriginalGame.X2;
        NativeExitGame = OriginalGame.X2;
    }

    internal X2StageCampaign(string id, X2SelectedStage selected)
        : this(id, [selected.Level], selected.Level.Id)
    {
        InitialCheckpoint = selected.Handoff.Checkpoint;
        Bind(selected);
    }

    private void Bind(X2SelectedStage selected)
    {
        var initial = selected.CreateContext();
        base.RestoreContext(initial);
        firstSpawnLives = initial.Lives;
        Selection = selected;
    }

    /// <summary>Enter the selected package through the normal engine level loader.</summary>
    public void LoadSelectedStage(BaseEngine engine, X2SelectedStage selected)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(selected);
        if (!ReferenceEquals(engine.GameManager, this) || Selection != null)
            throw new InvalidOperationException("Expected the installed X2 campaign awaiting its first selection.");

        var registered = ResolveLevel(selected.Level.Id);
        if (!ReferenceEquals(registered, selected.Level) && (selected.Level.FilePath == null ||
            registered.FilePath != selected.Level.FilePath || registered.Variant != selected.Level.Variant))
            throw new InvalidOperationException("This campaign registered a different level with the same ID.");

        var previous = Context;
        var previousPackage = engine.CurrentLevelPackage;
        Bind(selected);
        try
        {
            engine.LoadLevel(selected.Level, selected.Handoff.Checkpoint);
        }
        catch when (ReferenceEquals(engine.CurrentLevelPackage, previousPackage))
        {
            // The engine rejected the package during preparation, before replacing the level.
            base.RestoreContext(previous);
            firstSpawnLives = null;
            Selection = null;
            throw;
        }
    }

    public override void OnLevelLoaded(BaseEngine engine, LevelDefinition level)
    {
        if (firstSpawnLives.HasValue && Selection is { } selected)
        {
            if (level.Id != selected.Level.Id || engine.CurrentLevelPackage == null)
                throw new InvalidDataException("The X2 campaign did not load its selected package.");
            selected.ValidateLevel(engine.CurrentLevelPackage);
        }
        base.OnLevelLoaded(engine, level);
    }

    public override void OnPlayerSpawned(BaseEngine engine)
    {
        base.OnPlayerSpawned(engine);
        if (firstSpawnLives is not int lives)
            return;

        // BaseEngine.SpawnX restores its cached pre-load lives after Player.Spawn.
        // Apply the initial progression once, then leave deaths and retries alone.
        engine.Player.Lives = lives;
        firstSpawnLives = null;
    }

    protected override void RestoreContext(SessionContext restored)
    {
        // Only an old snapshot with the selected meters and no placement
        // mask needs the original handoff. A new snapshot owns its flags.
        if (restored is CampaignContext { X2SubTankMask: 0 } campaign && Selection is { } selected &&
            campaign.SubTanks.Contains("@x2/reserve/0"))
            campaign.X2SubTankMask = (byte) (selected.Progress[0x1FD0 - X2StageProgress.Address] & 0xF0);
        base.RestoreContext(restored);
        if (firstSpawnLives.HasValue)
            firstSpawnLives = restored.Lives;
    }
}
