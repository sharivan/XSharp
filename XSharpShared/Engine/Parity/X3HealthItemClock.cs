using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3HealthItemMeters(byte Health, byte Capacity, byte Reserve, byte SavedAction);

internal readonly record struct X3HealthItemState(byte Active, byte Routine, byte Phase, byte Mode,
    byte Timer, byte Counter)
{
    public static X3HealthItemState Read(ReadOnlySpan<byte> slot) =>
        new(slot[0], slot[1], slot[2], slot[3], slot[38], slot[39]);
}

internal readonly record struct X3HealthItemStep(X3HealthItemState State, int CpuMasterCycles,
    bool Draw = false, bool Move = false, bool Tick = false,
    int HealthGain = 0, int ReserveGain = 0, byte? Request = null);

/// <summary>
/// X3 $01:D6BD, launched health. Count only work outside the lifetime,
/// motion, submission, contact, player pair and animation services.
/// Both windows must succeed when visited. Only the first reserve is modeled.
/// </summary>
internal readonly record struct X3HealthItemClock(ushort Page, byte Type, short Vy, byte Previous)
{
    private const int Gravity = 0x37;
    private const int MaximumFall = 5 * 256;
    private int Dispatch => Type == 2 ? 18 : 0;

    public X3HealthItemStep Advance(X3HealthItemState s, X3HealthItemMeters meters,
        byte? contact = null, bool? hit = null)
    {
        if (Page is < 0x1518 or >= 0x1818 || (Page - 0x1518) % 48 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
        if (Type is not (0 or 2) || meters.Health == 0 || meters.Health > meters.Capacity ||
            meters.Capacity > 32 || Previous is not (0 or 4) || contact.HasValue != hit.HasValue)
            throw Unsupported();

        if (!hit.HasValue)
        {
            return (s.Active, s.Routine, s.Phase, s.Mode) switch
            {
                (1, 0, 0, 0) => new(s with { Routine = 2, Timer = 255 }, 2380 + 2 * Dispatch, true),
                (1, 2, 0, 0) => new(s with { Mode = 1 }, 1014 + Dispatch),
                // $D75A turns only after the signed speed crosses zero.
                (1, 2, 0, 1) when Vy is >= 0 and < Gravity =>
                    new(s with { Phase = 2 }, 1042 + Dispatch, true, true),
                (129, 2, 6, 2) => Recover(s, meters),
                (129, 2, 6, 4) when s.Timer == 4 => Release(s, meters.SavedAction),
                (1, 2, 6, 6) when Type == 0 && s.Timer is > 1 and <= 4 =>
                    new(s with { Timer = (byte)(s.Timer - 1) }, 794),
                (1, 2, 6, 6) when Type == 0 && s.Timer == 1 => new(Free(s) with { Timer = 0 }, 1618),
                (1, 4, 6, 0 or 4) => new(Free(s), 756 + Dispatch),
                _ => throw Unsupported()
            };
        }

        if (s.Active != 1 || s.Routine != 2 || contact is not (0 or 4)) throw Unsupported();
        if (s.Phase == 0 && s.Mode == 1 && Vy >= Gravity && contact == 0 && !hit.Value)
            return new(s, 1704 + Dispatch, true, true);
        if (s.Phase == 2 && s.Mode == 1 && Vy <= 0 && Vy >= Gravity - MaximumFall && s.Timer == 255)
        {
            // $D777 tests the preceding floor bit. First contact still
            // returns in flight. The next call integrates once more.
            if (Previous == 4)
            {
                if (contact != 4 || hit.Value) throw Unsupported();
                return new(s with { Phase = 4, Mode = 0, Timer = 240, Counter = 0 },
                    2024 + Dispatch, true, true);
            }
            if (!hit.Value) return new(s, 1802 + Dispatch, true, true);
            if (contact == 0) return Collect(s, meters, true, false);
        }
        if (s.Phase != 4 || s.Mode > 1 || Previous != 4 || contact != 4 || s.Timer is <= 1 or > 240)
            throw Unsupported();

        // $D7F2 tests the old count and consumes the blink before the pair.
        bool blink = s.Timer < 60;
        if ((blink && Type != 0) || (s.Mode == 0 && (s.Timer != 240 || hit.Value))) throw Unsupported();
        byte counter = blink ? unchecked((byte)(s.Counter - 1)) : s.Counter;
        bool draw = !blink || (counter & 1) == 0;
        var next = s with { Mode = 1, Timer = (byte)(s.Timer - 1), Counter = counter };
        if (hit.Value && draw) return Collect(next, meters, false, blink);
        if (hit.Value) throw Unsupported();
        int work = s.Mode == 0 ? 3298 : !blink ? 1946 : draw ? 1984 : 1928;
        return new(next, work + Dispatch, draw, Tick: true);
    }

    private X3HealthItemStep Collect(X3HealthItemState s, X3HealthItemMeters meters, bool falling, bool blink)
    {
        if (meters.Health < meters.Capacity)
        {
            if (blink || falling && Type != 2) throw Unsupported();
            byte budget = Type == 2 ? (byte)2 : (byte)8;
            int work = falling ? 3302 : Type == 2 ? 3382 : 3354;
            return new(new(129, 2, 6, 2, 4, budget), work, true, falling, Request: 0x98);
        }

        // A partly filled first tank can take a small item immediately.
        // A large item with room for both units queues a four-visit delay.
        if (meters.Reserve is < 0x80 or >= 0x8E) throw Unsupported();
        if (Type == 2 && !falling && meters.Reserve < 0x8D)
            return new(s with { Routine = 4, Phase = 6, Mode = 0 }, 3166, true, ReserveGain: 1);
        if (Type == 0 && falling && meters.Reserve == 0x8D)
            return new(s with { Routine = 4, Phase = 6, Mode = 0 }, 3586, true, true, ReserveGain: 1);
        if (Type != 0 || meters.Reserve >= 0x8C) throw Unsupported();
        return new(s with { Phase = 6, Mode = 6, Timer = 4 }, falling ? 3192 : blink ? 3310 : 3272,
            true, falling, ReserveGain: 2);
    }

    private X3HealthItemStep Recover(X3HealthItemState s, X3HealthItemMeters meters)
    {
        if (s.Timer is < 1 or > 4 || s.Counter == 0 || s.Counter > (Type == 2 ? 2 : 8))
            throw Unsupported();
        if (s.Timer > 1)
            return new(s with { Timer = (byte)(s.Timer - 1) }, 858 + Dispatch);

        // $D8D6..D8FB clamps before checking the remaining budget.
        bool capacity = meters.Health + 1 == meters.Capacity;
        if (meters.Health >= meters.Capacity) throw Unsupported();
        bool release = capacity || s.Counter == 1;
        int work = (Type, capacity) switch
        {
            (0, true) => 1744,
            (2, false) => release ? 1730 : 1690,
            _ => throw Unsupported()
        };
        return new(s with { Timer = 4, Counter = (byte)(s.Counter - 1), Mode = (byte)(release ? 4 : 2) },
            work, HealthGain: 1);
    }

    private X3HealthItemStep Release(X3HealthItemState s, byte saved)
    {
        // $04:D155 restores the saved dash substate. Walk and jump
        // instead use the path through $04:D15C.
        int work = saved switch { 0x14 => 1582, 4 or 6 => 1688, _ => throw Unsupported() };
        return new(s with { Active = 1, Routine = 4 }, work + Dispatch, Request: (byte)(saved | 128));
    }

    private static X3HealthItemState Free(X3HealthItemState s) =>
        s with { Active = 0, Routine = 0, Phase = 0, Mode = 0 };

    private static NotSupportedException Unsupported() => new("Unmodeled X3 health item path.");
}
