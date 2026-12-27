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
    protected override string VisualAnimation => "WallKickEffect";
    protected override int VisualFrame => 0; // Native sprite-17 artwork remains separately audited.
}
