using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Shared projectile behavior for all buster profiles. Profile selection is load-time,
/// so changing stage content never changes an in-flight shot's source art or audio.</summary>
public abstract class BusterWeapon : Weapon, INativeWeaponAttack
{
    public virtual BusterProfile Profile => Engine.PlayerBuster;

    private bool UsesX1ShotSlot => Engine.UseOriginalObjectSlots &&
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
        Origin = slot.ApplyFractions(Origin);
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
