using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Shared projectile behavior for all buster profiles. Profile selection is load-time,
/// so changing stage content never changes an in-flight shot's source art or audio.</summary>
public abstract class BusterWeapon : Weapon, INativeWeaponAttack
{
    public virtual BusterProfile Profile => Engine.PlayerBuster;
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
