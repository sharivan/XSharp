using System;

namespace XSharp.Engine.Players;

/// <summary>Native direction-edge parser: X1 $81:9712, X2 $08:BAE7,
/// X3 $04:A8C8. Timers count admitted player updates, not wall-clock time.</summary>
public sealed class CommandDashControl
{
    public const byte Window = 12;
    public readonly record struct State(Keys Direction, byte Remaining);

    public State Snapshot
    {
        get; private set;
    }

    /// <param name="accept">Runs the movement admission test. A rejected match
    /// decrements the timer; an accepted request leaves it unchanged, as RTS does
    /// before DEC +51 in the original. Opposite taps do not replace the first tap.</param>
    public void Advance(Keys pressed, bool enabled, bool allowUp, Func<Keys, bool> accept)
    {
        if (!enabled)
            return;
        if (Snapshot.Remaining == 0)
        {
            Keys direction = pressed & (Keys.LEFT | Keys.RIGHT | (allowUp ? Keys.UP : Keys.NONE));
            // X3 preserves Up only when it is the sole fresh direction. A fresh
            // horizontal diagonal is recorded as horizontal instead.
            if (direction != Keys.UP)
                direction &= Keys.LEFT | Keys.RIGHT;
            if (direction != Keys.NONE)
                Snapshot = new(direction, Window);
            return;
        }
        if ((Snapshot.Direction & pressed) != 0 && accept(Snapshot.Direction))
            return;
        byte remaining = (byte) (Snapshot.Remaining - 1);
        Snapshot = remaining == 0 ? default : Snapshot with
        {
            Remaining = remaining
        };
    }

    public void Restore(State value)
    {
        if (value.Remaining > Window || value.Remaining == 0 && value.Direction != Keys.NONE ||
            value.Remaining != 0 && value.Direction is not (Keys.LEFT or Keys.RIGHT or (Keys.LEFT | Keys.RIGHT) or Keys.UP))
            throw new ArgumentException("Invalid command dash input state.");
        Snapshot = value;
    }
}
