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

    [Output, XSharp.Serialization.NotSerializable] public event TimerEvent OnTimerLow;
    [Output, XSharp.Serialization.NotSerializable] public event TimerEvent OnTimerHigh;

    // Keep optional settings and the current random period in the existing snapshot dictionary.
    [Property] public bool StartDisabled
    {
        get => GetConfigurationValue(nameof(StartDisabled), false);
        set => SetConfigurationValue(nameof(StartDisabled), value);
    }

    [Property] public bool UpDown
    {
        get => GetConfigurationValue(nameof(UpDown), false);
        set => SetConfigurationValue(nameof(UpDown), value);
    }

    [Property] public double RefireTime
    {
        get => GetConfigurationValue(nameof(RefireTime), 0d);
        set => SetConfigurationValue(nameof(RefireTime), value);
    }

    [Property] public bool UseRandomTime
    {
        get => GetConfigurationValue(nameof(UseRandomTime), false);
        set => SetConfigurationValue(nameof(UseRandomTime), value);
    }

    [Property] public double LowerRandomBound
    {
        get => GetConfigurationValue(nameof(LowerRandomBound), 0d);
        set => SetConfigurationValue(nameof(LowerRandomBound), value);
    }

    [Property] public double UpperRandomBound
    {
        get => GetConfigurationValue(nameof(UpperRandomBound), 0d);
        set => SetConfigurationValue(nameof(UpperRandomBound), value);
    }

    public int ScheduledFrames
    {
        get => GetConfigurationValue(nameof(ScheduledFrames), 0);
        protected set => SetConfigurationValue(nameof(ScheduledFrames), value);
    }

    public bool NextHigh
    {
        get => GetConfigurationValue(nameof(NextHigh), false);
        protected set => SetConfigurationValue(nameof(NextHigh), value);
    }

    protected override bool StartsEnabled => !StartDisabled;

    protected override void OnSpawn()
    {
        TickCounter = 0;
        if (ScheduledFrames != 0) ScheduledFrames = 0;
        if (NextHigh) NextHigh = false;
        base.OnSpawn();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // A synchronous spawn listener may already have fired and scheduled the next pulse.
        if (ScheduledFrames == 0 && (UseRandomTime || RefireTime != 0)) ResetTimer();
    }

    private static int Frames(double seconds)
    {
        if (!double.IsFinite(seconds)) throw new System.ArgumentOutOfRangeException(nameof(seconds));
        return (int)System.Math.Clamp(System.Math.Ceiling(seconds * Consts.TICKRATE), -int.MaxValue, int.MaxValue);
    }

    [Input("RefireTime")]
    public void SetRefireTime(double seconds)
    {
        if (!double.IsFinite(seconds)) throw new System.ArgumentOutOfRangeException(nameof(seconds));
        seconds = System.Math.Max(0.01, seconds);
        if (RefireTime == seconds) return;
        RefireTime = seconds;
        ResetTimer();
    }

    [Input("UseRandomTime")] public void SetRandomTime(bool value) => UseRandomTime = value;
    [Input("LowerRandomBound")] public void SetLowerBound(double seconds) => LowerRandomBound = seconds;
    [Input("UpperRandomBound")] public void SetUpperBound(double seconds) => UpperRandomBound = seconds;

    [Input]
    public void ResetTimer()
    {
        if (!Enabled) return;
        TickCounter = 0;
        if (UseRandomTime)
        {
            double fraction = Engine.EntityRandom(this).NextValue() / (double)ushort.MaxValue;
            // Keep one RNG step even for a fixed range. Interpolating equal values can
            // round just above a tick boundary and add a frame in Frames().
            double lower = LowerRandomBound, upper = UpperRandomBound;
            RefireTime = lower == upper ? lower : lower * (1 - fraction) + upper * fraction;
        }
        if (UsesSeconds)
            ScheduledFrames = System.Math.Max(1, Frames(RefireTime));
    }

    [Input]
    public void AddToTimer(double seconds)
    {
        if (Enabled) TickCounter -= Frames(seconds);
    }

    [Input]
    public void SubtractFromTimer(double seconds)
    {
        if (Enabled) TickCounter = System.Math.Min(Threshold, TickCounter + Frames(seconds));
    }

    private bool UsesSeconds => UseRandomTime || RefireTime != 0 || ScheduledFrames != 0;

    protected override void OnEnabling()
    {
        if (UsesSeconds) ResetTimer();
    }

    public override void Enable()
    {
        // An explicit Enable input restarts a running timer. Reassigning Enabled does not.
        if (Enabled) OnEnabling();
        else base.Enable();
    }

    private long Threshold => ScheduledFrames > 0 ? ScheduledFrames - 1 : Interval;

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
        Engine.EntityOutputs.RunWithContext(new(this, this, this), () =>
        {
            if (!UpDown) OnTimer?.Invoke(this);
            else
            {
                if (NextHigh) OnTimerHigh?.Invoke(this);
                else OnTimerLow?.Invoke(this);
                NextHigh = !NextHigh;
            }
        });
        if (UsesSeconds) ResetTimer();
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

        if (TickCounter >= Threshold)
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