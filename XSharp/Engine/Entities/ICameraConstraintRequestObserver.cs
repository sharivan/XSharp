using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional simulation policy for a level's requested camera bounds, including repeated equal requests.</summary>
public interface ICameraConstraintRequestObserver
{
    void OnCameraConstraintsRequested(Box bounds);
}
