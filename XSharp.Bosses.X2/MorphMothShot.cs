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

using Kind = XSharp.Bosses.X2.MorphMothControl.Event;

namespace XSharp.Bosses.X2;

/// <summary>Slot and collision adapter for Morph Moth scrap, falling scales and shell halves.</summary>
public sealed class MorphMothShot : Enemy, INativeProjectileContact
{
    private EntityReference<MorphMoth> owner;
    public MorphMoth? Owner => owner?.Target;
    public MorphMothProjectile Projectile { get; private set; } = null!;

    public override OriginalGame SoundGame => OriginalGame.X2;
    public void OnWeaponDisplacement(Vector delta)
    {
        Projectile?.Displace(delta.X.Floor(), delta.Y.Floor());
    }

    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => Projectile?.ProjectileId ?? 0;
    public bool ExcludeFromShieldScan => Projectile?.ContactDamage is not 2;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => Projectile?.Small == true ? 2 : 1;

    internal static SnesObjectPoolController Main => SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
    internal static SnesObjectPoolController Small => SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);

    [Precache]
    internal static void Precache() { } // The encounter owns the shared atlas.

    private static MorphMothShot? Allocate(MorphMoth body, bool small, out int slot)
    {
        slot = 0;
        var pool = small ? Small : Main;
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MorphMothShot>(out var reference))
            return null;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        if (!pool.TryReserveUntilDeath(actor, out var reserved))
            throw new InvalidOperationException("Morph Moth slot disappeared during allocation.");
        if (reserved.Address != 0)
            slot = (reserved.Address - pool.StartAddress) / pool.SlotSize;
        return actor;
    }

    internal static void Launch(MorphMoth owner, MorphMothControl.Signal request)
    {
        bool split = request.Kind == Kind.SplitShell;
        for (int part = 0; part < (split ? 2 : 1); part++)
        {
            if (Allocate(owner, split, out int slot) is not { } actor)
                break;
            actor.Start(new(owner.Control, request, part, slot));
        }
    }

    private void Start(MorphMothProjectile projectile)
    {
        Projectile = projectile;
        Origin = MorphMoth.FromQ8(projectile.XRaw, projectile.YRaw);
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MorphMothAtlas.Sheet;
        SetAnimationNames(MorphMothAtlas.Sequence(0x4E), MorphMothAtlas.Sequence(0x4F), MorphMothAtlas.Sequence(0x69));
        InitialAnimationName = MorphMothAtlas.Sequence(0x4F);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Visible = Animating = false;
        InitializeHealth(Projectile.Health == 3 ? 3 : 1);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Projectile?.Hitbox ?? Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }

        var camera = Engine.Camera.LeftTop;
        var shot = Projectile;
        shot.Advance(body.Control, camera.X.Floor(), camera.Y.Floor(), MorphMoth.Draw);
        if (!shot.Active)
        {
            Kill();
            return;
        }
        if (shot.ScaleDelta != 0)
            body.AdjustScale(shot.ScaleDelta);
        if (shot.SpawnDust && Allocate(body, true, out _) is { } dust)
            dust.Start(shot.Dust());

        PlaceWithoutCollision(MorphMoth.FromQ8(shot.XRaw, shot.YRaw));
        Velocity = MorphMoth.FromQ8(shot.Horizontal, -shot.Upward);
        Direction = shot.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Visible = shot.Visible;
        if (Visible)
        {
            PaletteName = MorphMothAtlas.Palette(shot.Group);
            SetCurrentAnimationByName(MorphMothAtlas.Sequence(shot.Group), shot.Pose);
            Animating = false;
        }

        // $29:C81E tests weapons first. A lethal hit suppresses player contact on this same visit.
        HitResponse = shot.CheckWeapons ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (shot.CheckWeapons)
            CheckOriginalWeapons();
        ContactDamage = shot.ContactDamage;
        if (shot.ContactDamage != 0 && Engine.Player is { Alive: true, Dying: false } player)
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, ContactDamage);
        }
    }

    private static byte Response(Sprite attacker) => MorphMothProjectile.Response(MorphMoth.Column(attacker));

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots) return false;
        if (Response(attacker) is not (0 or 0x80))
            return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = SoundGame;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) => Response(attacker);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || !Projectile.CheckWeapons) return;
        Projectile.AcceptHit(Health.Floor());
        if (Projectile.Health == 0)
        {
            Visible = false;
            HitResponse = HitResponse.IGNORE;
            Owner?.PlayCue(0x23);
            Engine.SpawnExplosion(Origin.RoundToFloor(), ExplosionEffectSound.NONE, OriginalGame.X2);
        }
    }
}
