namespace XSharp.Gameplay.X2;

[XSharp.Serialization.Serializable]
public readonly record struct X2SteadyWeatherState(byte DesiredMode, byte Mode, byte Delay, byte Pending,
    byte Active, byte TailValue, byte Head, byte Tail, byte Region, ushort Timer);

public readonly record struct X2WeatherWork(int IntrinsicMasterCycles, ushort NextTimer);

/// <summary>
/// Optional X2 USA normal small-object work. The host supplies the handlers
/// actually visited, with their live inputs. No entity, RNG or clock is advanced.
/// </summary>
public static class X2SmallObjectWorkPlanner
{
    /// <summary>
    /// $01:F1BB..F1F9. Occupied includes both header bytes and the
    /// calling slot. Matching contains slots with the same $33 selector.
    /// The first matching peer retires the caller and clears its link.
    /// </summary>
    internal static (int IntrinsicMasterCycles, bool Retired) StartPalette(
        int slot, ulong occupied, ulong matching = 0, bool linked = false)
    {
        if ((uint)slot >= 40) throw new ArgumentOutOfRangeException(nameof(slot));
        ulong self = 1UL << slot;
        if (occupied >= (1UL << 40) || (occupied & self) == 0)
            throw new ArgumentOutOfRangeException(nameof(occupied));
        if ((matching & ~occupied) != 0)
            throw new ArgumentOutOfRangeException(nameof(matching));

        int clocks = 76 + 46;
        for (int i = 0; i < 40; i++)
        {
            ulong bit = 1UL << i;
            if (bit == self)
                clocks += 110;
            else if ((matching & bit) != 0)
                return (clocks + 304 + (linked ? 454 : 306), true);
            else if ((occupied & bit) != 0)
                clocks += 210;
            clocks += 180;
        }
        return (clocks - 6 + 172, false);
    }

    /// <summary>
    /// $CF39 JSR $D008 through $D02C RTS. Supply one intrinsic interval per
    /// active JSL/RTS trampoline, starting at the handler entry through RTL.
    /// Do not include the scan, trampoline or hardware waits in those intervals.
    /// </summary>
    public static int ScanNormal(ReadOnlySpan<int> longHandlers)
    {
        if (longHandlers.Length > 40)
            throw new ArgumentOutOfRangeException(nameof(longHandlers));

        // Forty $20-byte slots from $1818. Direct page is always unaligned.
        int clocks = 92 + 40 * 194 - 6 + 64;
        foreach (int work in longHandlers)
        {
            if (work <= 0)
                throw new ArgumentOutOfRangeException(nameof(longHandlers));
            clocks = checked(clocks + 174 + 104 + work); // $D014..D01C then JSL / RTS.
        }
        return clocks;
    }

    /// <summary>ID $3B at $01:8A95. The passive marker checks both axes before $DB4B unless X already failed.</summary>
    public static int ItemTracerMarker(ushort x, ushort y, ushort cameraX, ushort cameraY, bool linked, out bool retired)
    {
        bool outsideX = unchecked((ushort)(x - cameraX + 64)) >= 384;
        retired = outsideX || unchecked((ushort)(y - cameraY + 64)) >= 352;
        if (!retired) return 540;
        return (outsideX ? 374 : 522) + (linked ? 454 : 306);
    }

    /// <summary>ID $21 at $02:C640, including the gravity write and retirement paths.</summary>
    public static int GravityControl(byte routine, ushort playerX, bool gravityEnabled)
    {
        if (routine == 0) return 166;
        if (playerX >= 0x1780) return 416;
        return gravityEnabled ? 316 : 274;
    }

