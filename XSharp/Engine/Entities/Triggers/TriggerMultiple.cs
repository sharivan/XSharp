namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_multiple")]
public class TriggerMultiple : ContactTrigger
{
    private long nextActivation;

    /// <summary>Seconds between activations, shared by all occupants. A negative wait fires only once.</summary>
    [Property] public double Wait { get; set; } = 0.2;

    protected override void OnSpawn()
    {
        nextActivation = 0;
        base.OnSpawn();
    }

    protected override bool Activate(Entity entity)
    {
        if (FrameCounter < nextActivation) return false;
        nextActivation = Wait < 0 ? long.MaxValue : FrameCounter + RefireFrames(Wait);
        return true;
    }
}
