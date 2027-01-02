using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
namespace XSharp.Gameplay.X2;

public readonly record struct X2WallDustOriginalState(byte AnimationRemaining, byte AnimationFlags,
    byte AnimationFrame, ushort AnimationScript);

/// <summary>Small effect $10. Wall dust and rising particles share sheet $17 and its script clock.</summary>
public class NativeWallSlideDust : SpriteEffect, IX2ObjectLayout
{
    // Native OBJ group $17. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces03 =
    [
        new(-4, -4, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces04 =
    [
        new(-8, -9, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces05 =
    [
        new(-9, -9, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces06 =
    [
        new(-8, -8, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces07 =
    [
        new(-8, -8, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces1F =
    [
        new(0, -2, 8), new(-8, -3, 8)
    ];

    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces =>
        AnimationSheet != WallEffectSheet ? default : animation.Frame switch
    {
        3 => Pieces03,
        4 => Pieces04,
        5 => Pieces05,
        6 => Pieces06,
        7 => Pieces07,
        31 => Pieces1F,
        _ => default
    };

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
    protected virtual string VisualSheet => "X Effects";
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
        NativeImpactSpark or NativeLandingDust => 0xFF,
        NativeDashDust => 0,
        NativeDashSpark or NativeWallKickDust => 2,
        _ when rising => 0,
        // The stationary $10/$0D preset writes +$12 = 2. Its smoke
        // follows explosions in list 0 and precedes the player.
        _ => 2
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
        SpriteSheetName = VisualSheet;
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
        BindVisual();
    }
    private void BindVisual()
    {
        int frame = VisualFrame;
        bool dust = VisualAnimation == "WallSlideEffect" &&
            SpriteSheet?.GetFrameSequence(VisualAnimation) is { Count: 23 };
        // The six dust images occupy repeated cells in X Effects.
        // Other animations and compact sheets use their own indices.
        if (dust)
            frame = frame switch { 0 => 0, 1 => 4, 2 => 9, 3 => 14, 4 => 17, 5 => 20, _ => frame };
        SetCurrentAnimationByName(VisualAnimation, frame);
        Animating = false;
        if (!dust || CurrentAnimation == null) return;
        MirrorAnimationFromDirection = false;
        CurrentAnimation.Mirrored = FacingRight;
        // Centre the odd-sized crops on the integer component pivot.
        // Image $1F positions its last six opaque dots above the pivot.
        CurrentAnimation.Offset = animation.Frame switch
        {
            4 => (0, 1),
            5 => (FacingRight ? -1 : 1, 1),
            31 => (0, -5),
            _ => (0, 0)
        };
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
        BindVisual();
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
            unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.EventScroll.Y.Floor() + 16)) < 256;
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
public sealed class NativeWallKickDust : NativeContactFlash
{
    public NativeWallKickDust() : base(6) { }
    protected override byte AnimationId => 6;
    protected override int VisualFrame => 0;
}
