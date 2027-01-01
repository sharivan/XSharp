using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Small effect $1E. The deck and motor have independent lifetimes.</summary>
public sealed class VerticalLiftMotor : SpriteEffect
{
    private EntityReference<VerticalLift> lift;
    private Vector fraction;
    private bool retiring, initialVisibility;
    // $07:E62D puts the motor in list 4. Its small-effect pass
    // follows the hostile projectiles and precedes the deck in OBJ order.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == Content.OriginalGame.X3
        ? (byte)4 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public int Image { get; private set; }
    public int Remaining { get; private set; }

    [Precache]
    internal new static void Precache() => Engine.PrecacheX3VerticalLift();

    internal static void Start(VerticalLift owner, bool descending)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<VerticalLiftMotor>(out var reference)) return;
        var motor = reference.Target;
        var origin = owner.PixelOrigin;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(motor, out var slot))
                throw new System.InvalidOperationException("Lift motor slot changed during allocation.");
            motor.CameraEventSlotAddress = slot.Address;
            origin = slot.ApplyFractions(origin);
        }
        motor.Bind(owner, origin, descending ? 7 : 4, 3, false, false);
        motor.Spawn();
    }

    internal void Bind(VerticalLift owner, Vector origin, int image, int ticks, bool visible, bool ending)
    {
        lift = owner;
        Origin = origin;
        fraction = origin - origin.RoundToFloor();
        Image = image;
        Remaining = ticks;
        retiring = ending;
        initialVisibility = visible;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = nameof(VerticalLiftMotor);
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        Present(initialVisibility);
    }

    private void Present(bool visible)
    {
        SetCurrentAnimationByName("Original", Image - 4);
        Animating = false;
        Visible = visible;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Kill();
            return;
        }

        // $02:F763 enters routine 04 when the owner or its link is gone.
        VerticalLift owner = lift;
        if (owner is not { Alive: true, MarkedToRemove: false, MotorActive: true })
        {
            retiring = true;
            Visible = false;
            return;
        }

        // The visibility check precedes the copy of the integer position.
        bool visible = CurrentParticle.InView(Origin, Engine.Camera, 32);
        if (--Remaining == 0)
        {
            Remaining = 3;
            Image = Image switch { 6 => 4, 8 => 7, _ => Image + 1 };
        }
        Origin = owner.PixelOrigin + fraction;
        Present(visible);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
