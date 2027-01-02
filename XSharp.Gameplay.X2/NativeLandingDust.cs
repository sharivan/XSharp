using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Small $09/00 starts the stationary dust script on its first visit.</summary>
public sealed class NativeLandingDust : NativeWallSlideDust
{
    public override byte NativeDispatchId => 9;
    protected override bool AdvanceAnimationOnSpawn => true;
}

/// <summary>Effects on the Rabbit's OBJ page. Initialization selects
/// the image without submitting it until the first follow visit.</summary>
public abstract class RabbitEffect : Sprite
{
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (Slot - 0x1818) / 32;
    public bool FacingRight { get; internal set; }
    public ushort Slot { get; internal set; }
    protected override int? ObjectSubmissionIndex => Slot;
    protected abstract string Sheet { get; }
    protected abstract int Duration { get; }
    protected abstract int Pose(int age);
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = XSharp.Engine.Direction.LEFT;
        if (Engine.GetSpriteSheetByName(Sheet) == null) return;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = FacingRight ? XSharp.Engine.Direction.RIGHT : XSharp.Engine.Direction.LEFT;
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", Pose(0));
        Animating = false;
        Visible = KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (FrameCounter >= Duration)
        {
            Kill();
            return;
        }
        if (CurrentAnimation == null) return;
        SetCurrentAnimationByName("Original", Pose((int)FrameCounter + 1));
        Animating = false;
        Visible = unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.EventScroll.Y.Floor() + 16)) < 256;
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}

/// <summary>Stationary $10/13, independent of the two $09 clouds.</summary>
public sealed class RabbitLandingSlot : RabbitEffect
{
    protected override string Sheet => IX2DustEmitter.RabbitLandingSheet;
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPalette => 5;
    protected override int Duration => 20;
    protected override int Pose(int age) => System.Math.Min(4, age / 4);
}

/// <summary>$01:F139 copies integer coordinates before checking the end marker.
/// Facing is latched once at $03:8BD1, even if the rider turns.</summary>
public sealed class RabbitLinkedEffect : RabbitEffect
{
    private EntityReference<Sprite>? owner;
    public Sprite? Owner
    {
        get => owner?.Target;
        internal set => owner = value == null ? null : Engine.Entities.GetReferenceTo(value);
    }
    public bool Thrust { get; internal set; }
    protected override string Sheet => IX2DustEmitter.RabbitLinkedSheet;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => 0;
    protected override int Duration => Thrust ? 2 : 20;
    protected override int Pose(int age) => Thrust ? 5 : 6 + System.Math.Min(4, age % 12 / 2);

    protected override void OnThink()
    {
        if (Owner is { } source)
            Origin += source.Origin.RoundToFloor() - Origin.RoundToFloor();
        base.OnThink();
    }
}
