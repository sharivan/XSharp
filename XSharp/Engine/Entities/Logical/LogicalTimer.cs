namespace XSharp.Engine.Entities.Logical;

public delegate void TimerEvent(LogicalTimer source);

[Entity("logic_timer")]
public class LogicalTimer : LogicalEntity
{
    [Output]
    public event TimerEvent OnTimer;

    [Property]
    public int Interval // in frames
    {
        get;
        set;
    }

    [Property]
    public long TickCounter
    {
        get;
        private set;
    } = 0;

    public LogicalTimer()
    {
    }

    [Input]
    public void Reset()
    {
        TickCounter = 0;
    }

    [Input]
    public void FireTimer()
    {
        if (!Enabled)
            return;

        // Source CTimerEntity::FireTimer owns the activation cause, including manual FireTimer inputs.
        Engine.EntityOutputs.RunWithContext(new(this, this, this), () => OnTimer?.Invoke(this));
    }

    [Input]
    public void Increment(int amount)
    {
        TickCounter += amount;
    }

    [Input]
    public void Decrement(int amount)
    {
        TickCounter -= amount;
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (!Enabled)
            return;

        if (TickCounter >= Interval)
        {
            FireTimer();
            TickCounter = 0;
        }
        else
        {
            TickCounter++;
        }
    }
}