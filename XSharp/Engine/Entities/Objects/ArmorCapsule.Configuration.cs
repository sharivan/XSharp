using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using DialogueEntity = XSharp.Engine.Entities.HUD.Dialogue;

namespace XSharp.Engine.Entities.Objects;

public sealed partial class ArmorCapsule
{
    private ArmorParts configuredPart = ArmorParts.Legs;
    private bool configuredEnhanced, configuredHyper, rewardTriggered;
    private EntityReference<DialogueEntity> configuredDialogue;
    public DialogueEntity DialogueEntity
    { get => configuredDialogue; set => configuredDialogue = Engine.Entities.GetReferenceTo(value); }
    /// <summary>Selects native behavior and its optional prepared asset family.</summary>
    public OriginalGame Game
    {
        get;
        set
        {
            if (!Enum.IsDefined(value)) throw new ArgumentOutOfRangeException(nameof(value));
            if ((control != null || x1Control != null || x2Control != null) && value != field)
                throw new InvalidOperationException("A live capsule cannot change behavior profile.");
            field = value;
            if (!ResourcesCreated && SpriteSheetName != null) RefreshConfiguredBody();
        }
    } = OriginalGame.X3;
    public bool GrantUpgrade { get; set; } = true;
    public bool CheckOwnership { get; set; } = true;
    /// <summary>Penguin's mandatory boots scene is useful only for a strict X1
    /// player who has not unlocked dash. Authored capsules can leave this off.</summary>
    public bool RequireStrictX1Dash { get; set; }
    internal bool PlayerMeetsPresenceRequirement => !RequireStrictX1Dash ||
        Engine.PlayerProfile is StrictMegaManXPlayerProfile && !Engine.CanPlayerDash;
    /// <summary>Optional override within the selected native dialogue program set.
    /// File/plain-text dialogue is hosted by the general dialogue entity.</summary>
    public byte? DialogueMessage { get; set; }
    [Output("OnUpgradeGranted")] public event EntityActivatorEvent UpgradeGranted;
    [Output("OnReward")] public event EntityActivatorEvent Reward;
    [Output("OnActivated")] public event EntityActivatorEvent Activated;
    [Output("OnDialogueFinished")] public event EntityActivatorEvent DialogueFinished;
    [Output("OnAcquisitionFinished")] public event EntityActivatorEvent AcquisitionFinished;

    private void ConfigureReward(ArmorParts part, bool enhanced, bool hyper)
    {
        const ArmorParts all = ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs;
        if (part == all) hyper = true;
        if (part is not (ArmorParts.Helmet or ArmorParts.Arms or ArmorParts.Body or ArmorParts.Legs) && !(hyper && part == all))
            throw new ArgumentOutOfRangeException(nameof(part));
        if ((control != null || x1Control != null || x2Control != null) && (part != configuredPart || enhanced != configuredEnhanced || hyper != configuredHyper))
            throw new InvalidOperationException("A live capsule cannot change its reward.");
        var sequence = hyper ? X3CapsuleSequence.HyperChip : (part, enhanced) switch
        {
            (ArmorParts.Helmet, false) => X3CapsuleSequence.Helmet, (ArmorParts.Helmet, true) => X3CapsuleSequence.HelmetChip,
            (ArmorParts.Arms, false) => X3CapsuleSequence.Arms, (ArmorParts.Arms, true) => X3CapsuleSequence.ArmsChip,
            (ArmorParts.Body, false) => X3CapsuleSequence.Body, (ArmorParts.Body, true) => X3CapsuleSequence.BodyChip,
            _ => enhanced ? X3CapsuleSequence.LegsChip : X3CapsuleSequence.Legs
        };
        Sequence = sequence;
    }
    private void RefreshConfiguredBody()
    { SpriteSheetName = PaletteName = Game == OriginalGame.X1 ? X1CapsulePresentation.BodyKey : Game == OriginalGame.X2 ? X2CapsulePresentation.BodyKey : X3CapsulePresentation.BodyKey(Enhanced); }
    internal bool GrantConfiguredReward()
    {
        if (rewardTriggered) return false;
        rewardTriggered = true;
        bool granted = GrantUpgrade && (Game == OriginalGame.X3 && HyperChip
            ? Engine.TryAcquireX3HyperChip() : Engine.TryAcquireArmorCapsule(Game, Part, Enhanced));
        Reward?.Invoke(this, Engine.Player);
        if (granted) UpgradeGranted?.Invoke(this, Engine.Player);
        return granted;
    }
}
