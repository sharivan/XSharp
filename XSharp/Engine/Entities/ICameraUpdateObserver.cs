namespace XSharp.Engine.Entities;

/// <summary>
/// Optional simulation callback after this update's camera motion is resolved.
/// Event streaming can allocate actors here without advancing them until the next update.
/// </summary>
public interface ICameraUpdateObserver
{
    void OnCameraUpdated();
}

/// <summary>An X2 effect whose final visit frees its slot before the camera scans entering columns.</summary>
public interface IX2CameraSlotExpiry
{
    bool ExpiresOnNextVisit { get; }
}
