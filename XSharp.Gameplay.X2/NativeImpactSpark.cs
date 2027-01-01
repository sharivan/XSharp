namespace XSharp.Gameplay.X2;

/// <summary>Stationary buster or Crystal Hunter contact flash, small dispatcher 09 / subtype 01.</summary>
public sealed class NativeImpactSpark : NativeContactFlash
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

    // $2F:C6B2 advances the three images after four, two and one visible visits.
    protected override int VisualFrame => HasWeaponArt
        ? OriginalState.AnimationFrame switch { 1 => 4, 2 => 6, _ => 0 } : 0;
}

/// <summary>Sheet $17 image zero is shared by weapon hits and wall kicks.</summary>
public abstract class NativeContactFlash : NativeWallSlideDust
{
    protected NativeContactFlash(byte animationId) : base(animationId) { }

    private const string Weapons = "X Weapons";
    private const string Impact = "X2/LemonShotExplode";
    protected bool HasWeaponArt => SpriteSheetName == Weapons;
    protected override string VisualSheet =>
        Engine.GetSpriteSheetByName(Weapons)?.GetFrameSequence(Impact) is { Count: 7 } ? Weapons : base.VisualSheet;
    protected override string VisualAnimation => HasWeaponArt ? Impact : "WallKickEffect";

    protected override void OnCreate()
    {
        base.OnCreate();
        if (!HasWeaponArt) return;
        // The weapon contact is unflipped. Wall flashes follow slot +$11 bit 6.
        DefaultDirection = XSharp.Engine.Direction.LEFT;
        MirrorAnimationFromDirection = this is NativeWallKickDust;
    }
}
