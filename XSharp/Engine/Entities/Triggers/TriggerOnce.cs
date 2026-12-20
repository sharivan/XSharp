namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_once")]
public class TriggerOnce : ContactTrigger
{
    public TriggerOnce() => MaxTriggers = 1;

    protected override void OnTrigger(Entity entity)
    {
        // Keep the caller alive for queued outputs, but consume this activation.
        Disable();
        base.OnTrigger(entity);
    }
}
