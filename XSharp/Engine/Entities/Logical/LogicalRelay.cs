using XSharp.Engine.IO;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalRelayEvent(LogicalRelay source, [OutputActivator] Entity activator);

/// <summary>Source SDK2013 logic_relay: contextual forwarding, delayed refire,
/// caller-scoped cancellation and the two native relay flags as named options.</summary>
[Entity("logic_relay")]
public class LogicalRelay : LogicalEntity
{
    [Output] public event LogicalRelayEvent OnTrigger;

    [Property] public bool StartDisabled { get; set; }
    [Property] public bool RemoveAfterTrigger { get; set; }
    [Property] public bool AllowFastRetrigger { get; set; }
    private bool waitingForRefire;
    private long spawnOutputFrame = -1;
    public bool WaitingForRefire => waitingForRefire;

    protected override bool StartsEnabled => !GetConfigurationValue(nameof(StartDisabled), StartDisabled);

    protected override void OnSpawn()
    {
        waitingForRefire = false;
        base.OnSpawn();
    }

    protected override void FireSpawnOutput()
    {
        // Source Activate schedules the spawn output only when it has actions.
        // Its0.01s think becomes the next simulation update at the engine tickrate.
        spawnOutputFrame = Engine.EntityOutputs.HasOutputConnections(this, "OnSpawn")
            ? LifecycleFrame + 1 : -1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (spawnOutputFrame < 0 || LifecycleFrame < spawnOutputFrame) return;
        spawnOutputFrame = -1;
        Engine.EntityOutputs.RunWithContext(new(this, this, this), () => base.FireSpawnOutput());
        if (RemoveAfterTrigger) Kill();
    }

    protected internal override void OnLayoutClockChanged(long previousFrame, long nextFrame)
    {
        if (previousFrame != nextFrame && spawnOutputFrame >= 0)
            spawnOutputFrame = nextFrame + System.Math.Max(1, spawnOutputFrame - previousFrame);
    }

    [Input]
    public void EnableRefire()
    {
        (Engine.EntityLayout(this)?.Outputs ?? Engine.LevelOutputs).CancelControllerInputs(this);
        waitingForRefire = false;
    }

    [Input]
    public void CancelPending()
    {
        Engine.EntityOutputs.CancelEvents(this);
        waitingForRefire = false;
    }

    [Input]
    public void Trigger()
    {
        if (!Enabled || waitingForRefire)
            return;
        var source = Engine.EntityLayout(this)?.Outputs ?? Engine.LevelOutputs;
        OnTrigger?.Invoke(this, Engine.EntityOutputs.CurrentContext.Activator);
        if (RemoveAfterTrigger) Kill();
        else if (!AllowFastRetrigger && !MarkedToRemove)
        {
            var owner = Engine.EntityLayout(this)?.Outputs ?? Engine.LevelOutputs;
            double delay = source.GetMaxOutputDelay(this, nameof(OnTrigger), useBindings: source != owner);
            waitingForRefire = owner.EnqueueControllerInput(nameof(EnableRefire), delay + 0.001, new(this, this, this));
        }
    }
}
