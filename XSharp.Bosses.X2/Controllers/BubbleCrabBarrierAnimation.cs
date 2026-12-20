using Mode = XSharp.Bosses.X2.BubbleCrabControl.BarrierMode;

namespace XSharp.Bosses.X2;

/// <summary>Bubble Crab's BG2 scanline motion. Offsets are added to the source
/// sample, and y denotes the destination row relative to the body center.</summary>
[XSharp.Serialization.Serializable]
public sealed class BubbleCrabBarrierAnimation
{
    // $06:C6B8 and $06:C6D9. Each $FF holds the previous value.
    private static readonly byte[] Ground =
        [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 255, 11, 12, 12, 11, 11, 10, 8, 6, 4, 2, 1, 1, 2, 4, 6, 8, 6, 4, 2, 1, 255];
    private static readonly byte[] Air =
        [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 12, 16, 16, 255, 16, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 255];

    // $06:C6F7. Phases 8..15 have the opposite signs from 0..7.
    private static readonly byte[] Wave =
    [
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        2, 2, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0,
        3, 3, 3, 2, 2, 2, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0,
        5, 5, 4, 4, 3, 3, 2, 2, 1, 1, 1, 0, 0, 0, 0, 0,
        6, 6, 5, 5, 4, 4, 3, 3, 2, 2, 1, 0, 0, 0, 0, 0,
        4, 4, 3, 3, 2, 2, 2, 1, 1, 1, 0, 0, 0, 0, 0, 0,
        2, 2, 2, 2, 2, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0,
        1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0
    ];

    private Mode previous;
    private int phase, index, elapsed, radius, amplitude;
    private bool airborne, resting;

    public void Advance(Mode mode, bool active, bool effect)
    {
        if (!active)
        {
            phase = index = elapsed = radius = amplitude = 0;
            previous = default;
            resting = false;
            return;
        }

        phase = effect ? (phase + 1) & 15 : 0;
        if (mode != previous)
        {
            // $07:CC4A reverses the rise index. A shortened ascent on
            // custom terrain can miss the native falling range.
            index = mode switch
            {
                Mode.Land => 12,
                Mode.Fall => System.Math.Clamp(31 - index, 16, 28),
                _ => 0
            };
            resting = false;
            previous = mode;
            elapsed = 0;
        }
        elapsed++;
        amplitude = 0;
        radius = 56;
        if (mode == Mode.Form)
            radius = System.Math.Min(48, 2 + elapsed);
        else if (mode == Mode.Burst)
            radius = System.Math.Max(0, 46 - 4 * elapsed);
        else if (mode is Mode.Rest or Mode.Land or Mode.Rise or Mode.Fall)
        {
            airborne = !resting && mode is Mode.Rise or Mode.Fall;
            var table = airborne ? Air : Ground;
            if (elapsed > 2 && table[index + 1] != 255)
                index++;
            amplitude = table[index];
            if (mode == Mode.Fall && !resting && index >= 27)
            {
                resting = true;
                index = elapsed = 0;
            }
        }
    }

    public bool Includes(int y) => y >= -radius && y < radius;

    public int SourceX(int y)
    {
        if (y is < -56 or >= 56) return 0;
        int amount = Wave[(phase & 7) * 16 + (y + 56) / 7];
        return phase < 8 ? -amount : amount;
    }

    // $07:CD45/CDDE produce two ramps, each with floor(56 / amplitude)
    // equal samples per step. The unused tail has the base scroll.
    public int SourceY(int y)
    {
        if (amplitude == 0 || y is < -56 or >= 56)
            return 0;
        int step = (y + 56) / (56 / amplitude);
        if (step >= amplitude * 2)
            return 0;
        if (airborne)
            return step < amplitude ? step - amplitude : amplitude - step;
        return step < amplitude ? -step : step - 2 * amplitude;
    }
}
