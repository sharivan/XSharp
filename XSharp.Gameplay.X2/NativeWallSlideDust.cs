using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
namespace XSharp.Gameplay.X2;

public readonly record struct X2WallDustOriginalState(byte AnimationRemaining, byte AnimationFlags,
    byte AnimationFrame, ushort AnimationScript);

/// <summary>Small effect $10. Wall dust and rising particles share sheet $17 and its script clock.</summary>
public class NativeWallSlideDust : SpriteEffect
{
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    private NativeAnimation animation;
    private SnesObjectSlot slot;
    [XSharp.Serialization.NamedSnapshotOnly] private bool rising;
    protected virtual byte AnimationId => 0;
    private const byte WallEffectSheet = 0x17;
    protected virtual byte AnimationSheet => WallEffectSheet;

    // Dispatch $10 also hosts unrelated effects using other sheets.
    public static bool SupportsOriginalSlot(ReadOnlySpan<byte> slot) =>
        slot.Length == 32 && slot[0] != 0 && slot[10] == 0x10 && slot[22] == WallEffectSheet;
    protected virtual bool AdvanceAnimationOnSpawn => false;
    protected virtual bool EndsBeforeAnimationAdvance => true;
    public virtual byte NativeDispatchId => 0x10;
    protected virtual string VisualAnimation => "WallSlideEffect";
    protected virtual int VisualFrame => System.Math.Min(animation.Frame == 31 ? 5 : animation.Frame - 3, 5);
    public NativeWallSlideDust() : this(0) { }
    protected NativeWallSlideDust(byte animationId) : this(WallEffectSheet, animationId) { }
    protected NativeWallSlideDust(byte sheet, byte animationId) => animation = new(sheet, animationId);
    public bool FacingRight
    {
        get; set;
    }
    public ushort NativeSlotAddress => slot.Address;

    // $00:D88C selects the list from +$12 before $00:D42A visits each
    // owner. Within a list, small slots follow the player weapon pass.
    // The $10 presets can select different lists on the same sheet.
    protected override byte? OriginalObjectQueue => slot.Address == 0 ? base.OriginalObjectQueue : this switch
    {
        NativeImpactSpark => 0xFF,
        NativeDashDust => 0,
        NativeDashSpark or NativeWallKickDust => 2,
        _ when rising => 0,
        _ => base.OriginalObjectQueue
    };

    protected override int? ObjectSubmissionIndex => slot.Address == 0 ? base.ObjectSubmissionIndex : slot.Address;

    public X2WallDustOriginalState OriginalState => new(animation.Remaining, animation.Flags, animation.Frame, animation.Address);
    internal void AssignSlot(SnesObjectSlot value, bool rising = false)
    {
        slot = value;
        this.rising = rising;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Effects";
        SetAnimationNames(VisualAnimation);
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        // $07:ABCC..ABD2 writes zero horizontal and $0100 upward.
        // The first small-pool visit initializes the script without moving.
        if (rising)
            Velocity = (0, -1);
        Direction = FacingRight ? XSharp.Engine.Direction.RIGHT : XSharp.Engine.Direction.LEFT;
        animation.Set(AnimationSheet, AnimationId);
        if (AdvanceAnimationOnSpawn)
            animation.Advance();
        SetCurrentAnimationByName(VisualAnimation, VisualFrame);
        Animating = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin = slot.ApplyFractions(Origin);
        // Generic dust/spark initialization only selects animation. Impact flashes
        // continue into their controller and D859 during that same initialization.
        Visible = AdvanceAnimationOnSpawn && InsideDrawWindow();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (EndsBeforeAnimationAdvance && animation.Marker)
        {
            Kill();
            return;
        }
        animation.Advance();
        if (!EndsBeforeAnimationAdvance && animation.Marker && animation.Remaining == 1)
        {
            Kill();
            return;
        }
        SetCurrentAnimationByName(VisualAnimation, VisualFrame);
        Animating = false;
        if (rising)
            Origin += Velocity;
        SyncVisibility();
    }
    protected void SyncVisibility()
    {
        Visible = InsideDrawWindow();
    }

    private bool InsideDrawWindow()
    {
        return unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}

/// <summary>Short static flash from wall-kick initialization, original small dispatcher 10 / subtype 0E.</summary>
public sealed class NativeWallKickDust : NativeWallSlideDust
{
    public NativeWallKickDust() : base(6) { }
    protected override byte AnimationId => 6;
    protected override string VisualAnimation => "WallKickEffect";
    protected override int VisualFrame => 0;
}
