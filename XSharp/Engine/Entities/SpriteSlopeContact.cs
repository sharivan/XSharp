using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public abstract partial class Sprite
{
    /// <summary>Sample the center foot at the integer destination.</summary>
    protected bool TrySampleSlope(SpriteCollider collider, FixedSingle dx, out CollisionData material,
        out FixedSingle correction, int? probeReach = null)
    {
        // $84:9242..92AB marks only the center probe for slope contact.
        // Keep the original fractional position when applying the correction.
        int reach = probeReach ?? (collider.Underwater ? 6 : 4);
        var foot = new Vector((collider.Box.Origin.X + dx).Floor(), collider.Box.Bottom.Floor());
        return LanderCollisionChecker.SampleCenterFloor(foot, reach, out material, out correction, out _) &&
            correction.Abs <= reach;
    }
}
