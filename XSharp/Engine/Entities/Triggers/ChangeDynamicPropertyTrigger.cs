namespace XSharp.Engine.Entities.Triggers;

public enum DynamicProperty
{
    OBJECT_TILE,
    BACKGROUND_TILE,
    PALETTE
}

[Entity("trigger_change_dynamic_property")]
public class ChangeDynamicPropertyTrigger : SplitterTrigger
{
    [Property]
    public DynamicProperty Property
    {
        get; set;
    }

    [Property]
    public int Forward
    {
        get; set;
    }

    [Property]
    public int Backward
    {
        get; set;
    }

    public ChangeDynamicPropertyTrigger()
    {
    }

    private bool Streamed => SpawnOnNear && SpawnOnCameraColumn;

    internal bool UsesX2EventSlot => Engine.CurrentGame == Content.OriginalGame.X2 &&
        Engine.UseOriginalObjectSlots && CameraEventSlotAddress is >= 0x1D18 and < 0x1E18;

    protected override bool AutomaticallyRetireOffscreen => !Streamed;

    protected override bool ObserveOutsideTouch(Entity entity) => Streamed && entity is Player;

    protected override void OnThink()
    {
        base.OnThink();
        if (!Streamed || Engine.IsInterfaceEntity(this) || Engine.HoldsX1DoorEvent(this))
            return;

        if (Enabled && GameplayPlayer is { } player &&
            (Property != DynamicProperty.OBJECT_TILE || !Engine.X1PenguinDoorHoldsGraphics))
            ObserveSide(player);

        // All three games dispatch the side test before testing the camera margin.
        // X1 and native X2/X3 lines use the new scroll in NotifyCameraUpdated.
        if (Engine.CurrentGame != Content.OriginalGame.X1 && !UsesX2EventSlot && !Engine.UsesX3CameraMarker(this))
            TryRetireForCamera();
    }

    internal void ObserveX1DoorRelease(bool objectTilesOnly = true)
    {
        if (Streamed && Enabled && (!objectTilesOnly || Property == DynamicProperty.OBJECT_TILE) &&
            !Engine.IsInterfaceEntity(this) && GameplayPlayer is { } player)
            ObserveSide(player);
    }

    internal bool TryRetireForCamera()
    {
        if (!Streamed || !Alive || MarkedToRemove || !KillOnOffscreen)
            return false;
        if (UsesX2EventSlot)
        {
            // $00:D813 compares biased integer words with fixed live margins.
            var scroll = Engine.Camera.EventScroll;
            if (unchecked((ushort)(PixelOrigin.X.Floor() - scroll.X.Floor() + 64)) < 384 &&
                unchecked((ushort)(PixelOrigin.Y.Floor() - scroll.Y.Floor() + 64)) < 352)
                return false;
        }
        else if (IsInLiveArea(VectorKind.ORIGIN))
            return false;
        RetireForProximity();
        return true;
    }

    private void ChangeProperty(int value)
    {
        switch (Property)
        {
            case DynamicProperty.OBJECT_TILE:
                Engine.ObjectTile = value;
                if (Streamed)
                {
                    Engine.QueueX1ObjectGraphics(value);
                    Engine.NotifyX2ObjectGraphicsRequest(value);
                }
                break;

            case DynamicProperty.BACKGROUND_TILE:
                Engine.BackgroundTile = value;
                break;

            case DynamicProperty.PALETTE:
                Engine.Palette = value;
                if (Streamed)
                    Engine.NotifyX2StagePaletteRequest(value);
                break;
        }
    }

    protected override void OnSplitterTriggerEvent(Entity obj, SplitterTriggerDirection direction)
    {
        base.OnSplitterTriggerEvent(obj, direction);

        if (obj is not Player || !IsCurrentCrossing(obj, direction) || !CanAffectGameplay(obj))
            return;

        switch (direction)
        {
            case SplitterTriggerDirection.BACKWARD:
                ChangeProperty(Backward);
                break;

            case SplitterTriggerDirection.FORWARD:
                ChangeProperty(Forward);
                break;
        }
    }
}
