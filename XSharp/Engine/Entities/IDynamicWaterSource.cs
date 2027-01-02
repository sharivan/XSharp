using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Top left of a visual BG3 flood in world pixels. Does not enable swimming.</summary>
public interface IBackgroundFloodSource
{
    Vector? FloodOrigin { get; }
}

/// <summary>A moving water boundary in the current encounter. Positions are world coordinates.</summary>
public interface IDynamicWaterSource
{
    bool IsSubmerged(Vector position);

    /// <summary>Integer world Y of the active surface, or null outside this source's region.</summary>
    int? GetSurfaceY(Vector position) => null;

    /// <summary>Height available when the background controller runs. Zero requests
    /// the stage reference before the first publication, null is outside the source.</summary>
    int? GetScrollReferenceY(Vector position) => GetSurfaceY(position);
}
