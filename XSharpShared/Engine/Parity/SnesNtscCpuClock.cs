using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Parity;

public readonly record struct SnesCpuClockAdvance(long ElapsedMasterCycles, long RefreshStalls, long VBlankEdges, long FieldEdges);

/// <summary>
/// Optional, device-independent SNES NTSC CPU-work clock with DRAM refresh.
/// Tracks physical scanline clocks, long dots and the odd-field short line.
/// NMI/IRQ, DMA/HDMA and coprocessor waits must be accounted for separately;
/// crossing VBlank reports an edge without inventing an interrupt duration.
/// This clock does not change engine pacing or the player's physics profile.
/// </summary>
[Serializable]
public sealed class SnesNtscCpuClock
{
    private byte cpuVersion;
    private bool interlaced;
    private bool refreshed;
    // A supplied beam and a relative counter do not establish the phase
    // of a device clocked asynchronously to the CPU.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool HasAbsoluteOrigin { get; private init; }

    public long MasterCycles
    {
        get; private set;
    }
    public int HorizontalMasterCycles
    {
        get; private set;
    }
    public int Scanline
    {
        get; private set;
    }
    public bool OddField
    {
        get; private set;
    }
    public int MasterCyclesPerLine => !interlaced && OddField && Scanline == 240 ? 1360 : 1364;
    public int LinesPerField => interlaced && !OddField ? 263 : 262;
    public int RefreshPosition => cpuVersion == 1 ? 530 : 538 - (int) ((MasterCycles - HorizontalMasterCycles) & 7);
    public int HorizontalDot => MasterCyclesPerLine == 1360 ? HorizontalMasterCycles >> 2 :
        (HorizontalMasterCycles - (HorizontalMasterCycles > 1292 ? 2 : 0) - (HorizontalMasterCycles > 1310 ? 2 : 0)) >> 2;

    /// <summary>Recover the beam at an absolute bus boundary. The counter must
    /// include stalls and start at even field zero, with interlace always off.
    /// A counter relative to a savestate or to the current task is insufficient.</summary>
    public static SnesNtscCpuClock FromNonInterlacedPowerOn(long masterCycles)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(masterCycles);
        const int line = 1364;
        const int field = 262 * line;
        int within = (int)(masterCycles % (2 * field - 4));
        bool odd = within >= field;
        if (odd)
        {
            within -= field;
            // Line 240 has 1,360 clocks on the odd field. Restore the
            // four missing clocks only once the next line has begun.
            if (within >= 241 * line - 4) within += 4;
        }
        return new(masterCycles, within % line, within / line, odd) { HasAbsoluteOrigin = true };
    }

    /// <summary>Initializes at a CPU instruction boundary, after any preceding refresh has finished.</summary>
    public SnesNtscCpuClock(long masterCycles = 0, int horizontalMasterCycles = 0, int scanline = 0,
        bool oddField = false, bool interlaced = false, byte cpuVersion = 2)
    {
        if (masterCycles < 0)
            throw new ArgumentOutOfRangeException(nameof(masterCycles));
        if (cpuVersion is not (1 or 2))
            throw new ArgumentOutOfRangeException(nameof(cpuVersion));
        this.cpuVersion = cpuVersion;
        this.interlaced = interlaced;
        MasterCycles = masterCycles;
        HorizontalMasterCycles = horizontalMasterCycles;
        Scanline = scanline;
        OddField = oddField;
        if (scanline < 0 || scanline >= LinesPerField)
            throw new ArgumentOutOfRangeException(nameof(scanline));
        if (horizontalMasterCycles < 0 || horizontalMasterCycles >= MasterCyclesPerLine)
            throw new ArgumentOutOfRangeException(nameof(horizontalMasterCycles));
        refreshed = horizontalMasterCycles >= RefreshPosition;
    }

    /// <summary>
    /// Advances uninterrupted intrinsic CPU work. Refresh adds five eight-clock
    /// stalls once per scanline; it does not consume the supplied CPU work.
    /// Display edges use the SNES games' normal 224-line mode (VBlank at 225).
    /// </summary>
    public SnesCpuClockAdvance AdvanceCpuWork(long intrinsicMasterCycles)
    {
        if (intrinsicMasterCycles < 0)
            throw new ArgumentOutOfRangeException(nameof(intrinsicMasterCycles));
        long start = MasterCycles, refreshes = 0, blanks = 0, fields = 0;
        while (intrinsicMasterCycles > 0)
        {
            int boundary = refreshed ? MasterCyclesPerLine : RefreshPosition;
            int distance = boundary - HorizontalMasterCycles;
            if (intrinsicMasterCycles < distance)
            {
                Move((int) intrinsicMasterCycles);
                break;
            }
            Move(distance);
            intrinsicMasterCycles -= distance;
            if (!refreshed)
            {
                refreshed = true;
                Move(40);
                refreshes++;
            }
            else
            {
                HorizontalMasterCycles = 0;
                Scanline++;
                if (Scanline == 225)
                    blanks++;
                if (Scanline == LinesPerField)
                {
                    Scanline = 0;
                    OddField = !OddField;
                    fields++;
                }
                refreshed = false;
            }
        }
        return new(MasterCycles - start, refreshes, blanks, fields);
    }

    private void Move(int cycles)
    {
        MasterCycles = checked(MasterCycles + cycles);
        HorizontalMasterCycles += cycles;
    }
}
