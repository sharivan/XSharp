using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Intrinsic slow-LoROM work in X2 USA master clocks. Routine constants
/// include their local return and omit the caller's JSR. Refresh and DMA
/// are applied to the live clock, independently of scheduler admissions.
/// </summary>
public static class X2OpeningWorkClock
{
    // $DA55 clears 5534 bytes. $92F2 and $9306 share a decrement loop.
    // Taken branches cost six clocks more than the last iteration.
    public const int ClearActorWork = 202 + 0xACF * (46 + 3 * 14 + 22) - 6 + 98;
    public const int ClearLarge = 114 + 0x3F00 * (46 + 2 * 14 + 22) - 6 + 92;
    public const int ClearSmall = 114 + 0x200 * (46 + 2 * 14 + 22) - 6 + 92;
    public const int ClearStaging = 92 + 0x200 * (48 + 2 * 14 + 22) - 6 + 70; // $ADD3
    public const int ClearPlayer = 46 + 0x88 * (46 + 2 * 14 + 22) - 6 + 64;  // $92E3

    // $87AF writes two runs of eight words for each of 16 counter values.
    // Across those 16 values each bit takes both paths equally often.
    private const int Run = 2 * (16 + 38 + 26 + 20) + 16 + 22 + 8 * (36 + 14 + 22) - 6 + 22 + 14 + 22;
    private const int Group = 22 + 24 + 16 + 2 * Run - 6 + 28 + 14 + 16 + 22;
    private const int SetNmi = 62 + 32 + 16 + 30 + 44; // JSL, $E484 or $E47B, RTL
    private const int Blank = 62 + 30 + 22 + 32 + 16 + 30 + 32 + 44; // $E461, acknowledged
    public const int Setup = SetNmi + 30 + Blank + 16 + 30 + 30 + 32 + 30 + 16 +
        16 * Group - 6 + 32 + SetNmi + 42;

    // $859D, $DA55, $87FC, $86CD. The last call enters $86DB, posts
    // $A3 bits zero to two, then tail-jumps to a one-count wait.
    private const int ClearSlots = 32 + 64 * (2 * 38 + 4 * 14 + 22) - 6 +
        16 + 32 * (38 + 14 + 22) - 6 + 2 * 24 + 42;
    public const int Refresh = 46 + 46 + ClearSlots + 16 + 38 + 24 + 314;
    public const int ResetWork = 46 + 1020 + 46 + ClearActorWork + 46 + 296 + Refresh;
    public const int ResetDisplayAndWork = 2 * (16 + 46 + Setup) + ResetWork;

    // $9287..92AF with the NMI mask set. Two modified 1024-word runs
    // through $92BB and a separate plain fill of another 1024 words.
    private const int Copy = 154 + 1024 * (40 + 30 + 40 + 16 + 24 + 30 + 3 * 14 + 22) - 6 + 42;
    public const int DirectStores = 22 + 2 * (16 + 24 + 46 + Copy) +
        24 + 16 + 30 + 30 + 16 + 1024 * (30 + 30 + 14 + 22) - 6 + 22;

    /// <summary>
    /// Run CPU work to completion or the next VBlank edge. A crossing leaves
    /// uncharged CPU work in the caller's counter, even across many fields.
    /// </summary>
    public static bool RunUntilVBlank(SnesNtscCpuClock clock, ref int work)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (work < 0)
            throw new ArgumentOutOfRangeException(nameof(work));
        while (work > 0)
        {
            int count = System.Math.Min(work, UntilLineEnd(clock));
            work -= count;
            if (clock.AdvanceCpuWork(count).VBlankEdges != 0)
                return false;
        }
        return true;
    }

    private static int UntilLineEnd(SnesNtscCpuClock clock) =>
        clock.MasterCyclesPerLine - clock.HorizontalMasterCycles -
        (clock.HorizontalMasterCycles < clock.RefreshPosition ? 40 : 0);

    /// <summary>Consume the unused part of the current pass up to the next normal display edge.</summary>
    public static void WaitForVBlank(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        while (clock.AdvanceCpuWork(UntilLineEnd(clock)).VBlankEdges == 0)
        {
        }
    }

    /// <summary>Use the absolute NTSC VBlank phase to determine automatic-read completion.</summary>
    public static void BusyNmi(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        clock.AdvanceCpuWork(62 + 32);
        X2BlockedNmiWorkPlanner.Run(clock);
        clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles);
    }

    /// <summary>
    /// Mode zero with $09CE still posted. $2309 bypasses uploads and $202D
    /// bypasses sound. Supply the number of taken $259A automatic-read polls.
    /// </summary>
    public static void BusyNmi(SnesNtscCpuClock clock, int busyPolls)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (busyPolls < 0)
            throw new ArgumentOutOfRangeException(nameof(busyPolls));
        const int entry = 62 + 32 + 536; // CPU, vector and $2000..2024
        const int gated = 616 + 212;     // $22E0..233E and $2027..203A
        const int pads = 1068;           // $2596..25DB, valid ports, pulls and RTI
        clock.AdvanceCpuWork(checked(entry + gated + 66 * busyPolls + pads));
    }

    /// <summary>Ordinary mode zero, with optional fixed fills after a reset.</summary>
    public static void NormalNmi(SnesNtscCpuClock clock, ReadOnlySpan<ushort> uploads,
        ReadOnlySpan<byte> tiles, bool palette = false, bool fixedFills = false, X2NmiAudioState audio = default)
    {
        ArgumentNullException.ThrowIfNull(clock);
        clock.AdvanceCpuWork(62 + 32);
        X2NormalNmiWorkPlanner.Run(clock, uploads, tiles, fixedFillMask: fixedFills ? (byte) 7 : (byte) 0,
            palettePending: palette, audio: audio);
        clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles);
    }
}
