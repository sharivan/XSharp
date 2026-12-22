using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Hostile slot $25. Rays draw and hit independently. Claws follow the owner's marker.</summary>
public sealed class NeonTigerShot : Enemy, INativeProjectileContact
{
    private EntityReference<NeonTiger> owner;
    public NeonTiger? Owner => owner?.Target;
    public NeonTigerProjectile Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x25;
    public byte? ShieldResponse => 2;
    public bool ExcludeFromShieldScan => Control?.Kind != NeonTigerProjectileKind.Ray;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { } // Shared sheet and second row belong to the boss.

    internal static void Launch(NeonTiger body, NeonTigerProjectile control)
    {
        if (!X3BossProjectiles.TryCreate(control.Origin, out NeonTigerShot shot)) return;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Control = control;
        control.Origin = shot.Origin;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = NeonTiger.Sheet;
        PaletteName = NeonTiger.ShotPalette;
        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(Control.ContactDamage);
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Animating = false;
        SetCurrentAnimationByName("Shot", 0);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;

    // Entity.Hitbox and Sprite.CollisionBox already mirror relative to DefaultDirection.
    protected override Box GetHitbox() => Control == null ? default : NeonTigerContact.ProjectileHitbox(Control.Kind);
    protected override Box GetCollisionBox() => Control == null ? default : NeonTigerContact.ProjectileCollisionBox(Control.Kind);

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }

        Control.Advance(Engine.WorldCameraLeftTop, body.Control);
        if (Control.Removed)
        {
            Kill();
            return;
        }

        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Visible = Control.Visible;
        if (Visible) CurrentAnimation.CurrentFrame = Control.Pose;
        ContactDamage = Control.Contact ? Control.ContactDamage : 0;
        if (!Control.Contact || Engine.Player is not { Alive: true, Dying: false, IsCaptured: false } player) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
    }
}
