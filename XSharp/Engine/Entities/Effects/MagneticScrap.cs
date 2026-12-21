using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Rising or falling scrap continues beyond the field owner's lifetime.</summary>
public sealed class MagneticScrap : SpriteEffect
{
    private const string Sheet = "Magnetic scrap";
    private MagneticDebrisMotion motion = new();
    private EntityReference<MagneticField> emitter;
    private Box bounds;
    private bool upward, initialized;
    public MagneticDebris Kind { get; private set; }
    public bool IsSmallEffect => Kind != MagneticDebris.Heavy;
    public int TargetSpeed => motion.Target;
    public override bool UpdateAfterCamera => IsSmallEffect;
    public override int ControllerPriority => IsSmallEffect ? 201 : -100;

    [Precache]
    internal new static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 3, 16, Pixel);
    }

    // Procedural metal chips, with a dark bevel and a highlighted edge.
    private static int Pixel(int image, int x, int y)
    {
        int size = image switch { 0 => 7, 1 => 2, 2 => 4, _ => 0 };
        int u = System.Math.Abs(x + y / 3), v = System.Math.Abs(y);
        if (u > size || v > size || u + v > size + size / 2) return 0;
        return unchecked((int)(u == size || v == size || u + v == size + size / 2 ? 0xFF203040 :
            y < 0 && x < 1 ? 0xFFC0E0E8 : x + y > 0 ? 0xFF405870 : 0xFF8098A0));
    }

    internal void Begin(MagneticField field, MagneticDebris kind, Vector origin, bool up)
    {
        emitter = field;
        bounds = field.FieldBounds;
        Origin = origin;
        Kind = kind;
        upward = up;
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
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        SetCurrentAnimationByName("Original", (int)Kind);
        Animating = false;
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
        if (motion.Outside(bounds, Origin.Y.Floor()))
        {
            Kill();
            return;
        }
        if (!IsSmallEffect && Engine.Player is { Alive: true, NoClip: false } player && Hitbox.IsOverlaping(player.Hitbox))
            Hurt(player, 3);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => IsSmallEffect ? Box.EMPTY_BOX : new Box(-8, -8, 16, 16);
}
