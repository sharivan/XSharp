using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using Kind = XSharp.Bosses.X2.BubbleCrabProjectile.Kind;

namespace XSharp.Bosses.X2;

/// <summary>Slot and collision adapter for Bubble Crab shots, minions and individual shields.</summary>
public sealed class BubbleCrabShot : Enemy, INativeProjectileContact
{
    private EntityReference<BubbleCrab> owner;
    public BubbleCrab? Owner => owner?.Target;
    public BubbleCrabProjectile Projectile { get; private set; } = null!;

    private EntityReference<BubbleCrabShot>? crab;
    private bool initialized;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public void OnWeaponDisplacement(Vector delta)
    {
        Projectile?.Displace(delta.X.Floor(), delta.Y.Floor());
    }

    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => Projectile?.Id ?? 0;
    public bool ExcludeFromShieldScan => Projectile?.Role == Kind.Crab;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => Projectile?.Role == Kind.Crab ? 1 : 2;

    internal static SnesObjectPoolController Main => SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
    internal static SnesObjectPoolController Small => SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);

    [Precache]
    internal static void Precache() { } // The encounter owns the shared atlas.

    private static BubbleCrabShot? Allocate(BubbleCrab body, bool enemy = false)
    {
        var pool = enemy ? SnesObjectPoolController.GetOrCreate(Engine, 0x0D18, 64, 15) : Main;
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<BubbleCrabShot>(out var reference))
            return null;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        if (!pool.TryReserveUntilDeath(actor, out _))
            throw new InvalidOperationException("Bubble Crab slot disappeared during allocation.");
        return actor;
    }

    internal static bool TryLinkedShot(BubbleCrab owner)
    {
        if (Allocate(owner) is not { } actor) return false;
        var body = owner.Control;
        actor.Start(new(Kind.Linked, body.X, body.Y, body.Right));
        return true;
    }

    internal static void RequestSpreadShot(BubbleCrab owner, short horizontal, short upward)
    {
        var body = owner.Control;
        Allocate(owner)?.Start(new(Kind.Spread, body.X, body.Y, body.Right, horizontal, upward));
    }

    internal static void RequestSummon(BubbleCrab owner, byte pattern, byte index)
    {
        var body = owner.Control;
        Allocate(owner, true)?.Start(new(Kind.Crab, body.X, body.Y, body.Right, pattern: pattern, index: index));
    }

    internal static byte ActiveSummons(BubbleCrab owner)
    {
        byte count = 0;
        foreach (var actor in Engine.Entities.OfType<BubbleCrabShot>())
            if (actor.Owner == owner && (actor.Alive || actor.Spawning) && !actor.MarkedToRemove &&
                actor.Projectile is { Role: Kind.Shield, Active: true })
                count++;
        return count;
    }

    private void Start(BubbleCrabProjectile projectile)
    {
        Projectile = projectile;
        Origin = BubbleCrab.FromQ8(projectile.XRaw, projectile.YRaw);
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = BubbleCrabAtlas.Sheet;
        SetAnimationNames(BubbleCrabAtlas.Sequence(0x33));
        InitialAnimationName = BubbleCrabAtlas.Sequence(0x33);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Visible = Animating = false;
        InitializeHealth(Projectile.Health);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Projectile == null ? Box.EMPTY_BOX :
        BubbleCrabContact.ChildHitbox(Projectile.Id, Projectile.Subtype);

    protected override Box GetCollisionBox() => Projectile == null ? Box.EMPTY_BOX :
        BubbleCrabContact.ChildCollisionBox(Projectile.Id, Projectile.Subtype);

    private static BubbleCrabControl.Terrain Resolve(BubbleCrabProjectile shot) =>
        BubbleCrabTerrain.ResolveProjectile(shot.XRaw, shot.YRaw, shot.Horizontal, shot.Upward,
            BubbleCrabContact.ChildCollisionBox(shot.Id, shot.Subtype),
            BubbleCrabContact.ChildInset(shot.Id, shot.Subtype), false, BubbleCrab.MaterialAt);

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }

        var shot = Projectile;
        if (!initialized && shot.Role == Kind.Crab)
        {
            if (Allocate(body) is not { } bubble)
            {
                Kill();
                return;
            }
            bubble.crab = Engine.Entities.GetReferenceTo(this);
            bubble.Start(new(Kind.Shield, shot.XRaw, shot.YRaw, shot.Right));
        }
        initialized = true;

        var camera = Engine.Camera.LeftTop;
        var player = Engine.Player;
        bool detached = shot.Detached;
        shot.Advance(camera.X.Floor(), camera.Y.Floor(), body.Waterline,
            player?.Origin.X.Floor() ?? shot.X, player?.Origin.Y.Floor() ?? shot.Y,
            body.ClearSummons, crab?.Target?.Projectile, Resolve, body.Control.State == BubbleCrabControl.Phase.Defeat);
        if (!detached && shot.Detached) body.ShotDetached = true;
        if (!shot.Active)
        {
            if (shot.Explode)
            {
                body.PlayCue(0x23);
                Engine.SpawnExplosion(Origin.RoundToFloor(), ExplosionEffectSound.NONE, OriginalGame.X2);
            }
            Kill();
            return;
        }

        PlaceWithoutCollision(BubbleCrab.FromQ8(shot.XRaw, shot.YRaw));
        Velocity = BubbleCrab.FromQ8(shot.Horizontal, -shot.Upward);
        Direction = shot.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = true;
        SetCurrentAnimationByName(BubbleCrabAtlas.Sequence(0x33), shot.Pose);
        Animating = false;

        ContactDamage = shot.Contact ? 2 : 0;
        if (shot.Contact && player is { Alive: true, Dying: false })
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, ContactDamage);
        }
        HitResponse = shot.CheckWeapons ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (shot.CheckWeapons)
            CheckOriginalWeapons();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0) Projectile.Touched();
    }

    protected override void OnDeath()
    {
        if (Projectile?.Role == Kind.Linked && !Projectile.Detached && Owner is { } body)
            body.ShotDetached = true;
        if (Projectile?.Role == Kind.Shield)
            Projectile.Release(crab?.Target?.Projectile);
        base.OnDeath();
    }

    private byte Response(Sprite attacker) =>
        BubbleCrabContact.ChildResponse(Projectile.Id, Projectile.Subtype, BubbleCrab.Column(attacker));

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots) return false;
        byte response = Response(attacker);
        if (response is not (0 or BubbleCrabContact.Reflect))
            return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (response == BubbleCrabContact.Reflect)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) => Response(attacker);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || !Projectile.CheckWeapons) return;
        Projectile.AcceptHit(Health.Floor(), crab?.Target?.Projectile);
        if (Projectile.Health != 0) return;
        HitResponse = HitResponse.IGNORE;
        if (!Projectile.Active)
        {
            Visible = false;
            Kill();
        }
    }
}
