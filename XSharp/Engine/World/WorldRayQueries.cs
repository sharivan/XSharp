using System;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.World;

public partial class World
{
    /// <summary>First solid foreground intersection, including the occupied part
    /// of slopes. Water, ladders and other non-solid collision cells do not stop
    /// the ray. This reads prepared geometry without moving an actor/collider.</summary>
    public double? FirstSolidOnHorizontalRay(Vector origin, bool left, double maximumDistance)
    {
        if (!double.IsFinite(maximumDistance) || maximumDistance < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumDistance));
        int row = (int)System.Math.Floor((double)origin.Y / MAP_SIZE);
        if (row < 0 || row >= ForegroundLayout.MapRowCount || ForegroundLayout.MapColCount == 0) return null;
        double x = (double)origin.X, end = x + (left ? -maximumDistance : maximumDistance);
        double minimum = System.Math.Max(0, System.Math.Min(x, end));
        double maximum = System.Math.Min(ForegroundLayout.Width, System.Math.Max(x, end));
        if (minimum > maximum) return null;
        int first = (int)System.Math.Floor(minimum / MAP_SIZE);
        int last = (int)System.Math.Floor(maximum / MAP_SIZE);
        // At an exact grid edge a leftward ray enters the preceding cell.
        // Include an obstacle touched at the endpoint, not one behind the origin.
        if (left && minimum % MAP_SIZE == 0) first--;
        if (left && maximum % MAP_SIZE == 0) last--;
        if (last < 0 || first >= ForegroundLayout.MapColCount) return null;
        first = System.Math.Max(0, first);
        last = System.Math.Min(ForegroundLayout.MapColCount - 1, last);
        int column = left ? last : first, stop = left ? first : last, step = left ? -1 : 1;
        for (; left ? column >= stop : column <= stop; column += step)
        {
            var corner = new Vector(column * MAP_SIZE, row * MAP_SIZE);
            var map = ForegroundLayout.GetMapFrom(corner);
            if (map == null || !map.CollisionData.IsSolid()) continue;
            double? distance = map.CollisionData.IsSlope()
                ? HorizontalRay.IntersectionDistance(origin, left, map.CollisionData.MakeSlopeTriangle() + corner)
                : HorizontalRay.IntersectionDistance(origin, left, new Box(corner.X, corner.Y, MAP_SIZE, MAP_SIZE));
            if (distance is { } hit && hit <= maximumDistance) return hit;
        }
        return null;
    }
}
