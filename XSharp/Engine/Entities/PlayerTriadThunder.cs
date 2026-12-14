using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private EntityReference<X3TriadThunderWeapon> triadCast;

    internal void BeginTriadCast(X3TriadThunderWeapon field) => triadCast = Engine.Entities.GetReferenceTo(field);

    private bool UpdateTriadCast()
    {
        X3TriadThunderWeapon field = triadCast;
        if (field == null) return false;
        if (!field.Casting || field.PlayerOwner != this || TakingDamage || Dying || teleporting || IsCaptured || NoClip)
        {
            triadCast = null;
            return false;
        }
        if (Engine.Paused) return true;
        if (Landed)
        {
            Shooting = false;
            StopMoving();
        }
        return true;
    }
}
