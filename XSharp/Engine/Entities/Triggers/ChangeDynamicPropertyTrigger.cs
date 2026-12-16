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
        if (!Streamed)
            return;

        if (Enabled && Engine.Player is { Alive: true } player)
            ObserveSide(player);

        // All three games dispatch the side test before testing the camera margin.
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
            RetireForProximity();
    }

    private void ChangeProperty(int value)
    {
        switch (Property)
        {
            case DynamicProperty.OBJECT_TILE:
                Engine.ObjectTile = value;
                break;

            case DynamicProperty.BACKGROUND_TILE:
                Engine.BackgroundTile = value;
                break;

            case DynamicProperty.PALETTE:
                Engine.Palette = value;
                break;
        }
    }

    protected override void OnSplitterTriggerEvent(Entity obj, SplitterTriggerDirection direction)
    {
        base.OnSplitterTriggerEvent(obj, direction);

        if (obj is not Player)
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
