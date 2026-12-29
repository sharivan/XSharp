using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Actor $48 allocates projectile $1E before the room's next projectile pass.</summary>
public sealed class DoctorDopplerShot : Enemy, INativeProjectileContact, IX3WeaponTarget
{
    private EntityReference<DoctorDoppler> owner;
    public DoctorDopplerShotControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x1E;
    public byte? ShieldResponse => Control.Linked ? (byte)13 : (byte)2;
    public bool ExcludeFromShieldScan => Control.Linked && Control.State != 0;
    public bool Submitted => Control.Submitted && Control.OnScreen;
    public bool ActiveForTargeting => Control.State == 2 && Control.OnScreen;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static void Fire(DoctorDoppler body, bool linked)
    {
        if (!X3BossProjectiles.TryCreate(body.Origin.RoundToFloor(), out DoctorDopplerShot actor)) return;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.Control = new(actor.Origin, body.Control.Right, linked);
        actor.Direction = body.Direction;
        actor.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = DoctorDoppler.ShotSheet;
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
        InitializeHealth(Control.Damage);
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }

    protected override Box GetHitbox() =>
        Control.Linked ? new(-32, -32, 64, 64) : new(-10, -10, 20, 20);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Control.State == 4 || owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        Control.Advance(player.Origin, body.Origin, body.Control.Step, body.Defeated,
            Engine.WorldCameraLeftTop, player.X3TaskCounter, DoctorDoppler.Read);
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        SetCurrentAnimationByName("Original", 25 + Control.Pose);
        Animating = false;
        Visible = Submitted;
        if (!Control.Contacts) return;

        // $05:B280 queues ordinary shots for the player only. The linked
        // field has a weapon box in addition to its narrower player box.
        if (Control.Linked)
        {
            HitResponse = HitResponse.ACCEPT;
            try { CheckFirstX3Weapon(); }
            finally { HitResponse = HitResponse.IGNORE; }
        }
        var victim = player.MountedVehicle ?? player;
        var box = Control.Linked ? Origin + new Box(-18, -32, 36, 64) : Hitbox;
        if (X3BusterControl.Intersects(box, victim.Hitbox)) Hurt(victim, Control.Damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Control.Linked) return base.OnTakeDamage(attacker, ref damage);
        var column = NeonTiger.Column(attacker);
        if (attacker is Weapon weapon)
        {
            if (column == null || GravityBeetleContact.Response(13, column.Value) == 128)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        !Control.Linked && damage > 0 && NeonTiger.Column(attacker) is byte column
            ? BlizzardIceControl.DamageFor(column) : base.GetWeaponDamage(attacker, damage);
}
