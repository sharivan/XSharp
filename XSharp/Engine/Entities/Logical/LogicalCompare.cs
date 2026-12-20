namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalCompareEvent(LogicalCompare source);
public delegate void LogicalCompareValueEvent(LogicalCompare source, float value);

[Entity("logic_compare")]
public class LogicalCompare : LogicalEntity
{
    private float value = 0;
    private float compareValue = 0;

    // Keep the original one-argument C# events. Map actions use the paired
    // value events so delayed recipients receive the sample being compared.
    public event LogicalCompareEvent OnLessThan;
    [Output(nameof(OnLessThan))] public event LogicalCompareValueEvent OnLessThanValue;

    public event LogicalCompareEvent OnEqualTo;
    [Output(nameof(OnEqualTo))] public event LogicalCompareValueEvent OnEqualToValue;

    public event LogicalCompareEvent OnNotEqualTo;
    [Output(nameof(OnNotEqualTo))] public event LogicalCompareValueEvent OnNotEqualToValue;

    public event LogicalCompareEvent OnGreaterThan;
    [Output(nameof(OnGreaterThan))] public event LogicalCompareValueEvent OnGreaterThanValue;

    [Property]
    public float InitialValue
    {
        get;
        set
        {
            field = value;
            this.value = value;
        }
    }

    [Property]
    public float Value
    {
        get => value;
        set => SetValue(value);
    }

    [Property]
    public float CompareValue
    {
        get => compareValue;
        set => SetCompareValue(value);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        value = InitialValue;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Applying Enabled first must not suppress the authored numeric
        // properties through the disabled input guards.
        value = GetConfigurationValue(nameof(Value), InitialValue);
        compareValue = GetConfigurationValue(nameof(CompareValue), compareValue);
    }

    [Input]
    public void SetValue(float value)
    {
        if (!Enabled)
            return;

        this.value = value;
    }

    [Input]
    public int Compare()
    {
        if (!Enabled)
            return -2;

        float sample = value;
        if (sample == compareValue)
        {
            OnEqualToValue?.Invoke(this, sample);
            OnEqualTo?.Invoke(this);
            return 0;
        }

        bool greater = sample > compareValue;
        OnNotEqualToValue?.Invoke(this, sample);
        OnNotEqualTo?.Invoke(this);
        if (greater)
        {
            OnGreaterThanValue?.Invoke(this, sample);
            OnGreaterThan?.Invoke(this);
            return 1;
        }

        OnLessThanValue?.Invoke(this, sample);
        OnLessThan?.Invoke(this);
        return -1;
    }

    [Input]
    public int SetValueCompare(float value)
    {
        if (!Enabled)
            return -2;

        this.value = value;
        return Compare();
    }

    [Input]
    public void SetCompareValue(float compareValue)
    {
        if (!Enabled)
            return;

        this.compareValue = compareValue;
    }
}