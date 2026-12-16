using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_background_scroll")]
public sealed class BackgroundScrollTrigger : SplitterTrigger
{
    [Property] public BackgroundFollowMode ForwardMode { get; set; }
    [Property] public BackgroundFollowMode BackwardMode { get; set; }
    [Property] public Vector ForwardOffset { get; set; }
    [Property] public Vector BackwardOffset { get; set; }

    public BackgroundScrollTrigger()
    {
        SpawnOnNear = KillOnOffscreen = Enabled = true;
        Respawnable = false;
    }

    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ObserveOutsideTouch(Entity entity) => entity is Player;

    protected override void OnThink()
    {
        base.OnThink();
        if (Enabled && Engine.Player is { Alive: true } player)
            ObserveSide(player);
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
            RetireForProximity();
    }

    protected override void OnSplitterTriggerEvent(Entity target, SplitterTriggerDirection side)
    {
        if (target is not Player) return;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not BackgroundFollow { Alive: true, MarkedToRemove: false } follow) continue;
            if (side == SplitterTriggerDirection.FORWARD) follow.Change(ForwardOffset, ForwardMode);
            else follow.Change(BackwardOffset, BackwardMode);
        }
        base.OnSplitterTriggerEvent(target, side);
    }
}
