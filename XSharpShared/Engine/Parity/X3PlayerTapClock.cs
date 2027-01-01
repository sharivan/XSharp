using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ChargeStart(byte Cursor, byte Latch, bool Suppressed, int? FirstFree);
internal readonly record struct X3ChargeEffect(byte Next, byte Latch, ushort? Command, byte? Slot,
    byte? Family, ushort Blink, byte Index);

/// <summary>US X3 $04:8054..8241 before sustained charge or while firing is locked. The separate
/// display service owns $04:AF13. Pending actions and dash requests
/// keep their own preparation cost.</summary>
internal readonly record struct X3PlayerTapClock(byte Window, byte Mask, byte Phase, byte Timer, byte Level, byte Flags)
{
    // $04:A8ED checks the previous direction. $A938 counts down.
    // Reaching zero performs the extra store to clear the parser.
    internal static int CountdownCycles(byte remaining) => remaining == 0 ? 104 : 80;

    // $04:A8D6 tests up separately before masking a horizontal edge.
    internal static int FirstTapCycles(int pressed) => (pressed & 0x0B) switch
    {
        0 => 0,
        8 => 154,
        _ => 164
    };

    public X3PlayerTapClock Advance(bool held, byte pressed, bool locked, X3ChargeStart? threshold,
        out X3ChargeEffect? effect, out int clocks, bool carried = false)
    {
        if (carried && !locked || Level is not (0 or 2) && !(locked && Level is 6 or 8) ||
            Phase is not (0 or 2) || Phase == 2 && (pressed & Mask) != 0)
            throw new NotSupportedException("Expected early or locked charge without a second matching tap.");

        // Shared short exits. Price only the differences from released
        // level zero and the idle directional check at $04:A8D6.
        clocks = X3PlayerActionClock.Prepare(0, 0, out _, out _);
        var next = this;
        effect = null;
        if (locked)
        {
            // $AE45 skips the secondary request. With +$7D set,
            // charge exits at $AB6A before testing +$6E at $ABAE.
            clocks = carried ? X3PlayerActionClock.PrepareCarried(false) - 62 : clocks - 62 - 168;
        }
        else
        {
            if ((pressed & 64) != 0) clocks += 46; // $AE4D, empty secondary stock
            if (Level == 0)
            {
                if (held) clocks += 116;
                next = next with { Timer = 0, Level = (byte)(held ? 2 : 0) };
            }
            else if (!held)
            {
                // $ABDC clears the level and leaves the timer untouched.
                clocks -= 6;
                next = next with { Level = 0 };
            }
            else
            {
                byte timer = unchecked((byte)(Timer + 1));
                clocks += 142;
                next = next with { Timer = timer, Flags = (byte)(Flags | 32) };
                if (timer >= 20)
                {
                    if (threshold is not { } start)
                        throw new NotSupportedException("Missing the first charge effect request.");
                    next = next with { Level = 4 };
                    effect = Start(start, ref clocks);
                }
            }
        }
        if (threshold.HasValue != effect.HasValue)
            throw new NotSupportedException("Unexpected charge threshold.");

        // $A8C8 runs after charge, even while $6E blocks firing.
        if (Phase == 2)
        {
            byte window = unchecked((byte)(Window - 1));
            clocks += CountdownCycles(window);
            return next with { Window = window, Phase = (byte)(window == 0 ? 0 : 2) };
        }
        int edge = pressed & 0x0B;
        if (edge == 0) return next;
        clocks += FirstTapCycles(edge);
        return next with { Window = 12, Mask = (byte)(edge == 8 ? 8 : edge & 3), Phase = 2 };
    }

    private static X3ChargeEffect Start(X3ChargeStart entry, ref int clocks)
    {
        if ((entry.Cursor & ~30) != 0 || entry.Suppressed != (entry.FirstFree is null) ||
            entry.FirstFree is < 0 or > 12)
            throw new NotSupportedException("Invalid X3 charge queue or effect slot.");
        // $ABEB installs the blink first. Bit zero of +$87 suppresses
        // both the command and the effect allocation.
        clocks += 288;
        if (entry.Suppressed) return new(entry.Cursor, entry.Latch, null, null, null, 0x0404, 0);

        // $AC04 enqueues one word. $B691 then scans twelve word slots
        // at $0B48 in strides of $20. A full pool still keeps the cue.
        int occupied = entry.FirstFree!.Value;
        bool found = occupied < 12;
        clocks += 466 + 542 + 174 * occupied - (found ? 0 : 158);
        return new((byte)((entry.Cursor + 2) & 30), (byte)(entry.Latch | 1), 2,
            found ? (byte)255 : null, found ? (byte)1 : null, 0x0404, 0);
    }
}
