using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities;

/// <summary>Provides the requested edges of a horizontal lock while
/// its controller publishes intermediate horizontal limits. A read must
/// leave ownership unchanged. Return null when another request takes over.</summary>
public interface IHorizontalCameraPin
{
    FixedSingle? RequestedCameraLeft { get; }

    /// <summary>An explicit right edge when opening a region. A null
    /// value requests one viewport at the specified left edge.</summary>
    FixedSingle? RequestedCameraRight => null;
}
