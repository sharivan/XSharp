using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Native projectile01: separate terrain, weapon, contact, draw and cleanup phases.</summary>
internal sealed class CannonDriverHeavyProjectile : Enemy, INativeProjectileContact
{
    public void OnWeaponDisplacement(Vector delta) => Motion?.Displace(delta);
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 1;
    internal CannonDriverHeavyMotion Motion { get; private set; } = null!;
    private ICannonDriverProjectileOwner? owner;
    private SnesObjectSlot slot;
    private Direction facing;
    private sbyte terrainOffsetX, terrainOffsetY;
    private long initializedFrame;
    private bool previouslyDrawn;
    private bool damaged;
    [NotSerializable] private bool checkingWeapons;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(CannonDriverLaunch launch, Direction direction, SnesObjectSlot allocated,
        ICannonDriverProjectileOwner? source, byte timer, sbyte offsetX, sbyte offsetY)
    {
        slot = allocated;
        owner = source;
        facing = direction;
        terrainOffsetX = offsetX;
        terrainOffsetY = offsetY;
        Motion = new(slot.ApplyFractions(launch.Origin.RoundToFloor()), launch.Horizontal, timer);
        Origin = Motion.Origin;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CannonDriver.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 1;
        ContactDamage = 4;
        CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        previouslyDrawn = false;
        Sync();
        Visible = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        Motion.Advance(() => dispatcher.SpawnCannonDriverTrail(Motion.Origin, facing),
            p => (byte) (Engine.World.ForegroundLayout.GetMapFrom(p.RoundToFloor() + (terrainOffsetX, terrainOffsetY) + Consts.WORLD_OFFSET)?.CollisionData ?? 0),
            CheckWeapons, CheckPlayer,
            () => X2ActorCulling.IsOutsideCamera(Motion.Origin.X.Floor(), Motion.Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()),
            p =>
            {
                // $02:D721 calls E0BE before queuing 23, unlike E0F0.
                dispatcher.SpawnSilentExplosion(p);
                if (!Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame,
                    "Cannon Driver heavy projectile explosion", GetType().FullName))
                    Engine.PlaySound(2, "Enemy Die (1)");
            });
        if (Motion.Finished)
        {
            Kill();
            return;
        }
        Sync();
        Visible = Motion.RequestsDraw && X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        // Native $0E is updated by D859 only; a collision return skips that write.
        if (Motion.RequestsDraw)
            previouslyDrawn = Visible;
    }
    private bool CheckWeapons()
    {
        Sync();
        if (damaged)
        {
            damaged = false;
            return true;
        }
        if (Motion.ExplosionInitialized || !previouslyDrawn || Health <= 0)
            return false;
        checkingWeapons = true;
        try
        {
            foreach (var shot in Engine.Entities.OfType<Weapon>())
                if (shot.Alive && !shot.MarkedToRemove && shot.Shooter == Engine.Player && shot.CanHit(this))
                {
                    shot.Hit(this);
                    // $08:D7C1 jumps to the receiver. Reflection returns zero to the projectile.
                    break;
                }
        }
        finally { checkingWeapons = false; }
        bool result = damaged;
        damaged = false;
        return result;
    }
    private bool CheckPlayer()
    {
        Sync();
        // $08:D752 rejects zero HP even after $02:D700 has set up the explosion hitbox.
        if (Health <= 0 || !previouslyDrawn || Engine.Player is not { Alive: true, MarkedToRemove: false, Invincible: false, NoClip: false } player ||
            !Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            return false;
        var health = player.Health;
        Hurt(player, ContactDamage);
        return player.Health < health;
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = (FixedSingle.FromSubpixels(Motion.Horizontal), 0);
        Direction = facing;
        ContactDamage = Motion.ContactDamage;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    internal static byte? NativeDamage(Sprite attacker)
    {
        return attacker is INativeWeaponAttack
        { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2, NativeWeaponIndex: < 38 } native
        ? (byte) CannonDriver.Data.Art.OriginalAnimation.Read(0x06F68F + native.NativeWeaponIndex, true) : null;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Motion.ExplosionInitialized || Health <= 0 || attacker is Weapon && !checkingWeapons)
            return false;
        byte? response = NativeDamage(attacker);
        if (response == 0x80)
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        if (response is byte value && value < 128)
            damage = value;
        return damage > 0 && base.OnTakeDamage(attacker, ref damage);
    }
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        damaged = damage > 0;
        base.OnTakeDamagePost(attacker, damage);
    }
    // Source damage zeroes HP, but the projectile remains for its own explosion/removal controller.
    protected override bool OnBreak()
    {
        return false;
    }

    protected override Box GetHitbox()
    {
        return Motion?.ExplosionInitialized == true ? new(-15, -15, 30, 30) : new(-6, -4, 12, 10);
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault();
        if (dispatcher != null)
        {
            if (slot.Address != 0 && Motion != null)
                dispatcher.StoreCannonDriverHeavyRetained(this, Motion);
            dispatcher.ReleaseProjectileSlot(this);
        }
        owner?.ReleaseProjectile(1);
        owner = null;
        base.OnDeath();
    }
}
