using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using XSharp.Engine.IO;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalMultiCompareEvent(LogicalMultiCompare source);

[Entity("logic_multicompare")]
public class LogicalMultiCompare : LogicalEntity
{
    // A connection contributes one sample, regardless of its number of firings.
    // String keys preserve the full output GUID in the engine's save format.
    private Dictionary<string, int> samples = [];

    [Property] public int IntegerValue { get; set; }
    [Property] public bool ShouldCompareToValue { get; set; }

    [Output] public event LogicalMultiCompareEvent OnEqual;
    [Output] public event LogicalMultiCompareEvent OnNotEqual;

    protected override void OnSpawn()
    {
        samples.Clear();
        base.OnSpawn();
    }

    [Input]
    public void InputValue(EntityIOValue value, EntityIOContext context)
    {
        if (!Enabled || !TryInteger(value, out int sample))
            return;

        Engine.EntityOutputs.EnqueueSelfInputOnce(this, nameof(CompareValues), context.Activator);
        samples[context.OutputId.ToString("N")] = sample;
    }

    [Input]
    public void CompareValues()
    {
        if (!Enabled)
            return;

        int expected = IntegerValue;
        bool useFirst = !ShouldCompareToValue;
        foreach (int sample in samples.Values)
        {
            if (useFirst)
            {
                expected = sample;
                useFirst = false;
            }
            else if (sample != expected)
            {
                OnNotEqual?.Invoke(this);
                return;
            }
        }
        OnEqual?.Invoke(this);
    }

    // Source variant_t converts numbers by truncation and reads the signed
    // decimal prefix of text. Do not loosen parsing for other entity inputs.
    private static bool TryInteger(EntityIOValue value, out int result)
    {
        result = 0;
        if (value?.Kind != EntityIOValueKind.Data)
            return false;

        using var json = JsonDocument.Parse(value.Json);
        var data = json.RootElement;
        if (data.ValueKind == JsonValueKind.Number)
        {
            double number = System.Math.Truncate(data.GetDouble());
            if (number < int.MinValue || number > int.MaxValue)
                return false;
            result = (int) number;
            return true;
        }
        if (data.ValueKind != JsonValueKind.String)
            return false;

        var text = data.GetString().AsSpan().TrimStart();
        int start = text.Length > 0 && text[0] is '+' or '-' ? 1 : 0;
        int end = start;
        while (end < text.Length && char.IsAsciiDigit(text[end]))
            end++;
        return end == start || int.TryParse(text[..end], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out result);
    }
}
