namespace XSharp.Gameplay.X2;

/// <summary>$1FD6..1FD8 in slot order. A set sign bit marks a recovered part.</summary>
[XSharp.Serialization.Serializable]
public readonly record struct X2HunterPositions(byte First, byte Second, byte Third)
{
    internal byte this[int index] => index switch
    {
        0 => First,
        1 => Second,
        2 => Third,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };

    // $2A:ABB7 before departure. Bit 6 also admits a negative old position
    // on the departing marker path. It is dropped before the next search.
    internal X2HunterPositions Tag(X2StageSelectRoute route)
    {
        byte Mark(byte value)
        {
            value &= 0xCF;
            if (value == 0 || (value & 0xC0) == 0x80)
                return value;
            byte stage = (byte) (value & 15);
            if (stage is 0 or > 8)
                throw new ArgumentOutOfRangeException(nameof(route), "Expected a valid Hunter stage.");
            if (value < 0x80 && route.Owns(stage))
                value |= 0x40;
            return value;
        }
        return new(Mark(First), Mark(Second), Mark(Third));
    }

    // $00:BE54, $2A:ABEB. Later slots reserve their new stages first.
    internal X2HunterPositions Rotate(X2StageSelectRoute route, byte count)
    {
        if (count < 2)
            return default;
        Span<byte> slots = [First, Second, Third];
        for (int i = 0; i < slots.Length; i++)
            slots[i] = (byte) (slots[i] >= 0x80 ? 0x80 : slots[i] & 15);
        bool fresh = count == 2 && (slots[0] | slots[1] | slots[2]) == 0;
        if (fresh)
        {
            slots[0] = 8;
            slots[1] = 3;
            slots[2] = 6;
        }

        int remaining = 8 - count;
        for (int i = 2; i >= 0; i--)
        {
            byte stage = slots[i];
            if (stage is 0 or 0x80)
                continue;
            if (remaining == 0 || (!fresh && route.Owns(stage)))
            {
                slots[i] = 0;
                continue;
            }

            remaining--;
            if (i == 2 && count == 7)
                continue;
            do
                stage = (byte) ((stage & 7) + 1);
            while (route.Owns(stage) || slots[(i + 1)..].Contains(stage));
            slots[i] = stage;
        }
        return new(slots[0], slots[1], slots[2]);
    }
}

public sealed partial class X2StageSelectControl
{
    private readonly byte[] markerFlags = new byte[3];
    private int setupVisits, markerWait;
    public X2HunterPositions Hunters { get; private set; }
    public ReadOnlySpan<byte> MarkerFlags => markerFlags;

    private void AdvanceSetup()
    {
        setupVisits++;
        switch (Phase)
        {
            case 2:
                // $BD62..BDDD has four unconditional visits, then up to
                // five variant requests. A separate visit leaves the loop.
                if (Step < 8)
                    Step += 2;
                else if (Ordinal < route.Variant && Ordinal < 5)
                    Ordinal++;
                else
                {
                    Phase = 4;
                    Step = 0;
                }
                break;
            case 4:
                if (Step == 0)
                {
                    Step = Delay = 2;
                    NextBrightness = 1;
                }
                else if (--Delay == 0)
                {
                    Delay = 2;
                    Brightness = NextBrightness++;
                    if (NextBrightness == 16)
                    {
                        Phase = 6;
                        Delay = Step = 0;
                    }
                }
                break;
            case 6:
            case 8:
                AdvanceMarkers();
                break;
        }
    }

    // $BE25..BEB8. The normal fresh pool admits all three markers.
    // $D008 runs their local controllers after this visit, so a flag
    // written by an actor is first observed on the following visit.
    private void AdvanceMarkers()
    {
        bool arriving = Phase == 8;
        switch (Step)
        {
            case 0:
                Array.Clear(markerFlags);
                Ordinal = 0;
                Step = 2;
                break;
            case 2:
                markerWait = MarkerWait(Hunters[Ordinal], arriving);
                markerFlags[Ordinal] = (byte) (!arriving && markerWait > 0 ? 1 : 0);
                Step = 4;
                break;
            case 4:
                if (markerWait != 0)
                {
                    if (--markerWait == 0)
                        markerFlags[Ordinal] = (byte) (!arriving ? 0 : Hunters[Ordinal] is 0 or 0x80 ? 0xFF : 1);
                    break;
                }
                if (++Ordinal < 3)
                    Step = 2;
                else if (arriving)
                {
                    Delay = (byte) (WeaponCount < 2 ? 1 : 30);
                    Step = 6;
                }
                else
                {
                    Hunters = Hunters.Rotate(route, WeaponCount);
                    Phase = 8;
                    Step = 0;
                }
                break;
            case 6 when --Delay == 0:
                Phase = 10;
                Step = 0;
                break;
        }
    }

    private int MarkerWait(byte slot, bool arriving)
    {
        // $01:F2AD and $F40A. Inactive arrivals post $FF after init.
        // Departures with no placement clear their flag in the same visit.
        if (slot == 0 || (slot & 0xC0) == 0x80)
            return arriving ? 1 : 0;

        // $06:F0D1 has a different Y for stage five from the cursor map.
        ReadOnlySpan<byte> heights = [118, 112, 128, 86, 86, 128, 100, 128];
        int y = heights[(slot & 15) - 1];
        if (arriving)
        {
            // $F2F8..F34C: placement, +4 until Y >= target, then two
            // negative flag waits (sheet $91, selector 5 and 7/6/8).
            return 1 + (y + 3) / 4 + 2 + 6;
        }

        // $F42E..F47F: selector 1 alternates its flag every 16 updates,
        // whereas 2 and 3 loop on their already negative second record.
        // The first request always follows at least 36 updates. Change to
        // 9, subtract 8 next visit, then -4 until Y + 32 is strictly negative.
        int flagWait = Ordinal == 1 ? System.Math.Max(0, 16 - setupVisits % 32) : 0;
        return flagWait + 2 + (y - 8 + 32) / 4 + 1;
    }
}
