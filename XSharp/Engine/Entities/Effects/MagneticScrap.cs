using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Rising or falling scrap continues beyond the field owner's lifetime.</summary>
public sealed class MagneticScrap : SpriteEffect
{
    internal const string Sheet = "Magnetic scrap";
    private MagneticDebrisMotion motion = new();
    private EntityReference<MagneticField> emitter;
    private Box bounds;
    private bool upward, initialized;
    public MagneticDebris Kind { get; private set; }
    public bool IsSmallEffect => Kind != MagneticDebris.Heavy;
    public int TargetSpeed => motion.Target;
    public readonly record struct MotionState(bool Initialized, bool Upward, int Speed, int Target, int UpperY, int LowerY);
    public MotionState OriginalState => new(initialized, upward, motion.Speed, motion.Target,
        bounds.Top.Floor(), bounds.Bottom.Floor());
    // $02:D96E submits the projectile ahead of X. $04:D8A3 puts both
    // small-slot poses behind X, even the one with the larger picture.
    protected override byte? OriginalObjectQueue => IsSmallEffect ? (byte)4 : (byte)2;
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress == 0 ? null : CameraEventSlotAddress;
    public override bool UpdateAfterCamera => IsSmallEffect;
    public override int ControllerPriority => IsSmallEffect ? 201 : -100;

    [Precache]
    internal new static void Precache() => Engine.PrecacheMagneticScrap();

    internal void Begin(MagneticField field, MagneticDebris kind, Vector origin, bool up)
    {
        emitter = field;
        bounds = field.FieldBounds;
        Origin = origin;
        Kind = kind;
        upward = up;
        initialized = false;
        if (IsSmallEffect)
            Visible = false;
        // $04:D859 runs in the issuing pass for a later small slot.
        // $02:D92B belongs to the next projectile pass.
        if (IsSmallEffect && (CameraEventSlotAddress == 0 || CameraEventSlotAddress > field.CameraEventSlotAddress))
            InitializeMotion();
    }

    private void InitializeMotion()
    {
        motion.Initialize(Kind, upward, Engine.RNG.NextValue());
        initialized = true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        SetCurrentAnimationByName("Original", (int)Kind);
        Animating = false;
        if (IsSmallEffect)
            Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!initialized)
        {
            InitializeMotion();
            return;
        }
        Velocity = (0, FixedSingle.FromSubpixels(motion.Step(emitter?.Target?.Polarity ?? MagneticPolarity.Off)));
        Origin += Velocity;
        // $02:D99B checks player weapons only. The heavy piece's +$28
        // value of 3 selects a weapon response row. Neither magnetic
        // path calls the player damage scan at $08:D752.
        if (motion.Outside(bounds, Origin.Y.Floor()))
        {
            Kill();
            return;
        }
        // $04:D8AF leaves setup without a draw. $04:D8C2 tail-calls
        // $00:D859 after motion, independently of the field boundaries.
        if (IsSmallEffect)
            Visible = unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
                unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => IsSmallEffect ? Box.EMPTY_BOX : new Box(-8, -8, 16, 16);
}
