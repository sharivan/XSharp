using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Moving variant of X3 projectile $18, $08:C9FF and $08:CA91.</summary>
public sealed class GansekiCarrierShot : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => GansekiCarrier.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x18;
    public Direction Facing { get; set; }

    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    private bool retiring;
    private int age;

    [Precache]
    internal static void Precache()
    {
        // The carrier supplies the sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Direction = Facing;
        Velocity = (3 * Facing.GetHorizontalSignal(), 0);
        Health = 1;
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 22);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-8, -4, 16, 8);

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        // $08:CA72 submits before the timer test. A missed submission alone
        // does not retire a moving carrier shot.
        if (CameraEventSlotAddress != 0) Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (++age == 60)
        {
            Retire();
            return;
        }
        Origin += Velocity;
        var leadingEdge = Origin + (8 * Facing.GetHorizontalSignal(), 0);
        var map = Engine.World.ForegroundLayout.GetMapFrom(leadingEdge + Consts.WORLD_OFFSET);
        if (map?.CollisionData.IsSolid() == true)
            Retire();
    }

    protected override void DoPhysics()
    {
        // $08:CA91 checks expiry before integrating, collision afterwards.
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Retire();
    }

    private void Retire()
    {
        bool submitted = CameraEventSlotAddress != 0 && Visible;
        X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
        if (submitted) Visible = true;
    }

    protected override void DropItems()
    {
    }
}

/// <summary>Projectile 18 variant 1, $08:CAB9. Selectors 8..12 use the
/// existing second layer of the carrier assembly, without player contact.</summary>
public sealed class GansekiCarrierAttachment : ContentEnemy, INativeProjectileContact
{
    protected override byte? OriginalObjectQueue => 8;
    public override byte? OriginalObjectPriority => 2;

    public override EnemyDefinition Definition => GansekiCarrier.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x18;
    public bool ExcludeFromShieldScan => true;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public EntityReference<GansekiCarrier> Owner { get; set; }
    public int FirstFrame { get; set; }
    private int retractTicks = -1;
    private bool retiring;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        if (Owner?.Target is { } owner) Direction = owner.Direction;
        SetCurrentAnimationByName("Original", FirstFrame);
        Animating = false;
    }

    internal void Retract() => retractTicks = 0;

    protected override void UpdateController()
    {
        // $08:CA3F only initializes the support. Even without a reserved
        // projectile slot, the first draw is on the next projectile pass.
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring) || FrameCounter == 0) return;
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false, Defeated: false })
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (retractTicks < 0) return;
        int frame = FirstFrame + ++retractTicks / 6;
        if (frame >= 15) retractTicks = -1;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
}
