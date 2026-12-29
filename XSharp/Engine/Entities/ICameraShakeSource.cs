using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>A presentation offset for world rendering. It does not move the
/// tracking camera, collisions or the gameplay HUD. Only explicit
/// foreground register writes affect the event scanner.</summary>
public interface ICameraShakeSource
{
    Vector CameraShakeOffset { get; }
    // A stepped shake can have zero offset on alternate updates.
    bool CameraShakeActive => CameraShakeOffset != Vector.NULL_VECTOR;
    bool ShakeBackground => true;
    bool PublishesEventScroll => false;
}
