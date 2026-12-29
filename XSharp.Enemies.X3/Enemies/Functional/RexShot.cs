using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Projectile $29, unrelated to the same ID in the small pool.</summary>
public sealed class RexShot : Enemy, INativeProjectileContact
{
    private EntityReference<Rex> body;
    private bool guided, started, retiring;
    public RexShotControl Control { get; private set; } = new();
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x29;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;
    protected override byte? OriginalObjectQueue => 4;
    protected override bool UsesSingleHitFlash => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void OnExplode() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => guided ? new(-8, -8, 16, 16) : new(-3, -3, 6, 6);

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X3MovementTrail>();

    internal static void Allocate(Rex owner, RexShotKind kind)
    {
        // $3C:CDE4 requests smoke even when the projectile list is full.
        if (kind == RexShotKind.Horizontal) X3MovementTrail.Emit(owner, -16, 6, stationary: true);
        if (!X3ProjectileSlots.TryCreate(owner.PixelOrigin, out RexShot shot)) return;
        shot.body = Engine.Entities.GetReferenceTo(owner);
        shot.guided = kind == RexShotKind.Steering;
        shot.Layer = owner.Layer;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Rex.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CanGoOutOfMapBounds = true;
        KillOnOffscreen = Animating = Visible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = 2;
        ContactDamage = guided ? 4 : 2;
        HitResponse = guided ? HitResponse.ACCEPT : HitResponse.IGNORE;
        started = retiring = false;
        Control = new();
    }

    protected override void OnThink()
    {
        base.OnThink();
        var owner = body?.Target;
        if (guided && (owner == null || owner.Control.Phase is RexPhase.Defeat or RexPhase.Released))
        {
            ExplodeAndRelease();
            return;
        }
        if (retiring)
        {
            Kill();
            return;
        }
        bool launch = !started;
        if (launch)
        {
            started = true;
            Control.Start(owner?.Origin ?? Origin, Origin - PixelOrigin, guided, Rex.Read);
        }
        else
        {
            int clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
            Control.Move(Engine.Player?.Origin ?? Origin, clock, Rex.Read);
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        if (Control.RequestTrail)
            X3MovementTrail.Emit(this, Control.TrailOffset.X.Floor(), Control.TrailOffset.Y.Floor(), stationary: true);
        CheckTouchingEntities = !guided || !launch;
        if (CheckTouchingEntities)
        {
            X3EnemyContact.CheckPlayer(this, Hitbox);
            if (MarkedToRemove) return;
            if (guided && CheckFirstX3Weapon())
            {
                ExplodeAndRelease();
                return;
            }
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible)
            SetCurrentAnimationByName("Original", Control.Image);
        else if (Control.CullOutside)
        {
            if (guided) Kill();
            else X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
        }
    }

    private void ExplodeAndRelease()
    {
        if (MarkedToRemove) return;
        Engine.EmitX3SmallExplosion(PixelOrigin, nameof(RexShot));
        Kill();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (guided && damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle))
            ExplodeAndRelease();
    }

    protected override bool OnBreak() => false;
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
}
