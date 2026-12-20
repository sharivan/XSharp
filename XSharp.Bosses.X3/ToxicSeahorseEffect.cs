using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Acid = XSharp.Bosses.X3.ToxicSeahorseProjectileControl;

namespace XSharp.Bosses.X3;

/// <summary>Acid projectile effects in X3's separate $1818 pool.</summary>
public sealed class ToxicSeahorseEffect : Sprite
{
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
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        Control.Advance(Engine.Camera.LeftTop, Draw);
        if (!Control.Active)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Visible = Control.Visible;
        CurrentAnimation.CurrentFrame = Control.Image;
        CurrentAnimation.Flipped = Control.Flipped;
    }
}
