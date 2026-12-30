using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>$07:E2F7 runs between the player integration and the
    /// final $04:B58A terrain pass, even when fall speed is positive.</summary>
    public void ApplyX3TurbineLift()
    {
        Origin -= new Vector(0, 6);
        if (!CheckCollisionWithWorld || NoClip || Dying || teleporting || spawning || CrossingBossDoor)
            return;

        ResolveWorldCeilingPenetration(liftedByField: true);
        // $04:B59B adds one map to the integer word if the player is
        // still more than one map above the effective scrolling limit.
        if (!CanGoOutOfCameraBounds && Engine.Camera != null &&
            Origin.Y.Floor() + Consts.MAP_SIZE < Engine.MinCameraPos.Y.Floor())
            Origin += new Vector(0, Consts.MAP_SIZE);
    }
}
