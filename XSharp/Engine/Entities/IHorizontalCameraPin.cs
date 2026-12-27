using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities;

/// <summary>Provides the requested left edge of a one-viewport lock while
/// its controller publishes intermediate horizontal limits. A read must
/// leave ownership unchanged. Return null when another request takes over.</summary>
public interface IHorizontalCameraPin
{
    FixedSingle? RequestedCameraLeft { get; }
}
