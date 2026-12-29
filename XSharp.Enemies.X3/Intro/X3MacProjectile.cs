using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The capture shot is visible to the regular projectile pool.
/// Its contact belongs to the fixed record, outside the damage walker.</summary>
internal sealed class X3MacProjectile : Enemy, IEnemyProjectile
{
    private EntityReference<Mac>? owner;
    internal X3MacShotControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override byte? OriginalObjectPalette => 5;
    protected override byte? OriginalObjectQueue => 0;

    [Precache]
    internal static void Precache() { }

    internal void Launch(Mac source)
    {
        owner = Engine.Entities.GetReferenceTo(source);
        Control = new();
        Control.Start(source.Origin);
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        Direction = DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Mac.ProjectileSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(2);
        Visible = Animating = false;
        Layer = 0;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Fixed: { } scene })
        {
            Kill();
            return;
        }
        Control.Advance(Engine.WorldCameraLeftTop, scene.RetireShot, Mac.Read);
        if (Control.Phase == 6)
        {
            Kill();
            return;
        }
        Origin = Control.Origin + (Origin - Origin.RoundToFloor());
        Visible = Control.Visible;
        if (Visible && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", Control.Pose);
    }
}
