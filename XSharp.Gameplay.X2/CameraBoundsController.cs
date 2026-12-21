using XSharp.Engine.Entities;

namespace XSharp.Gameplay.X2;

/// <summary>Opt-in X2 camera transitions.</summary>
public sealed class CameraBoundsController : NativeCameraBoundsController
{
    protected override void ConfigureFocus() => Engine.CameraFocusScreenBounds = FocusRegion;
}
