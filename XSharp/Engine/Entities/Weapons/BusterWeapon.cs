using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Shared projectile behavior for all buster profiles. Profile selection is load-time,
/// so changing stage content never changes an in-flight shot's source art or audio.</summary>
public abstract class BusterWeapon : Weapon
{
    public BusterProfile Profile => Engine.PlayerBuster;
    protected abstract PlayerWeaponKind Kind { get; }
    protected string Sequence(string name) => Profile.Sequence(name);
    protected void PlayShotSound() => Engine.PlayBusterShot(Kind, GetType().FullName);
}
