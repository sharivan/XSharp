namespace XSharp.Gameplay.X2;

/// <summary>Stationary buster or Crystal Hunter contact flash, small dispatcher 09 / subtype 01.</summary>
public sealed class NativeImpactSpark : NativeWallSlideDust
{
    public NativeImpactSpark() : base(1) { }
    public ushort WeaponSlotAddress
    {
        get; set;
    }
    public override byte NativeDispatchId => 9;
    protected override byte AnimationId => 1;
    protected override bool AdvanceAnimationOnSpawn => true;
    protected override bool EndsBeforeAnimationAdvance => false;

    private const string Weapons = "X Weapons";
    private const string Impact = "X2/LemonShotExplode";
    protected override string VisualSheet =>
        Engine.GetSpriteSheetByName(Weapons)?.GetFrameSequence(Impact) is { Count: 7 } ? Weapons : base.VisualSheet;
    protected override string VisualAnimation => SpriteSheetName == Weapons ? Impact : "WallKickEffect";

    protected override void OnCreate()
    {
        base.OnCreate();
        // $17:00..02 use the unflipped weapon cells even for a rightward shot.
        if (SpriteSheetName == Weapons)
            MirrorAnimationFromDirection = false;
    }

    // $2F:C6B2 advances the three images after four, two and one visible visits.
    protected override int VisualFrame => SpriteSheetName == Weapons
        ? OriginalState.AnimationFrame switch { 1 => 4, 2 => 6, _ => 0 } : 0;
}
