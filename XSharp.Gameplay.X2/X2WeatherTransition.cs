namespace XSharp.Gameplay.X2;

/// <summary>Stage 02's two deterministic starting bands. The native ring
/// collapses to a head and one pending value here. Crossing a region truncates
/// the tail and the 600-tick refresh can only request the same code again.
/// A different region family requires the bridge and high-weather programs.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X2WeatherTransition
{
    internal byte Action { get; private set; }
    internal byte Phase { get; private set; }
    internal byte Transition { get; private set; }
    internal byte Hold { get; private set; }
    private byte next;
    private byte published = 1;
    private bool unavailable;
    internal byte? AppliedWeather => unavailable ? null : published;

    // Restore only steady states with a known head. Low WRAM has the
    // active small slot but not the separate transition queue at $7F:CD90.
    internal static X2WeatherTransition Restore(ReadOnlySpan<byte> ram)
    {
        if (ram.Length >= 8192)
        {
            for (int slot = 0x1818; slot < 0x1D18; slot += 32)
            {
                if (ram[slot] == 0 || ram[slot + 1] != 2 || ram[slot + 10] != 0x19)
                    continue;
                byte action = ram[slot + 2], region = ram[slot + 16];
                bool stable = action switch
                {
                    0 => (region is 0 or 3) && ram[0x1F53] == 1,
                    2 => region == 6 && ram[0x1F53] == 0,
                    _ => false
                };
                if (!stable || ram[slot + 3] != 4 || ram[slot + 11] != 4 ||
                    ram[slot + 30] > 12 || ram[slot + 31] > 20)
                    break;
                return new()
                {
                    published = ram[0x1F53], Action = action, next = action, Phase = 4,
                    Transition = ram[slot + 30], Hold = ram[slot + 31]
                };
            }
        }
        return new() { unavailable = true };
    }

    internal void Advance(byte region, byte candidate, byte logicCounter)
    {
        if (unavailable)
            return;
        if (region is not (0 or 3 or 6) || candidate != (region == 6 ? 2 : 0))
        {
            unavailable = true;
            return;
        }

        // $07:F7C3 chooses the outgoing phase before this visit's hold decrement.
        if (Phase == 4 && Hold == 0 && Action != candidate)
        {
            next = candidate;
            Phase = 6;
        }
        if (Phase == 6)
        {
            // $07:F869 and $07:F940. Loading the successor takes a separate visit.
            if (Action == 0 || Transition == 12)
                Action = Phase = 0;
            else if ((logicCounter & 3) == 0)
                Transition++;
            return;
        }

        if (Phase == 0)
        {
            // $07:F82B publishes 1. $07:F87E publishes 0 before entering the fade.
            Action = next;
            Hold = 20;
            published = Action == 0 ? (byte) 1 : (byte) 0;
            Phase = Action == 0 ? (byte) 4 : (byte) 2;
            if (Phase == 2)
                Transition = 12;
        }

        if (Phase == 2)
        {
            // $07:F8E0 decrements on qualified visits, unlocking one visit later.
            if (Transition != 0)
            {
                if ((logicCounter & 3) == 0)
                    Transition--;
                return;
            }
            Phase = 4;
        }
        if (Hold != 0)
            Hold--;
    }
}
