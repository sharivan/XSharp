using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public interface IBackgroundScrollSource
{
    bool ControlsBackground { get; }
    bool BackgroundVisible => true;
    bool UpperBackgroundOverTerrain => false;
    bool UpperBackgroundOverActors => false;
    XSharp.Graphics.Color? BackdropColor => null;
    Vector BackgroundCameraPosition { get; }
    bool RepeatHorizontally { get; }
}
