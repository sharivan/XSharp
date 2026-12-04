using System;

namespace XSharp.Engine.Entities.Logical;

public delegate void MathRemapValueEvent(MathRemap source, float value);

/// <summary>Source-style scalar remapping. Input limits normalize on spawn;
/// extrapolation is enabled unless IgnoreOutOfRange or ClampOutputToRange says otherwise.</summary>
[Entity("math_remap")]
public class MathRemap : LogicalEntity
{
    [Output] public event MathRemapValueEvent OutValue;
    [Property] public float MinInput { get; set; } = 0;
    [Property] public float MaxInput { get; set; } = 100;
    [Property] public float MinOutput { get; set; } = 0;
    [Property] public float MaxOutput { get; set; } = 100;
    [Property] public bool IgnoreOutOfRange { get; set; }
    [Property] public bool ClampOutputToRange { get; set; }
    private bool warnedInvalidValue;

    protected override void OnPostSpawn()
    {
        // Authored values are reapplied by the base implementation here.
        base.OnPostSpawn();
        warnedInvalidValue = false;
        try { (MinInput, MaxInput) = InputRange(); }
        catch (InvalidOperationException error) { WarnInvalid(error.Message); }
    }

    private (float Min, float Max) InputRange()
    {
        if (!float.IsFinite(MinInput) || !float.IsFinite(MaxInput))
            throw new InvalidOperationException("math_remap input limits must be finite.");
        // Source Spawn replaces equal limits, rather than incrementing in2.
        if (MinInput == MaxInput) return (0, 1);
        return MinInput < MaxInput ? (MinInput, MaxInput) : (MaxInput, MinInput);
    }

    /// <summary>Calculate without emitting an output. Runtime-edited input ranges
    /// use the same normalization locally; invalid/nonfinite arithmetic is rejected.</summary>
    public float Interpolate(float input)
    {
        if (!float.IsFinite(input)) throw new ArgumentOutOfRangeException(nameof(input), "math_remap input must be finite.");
        if (!float.IsFinite(MinOutput) || !float.IsFinite(MaxOutput))
            throw new InvalidOperationException("math_remap output limits must be finite.");
        var (min, max) = InputRange();
        // Keep Source's multiply-before-divide order; dividing first changes float rounding.
        float numerator = (input - min) * (MaxOutput - MinOutput);
        float result = MinOutput + numerator / (max - min);
        if (!float.IsFinite(result))
            throw new InvalidOperationException("math_remap produced a nonfinite output.");
        if (ClampOutputToRange)
        {
            // Source mathlib clamp returns maxVal for an inverted output range.
            if (MaxOutput < MinOutput || result > MaxOutput) result = MaxOutput;
            else if (result < MinOutput) result = MinOutput;
        }
        return result;
    }

    [Input]
    public float InValue(float input)
    {
        float fallback = float.IsFinite(MinOutput) ? MinOutput : 0;
        if (!Enabled) return fallback;
        float result;
        try
        {
            var (min, max) = InputRange();
            if (IgnoreOutOfRange && (input < min || input > max)) return fallback;
            result = Interpolate(input);
        }
        catch (Exception error) when (error is ArgumentOutOfRangeException or InvalidOperationException)
        {
            WarnInvalid(error.Message);
            return fallback;
        }
        OutValue?.Invoke(this, result);
        return result;
    }

    private void WarnInvalid(string message)
    {
        if (warnedInvalidValue) return;
        warnedInvalidValue = true;
        Engine.LogWarning(message + " Input skipped.", TargetName ?? "math_remap");
    }
}
