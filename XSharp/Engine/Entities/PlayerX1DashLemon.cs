using System.Linq;

using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 USA Rev 1 +$55 is separate from the magnitude at +$5C.
    // The vehicle exit at $83:86AC only sets the latter.
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool x1DashShotArmed;

    private void UpdateX1DashShotState(PlayerState next)
    {
        // $81:8934 arms the dash. $81:95D8, 95E3, 9679 and 96B6
        // clear it on idle, walk, landing and wall-slide requests.
        switch (next)
        {
            case PlayerState.PRE_DASH or PlayerState.DASH:
                x1DashShotArmed = true;
                break;
            case PlayerState.SPAWN or PlayerState.STAND or PlayerState.WALK or PlayerState.LAND or PlayerState.WALL_SLIDE:
                x1DashShotArmed = false;
                break;
        }
    }

    private bool SelectDashLemon()
    {
        // X2 $08:B86F..B879 also tests +$63. Both X2 buster adapters
        // retain the dash pellet through contact until $01:88C5 retires it.
        if (Engine.PlayerBuster is Players.MegaManX2BusterProfile)
            return baseHSpeed == Physics.DashSpeed && !Engine.Entities.OfType<Weapon>().Any(shot =>
                shot is INativeWeaponAttack { WeaponGame: Content.OriginalGame.X2, NativeWeaponIndex: 6 } &&
                shot.Shooter == this && shot.Alive && !shot.MarkedToRemove);

        if (!UsesStrictX1BusterControl)
            return baseHSpeed == Physics.DashSpeed;

        // $81:94CB..94D5 substitutes $06 for $00 only when +$55 is
        // nonzero and +$63 is zero. $81:A4DF and $81:A54E bracket the
        // live dash projectile, including its contact and reflection paths.
        return x1DashShotArmed && !Engine.Entities.OfType<BusterLemon>().Any(shot =>
            shot.Shooter == this && shot.DashLemon && shot.Alive && !shot.MarkedToRemove);
    }
}
