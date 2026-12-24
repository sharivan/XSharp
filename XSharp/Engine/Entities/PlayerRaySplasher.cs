using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private EntityReference<X3RaySplasherWeapon> rayCast;

    internal void BeginRayCast(X3RaySplasherWeapon weapon)
    {
        rayCast = Engine.Entities.GetReferenceTo(weapon);
        if (Landed)
        {
            StopMoving();
            return;
        }
        jumping = WallJumping = false;
        armorAirDashControl?.Cancel();
        armorAirDashMotionPrepared = commandDashActive = false;
        SetState(PlayerState.FALL, 0);
    }

    internal byte? RayCastImage => rayCast?.Target is { Casting: true } source && source.PlayerOwner == this
        ? source.CastImage : null;

    private bool UpdateRayCast()
    {
        X3RaySplasherWeapon source = rayCast;
        if (source == null || !source.Casting || source.PlayerOwner != this || source.MarkedToRemove ||
            TakingDamage || Dying || teleporting || CrossingBossDoor || NoClip || IsCaptured)
        {
            rayCast = null;
            return false;
        }
        if (Engine.Paused) return true;
        Shooting = false;
        if (Landed) StopMoving();
        return true;
    }
}
