using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public interface IBackgroundScrollSource
{
    bool ControlsBackground { get; }
    Vector BackgroundCameraPosition { get; }
    bool RepeatHorizontally { get; }
}
