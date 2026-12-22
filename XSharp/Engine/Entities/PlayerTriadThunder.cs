using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private EntityReference<X3TriadThunderWeapon> triadCast;

    internal void BeginTriadCast(X3TriadThunderWeapon field)
    {
        triadCast = Engine.Entities.GetReferenceTo(field);
        if (Landed) return;
        // $04:A2BE selects $57 and loads the $06:B320 motion entry.
        jumping = WallJumping = false;
        armorAirDashControl?.Cancel();
        armorAirDashMotionPrepared = commandDashActive = false;
        Velocity = Vector.NULL_VECTOR;
        SetState(PlayerState.FALL, 0);
    }

    internal byte? TriadCastImage
    {
        get
        {
            X3TriadThunderWeapon cast = triadCast;
            return cast?.PlayerOwner == this ? cast.CastPose?.Image : null;
        }
    }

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
        Shooting = false;
        if (Landed)
        {
            StopMoving();
        }
        return true;
    }
}
