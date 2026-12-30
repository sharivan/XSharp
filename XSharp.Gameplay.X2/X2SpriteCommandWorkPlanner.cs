namespace XSharp.Gameplay.X2;

public enum X2SpriteCommandBoundary : byte
{
    Entry, IdleRead, InterruptsMasked, PageSelected, PageRead, CommandStarted, CommandRead, InterruptsRestored, Complete
}

public readonly record struct X2SpriteCommandStep(X2SpriteCommandBoundary Next, int IntrinsicMasterCycles);

internal enum X2PauseGate { NoStart, Locked, Inhibited, NoLife, Open }

/// <summary>
/// X2 USA CPU work for the normal HUD, sprite lists and CX4 command zero.
/// The caller supplies live priority counts before $D2F6 clears them and
/// owns the physical clock, interrupt delivery and coprocessor. No rendering.
/// </summary>
public static class X2SpriteCommandWorkPlanner
{
    // $D2AA..990B with $1F69/6A/6C clear, live player and $1F36 clear,
    // then $963E JSR $815F, byte-index yield, and $8118..810A for slot one.
    public const int ReturnToSlotOneMasterCycles = 62 + 98 + 474 + 182 + 46 + 314 + 128;

    /// <summary>
    /// $CF4E RTS through arrival at $7E:2680. Only the ordinary unpaused,
    /// player-only HUD ($1F22=0, $1F23=4, $1F1F word clear), no special
    /// action at $9F3E and three empty auxiliary slots at $D3F9. The player
    /// is separate from the sum of the six $E8..ED priority list counts.
    /// </summary>
    public static int PrepareNormal(ushort previousX, ushort previousY, ushort x, ushort y,
        byte life, byte maximumLife, bool playerVisible, int priorityEntries)
    {
        if (priorityEntries < 0 || priorityEntries > (playerVisible ? 63 : 64))
            throw new ArgumentOutOfRangeException(nameof(priorityEntries));
        return BeforeLists(previousX, previousY, x, y, life, maximumLife, out _, out _, default, 0)
            + ListsToCommandMasterCycles(playerVisible, priorityEntries);
    }

    internal static X2PauseGate PauseGate(byte locked, byte flags, byte life, byte edges)
    {
        if (locked != 0) return X2PauseGate.Locked;
        if ((flags & 1) != 0) return X2PauseGate.Inhibited;
        if ((life & 127) == 0) return X2PauseGate.NoLife;
        return (edges & 0x10) != 0 ? X2PauseGate.Open : X2PauseGate.NoStart;
    }

    // $9F3E including RTS. The JSR and all bus stalls are separate.
    internal static int PauseMasterCycles(X2PauseGate gate) => gate switch
    {
        X2PauseGate.Locked => 96,
        X2PauseGate.Inhibited => 158,
        X2PauseGate.NoLife => 222,
        X2PauseGate.NoStart => 286,
        _ => throw new NotSupportedException("An accepted X2 Start edge enters the pause menu.")
    };

    internal static int BeforeLists(ushort previousX, ushort previousY, ushort x, ushort y,
        byte life, byte maximumLife, out int scan, out bool visitedRecords, ReadOnlySpan<byte> bank29, byte stage,
        ReadOnlySpan<ushort> linkedPlacements = default, X2TriggerPlacementBuffer? placements = null,
        Span<X2CameraEventScan.ColumnTiming> columns = default,
        X2PauseGate pause = X2PauseGate.NoStart, ReadOnlySpan<byte> itemSlots = default,
        byte? selectedEnergy = null)
    {
        int health = life & 127;
        if (health == 0 || maximumLife is 0 or > 127)
            throw new NotSupportedException("Expected a living player and an ordinary life bar.");

        int pauseClocks = PauseMasterCycles(pause);
        scan = X2CameraEventScan.Measure(previousX, previousY, x, y, out visitedRecords,
            bank29, stage, linkedPlacements, placements, columns, itemSlots);
        int clocks = 42 + 46 + scan + 46 + pauseClocks + 46;
        return clocks + HudToLists(health, maximumLife, selectedEnergy);
    }

