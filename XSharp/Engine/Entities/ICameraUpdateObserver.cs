namespace XSharp.Engine.Entities;

/// <summary>
/// Optional simulation callback after this update's camera motion is resolved.
/// Event streaming can allocate actors here without advancing them until the next update.
/// </summary>
public interface ICameraUpdateObserver
{
    void OnCameraUpdated();
}
