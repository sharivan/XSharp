using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Separate X1 damage bounds for targets whose physical support changes independently.</summary>
public interface IX1BusterTarget
{
    Box BusterHitbox { get; }
}

/// <summary>Shared projectile behavior for all buster profiles. Profile selection is load-time,
/// so changing stage content never changes an in-flight shot's source art or audio.</summary>
public abstract class BusterWeapon : Weapon, INativeWeaponAttack
{
    public virtual BusterProfile Profile => Engine.PlayerBuster;

    protected virtual bool UsesClosedX1Contact => false;

    // At X1 fight contact the projectile and the target share a single
    // integer X coordinate. Keep the drawn hitbox and widen only the query.
    protected override Box GetTouchingBox()
    {
        Box box = base.GetTouchingBox();
        return UsesClosedX1Contact
            ? new Box(box.Origin, box.Mins - new Vector(1, 1), box.Maxs + new Vector(1, 1))
            : box;
    }

    protected override bool CheckTouching(Entity entity)
    {
        if (UsesClosedX1Contact && entity is Enemy { OwnsWeaponCollisionPass: false } enemy)
            return TouchesClosedHitbox(enemy);
        return base.CheckTouching(entity);
    }

    protected static Box TargetBox(Enemy enemy) => enemy is IX1BusterTarget target ? target.BusterHitbox : enemy.Hitbox;

    protected virtual Box GetContactBox(Enemy enemy) => Hitbox;

    private bool TouchesClosedHitbox(Enemy enemy)
    {
        var shot = GetContactBox(enemy);
        if (enemy is IX1BusterTarget target)
            return XSharp.Gameplay.X2.X2BusterControl.Intersects(shot, target.BusterHitbox);
        for (int i = 0; i < enemy.HitboxPartCount; i++)
            if (XSharp.Gameplay.X2.X2BusterControl.Intersects(shot, enemy.GetHitboxPart(i)))
                return true;
        return false;
    }

    public override bool CanHit(Enemy enemy) => UsesClosedX1Contact
        ? Damage > 0 && TouchesClosedHitbox(enemy)
        : base.CanHit(enemy);

    protected Vector X1GunAnchor => Shooter is Player player ? player.X1GunAnchor : Shooter.Origin;

    private EntityReference<SnesObjectPoolController> x1ShotPool;

    protected bool UsesX1ShotSlot => Engine.UseOriginalObjectSlots &&
        (this is X1FullCharge || this is BusterSemiCharged { InitialX1GunPose: not null } ||
         this is BusterLemon { InitialX1GunPose: not null } && Profile is MegaManXBusterProfile);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!UsesX1ShotSlot || MarkedToRemove)
            return;
        var shots = SnesObjectPoolController.GetOrCreate(Engine, 0x1228, 64, 8);
        if (!shots.TryReserveUntilDeath(this, out var slot))
        {
            Kill();
            return;
        }
        x1ShotPool = shots;
        Origin = slot.ApplyFractions(Origin);
        // X1 $83:8C4E does not write the speed words until full charge
        // launches. The muzzle follows the player independently of them.
        if (this is X1FullCharge && shots.Pool.UsesNativeSlots)
            Velocity = new Vector(
                FixedSingle.FromSubpixels(unchecked((short)shots.Pool.ReadRetainedWord(Index, 0x1A))),
                FixedSingle.FromSubpixels(-unchecked((short)shots.Pool.ReadRetainedWord(Index, 0x1C))));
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

    // $82:80B4 tests the integer origin against the viewport with a
    // 32-pixel horizontal and 16-pixel vertical margin, upper bound excluded.
    internal static bool OutsideX1ShotBounds(int dx, int dy, int width, int height)
        => dx < -32 || dx >= width + 32 || dy < -16 || dy >= height + 16;

    protected bool HasLeftX1Viewport()
    {
        var camera = Engine.Camera;
        return KillOnOffscreen && camera != null && OutsideX1ShotBounds(
            Origin.X.Floor() - camera.Left.Floor(), Origin.Y.Floor() - camera.Top.Floor(),
            camera.Width.Floor(), camera.Height.Floor());
    }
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