    /// <summary>
    /// ID $19 routine 2 with unchanged, idle weather. Pass the region and
    /// candidate already selected by X2WeatherSelection. The work includes
    /// its RNG call but never draws another random value.
    /// </summary>
    public static X2WeatherWork Weather(X2SteadyWeatherState state, byte region, byte candidate,
        ushort playerX, ushort playerY, byte playerMode)
    {
        if (state.DesiredMode != 4 || state.Mode != 0 || state.Delay != 0 || state.Pending != 0 ||
            state.Active != 0 || state.Head != state.Tail || state.Head > 15 ||
            state.Region != region || region > 24 || region % 3 != 0 ||
            playerX >= 0x1780 || playerY >= 0x400 || playerMode == 0x58)
            throw new NotSupportedException("The active X2 weather path requires a different handler.");

        // $07:F6C9/F75D, $FF03 selector (three bytes per band), $08:CB42
        // RNG, then $F785..F7D9 and $F806/F81C/F862 return with an idle queue.
        int clocks = 660 + 588 + 208 * (region / 3) + 376 + 750;
        if (state.Timer > 1)
            return new(clocks, (ushort) (state.Timer - 1));
        if (candidate != state.TailValue)
            throw new NotSupportedException("The weather queue would enqueue a new effect.");

        // $F795..F7BD and $FD27..FD41 find the candidate already present.
        // At zero on entry the initial decrement is skipped.
        return new(clocks + 642 - (state.Timer == 0 ? 104 : 0), 600);
    }

    /// <summary>ID $31 subtype zero. Use the post-motion camera-relative integer position.</summary>
    public static int DashDust(X2WallDustOriginalState before, int x, int y, bool priorityFull = false)
    {
        if (before == default)
            return 584 + 1178; // $01:F177 initializes sheet $17 through $08:C690.
        if ((before.AnimationFlags & 128) != 0)
            return 130 + 202; // $00:DB5C.
        // $D957 adds upward acceleration without horizontal motion.
        return 260 + AdvanceAnimation(before) + 1114 + Draw(x, y, priorityFull);
    }

    /// <summary>ID $0B subtype one. Pass default on the first visit only.</summary>
    public static int DashSpark(X2WallDustOriginalState before, int x, int y, bool dashing, bool priorityFull = false)
    {
        if (before == default)
            return 658 + 1178; // $01:EB0D initializes sheet $60.
        if (!dashing) return 222 + 202;
        if ((before.AnimationFlags & 128) != 0) return 262 + 202;
        return 330 + Draw(x, y, priorityFull) + AdvanceAnimation(before);
    }

    /// <summary>ID $10 subtype $0E, using the common wall handler.</summary>
    public static int WallKickDust(X2WallDustOriginalState before, int x, int y, bool priorityFull = false)
        => WallDust(before, x, y, priorityFull);

    /// <summary>$03:EAC3 selects sheet $17 animation 0 ($0D) or 6 ($0E).</summary>
    public static int WallDust(X2WallDustOriginalState before, int x, int y, bool priorityFull = false)
    {
        // Y=$34 or $38 makes all four loads from $06:E7EF..E7F2 carry to the next page.
        if (before == default)
            return 620 + 4 * 6 + 1178;
        // $EB28 tests the marker before advancing or requesting priority two.
        if ((before.AnimationFlags & 128) != 0)
            return 128 + 280;
        return 128 + 146 + AdvanceAnimation(before) + Draw(x, y, priorityFull);
    }

    /// <summary>
    /// ID $10 action $10, preset $14. Supply post-motion camera-relative
    /// coordinates. The four indexed preset reads also cross a page here.
    /// </summary>
    public static int RisingDust(X2WallDustOriginalState before, int x, int y, bool priorityFull = false)
    {
        int work = WallDust(before, x, y, priorityFull);
        if (before == default || (before.AnimationFlags & 128) != 0)
            return work;
        return work + 62 + 728; // $03:EBCF JSL and $D9AF with zero X and positive upward Y.
    }

    private static int AdvanceAnimation(X2WallDustOriginalState before)
    {
        if (before.AnimationRemaining == 0)
            throw new ArgumentException("Expected an active X2 effect.", nameof(before));
        if (before.AnimationRemaining > 1)
            return 232; // $08:C679 BNE.
        int low = (before.AnimationScript + 3) & 255;
        // $C6CB and $C6D0 use Y = 1 and Y = 2 with 8-bit indices.
        return 806 + (low == 255 ? 12 : low == 254 ? 6 : 0);
    }

    private static int Draw(int x, int y, bool full)
    {
        // $00:D859..D88C, then $D8B0 or $D8C5 for priorities zero and two.
        if (unchecked((ushort) (x + 32)) >= 320) return 294;
        if (unchecked((ushort) (y + 16)) >= 256) return 458;
        return 556 + (full ? 114 : 286);
    }
}
