using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>A moving water boundary in the current encounter. Positions are world coordinates.</summary>
public interface IDynamicWaterSource
{
    bool IsSubmerged(Vector position);

    /// <summary>Integer world Y of the active surface, or null outside this source's region.</summary>
    int? GetSurfaceY(Vector position) => null;
}
