namespace XSharp.Gameplay.X2;

/// <summary>
/// Optional X2 USA main work surrounding the variable $08:9428 and $08:C314
/// player calls. The ordinary pass requires $1F24..2B and $1F35 clear.
/// A separate path handles heart acquisition during the item scan.
/// All values are intrinsic CPU master clocks.
/// </summary>
public static class X2MainActorWorkPlanner
{
    // $CE75..CEA4 for an empty $0CC8 slot, stopping before the first JSL.
    public const int NormalEntryMasterCycles = 22 + 22 + 32 + 16 + 160 + 22 + 46 + 32 +
        32 + 22 + 46 + 32 + 22 + 42 + 32 + 16;

    // $CF1E..CF26 after the second JSL. Camera timing starts at $CF26.
    public const int AfterLatePlayerMasterCycles = 32 + 32 + 16;

    // Direct RTS target of a JMP (table,X), for example $F5D0 or $FC6A.
    public const int ImmediateReturn = 42;

    /// <summary>
    /// $CEA8..CF1A, ending before the late player JSL. Supply one interval
    /// per active slot from its JMP target through RTS. Include the JSL and
    /// RTS only for actual long-call trampolines. Exclude the scan and JMP.
    /// </summary>
    public static int BetweenPlayerCalls(ReadOnlySpan<int> pool10D8 = default,
        ReadOnlySpan<int> pool0B48 = default, ReadOnlySpan<int> pool1318 = default,
        ReadOnlySpan<int> pool1518 = default, ReadOnlySpan<int> pool0D18 = default)
    {
        // $CEA8..CEBA, four normal selections between calls, $CEF1..CF1A.
        int clocks = 134 + 4 * 54 + 150;
        return checked(clocks + Scan(9, pool10D8) + Scan(12, pool0B48, shortSlot: true) +
            Scan(8, pool1318) + Scan(16, pool1518) + Scan(15, pool0D18));
    }

    // $CED7..CEE4 and $CEE4..CEF1, with each ordinary selector.
    internal static int NormalGateItems(int handler) =>
        54 + (handler == 0 ? Scan(16, []) : Scan(16, [handler]));

    internal static int NormalGateEnemies => 54 + Scan(15, []);

    internal static (int ThroughEffects, int Auxiliary) NormalGatePools(int particle)
    {
        int effects = particle == 0 ? Scan(12, [], true) : Scan(12, [particle], true);
        return (134 + 54 + Scan(9, []) + effects, 54 + Scan(8, []));
    }

    // $CEA8..CECA includes the first selector and the two taken branches
    // into $CF60 and $D14D. $CECA..CED7 selects the third held pass.
    // A live negative short header pays the extra sign and flag tests.
    internal static (int ThroughEffects, int Auxiliary) HeldGatePools(int particle)
    {
        int effects = particle == 0 ? Scan(12, [], true) : Scan(12, [particle], true) + 38;
        return (134 + 16 + 70 + Scan(9, []) + effects, 70 + Scan(8, []));
    }

    // A hook writes $1F35 during the first scan at $CEBA. $CEF4
    // falls through and repeats the two pools at $CF00. Later visits
    // use only the second scan, which costs the ordinary interval.
    internal static int ExtraWeaponScan(int launchHandler) =>
        2 * 54 - 6 + Scan(9, [launchHandler]) + Scan(12, [], shortSlot: true);

    // $CE7C branches over two position copies. $CE95 selects $CF60
    // for the empty vehicle slot and returns through the extra BRA.
    internal const int HeartEntryMasterCycles = NormalEntryMasterCycles - 160 + 6 - 6 + 22;

    // $CFB0 and $CFDE select the scan for the next slot after the
    // item handler. Entry and exit can therefore use different loops.
    internal static int HeartPass(X2PlacedHeartWork heart, ReadOnlySpan<int> weapons,
        ReadOnlySpan<int> effects, bool? heldWeaponVisible = null)
    {
        if (!heart.HeldOnEntry && (!heart.PausesActors || heart.Acquisition != 6))
            throw new ArgumentException("Only a heart grant starts this pause.", nameof(heart));
        if (heldWeaponVisible.HasValue && !heart.HeldOnEntry)
            throw new ArgumentException("The ordinary weapon scan requires its handler work.", nameof(heldWeaponVisible));
        int clocks = BetweenPlayerCalls(weapons, effects, pool1518: [heart.HandlerMasterCycles]);
        if (heart.HeldOnEntry)
        {
            if (!weapons.IsEmpty)
                throw new NotSupportedException("A held X2 weapon cannot execute its handler.");
            // $CF60 tests +$0E on a positive header. A visible object
            // still calls $D859 with its old position and pose.
            if (heldWeaponVisible is bool visible)
                clocks += 68 + (visible ? 898 : 0);
            // Four alternate JSRs, active negative effects and $CFFB
            // instead of $CFF1 for the item. No integer origin copies.
            clocks += 4 * 16 + 38 * effects.Length - 136;
        }
        if (heart.HeldOnEntry != heart.PausesActors)
            clocks += 54;
        // $CEE7 selects the held enemy scan. Taken branches at $CF18
        // and $CF24 then skip the late player and the three camera JSRs.
        if (heart.PausesActors)
            clocks = checked(clocks + 16 + 6 + AfterLatePlayerMasterCycles + 6);
        return clocks;
    }

