using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Small effect 1E, $02:F730. Both wings have a script cursor and a separate pool record.</summary>
public sealed class TombortWing : Sprite
{
    private EntityReference<Tombort> owner;
    private bool front, retiring;
    private int age;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static bool Attach(Tombort body, bool front)
    {
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { Pool.HasFree: false } ||
            !Engine.Entities.TryCreate<TombortWing>(out var reference)) return false;
        var wing = reference.Target;
        wing.Origin = body.Origin.RoundToFloor();
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(wing, out var slot))
                throw new InvalidOperationException("Tombort wing allocation changed.");
            wing.Origin = slot.ApplyFractions(body.Origin);
        }
        wing.owner = Engine.Entities.GetReferenceTo(body);
        wing.front = front;
        wing.Layer = body.Layer;
        wing.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Tombort.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        age = 0;
        retiring = false;
        Submit();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Kill();
            return;
        }
        age++;
        Submit();
    }

    private void Submit()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Linked: true } body)
        {
            Visible = false;
            retiring = true;
            return;
        }
        // $06:C172 selects 11 and 00. Both cycle every eight ticks.
        int index = age / 2 & 3;
        Origin = body.Origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
        Direction = body.Direction;
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        SetCurrentAnimationByName("Original", front ? 20 + index : index == 3 ? 18 : 1 + index);
        Animating = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}

/// <summary>Projectile 0F mode 04, $05:CA87. Loose parts never run the shot's contact pass.</summary>
public sealed class TombortDebris : Enemy, IEnemyProjectile
{
    private int delay, remaining, ax, vx, vy;
    private bool retiring, drifting;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public bool ExcludeFromShieldScan => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(Tombort body)
    {
        if (!X3ProjectileSlots.TryCreate(body.Origin.RoundToFloor(), out TombortDebris part)) return;
        // $07:DB55 chooses an angle only after a successful reservation.
        (part.vx, part.vy) = (Engine.RNG.NextValue() & 3) switch
        {
            0 => (0, -1024), 1 => (248, -992), 2 => (456, -914), _ => (614, -818)
        };
        part.Direction = body.Direction;
        part.Layer = body.Layer;
        part.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Tombort.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        retiring = drifting = false;
        remaining = 96;
        delay = Engine.RNG.NextValue() & 31;
        StoreVelocity();
        SetCurrentAnimationByName("Original", 8);
        Animating = false;
    }

    private void StoreVelocity() => Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (!drifting)
        {
            Visible = X3ProjectileSlots.InDrawWindow(Origin);
            Origin += Velocity;
            // DEC wraps zero to FF. A zero seed therefore takes 256 updates.
            delay = (delay - 1) & 255;
            if (delay != 0) return;
            drifting = true;
            vx = 0;
            vy = 256;
            ax = (Engine.RNG.NextValue() & 1) == 0 ? -32 : 32;
            Direction = ax < 0 ? Direction.RIGHT : Direction.LEFT;
        }
        else
        {
            // $05:CB89 accelerates before movement and changes pose afterwards.
            vx -= ax;
            vy -= 5;
            StoreVelocity();
            Origin += Velocity;
            if (--remaining == 0)
            {
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return;
            }
            int mask = remaining >= 48 ? 0 : remaining >= 32 ? 1 : 7;
            Visible = (remaining & mask) == 0 && X3ProjectileSlots.InDrawWindow(Origin);
            if (System.Math.Abs(vx) >= 1024) ax = (sbyte) ~ax;
            if (System.Math.Abs(vx) < 16)
            {
                vy = 256;
                Direction = Direction.Oposite();
            }
            SetCurrentAnimationByName("Original", vy > 80 ? 8 : vy > 16 ? 9 : 10);
            Animating = false;
        }
        StoreVelocity();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void DropItems() { }
}
