namespace XSharp.Engine.Entities.Triggers;

/// <summary>Observe the player across an axis while the camera keeps this event active.</summary>
[Entity("trigger_player_crossing")]
public class PlayerCrossingTrigger : SplitterTrigger
{
    // Camera-resident markers sample the player independently of contact.
    public PlayerCrossingTrigger() : base(XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX)
    {
        SpawnOnNear = KillOnOffscreen = Enabled = true;
        Respawnable = false;
    }

    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ObserveOutsideTouch(Entity entity) => entity is Player;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.IsInterfaceEntity(this)) return;
        if (Enabled && GameplayPlayer is { } player)
            ObserveSide(player);
        if (KillOnOffscreen && !Engine.UsesX3CameraMarker(this) && !IsInLiveArea(VectorKind.ORIGIN))
            RetireForProximity();
    }

    protected override void OnSplitterTriggerEvent(Entity target, SplitterTriggerDirection side)
    {
        if (target is Player)
            base.OnSplitterTriggerEvent(target, side);
    }
}
