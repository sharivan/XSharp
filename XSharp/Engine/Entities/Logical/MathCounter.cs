using System;

namespace XSharp.Engine.Entities.Logical;

public delegate void MathCounterEvent(MathCounter source);
public delegate void MathCounterValueEvent(MathCounter source, float value);

[Entity("math_counter")]
public class MathCounter : LogicalEntity
{
    [Output] public event MathCounterValueEvent OutValue;
    [Output] public event MathCounterEvent OnHitMin;
    [Output] public event MathCounterEvent OnHitMax;
    [Output(ForwardCaller = true)] public event MathCounterValueEvent OnGetValue;
    [Output] public event MathCounterValueEvent OutGetValue;
    [Output] public event MathCounterEvent OnChangedFromMin;
    [Output] public event MathCounterEvent OnChangedFromMax;

    private float value;
    private bool hitMin, hitMax, warnedZero, warnedNonfinite;
    private bool initializing;

    [Property]
    public float Value
    {
        get => value;
        set
        {
            if (initializing || !Alive)
                this.value = value;
            else
                SetValue(value);
        }
    }

    [Property(Alias = "startvalue")] public float InitialValue { get; set; }
    [Property(Alias = "min")] public float MinValue { get; set; }
    [Property(Alias = "max")] public float MaxValue { get; set; } = 100;
    [Property] public bool StartDisabled { get; set; }

    protected override bool StartsEnabled => !GetConfigurationValue(nameof(StartDisabled), StartDisabled);

    protected override void OnPostSpawn()
    {
        // Apply the authored Value and limits before initializing, independent
        // of the order in which the level writer stored those properties.
        initializing = true;
        try { base.OnPostSpawn(); }
        finally { initializing = false; }

        hitMin = hitMax = warnedZero = warnedNonfinite = false;
        if (MinValue > MaxValue)
            (MinValue, MaxValue) = (MaxValue, MinValue);
        float start = GetConfigurationValue(nameof(Value), InitialValue);
        value = Valid(start) ? Clamp(start) : 0;
    }

    private bool HasLimits => MinValue != 0 || MaxValue != 0;

    private float Clamp(float candidate) => HasLimits
        ? System.Math.Clamp(candidate, System.Math.Min(MinValue, MaxValue), System.Math.Max(MinValue, MaxValue))
        : candidate;

    private bool Valid(float candidate)
    {
        if (float.IsFinite(candidate) && float.IsFinite(MinValue) && float.IsFinite(MaxValue))
            return true;
        if (!warnedNonfinite)
        {
            warnedNonfinite = true;
            Engine.LogWarning("math_counter ignored a nonfinite value or limit.", TargetName ?? "math_counter");
        }
        return false;
    }

    [Input]
    public float GetValue()
    {
        float current = value;
        OnGetValue?.Invoke(this, current);
        OutGetValue?.Invoke(this, current);
        return current;
    }

    [Input]
    public void SetHitMin(float minimum)
    {
        if (!Valid(minimum)) return;
        MinValue = minimum;
        MaxValue = System.Math.Max(minimum, MaxValue);
        UpdateValue(value);
    }

    [Input]
    public void SetHitMax(float maximum)
    {
        if (!Valid(maximum)) return;
        MaxValue = maximum;
        MinValue = System.Math.Min(maximum, MinValue);
        UpdateValue(value);
    }

    private float UpdateValue(float candidate)
    {
        // Source checks the raw result, maximum first. Silent assignments do
        // not rearm a limit, and ordinary updates always publish the result.
        float previous = value;
        value = Clamp(candidate);
        if (HasLimits)
        {
            bool atMax = candidate >= MaxValue, atMin = candidate <= MinValue;
            bool fireMax = atMax && !hitMax, fireMin = atMin && !hitMin;
            hitMax = atMax;
            hitMin = atMin;
            if (fireMax) OnHitMax?.Invoke(this);
            if (fireMin) OnHitMin?.Invoke(this);
        }
        OutValue?.Invoke(this, value);
        if (value != previous && HasLimits)
        {
            if (previous == MinValue) OnChangedFromMin?.Invoke(this);
            if (previous == MaxValue) OnChangedFromMax?.Invoke(this);
        }
        return value;
    }

    [Input]
    public float SetValue(float value) => Enabled && Valid(value) ? UpdateValue(value) : this.value;

    [Input]
    public float SetValueNoFire(float value)
    {
        if (Enabled && Valid(value)) this.value = Clamp(value);
        return this.value;
    }

    [Input] public float Reset() => SetValue(InitialValue);
    [Input] public float Increment() => Add(1);
    [Input] public float Decrement() => Subtract(1);
    [Input] public float Add(float value) => SetValue(this.value + value);
    [Input] public float Subtract(float value) => SetValue(this.value - value);
    [Input] public float Multiply(float value) => SetValue(this.value * value);

    [Input]
    public float Divide(float value)
    {
        if (!Enabled || !Valid(value)) return this.value;
        if (value != 0) return SetValue(this.value / value);
        if (!warnedZero)
        {
            warnedZero = true;
            Engine.LogWarning("math_counter division by zero kept the current value.", TargetName ?? "math_counter");
        }
        return UpdateValue(this.value);
    }
}
