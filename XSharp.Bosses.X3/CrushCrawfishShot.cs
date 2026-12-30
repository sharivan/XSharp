using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Contact = XSharp.Bosses.X3.CrushCrawfishContact;

namespace XSharp.Bosses.X3;

public sealed class CrushCrawfishShot : Enemy, INativeProjectileContact
{
    private EntityReference<CrushCrawfish> owner;
    public CrushCrawfish? Owner => owner?.Target;
    public CrushCrawfishProjectileControl Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => CrushCrawfishControl.ProjectileId;
    public byte? ShieldResponse => Control?.Kind == CrushCrawfishProjectile.Claw ? (byte)0x0D : null;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { } // The body owns the shared sheet.

    internal static void Launch(CrushCrawfish body)
    {
        var source = body.Control;
        if (!X3BossProjectiles.TryCreate(source.ProjectileOrigin, out CrushCrawfishShot shot)) return;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Control = new(source.ProjectileRequest, source.ProjectileOrigin, source.FacingRight,
            source.PlayerAboveMidpointAtWindup);
        if (shot.CameraEventSlotAddress != 0)
            shot.Control.Origin += shot.Origin - shot.Origin.RoundToFloor();
        shot.Origin = shot.Control.Origin;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CrushCrawfish.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(4);
        Visible = Animating = false;
        SetCurrentAnimationByName("Body", Control.Pose);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Control is null ? default :
        new(Vector.NULL_VECTOR, new Vector(-Control.RadiusX, -Control.RadiusY), new Vector(Control.RadiusX, Control.RadiusY));

    protected override void OnThink()
    {
        base.OnThink();
        var body = Owner;
        if (body is not { Alive: true, MarkedToRemove: false, Exploding: false })
        {
            Kill();
            return;
        }
        if (FrameCounter == 0) return;
        var player = Engine.Player;
        bool available = player.CaptureOwner == this || player.CanBeCapturedBy(this);
        Control.Advance(Engine.WorldCameraLeftTop, body.Control, player.Origin, CrushCrawfish.MaterialAt,
            available && X3BusterControl.Intersects(GetHitbox() + Control.Origin, player.Hitbox), available, ScanWeapons);
        if (Control.ClawReturned) body.ReturnClaw();
        // Only $08:AA1B posts $96. The bouncing volley moves X without
        // requesting a new pose at $08:A994.
        if (Control.CapturePlayer && player.CaptureOwner != this && player.TryCapture(this) &&
            Control.Kind == CrushCrawfishProjectile.Contact)
            player.RequestX3CapturePose(this);
        if (Control.HoldPlayer)
            player.SetCapturedPose(this, Control.HeldPlayerOrigin, hidden: false, allowWeapons: false);
        if (Control.ReleasePlayer || Control.Retired)
            player.ReleaseCaptureIntoFall(this);
        if (Control.HitPlayer) Hurt(player, Control.ContactDamage);
        if (Control.Retired)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        CurrentAnimation.CurrentFrame = Control.Pose;
        Visible = Control.Visible;
        if (Visible && Control.Kind == CrushCrawfishProjectile.Claw && !player.IsCaptured)
        {
            var victim = player.MountedVehicle ?? player;
            if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, Control.ContactDamage);
        }
    }

    // $0D has no damage columns. A blocked shot cannot destroy the claw.
    private int ScanWeapons(CrushCrawfishProjectileControl shot)
    {
        PlaceWithoutCollision(shot.Origin);
        HitResponse = HitResponse.ACCEPT;
        try { CheckFirstX3Weapon(); }
        finally { HitResponse = HitResponse.IGNORE; }
        return 0;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (attacker is Weapon weapon)
        {
            if (CrushCrawfish.Column(attacker) is byte column && Contact.Response(0x0D, column) == Contact.Reflect)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        base.OnDeath();
    }
}
