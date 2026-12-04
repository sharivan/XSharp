using System;

namespace XSharp.Math.Fixed.Geometry;

/// <summary>Exact horizontal cross-sections of existing collision shapes. Distances
/// use doubles over fixed-point input coordinates; this does not advance physics.</summary>
public static class HorizontalRay
{
    public static double? IntersectionDistance(Vector origin, bool left, Box bounds)
    {
        if (!bounds.IsValid() || origin.Y < bounds.Top || origin.Y > bounds.Bottom) return null;
        return IntervalDistance((double)origin.X, left, (double)bounds.Left, (double)bounds.Right);
    }

    public static double? IntersectionDistance(Vector origin, bool left, RightTriangle slope)
    {
        double height = (double)slope.RawVCathetus;
        if (height == 0 || slope.RawHCathetus == 0) return null;
        double fraction = ((double)origin.Y - (double)slope.Origin.Y) / height;
        if (fraction < 0 || fraction > 1) return null;
        double x0 = (double)slope.Origin.X;
        double edge = x0 + (double)slope.RawHCathetus * (1 - fraction);
        return IntervalDistance((double)origin.X, left, System.Math.Min(x0, edge), System.Math.Max(x0, edge));
    }

    private static double? IntervalDistance(double origin, bool left, double minimum, double maximum)
    {
        if (left ? minimum > origin : maximum < origin) return null;
        return System.Math.Max(0, left ? origin - maximum : minimum - origin);
    }
}
