using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 small effect 24, $01:F9DB. Each link moves independently of the mace.</summary>
public sealed class HammaHammaLink : Sprite
{
    private EntityReference<HammaHammaMace> mace;
    private Vector launch;
    private int remaining;
    private bool returning, falling, retiring;

    public override bool InitializeInCurrentUpdate => true;
    protected override byte? OriginalObjectQueue => 4;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static bool EmitChain(HammaHammaMace source, int steps)
    {
        // $08:C824 stops at the first rejected effect. Existing links
        // observe the premature hold in their initialization pass.
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        for (int quarter = 3; quarter >= 0; quarter--)
        {
            if (pool is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES ||
                !Engine.Entities.TryCreate<HammaHammaLink>(out var reference)) return false;
            var link = reference.Target;
            link.Origin = source.Origin.RoundToFloor();
            if (pool != null)
            {
                if (!pool.TryReserveUntilDeath(link, out var slot))
                    throw new InvalidOperationException("Mace link allocation changed.");
                link.Origin = slot.ApplyFractions(source.Origin);
            }
            link.mace = Engine.Entities.GetReferenceTo(source);
            link.Layer = source.Layer;
            link.remaining = steps;
            link.launch = (Component(source.Velocity.X, quarter), -Component(-source.Velocity.Y, quarter));
            link.Spawn();
        }
        return true;
    }

    // $08:C94D uses arithmetic shifts and sums two separately rounded terms.
    private static FixedSingle Component(FixedSingle speed, int quarter)
    {
        int v = speed.RawValue >> 8;
        return FixedSingle.FromSubpixels(quarter switch
        {
            3 => (v >> 1) + (v >> 2),
            2 => v >> 1,
            1 => v >> 2,
            _ => 0
        });
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = HammaHamma.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Animating = Visible = returning = falling = retiring = false;
        CanGoOutOfMapBounds = true;
        if (mace?.Target is not { Extended: false } owner)
        {
            Kill();
            return;
        }
        Direction = owner.Facing;
        Velocity = launch;
        SetCurrentAnimationByName("Original", owner.RearArm ? 25 : 24);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Kill();
            return;
        }
        var owner = mace?.Target;
        if (!falling && owner is not { Alive: true, MarkedToRemove: false, Retiring: false })
        {
            Visible = false;
            retiring = true;
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (falling || owner.Falling)
        {
            falling = true;
            if (!Visible)
            {
                retiring = true;
                return;
            }
            Velocity += (0, FixedSingle.FromSubpixels(64));
            Origin += Velocity;
        }
        else if (remaining > 0)
        {
            Origin += Velocity;
            remaining--;
        }
        else if (returning)
            Origin += Velocity;
        else if (owner.Returning)
        {
            // $01:FA6E reverses each signed native component without moving.
            Velocity = (FixedSingle.FromSubpixels((-Velocity.X.RawValue) >> 9),
                FixedSingle.FromSubpixels(-(Velocity.Y.RawValue >> 9)));
            returning = true;
        }
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
