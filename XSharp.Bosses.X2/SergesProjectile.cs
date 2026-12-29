using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Kind = XSharp.Bosses.X2.SergesProjectileControl.Kind;
using Phase = XSharp.Bosses.X2.SergesProjectileControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Three consecutive projectile selectors share the roaming
/// actor's art. Only $25 enables its weapon receiver after setup.</summary>
public sealed class SergesProjectile : Enemy, INativeProjectileContact, IMovieActorState
{
    private EntityReference<Serges>? owner;
    private bool accepted;
    public Serges? Owner => owner?.Target;
    public SergesProjectileControl Control { get; private set; } = new();
    public ushort NativeSlot { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public byte NativeProjectileId => (byte)(0x25 + (int)Control.Role);
    public byte? ShieldResponse => Control.Role == Kind.Mine && Control.State != Phase.Setup ? (byte)3 : (byte)0;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;

    [Precache]
    internal static void Precache() { }

    public static bool Launch(Serges body, Kind kind, int angle = 0, int anchor = 0)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) ||
            !Engine.Entities.TryCreate<SergesProjectile>(out var shot)) return false;
        var actor = shot.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, actor, out var slot))
            throw new InvalidOperationException("The checked Serges projectile slot became unavailable.");
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.NativeSlot = slot.Address;
        actor.Origin = slot.ApplyFractions(new Vector(body.Control.X, body.Control.Y));
        actor.Control.Launch(kind, actor.Origin, angle, body.Control.FacingRight, anchor);
        actor.Spawn();
        return true;
    }

    public void OnWeaponDisplacement(Vector delta)
    {
        // The weapon already changed the actor origin. Apply the same
        // integer displacement to the controller without changing speed.
        if (ShieldResponse == 3) Control.Displace(delta);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Serges;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        HitResponse = HitResponse.IGNORE;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        ContactDamage = 0;
        Visible = Animating = false;
        InitializeHealth(Control.Role == Kind.Mine ? 127 : 1);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;

    protected override Box GetHitbox() => Control.Role switch
    {
        Kind.Mine => new(-6, -4, 12, 8),
        Kind.Radial => new(-5, -5, 10, 10),
        _ => new(-16, -16, 32, 32)
    };

    private bool ScanWeapons()
    {
        PlaceWithoutCollision(Control.Origin);
        HitResponse = HitResponse.ACCEPT;
        accepted = false;
        CheckOriginalWeapons(stopAfterContact: true);
        return accepted;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Control.Role != Kind.Mine || IgnoreShots) return false;
        if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } weapon &&
            WireSpongeProjectile.Response(weapon.NativeWeaponIndex) == 0x80)
        {
            if (attacker is Weapon shot)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } weapon
            ? WireSpongeProjectile.Response(weapon.NativeWeaponIndex) : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage) => accepted = damage > 0;

    private bool ScanPlayer()
    {
        PlaceWithoutCollision(Control.Origin);
        if (Engine.Player is not { Alive: true, Dying: false } player) return false;
        var victim = player.MountedVehicle ?? player;
        if (!X2BusterControl.Intersects(Hitbox, victim.Hitbox) || victim.Invincible) return false;
        Hurt(victim, Control.Role == Kind.Mine ? 4 : 1);
        return true;
    }

    protected override void OnThink()
    {
        var camera = Engine.Camera;
        var step = Control.Advance(new(unchecked((int)ILogicClockSource.GetTick(this)), camera.Left.Floor(), camera.Top.Floor())
        {
            OwnerDying = Owner is not { Alive: true, MarkedToRemove: false } ||
                Owner.Control.State >= SergesControl.Phase.Lethal,
            MaterialAt = CrystalSnail.MaterialAt,
            WeaponScan = ScanWeapons,
            PlayerScan = ScanPlayer
        }, X2HunterArt.Get(Engine, X2HunterArt.Serges));

        if (step.Retire)
        {
            if (step.Explosion)
            {
                Owner?.Control.ReleaseMine(Control.Anchor);
                Engine.SpawnExplosion(PixelOrigin, ExplosionEffectSound.NONE, OriginalGame.X2);
            }
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Visible = step.Submit;
        SetCurrentAnimationByName(X2HunterArt.Original, Control.Cursor.Pose);
        Animating = false;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "projectile", dispatch = NativeProjectileId, NativeSlot, ShieldResponse,
        phase = Control.State.ToString(), Control.Cursor, Control.Angle, Control.Anchor
    };
}
