using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>The follower uses group $49 program 17. Breaking free emits
/// two $8E and three $8F fragments through the same small-object pool.</summary>
public sealed class OverdriveIce : Sprite
{
    internal const string Frozen = "X2.OverdriveOstrich.Frozen";
    private const string Sparkle = "X2.OverdriveOstrich.Sparkle";
    private EntityReference<OverdriveOstrich> owner;
    private SnesObjectSlot slot;
    private int age;
    public int Subtype { get; private set; }
    public ushort NativeSlot => slot.Address;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1818) / 32);
    protected override int? ObjectSubmissionIndex => NativeSlot == 0 ? null : NativeSlot;
    protected override byte? OriginalObjectQueue => 0;

    [Precache]
    internal static void Precache() =>
        Engine.PrecacheObjectBank("Objects/X2/OstrichIce.bin", [Sparkle, Frozen],
            4, 5, 0, 0, 64, 2, 64, typeof(OverdriveIce).Assembly);

    internal static void Emit(OverdriveOstrich parent, Vector origin, bool shatter)
    {
        if (Engine.GetSpriteSheetByName(Sparkle) == null) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        for (int i = 0; i < (shatter ? 5 : 1); i++)
        {
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<OverdriveIce>(out var created)) continue;
            var part = created.Target;
            if (!pool.TryReserveUntilDeath(part, out part.slot))
                throw new InvalidOperationException("The checked Overdrive ice slot became unavailable.");
            part.owner = Engine.Entities.GetReferenceTo(parent);
            part.Subtype = !shatter ? 4 : i < 2 ? 0x8E : 0x8F;
            part.Origin = part.slot.ApplyFractions(origin);
            part.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sparkle;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        age = 0;
        // $04:DB08 clears both flip bits on the follower. $01:F068
        // retains the body's palette and facing for the fragments.
        if (Subtype == 4)
        {
            Direction = Direction.LEFT;
            SetCurrentAnimationByName("Original", 2);
        }
        else
        {
            PaletteName = Frozen;
            Direction = owner.Target.Direction;
            Velocity = X2FortressSlots.FragmentKick(Engine.RNG.NextValue(), Engine.RNG.NextValue());
            SetCurrentAnimationByName("Original", Subtype == 0x8E ? 3 : 4);
        }
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        age++;
        if (Subtype == 4)
        {
            // The 96-visit lifetime is independent of the 65-visit
            // grounded delay. Sparkles can outlast the immobilization.
            if (age >= 96 || owner?.Target is not { Alive: true, MarkedToRemove: false } body || body.Health <= 0)
            {
                Kill();
                return;
            }
            PlaceWithoutCollision(slot.ApplyFractions(body.Origin));
            SetCurrentAnimationByName("Original", (age & 7) switch { < 2 => 2, < 6 => 1, _ => 0 });
            Animating = false;
            Visible = true;
            return;
        }
        var step = X2FortressSlots.AdvanceFragment(Origin, Velocity, Engine.Camera.LeftTop, age, NativeSlot);
        if (!step.Alive)
        {
            Kill();
            return;
        }
        Velocity = step.Velocity;
        PlaceWithoutCollision(step.Origin);
        Visible = step.Visible;
    }
}
