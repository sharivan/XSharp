using XSharp.Engine.Entities.Logical;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_foreground_blend")]
public sealed class ForegroundBlendTrigger : PlayerCrossingTrigger
{
    [Property] public bool BlendForward { get; set; } = true;
    [Property] public bool BlendBackward { get; set; }

    protected override void OnSplitterTriggerEvent(Entity target, SplitterTriggerDirection side)
    {
        if (target is not Player) return;
        foreach (var entity in Engine.AliveEntities)
            if (entity is ForegroundBlend { Alive: true, MarkedToRemove: false } blend &&
                ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(blend)))
                blend.Active = side == SplitterTriggerDirection.FORWARD ? BlendForward : BlendBackward;
        base.OnSplitterTriggerEvent(target, side);
    }
}
