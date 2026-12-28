using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public interface IBackgroundScrollSource
{
    bool ControlsBackground { get; }
    bool BackgroundVisible => true;
    bool UpperBackgroundOverTerrain => false;
    bool UpperBackgroundOverActors => false;
    XSharp.Graphics.Color? BackdropColor => null;
    /// <summary>Fixed-color addition for BG2 only, in five-bit channels.</summary>
    (int Red, int Green, int Blue) BackgroundAddition => default;
    Vector BackgroundCameraPosition { get; }
    bool RepeatHorizontally { get; }
    /// <summary>Resident 256-pixel source row when vertical scroll wraps in a loaded tilemap.</summary>
    int? RepeatingSceneRow => null;
}
