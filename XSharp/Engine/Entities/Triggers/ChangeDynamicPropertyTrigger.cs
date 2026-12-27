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

    protected override bool AutomaticallyRetireOffscreen => !Streamed;

    protected override bool ObserveOutsideTouch(Entity entity) => Streamed && entity is Player;

    protected override void OnThink()
    {
        base.OnThink();
        if (!Streamed || Engine.IsInterfaceEntity(this))
            return;

        if (Enabled && GameplayPlayer is { } player)
            ObserveSide(player);

        // All three games dispatch the side test before testing the camera margin.
        // X1 performs this test against the *new* scroll in NotifyCameraUpdated.
        if (Engine.CurrentGame != Content.OriginalGame.X1)
            TryRetireForCamera();
    }

    internal bool TryRetireForCamera()
    {
        if (!Streamed || !Alive || MarkedToRemove || !KillOnOffscreen || IsInLiveArea(VectorKind.ORIGIN))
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
