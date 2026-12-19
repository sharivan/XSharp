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

namespace XSharp.Enemies.X1;

/// <summary>X1 hostile-pool type0C. Uses selector6 (projectile art), its own terrain
/// box, native depth/fuse and drop-before-explosion order.</summary>
internal sealed class AmenhopperProjectile : Enemy
{
    internal AmenhopperProjectileMotion Motion { get; private set; } = null!;
    private SnesObjectSlot slot;
    private bool reserved, damaged;
    private byte terrainBelow, terrainSide;
    private long initializedFrame;
    [NotSerializable] private bool checkingWeapons;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override int ControllerPriority => 100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1428) / 64);
    protected override bool UseX1StandardBusterDamage => true;
    protected override FixedSingle LegacyHealthScale => 1;
    [Precache]
    internal static void Precache()
    {
    }
    internal static bool Emit(Vector origin)
    {
        var pool = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool : null;
        if (pool?.HasFree == false || Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        var shot = Engine.Entities.Create<AmenhopperProjectile>().Target;
        shot.slot = default;
        shot.reserved = false;
        if (pool != null)
        {
            if (!pool.TryAllocate(shot.Index, out shot.slot))
                return false;
            shot.reserved = true;
        }
        shot.Origin = shot.slot.ApplyFractions(origin.RoundToFloor());
        shot.Spawn();
        return true;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Amenhopper.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 1;
        ContactDamage = 1;
        damaged = false;
        terrainBelow = terrainSide = 0;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Motion = new(Origin);
        initializedFrame = Engine.FrameCounter;
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        AdvanceLive(Motion, () => Engine.RNG.NextValue(), Resolve, CheckPlayer, CheckWeapons,
            row => AmenhopperRuntime.Drop(Motion.Origin, row), InsideDrawWindow);
        Sync();
        if (Motion.RequestsExplosion)
            OnExplode();
        if (Motion.Finished)
            Kill();
    }

    internal static void AdvanceLive(AmenhopperProjectileMotion motion, Func<ushort> random,
        Func<AmenhopperTerrainQuery, AmenhopperTerrainResult> resolve,
        Func<bool> hitPlayer, Func<byte?> weaponDropRow, Action<byte> drop, Func<bool> drawWindow)
    {
        // $84:9B03 and $84:9B43 both reject a clear $0E before testing overlap.
        // Sample the previous draw here. Advance clears RequestsDraw on entry
        // and receives service results directly when replaying native captures.
        if (!motion.RequestsDraw)
        {
            hitPlayer = static () => false;
            weaponDropRow = static () => null;
        }
        motion.Advance(random, resolve, hitPlayer, weaponDropRow, drop, drawWindow);
    }

    private AmenhopperTerrainResult Resolve(AmenhopperTerrainQuery q)
    {
        var r = AmenhopperRuntime.Resolve(q, false, new(0, 2, 4, 4, 1), terrainBelow, terrainSide);
        terrainBelow = r.Below;
        terrainSide = r.Side;
        return new(r.Origin, r.Contact, r.Below);
    }
    private bool CheckPlayer()
    {
        Sync();
        if (Engine.Player is not { Alive: true, MarkedToRemove: false, NoClip: false } player ||
            !Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            return false;
        Hurt(player, ContactDamage);
        return true;
    }
    private byte? CheckWeapons()
    {
        if (damaged)
        {
            damaged = false;
            return Health <= 0 ? (byte) 255 : (byte) 1;
        }
        Sync();
        checkingWeapons = true;
        try
        {
            foreach (var shot in Engine.Entities.OfType<Weapon>())
                if (shot.Alive && !shot.MarkedToRemove && shot.Shooter == Engine.Player && shot.CanHit(this))
                {
                    shot.Hit(this);
                    if (damaged)
                        break;
                }
        }
        finally { checkingWeapons = false; }
        if (!damaged)
            return null;
        damaged = false;
        return Health <= 0 ? (byte) 255 : (byte) 1;
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = (0, FixedSingle.FromSubpixels(-Motion.Upward));
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
        Visible = Motion.RequestsDraw;
    }
    private bool InsideDrawWindow()
    {
        return unchecked((ushort) (Motion.Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
        unchecked((ushort) (Motion.Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return AmenhopperRuntime.WeaponDamage(attacker, base.GetWeaponDamage(attacker, damage));
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return (attacker is not Weapon || checkingWeapons) && base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        damaged = damage > 0;
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override bool OnBreak()
    {
        return false;
    }

    protected override Box GetHitbox()
    {
        return new(-4, -2, 8, 8);
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        if (reserved)
        {
            SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool.Release(Index, Origin);
            reserved = false;
        }
        base.OnDeath();
    }
}