    internal static int HudToLists(int health, int maximumLife, byte? selectedEnergy = null)
    {
        // $D25A..D523 dispatch, sixteen initial entries and a conditional clamp.
        int clocks = 112 + 128 + 5686 + (health >= maximumLife ? 128 : 70);
        health = System.Math.Min(health, maximumLife);
        // $D52C exits early for an exact number of filled units. $D572
        // always draws the final empty segment, even at zero remaining.
        clocks += 88 + (health / 8) * 358 + (health % 8 == 0 ? 46 : 418);
        clocks += 264 + ((maximumLife - health) / 8) * 342 + 418 + 42;
        // $D262..D36D selects the second bar and sets up sprite registers.
        clocks += 46 + 128 + 46 + 104 + 550;
        if (selectedEnergy is not byte stored)
            return clocks + 1164; // $D6D1
        // $D5E3 forces a redraw even when the dirty bit was clear.
        int raw = stored & 63, energy = System.Math.Min(28, raw);
        clocks += 184 + 2856 + 202 + (raw >= 28 ? 118 : 54);
        clocks += 88 + 226 + 402 + 158; // Setup, stock write, final empty portion, cap and RTS.
        clocks += (energy / 8) * 358 + (energy % 8 == 0 ? 46 : 418);
        clocks += ((28 - energy) / 8) * 342;
        return clocks;
    }

    internal const int RecordMasterCycles = 1716;

    // $D36D and $D3B3 each scan three lists. Each queued slot uses
    // $D42A once, plus the list loop. $D49C can omit the player.
    internal static int ThreeListsMasterCycles(int entries) => 432 + entries * (280 + RecordMasterCycles);

    internal static int ListsToCommandMasterCycles(bool playerVisible, int priorityEntries) =>
        ThreeListsMasterCycles(priorityEntries) + ThreeListsMasterCycles(0) +
        46 + 204 + 46 + (playerVisible ? 116 + RecordMasterCycles + 42 : 118) + 46 + 154;

    /// <summary>
    /// Step between CPU boundaries of $7E:2680. A Read boundary is just
    /// after LDA $007F5E and requires its value. The write boundaries are
    /// after $4200, $7F48=1, $7F4F=0 and the final $4200 respectively.
    /// Advance the caller's clock once per step. Complete is $00:D2AA.
    /// </summary>
    public static X2SpriteCommandStep Advance(X2SpriteCommandBoundary boundary, byte? status = null)
    {
        bool read = boundary is X2SpriteCommandBoundary.IdleRead or
            X2SpriteCommandBoundary.PageRead or X2SpriteCommandBoundary.CommandRead;
        if (status.HasValue != read)
            throw new ArgumentException("Supply a CX4 status only at each read boundary.", nameof(status));
        if ((status.GetValueOrDefault() & 0x40) != 0)
            return new(boundary, 16 + 22 + 40); // AND, taken BNE, next LDA.

        return boundary switch
        {
            X2SpriteCommandBoundary.Entry => new(X2SpriteCommandBoundary.IdleRead, 30 + 22 + 40),
            X2SpriteCommandBoundary.IdleRead => new(X2SpriteCommandBoundary.InterruptsMasked, 32 + 40 + 16 + 38),
            X2SpriteCommandBoundary.InterruptsMasked => new(X2SpriteCommandBoundary.PageSelected, 28 + 40 + 16 + 40 + 14 + 40),
            X2SpriteCommandBoundary.PageSelected => new(X2SpriteCommandBoundary.PageRead, 40),
            X2SpriteCommandBoundary.PageRead => new(X2SpriteCommandBoundary.CommandStarted, 32 + 14 + 40),
            X2SpriteCommandBoundary.CommandStarted => new(X2SpriteCommandBoundary.CommandRead, 40),
            X2SpriteCommandBoundary.CommandRead => new(X2SpriteCommandBoundary.InterruptsRestored, 32 + 40 + 30),
            X2SpriteCommandBoundary.InterruptsRestored => new(X2SpriteCommandBoundary.Complete, 44),
            X2SpriteCommandBoundary.Complete => throw new InvalidOperationException("The CX4 polling routine has returned."),
            _ => throw new ArgumentOutOfRangeException(nameof(boundary))
        };
    }
}
