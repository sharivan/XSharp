using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // Rev 1 $80:D25B runs the enemy slots before the player's final
    // $80:D268 map pass. Jamminger's $84:A081 sees the integrated X
    // and the integer Y already transferred by earlier controllers.
    internal Vector X1PursuitTarget => Physics is StrictMegaManXPhysicsProfile &&
        Engine.UpdatePlayerPhysicsBeforeActors && CheckCollisionWithWorld && !NoClip &&
        ((resolvedWallContact & Direction.LEFT) != 0 && WorldCollider.BlockedLeft ||
         (resolvedWallContact & Direction.RIGHT) != 0 && WorldCollider.BlockedRight)
            ? new(RequestedPhysicsOrigin.X, Origin.Y) : Origin;

    /// <summary>Run the X1 upper map probe after a controller has lifted
    /// the rider. The ordinary physics sweep ran before this displacement.</summary>
    public void ResolveX1CarriedCeiling()
    {
        if (Physics is not StrictMegaManXPhysicsProfile || !CheckCollisionWithWorld || NoClip ||
            Dying || teleporting || spawning || CrossingBossDoor)
            return;

        // $84:91ED..9473 checks the integrated head at the center and
        // then the two inclusive extents ($86:A552 or $86:BB38).
        var box = CollisionBox;
        int y = box.Top.Floor();
        var layout = Engine.World.ForegroundLayout;
        foreach (int x in (System.ReadOnlySpan<int>)[box.Origin.X.Floor(), box.Left.Floor(), box.Right.Floor()])
        {
            var map = layout.GetMapAtCell(y >> 4, x >> 4);
            if (map == null || (int)map.CollisionData is < 0x34 or > 0x3F)
                continue;

            // $84:9542..9556 adjusts integer Y in the first blocking
            // cell only. A second, contiguous solid can remain below it.
            Origin += (0, 16 - (y & 15));
            WasBlockedUp = true;
            // $84:9590..95C1 admits damage after correcting the position.
            // $81:8145..8149 snapshots +$30 before $81:8672 sets it
            // on recoil entry. Protection applies from the next visit.
            if (!IsDamageImmune && !(TakingDamage && TakingDamageFrameCounter >= 2))
            {
                if (map.CollisionData == CollisionData.LETHAL_SPIKE)
                    Die();
                else if (map.CollisionData == CollisionData.NON_LETHAL_SPIKE)
                    Hurt(this, NonLethalSpikeDamage);
            }
            return;
        }
    }
}
