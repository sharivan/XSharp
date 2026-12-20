using System;
using XSharp.Engine.IO;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalCaseEvent(LogicalCase source);
public delegate void LogicalCaseDefaultEvent(LogicalCase source, EntityIOValue value);

[Entity("logic_case")]
public class LogicalCase : LogicalEntity
{
    private const int SlotCount = 16;
    private byte[] shuffle = new byte[SlotCount];
    private int remaining;
    private byte last = byte.MaxValue;

    [Property] public string Case01 { get; set; }
    [Property] public string Case02 { get; set; }
    [Property] public string Case03 { get; set; }
    [Property] public string Case04 { get; set; }
    [Property] public string Case05 { get; set; }
    [Property] public string Case06 { get; set; }
    [Property] public string Case07 { get; set; }
    [Property] public string Case08 { get; set; }
    [Property] public string Case09 { get; set; }
    [Property] public string Case10 { get; set; }
    [Property] public string Case11 { get; set; }
    [Property] public string Case12 { get; set; }
    [Property] public string Case13 { get; set; }
    [Property] public string Case14 { get; set; }
    [Property] public string Case15 { get; set; }
    [Property] public string Case16 { get; set; }

    [Output] public event LogicalCaseEvent OnCase01;
    [Output] public event LogicalCaseEvent OnCase02;
    [Output] public event LogicalCaseEvent OnCase03;
    [Output] public event LogicalCaseEvent OnCase04;
    [Output] public event LogicalCaseEvent OnCase05;
    [Output] public event LogicalCaseEvent OnCase06;
    [Output] public event LogicalCaseEvent OnCase07;
    [Output] public event LogicalCaseEvent OnCase08;
    [Output] public event LogicalCaseEvent OnCase09;
    [Output] public event LogicalCaseEvent OnCase10;
    [Output] public event LogicalCaseEvent OnCase11;
    [Output] public event LogicalCaseEvent OnCase12;
    [Output] public event LogicalCaseEvent OnCase13;
    [Output] public event LogicalCaseEvent OnCase14;
    [Output] public event LogicalCaseEvent OnCase15;
    [Output] public event LogicalCaseEvent OnCase16;
    [Output] public event LogicalCaseDefaultEvent OnDefault;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        remaining = 0;
        last = byte.MaxValue;
    }

    private (string Label, string Name, LogicalCaseEvent Fire) Slot(int index) => index switch
    {
        0 => (Case01, nameof(OnCase01), OnCase01),
        1 => (Case02, nameof(OnCase02), OnCase02),
        2 => (Case03, nameof(OnCase03), OnCase03),
        3 => (Case04, nameof(OnCase04), OnCase04),
        4 => (Case05, nameof(OnCase05), OnCase05),
        5 => (Case06, nameof(OnCase06), OnCase06),
        6 => (Case07, nameof(OnCase07), OnCase07),
        7 => (Case08, nameof(OnCase08), OnCase08),
        8 => (Case09, nameof(OnCase09), OnCase09),
        9 => (Case10, nameof(OnCase10), OnCase10),
        10 => (Case11, nameof(OnCase11), OnCase11),
        11 => (Case12, nameof(OnCase12), OnCase12),
        12 => (Case13, nameof(OnCase13), OnCase13),
        13 => (Case14, nameof(OnCase14), OnCase14),
        14 => (Case15, nameof(OnCase15), OnCase15),
        15 => (Case16, nameof(OnCase16), OnCase16),
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };

    [Input]
    public void InValue(EntityIOValue value)
    {
        if (!Enabled)
            return;

        string text = Engine.EntityOutputs.PayloadText(value);
        for (int i = 0; i < SlotCount; i++)
        {
            var slot = Slot(i);
            if (!string.IsNullOrEmpty(slot.Label) && string.Equals(slot.Label, text, StringComparison.OrdinalIgnoreCase))
            {
                slot.Fire?.Invoke(this);
                return;
            }
        }
        OnDefault?.Invoke(this, value);
    }

    private bool Connected(string name, LogicalCaseEvent fire)
    {
        if (fire == null)
            return false;

        // An exhausted one-shot can still have a subscribed I/O bridge.
        // Direct event subscribers are connections in their own right.
        foreach (var handler in Delegate.EnumerateInvocationList(fire))
            if (handler.Target is not ITransientEventTarget)
                return true;
        return Engine.EntityOutputs.HasOutputConnections(this, name);
    }

    private int Collect(Span<byte> slots)
    {
        int count = 0;
        for (byte i = 0; i < SlotCount; i++)
        {
            var slot = Slot(i);
            if (Connected(slot.Name, slot.Fire))
                slots[count++] = i;
        }
        return count;
    }

    [Input]
    public void PickRandom()
    {
        if (!Enabled)
            return;

        Span<byte> slots = stackalloc byte[SlotCount];
        int count = Collect(slots);
        if (count > 0)
            Slot(slots[(int) Random.NextInt((uint) count)]).Fire.Invoke(this);
    }

    [Input]
    public void PickRandomShuffle()
    {
        if (!Enabled)
            return;

        int choices = remaining;
        if (remaining == 0)
        {
            choices = remaining = Collect(shuffle);
            if (remaining == 0)
                return;

            // Exclude the previous winner for just the first draw of the round.
            int previous = Array.IndexOf(shuffle, last, 0, remaining);
            if (choices > 1 && previous >= 0)
            {
                choices--;
                (shuffle[previous], shuffle[choices]) = (shuffle[choices], shuffle[previous]);
            }
        }

        int draw = (int) Random.NextInt((uint) choices);
        last = shuffle[draw];
        shuffle[draw] = shuffle[--remaining];
        Slot(last).Fire?.Invoke(this);
    }
}
