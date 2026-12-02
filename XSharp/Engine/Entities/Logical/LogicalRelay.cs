using XSharp.Engine.IO;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalRelayEvent(LogicalRelay source, [OutputActivator] Entity activator);

/// <summary>Forwards an activation to authored outputs without losing the original activator.</summary>
[Entity("logic_relay")]
public class LogicalRelay : LogicalEntity
{
    [Output] public event LogicalRelayEvent OnTrigger;

    [Input]
    public void Trigger()
    {
        if (!Enabled)
            return;
        OnTrigger?.Invoke(this, Engine.EntityOutputs.CurrentContext.Activator);
    }
}
