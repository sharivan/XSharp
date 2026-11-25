using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Shared projectile behavior for all buster profiles. Profile selection is load-time,
/// so changing stage content never changes an in-flight shot's source art or audio.</summary>
public abstract class BusterWeapon : Weapon, INativeWeaponAttack
{
    public BusterProfile Profile => Engine.PlayerBuster;
    protected abstract PlayerWeaponKind Kind { get; }
    public OriginalGame WeaponGame => Profile.SourceGame ?? Engine.CurrentGame;
    public bool UsesOriginalWeaponDamage => Profile.SourceGame.HasValue;
    public byte NativeWeaponIndex => Kind switch
    {
        PlayerWeaponKind.Lemon => this is BusterLemon { DashLemon: true } ? (byte)6 : (byte)0,
        PlayerWeaponKind.SemiCharged => 1, PlayerWeaponKind.Charged => 3,
        _ => throw new System.InvalidOperationException("Unsupported buster level.")
    };
    protected string Sequence(string name) => Profile.Sequence(name);
    protected void PlayShotSound() => Engine.PlayBusterShot(Kind, GetType().FullName);
}
