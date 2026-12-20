using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>A moving water boundary in the current encounter. Positions are world coordinates.</summary>
public interface IDynamicWaterSource
{
    bool IsSubmerged(Vector position);
}
