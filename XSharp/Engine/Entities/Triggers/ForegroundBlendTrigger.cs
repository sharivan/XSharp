using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_foreground_blend")]
public sealed class ForegroundBlendTrigger : SplitterTrigger
{
    [Property] public bool BlendForward { get; set; } = true;
    [Property] public bool BlendBackward { get; set; }

    public ForegroundBlendTrigger()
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
        foreach (var entity in Engine.AliveEntities)
            if (entity is ForegroundBlend { MarkedToRemove: false } blend)
                blend.Active = side == SplitterTriggerDirection.FORWARD ? BlendForward : BlendBackward;
        base.OnSplitterTriggerEvent(target, side);
    }
}
