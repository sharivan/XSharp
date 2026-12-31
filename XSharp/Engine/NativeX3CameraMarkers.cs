using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool UsesX3CameraMarker(Entity entity) =>
        UsesX3StageSlots && entity is ChangeDynamicPropertyTrigger or BackgroundScrollTrigger &&
        entity.SpawnOnNear && entity.SpawnOnCameraColumn && entity.CameraEventSlotAddress is >= 0x1D18 and < 0x1E18;

    // $00:DA23 runs the ordinary marker pass only while $1F2A is clear.
    // $39:BF97 and $03:C47D call $02:D58A after the crossing check, before
    // $00:DE3A admits actors from the new band. Compare wrapping words.
    private bool TryRetireX3CameraMarker(Entity entity)
    {
        if (!UsesX3CameraMarker(entity) || Freezing || !entity.Alive || entity.MarkedToRemove || !entity.KillOnOffscreen)
            return false;
        var scroll = Camera.EventScroll;
        if (unchecked((ushort)(entity.PixelOrigin.X.Floor() - scroll.X.Floor() + 64)) < 384 &&
            unchecked((ushort)(entity.PixelOrigin.Y.Floor() - scroll.Y.Floor() + 64)) < 352)
            return false;
        entity.RetireForProximity();
        return true;
    }
}
