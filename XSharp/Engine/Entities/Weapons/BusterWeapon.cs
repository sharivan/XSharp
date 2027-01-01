using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Separate X1 damage bounds for targets whose physical support changes independently.</summary>
public interface IX1BusterTarget
{
    Box BusterHitbox { get; }
}

/// <summary>A receiver can combine a numbered X2 buster with another native
/// weapon after motion. Null leaves the ordinary touch path in control.</summary>
public interface IX2BusterTarget
{
    ushort? DeferredBusterSlot(Weapon shot);
}

/// <summary>Shared projectile behavior for all buster profiles. Profile selection is load-time,
/// so changing stage content never changes an in-flight shot's source art or audio.</summary>
public abstract class BusterWeapon : Weapon, IBusterAttack
{
    // Receivers that know the point of deflection can retain it for the
    // next weapon visit. Other profiles keep their own reflection path.
    public virtual void ReflectFrom(Enemy target) => Reflect();

    public virtual BusterProfile Profile => Engine.PlayerBuster;

    protected virtual bool UsesClosedX1Contact => false;
    protected virtual bool UsesClosedContact => UsesClosedX1Contact;

    // A native projectile and its target can share a single integer X
    // coordinate. Keep the drawn hitbox and widen only the query.
    protected override Box GetTouchingBox()
    {
        Box box = base.GetTouchingBox();
        return UsesClosedContact
            ? new Box(box.Origin, box.Mins - new Vector(1, 1), box.Maxs + new Vector(1, 1))
            : box;
    }

    protected override bool CheckTouching(Entity entity)
    {
        if (entity is IX2BusterTarget target && target.DeferredBusterSlot(this).HasValue)
            return false;
        if (UsesClosedContact && entity is Enemy { OwnsWeaponCollisionPass: false } enemy)
            return TouchesClosedHitbox(enemy);
        return base.CheckTouching(entity);
    }

    protected static Box TargetBox(Enemy enemy) => enemy is IX1BusterTarget target ? target.BusterHitbox : enemy.Hitbox;

    protected virtual Box GetContactBox(Enemy enemy) => Hitbox;

    private protected bool TryGetX1ReceiverBox(Enemy enemy, out Box region)
    {
        var shot = GetContactBox(enemy);
        if (enemy is IX1BusterTarget || enemy.HitboxPartCount <= 1)
        {
            region = TargetBox(enemy);
            return X2BusterControl.Intersects(shot, region);
        }

        // The active receiver's individual box feeds both the overlap test
        // and the midpoint calculation. Its union only bounds the search.
        for (int i = 0; i < enemy.HitboxPartCount; i++)
        {
            region = enemy.GetHitboxPart(i);
            if (X2BusterControl.Intersects(shot, region))
                return true;
        }
        region = enemy.Hitbox;
        return false;
    }

    private protected Vector X1ContactPoint(Enemy enemy)
    {
        TryGetX1ReceiverBox(enemy, out var region);
        return X2BusterControl.ContactPoint(region, GetContactBox(enemy), Origin);
    }

    private bool TouchesClosedHitbox(Enemy enemy)
    {
        if (UsesClosedX1Contact)
            return TryGetX1ReceiverBox(enemy, out _);
        var shot = GetContactBox(enemy);
        for (int i = 0; i < enemy.HitboxPartCount; i++)
            if (X2BusterControl.Intersects(shot, enemy.GetHitboxPart(i)))
                return true;
        return false;
    }

    public override bool CanHit(Enemy enemy) => UsesClosedContact
        ? Damage > 0 && TouchesClosedHitbox(enemy)
        : base.CanHit(enemy);

    protected Vector X1GunAnchor => Shooter is Player player ? player.X1GunAnchor : Shooter.Origin;

    private EntityReference<SnesObjectPoolController> x1ShotPool;
    internal SnesObjectPoolController X1ShotPool => x1ShotPool?.Target;

    protected internal ushort X1ShotAddress =>
        x1ShotPool?.Target is { Pool.UsesNativeSlots: true } shots && shots.Pool.TryGetOwnedSlot(Index, out var slot)
            ? slot.Address : (ushort)0;

    protected bool UsesX1ShotSlot => Engine.UseOriginalObjectSlots &&
        (this is X1FullCharge || this is BusterSemiCharged { InitialX1GunPose: not null } ||
         this is BusterLemon { InitialX1GunPose: not null } && Profile is MegaManXBusterProfile);

    private byte? x2LaunchPose;
    private XSharp.Engine.Parity.SnesObjectSlot x2Slot;
    /// <summary>Gun selector retained at the X2 firing request, before player movement.</summary>
    public byte? X2LaunchPose => x2LaunchPose;
    protected ushort X2ShotAddress => x2Slot.Address;

    internal void SpawnBasicShot()
    {
        if (Profile is MegaManX2BusterProfile && Shooter is Player player)
        {
            x2LaunchPose = player.CaptureX2GunPose();
            InitialDirection = player.X2ShotDirection;
            if (Engine.X2WeaponPool() is { } pool && !pool.TryReserveUntilDeath(this, out x2Slot))
                throw new System.InvalidOperationException("X2 buster slot changed during allocation.");
        }
        Spawn();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!MarkedToRemove && Shooter is Player player && (x2LaunchPose.HasValue || x2Slot.Address != 0))
        {
            var reserved = x2Slot.Address != 0 ? x2Slot.ApplyFractions(Origin) : Origin;
            Origin = player.X2WeaponLaunchOrigin(reserved, Direction, x2LaunchPose);
            return;
        }
        if (!UsesX1ShotSlot || MarkedToRemove)
            return;
        var shots = SnesObjectPoolController.GetOrCreate(Engine, 0x1228, 64, 8);
        if (!shots.TryReserveUntilDeath(this, out var slot))
        {
            Kill();
            return;
        }
        x1ShotPool = shots;
        // The sprite was inserted before reservation. $80:D23D walks the
        // shot records from $1228 up, including a newly reused lower slot.
        if (shots.Pool.UsesNativeSlots)
            RefreshObjectOrder();

