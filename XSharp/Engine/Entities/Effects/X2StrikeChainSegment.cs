using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Effects;

public sealed class X2StrikeChainSegment : SpriteEffect
{
    [Precache] internal new static void Precache() => Engine.PrecacheStrikeChainArt();
    private EntityReference<X2StrikeChainWeapon> chain;
    private X2StrikeChainSegmentControl control = new();
    private long initializedFrame;
    public X2StrikeChainWeapon Chain { get => chain; set => chain = Engine.Entities.GetReferenceTo(value); }
    public int SegmentIndex { get; set; }
    internal int? ChainIndex => chain?.TargetIndex;
    internal X2StrikeChainSegmentControl Control => control;
    public SnesObjectSlot NativeSlot { get; set; }
    // $01:84A9 sets +$12 for both kinds of link. The active hook
    // moves the $0B48 scan to $00:CF00, after the nine weapon slots
    // ($10D8..$12D8) and before the small objects ($1818 onward).
    protected override int? ObjectSubmissionIndex => NativeSlot.Address != 0 && !MarkedToRemove
        ? 0x1318 + (NativeSlot.Address - 0x0B48) / 32 : base.ObjectSubmissionIndex;
    protected override byte? OriginalObjectQueue => NativeSlot.Address != 0 && !MarkedToRemove
        ? (byte)4 : base.OriginalObjectQueue;

    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate() { base.OnCreate(); SpriteSheetName = BaseEngine.StrikeChainSheet; SetAnimationNames("Original"); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); initializedFrame = Engine.FrameCounter; DefaultDirection = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false; KillOnOffscreen = false;
        control.Begin(Chain.Charged); Sync();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink()
    {
        base.OnThink();
        if (Chain == null || !Chain.Alive || Chain.MarkedToRemove || !Chain.Control.RopeActive) { Kill(); return; }
        if (Engine.FrameCounter != initializedFrame) control.Step();
        Sync();
    }
    private void Sync()
    {
        if (Chain == null || !Chain.Control.RopeActive) { Visible = false; return; }
        Origin = NativeSlot.ApplyFractions(Chain.Control.SegmentOrigin(SegmentIndex)); Direction = Chain.Direction;
        Visible = true; SetCurrentAnimationByName("Original", control.Image); Animating = false; PaletteName = BaseEngine.StrikeChainSheet;
    }
    protected override void DoPhysics() { }
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0) SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12).Pool.Release(Index, Origin);
        NativeSlot = default; base.OnDeath();
    }
}
