using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Acid = XSharp.Bosses.X3.ToxicSeahorseProjectileControl;
using Kind = XSharp.Bosses.X3.ToxicSeahorseProjectileControl.EffectKind;

namespace XSharp.Bosses.X3;

/// <summary>Acid projectile effects in X3's separate $1818 pool.</summary>
public sealed class ToxicSeahorseEffect : Sprite
{
    private const string SpraySheet = "X3DefeatEffects";
    private long initialized;
    public override byte? OriginalObjectPalette => Control.Effect switch
    {
        Kind.Spray => 2, Kind.Splash => 5, _ => null
    };
    public override byte? OriginalObjectPriority => Control.Effect switch
    {
        Kind.Spray => 2, Kind.Splash => 3, _ => null
    };
    protected override byte? OriginalObjectQueue => Control.Effect is Kind.Spray or Kind.Splash ? (byte)2 : null;
    public ToxicSeahorseEffectControl Control { get; private set; } = new();
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { } // The boss prepares group $93.

    internal static void TryStart(Acid.Effect effect)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<ToxicSeahorseEffect>(out var reference)) return;
        var actor = reference.Target;
        actor.Origin = effect.Origin;
        // Group $17 is shared with defeat smoke, including OBJ row 2. Choose
        // the sequence before Spawn creates the animations. A stripped package
        // still admits the record and consumes the normal allocation draw.
        if (effect.Kind == Kind.Spray && Engine.GetSpriteSheetByName(SpraySheet) != null)
        {
            actor.SpriteSheetName = actor.PaletteName = SpraySheet;
            actor.SetAnimationNames("Smoke");
        }
        actor.Spawn();
        int index = actor.Index;
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(actor, out var slot))
            {
                actor.Kill();
                return;
            }
            actor.Origin = slot.ApplyFractions(effect.Origin);
            index = (slot.Address - 0x1818) / 32;
        }
        actor.Control.Initialize(effect with { Origin = actor.Origin }, index, Draw);
    }

    private static byte Draw() => (byte)Engine.RNG.NextValue();

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = ToxicSeahorseAtlas.Sheet;
        PaletteName = ToxicSeahorseAtlas.ShotPalette;
        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        Animating = Visible = false;
        initialized = Engine.FrameCounter;
        AdvanceEffect();
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceEffect();
    }

    private void AdvanceEffect()
    {
        Control.Advance(Engine.WorldCameraLeftTop, Draw);
        if (!Control.Active)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        if (Control.Effect == Kind.Spray && SpriteSheetName != SpraySheet) return;
        Visible = Control.Visible;
        CurrentAnimation.CurrentFrame = Control.Image;
        CurrentAnimation.Flipped = Control.Flipped;
    }
}
