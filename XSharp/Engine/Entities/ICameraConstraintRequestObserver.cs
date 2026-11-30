using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>World-box edges explicitly changed by a level camera constraint request.</summary>
[Flags]
public enum CameraConstraintEdges
{
    None = 0,
    Left = 1,
    Right = 2,
    Top = 4,
    Bottom = 8,
    All = Left | Right | Top | Bottom
}

/// <summary>Explicit edge destinations before merging with an optional policy's pending request.</summary>
public readonly record struct CameraConstraintRequest(FixedSingle Left, FixedSingle Right, FixedSingle Top, FixedSingle Bottom,
    CameraConstraintEdges ChangedEdges)
{
    // Keep directed edge values separately: a valid destination may cross the
    // opposite effective edge during interpolation, and Box normalizes corners.
    public Box Bounds => new(Left, Top, Right - Left, Bottom - Top);
}

/// <summary>Optional simulation policy for a level's requested camera bounds, including repeated equal requests.</summary>
public interface ICameraConstraintRequestObserver
{
    void OnCameraConstraintsRequested(Box bounds);

    /// <summary>Unchanged edges may still be interpolating; policies retain their previous requested destinations.</summary>
    void OnCameraConstraintsRequested(CameraConstraintRequest request)
    {
        OnCameraConstraintsRequested(request.Bounds);
    }
}
