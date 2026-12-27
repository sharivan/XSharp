using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$29:C962. The shot keeps the launch direction even if its
/// source retargets, stops or falls before the charge expires.</summary>
internal sealed class QuartzShot : Enemy, INativeProjectileContact
{
    private static readonly Vector[] Offsets =
    [
        (5, 0), (4, 4), (3, 5), (1, 6), (-1, 6), (-1, 6), (-3, 5), (-4, 4),
        (-5, 0), (-4, -4), (-3, -5), (-1, -6), (1, -6), (1, -6), (3, -5), (4, -4)
    ];
    private QuartzAnimation pose = new();
    private SnesObjectSlot slot;
    private int timer, heading;
    internal int ContactsLeft { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x24;
    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);

    [Precache]
    internal static void Precache() { }

    internal static void Fire(QuartzSatellite source)
    {
        IX2ProjectileSlotSource pool = X2EnemyFactories.EnsureDispatcher(Engine);
        if (!pool.HasFreeProjectileSlot || !Engine.Entities.TryCreate<QuartzShot>(out var result)) return;
        var shot = result.Target;
        if (!pool.ReserveProjectile(shot, out shot.slot))
            throw new InvalidOperationException("The checked Quartz projectile slot became unavailable.");
        shot.heading = source.Heading & 30;
        shot.Origin = shot.slot.ApplyFractions(source.PixelOrigin + Offsets[shot.heading >> 1]);
        shot.Spawn();
        shot.Direction = source.Direction;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        if (Engine.GetSpriteSheetByName(MagnaQuartz.SheetName)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = PaletteName = MagnaQuartz.SheetName;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 2;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Velocity = Vector.NULL_VECTOR;
        pose.Set(4);
        timer = 20;
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (timer >= 0)
        {
            if (--timer < 0)
            {
                ContactsLeft = 4;
                Velocity = QuartzSatellite.VelocityForDirection(heading);
                pose.Set(5);
                PlayNativeSound(0x2F, "Magna Quartz beam");
            }
            pose.Advance();
            Present();
            return;
        }

        // $29:C9CD requests the trail at the old origin. Vertical contact
        // wins on a corner and the fourth response bypasses player contact.
        QuartzTrail.Emit(this, pose.Frame, true);
        Vector velocity = Velocity;
        base.DoPhysics();
        bool vertical = velocity.Y < 0 && BlockedUp || velocity.Y > 0 && Landed;
        bool horizontal = velocity.X < 0 && BlockedLeft || velocity.X > 0 && BlockedRight;
        if (vertical || horizontal)
        {
            Velocity = vertical ? (velocity.X, -velocity.Y) : (-velocity.X, velocity.Y);
            if (--ContactsLeft == 0)
            {
                Kill();
                return;
            }
        }
        ContactDamage = 2;
        pose.Advance();
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        Present();
    }

    private void Present()
    {
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
        Visible = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override Box GetHitbox() => new(-2, -2, 4, 4);
    protected override Box GetCollisionBox() => new(-4, -4, 8, 8);
    protected override void DropItems() { }
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
}
