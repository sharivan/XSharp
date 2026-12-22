using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Contact = XSharp.Bosses.X3.VoltCatfishContact;

namespace XSharp.Bosses.X3;

public sealed class VoltCatfishShot : Enemy, INativeProjectileContact
{
    private EntityReference<VoltCatfish> owner;
    public VoltCatfish? Owner => owner?.Target;
    public VoltCatfishProjectileControl Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => VoltCatfishControl.ProjectileId;
    public byte? ShieldResponse => (byte)(Control?.Receiver ?? 0x16);
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { } // The body owns the shared sheet.

    internal static bool Launch(VoltCatfish body, VoltCatfishProjectile kind, int index)
    {
        if (!X3BossProjectiles.TryCreate(body.Origin, out VoltCatfishShot shot)) return false;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Control = new(kind, index, body.Origin, body.Control.FacingRight, Draw);
        if (shot.CameraEventSlotAddress != 0)
            shot.Control.Origin += shot.Origin - shot.Origin.RoundToFloor();
        shot.Origin = shot.Control.Origin;
        shot.Spawn();
        return true;
    }

    private static int Draw() => Engine.RNG.NextValue();

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = VoltCatfishAtlas.Sheet;
        PaletteName = VoltCatfishAtlas.ShotPalette;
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
        InitializeHealth(Control.Health);
        Visible = Animating = false;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        SetCurrentAnimationByName("Shot", Control.Pose);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Contact.ProjectileHitbox(Control?.Kind ?? VoltCatfishProjectile.Single);

    protected override void OnThink()
    {
        base.OnThink();
        var body = Owner;
        if (body is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (FrameCounter == 0) return;
        body.Signal(Control.Advance(Engine.WorldCameraLeftTop, body.Control, VoltCatfish.MaterialAt, TouchPlayer, ScanWeapons));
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
    }

    private void TouchPlayer(VoltCatfishProjectileControl shot)
    {
        if (Engine.Player is not { Alive: true, GodMode: false, NoClip: false, Dying: false } player) return;
        var victim = player.MountedVehicle ?? player;
        if (!Contact.ProjectileOverlaps(shot.Kind, shot.Origin, victim.Hitbox)) return;
        PlaceWithoutCollision(shot.Origin);
        Hurt(victim, shot.ContactDamage);
    }

    private int ScanWeapons(VoltCatfishProjectileControl shot)
    {
        PlaceWithoutCollision(shot.Origin);
        HitResponse = HitResponse.ACCEPT;
        try { X3BossProjectiles.OfferFirstShot(this); }
        finally { HitResponse = HitResponse.IGNORE; }
        return shot.Health - Health.Floor();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (VoltCatfish.Column(attacker) is byte column && Contact.Response(Control.Receiver, column) == Contact.Reflect)
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && VoltCatfish.Column(attacker) is byte index ? Contact.Response(Control.Receiver, index) :
            base.GetWeaponDamage(attacker, damage);
}
