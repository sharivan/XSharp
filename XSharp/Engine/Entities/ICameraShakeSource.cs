using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>A presentation offset for world rendering. It does not move the
/// tracking camera, collisions, proximity activation or the gameplay HUD.</summary>
public interface ICameraShakeSource
{
    Vector CameraShakeOffset { get; }
    bool ShakeBackground => true;
}
