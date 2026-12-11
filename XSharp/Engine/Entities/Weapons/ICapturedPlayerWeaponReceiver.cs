namespace XSharp.Engine.Entities.Weapons;

/// <summary>Optional captor hook for a newly initialized player shot. Existing shots
/// are unaffected. Returning true consumes this new emission inside the captor.</summary>
public interface ICapturedPlayerWeaponReceiver
{
    bool ReceiveCapturedWeapon(Player player, Weapon weapon);
}
