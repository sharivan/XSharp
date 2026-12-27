using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$07:E29E allocates a type-one $10/$19 or $1A surface effect.
/// $03:EBF7 applies the owner's integer displacement before each draw.</summary>
internal sealed class X2LavaSpray : Sprite
{
    private static readonly int[] durations = [6, 3, 4, 5, 6, 5, 4];
    private EntityReference<X2LavaRise>? owner;
    private SnesObjectSlot slot;
    private Vector previous;
    private bool compact, initialized, mirrored;
    private int image, remaining;
    public override byte? OriginalObjectPalette => 6;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    internal static void TryEmit(X2LavaRise source)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (pool == null || !pool.Pool.HasFree || !Engine.Entities.TryCreate<X2LavaSpray>(out var reference)) return;
        var effect = reference.Target;
        if (!pool.TryReserveUntilDeath(effect, out effect.slot))
            throw new InvalidOperationException("Checked lava spray slot is no longer available.");
        effect.owner = Engine.Entities.GetReferenceTo(source);
        effect.previous = source.Origin.RoundToFloor();
        effect.compact = (Engine.RNG.NextValue() & 1) != 0;
        effect.mirrored = (Engine.RNG.NextValue() & 64) != 0;
        effect.Origin = effect.slot.ApplyFractions(effect.previous + ((Engine.RNG.NextValue() & 127) - 64, 8));
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName(X2LavaVent.Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = X2LavaVent.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        DefaultDirection = Direction.LEFT;
        Direction = mirrored ? Direction.RIGHT : Direction.LEFT;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        if (!initialized)
        {
            remaining = compact ? 8 : durations[0];
            initialized = true;
            return;
        }
        if (owner?.Target is { Alive: true, MarkedToRemove: false } surface)
        {
            var point = surface.Origin.RoundToFloor();
            Origin += point - previous;
            previous = point;
        }
        if (image == (compact ? 3 : durations.Length))
        {
            Kill();
            return;
        }
        if (CurrentAnimation != null)
        {
            SetCurrentAnimationByName("Original", (compact ? 16 : 9) + image);
            Animating = false;
            Visible = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        }
        if (--remaining == 0 && ++image < durations.Length) remaining = compact ? 8 : durations[image];
    }
}