        // $83:8C52 excludes full charge until the first visible muzzle.
        // $81:A576 clears the gate immediately for lemons and semi-charges.
        // Neither path resets the integer contact words.
        SetX1ShotExclusion(this is X1FullCharge ? (byte)2 : (byte)0);
        Origin = slot.ApplyFractions(Origin);
        // X1 $83:8C4E does not write the speed words until full charge
        // launches. The muzzle follows the player independently of them.
        if (this is X1FullCharge && shots.Pool.UsesNativeSlots)
            Velocity = new Vector(
                FixedSingle.FromSubpixels(unchecked((short)shots.Pool.ReadRetainedWord(Index, 0x1A))),
                FixedSingle.FromSubpixels(-unchecked((short)shots.Pool.ReadRetainedWord(Index, 0x1C))));
    }

    // $84:9E69..9EDC writes the point on both branches. A lethal
    // semi-charge can keep flying and replace it on its next contact.
    private protected void RetainX1ShotContact(Enemy target, FixedSingle damage, Vector? contact = null)
    {
        if (damage > 0 && !target.Broke && !target.Invincible)
            RetainX1ShotPoint(contact ?? X1ContactPoint(target), target.Health > damage);
    }

    private protected void RetainX1ShotPoint(Vector point, bool exclude)
    {
        if (Engine.CurrentGame != OriginalGame.X1 || X1ShotPool is not { Pool.UsesNativeSlots: true } shots ||
            !shots.Pool.TryGetOwnedSlot(Index, out _))
            return;
        shots.Pool.WriteRetainedWord(Index, 0x33, unchecked((ushort)point.X.Floor()));
        shots.Pool.WriteRetainedWord(Index, 0x35, unchecked((ushort)point.Y.Floor()));
        if (exclude)
            AdvanceX1ShotExclusion();
    }

    private protected void SetX1ShotExclusion(byte value)
    {
        if (Engine.CurrentGame == OriginalGame.X1 && X1ShotPool is { Pool.UsesNativeSlots: true } shots &&
            shots.Pool.TryGetOwnedSlot(Index, out _))
            shots.Pool.WriteRetainedByte(Index, 0x30, value);
    }

    // The response dispatcher increments +$30 independently of the
    // receiver's immediate increment for a surviving target.
    private protected void AdvanceX1ShotExclusion()
    {
        if (x1ShotPool?.Target is { Pool.UsesNativeSlots: true } shots && Engine.CurrentGame == OriginalGame.X1 &&
            shots.Pool.TryGetOwnedSlot(Index, out _))
            shots.Pool.WriteRetainedByte(Index, 0x30, unchecked((byte)(shots.Pool.ReadRetainedByte(Index, 0x30) + 1)));
    }

    protected override void OnDeath()
    {
        // ReleaseSlot clears lifecycle fields but leaves the last speeds.
        if (x1ShotPool?.Target is { Pool.UsesNativeSlots: true } shots && shots.Pool.TryGetOwnedSlot(Index, out _))
        {
            shots.Pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            shots.Pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        x1ShotPool = null;
        base.OnDeath();
    }

    // The original muzzle and impact writes change only the two pixel words.
    protected Vector WithX1ShotFractions(Vector point) => UsesX1ShotSlot
        ? point.RoundToFloor() + (Origin - Origin.RoundToFloor()) : point;

    protected bool HasLeftX1Viewport() => KillOnOffscreen && !InX1Viewport();
    protected abstract PlayerWeaponKind Kind
    {
        get;
    }
    public PlayerWeaponKind BusterKind => Kind;
    public override WeaponAttackIdentity AttackIdentity=>new("buster",Kind switch
    {
        PlayerWeaponKind.Lemon=>IsDashBuster?"dash":"normal",
        PlayerWeaponKind.SemiCharged=>"semi_charged",
        _=>"charged"
    });
    public virtual bool IsDashBuster => this is BusterLemon { DashLemon: true };
    public OriginalGame WeaponGame => Profile.SourceGame ?? Engine.CurrentGame;
    public bool UsesOriginalWeaponDamage => Profile.SourceGame.HasValue;
    public virtual byte NativeWeaponIndex => Kind switch
    {
        PlayerWeaponKind.Lemon => IsDashBuster ? (byte) 6 : (byte) 0,
        PlayerWeaponKind.SemiCharged => 1,
        PlayerWeaponKind.Charged => 3,
        _ => throw new System.InvalidOperationException("Unsupported buster level.")
    };
    protected string Sequence(string name)
    {
        return Profile.Sequence(name);
    }

    protected void PlayShotSound()
    {
        Engine.PlayBusterShot(Profile, Kind, GetType().FullName);
    }

    /// <summary>Spawn-only direction captured with the gun request. Later player
    /// turns must not change a shot queued for the late-spawn phase.</summary>
    [field: XSharp.Serialization.NotSerializable]
    public Direction? InitialDirection
    {
        get; set;
    }
}