    // $CF2F..CF49 while $1F29 and $1F2A are set. Negative small
    // headers keep running. Positive hidden owners test +$0E and
    // skip $D859. This profile excludes visible held sprites and
    // negative trigger headers.
    internal static int HeartPauseSmallPools(ReadOnlySpan<int> handlers, int hidden)
    {
        if ((uint)hidden > 40u || hidden + handlers.Length > 40)
            throw new ArgumentOutOfRangeException(nameof(hidden));
        const int selection = 32 + 16 + 22;
        int small = X2SmallObjectWorkPlanner.ScanNormal(handlers);
        return checked(2 * selection + small + 38 * handlers.Length + 68 * hidden +
            X2GraphicsTriggerWorkPlanner.ScanNormal([]));
    }

    // $00:851E takes the signed half-distance. Include the caller's JSL.
    internal static int PositionedCue(ushort x, ushort playerX)
    {
        int delta = unchecked((short)(x - playerX));
        return delta switch { < -254 => 868, < 0 or >= 254 => 828, _ => 810 };
    }

    /// <summary>Wrap the long handler from its first instruction through RTL.</summary>
    public static int LongHandler(int intrinsicMasterCycles)
    {
        if (intrinsicMasterCycles <= 0)
            throw new ArgumentOutOfRangeException(nameof(intrinsicMasterCycles));
        return checked(62 + intrinsicMasterCycles + 42);
    }

    /// <summary>$00:FCA4, $07:937B. The loading actor sees the graphics
    /// task before the scheduler resumes it. The first idle read arms its timer.</summary>
    public static int MechaniloidGate(bool graphicsBusy) => LongHandler(graphicsBusy ? 250 : 1932);

    /// <summary>$07:93D8..93E4. The transition follows the decrement.
    /// Only the visit that reaches zero advances to the next action.</summary>
    public static int MechaniloidDelay(byte remaining) => LongHandler(remaining == 1 ? 786 : 746);

    /// <summary>$1318 pool ID $19, checking its +37 link to the weather actor.</summary>
    public static int IdleWeatherLink(bool linkedActive, byte linkedId, byte linkedMode)
    {
        if (!linkedActive || linkedId != 0x19 || linkedMode == 8)
            throw new NotSupportedException("Weather link lost or active at $08:FD4C.");
        // $FB15 JSL and $08:FD4C..FD63 with BNE to $FD9F RTL.
        return LongHandler(30 + 22 + 38 + 38 + 16 + 38 + 16 + 16 + 38 + 16 + 22 + 44);
    }

    /// <summary>$0D18 pool ID $2B, early return before the routine dispatch.</summary>
    public static int DormantObject2B(ushort playerX)
    {
        if (playerX is < 0x1500 or >= 0x1780)
            throw new NotSupportedException("The ID 2B stage object needs its own routine dispatch.");
        // $FD31 JSL, $02:C866 JSR $CAD4, INC $37 and BNE to $C874 RTL.
        return LongHandler(30 + 46 + 22 + 40 + 24 + 22 + 24 + 22 + 16 + 44 + 42 + 30 + 22 + 44);
    }

    private static int Scan(int slots, ReadOnlySpan<int> handlers, bool shortSlot = false)
    {
        if (handlers.Length > slots)
            throw new ArgumentOutOfRangeException(nameof(handlers));
        // The $0B48 pool omits the per-slot dispatch flag check and the
        // two position copies. Every slot has an unaligned direct page.
        int clocks = 92 + slots * (shortSlot ? 194 : 242) - 6 + 64;
        foreach (int handler in handlers)
        {
            if (handler <= 0)
                throw new ArgumentOutOfRangeException(nameof(handlers));
            clocks = checked(clocks + (shortSlot ? 226 : 400) + handler);
        }
        return clocks;
    }
}
