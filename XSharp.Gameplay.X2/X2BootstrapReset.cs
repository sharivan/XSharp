using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Device-free X2 USA reset scheduling for a BSNESv115+ NTSC power-on.
/// Tracks the descending clear and first task admission without materializing
/// uninitialized memory. The host supplies the high-WRAM header comparison.
/// </summary>
public sealed class X2BootstrapReset
{
    private readonly bool? headerMatches;

    public X2BootstrapReset(bool headerMatches) => this.headerMatches = headerMatches;
    internal X2BootstrapReset() { }

    // Intrinsic master clocks. Each backwards loop has a six-clock saving on
    // its final untaken branch. DRAM refresh is charged by the shared clock.
    private const int ResetEntry = 22 * 6 + 54; // BizHawk 2.11 reset and emulation-mode vector
    private const int Setup = 250 + 540; // $8000..8012 and initial register writes
    private const int ByteCopy = 62 + 46 + 335 * 116 - 6 + 66; // $8016 and $CE41
    private const int WordCopy = 188 + 751 * 144 - 6; // $801A..8034
    private const int Stubs = 104 + 12 * 106 - 6 + 46; // $8036..8049
    // Nine records, 61 destinations, 14 second writes. The last term includes
    // the terminator and the $807A..807C width/index setup.
    private const int Registers = 9 * 274 + 61 * 250 + 14 * 84 + 106;
    private const int ClearStart = ResetEntry + Setup + ByteCopy + WordCopy + Stubs + Registers;
    private const int ClearEnd = 0x1FDE;
    private const int ClearLoop = 38 + 14 + 14 + 22; // $807F..8083
    private const int AfterClear = ClearStart + ClearEnd / 2 * ClearLoop - 6;
    private const int StackTops = 90 + 7 * 210 - 6;
    private const int PollStart = AfterClear + StackTops + 364 + 666 + 110 + 24 + 82;
    private const int Poll = 32 + 22; // $8100 LDA and taken BEQ
    private int intrinsic;

    public SnesNtscCpuClock Clock { get; } = new();
    public X2BootstrapControl? Control { get; private set; }

    /// <summary>Intrinsic clocks into the 54-clock $8100 poll at the first enabled display edge.</summary>
    public int? FirstPollPhase => Control == null ? null : (intrinsic - PollStart) % Poll;

    /// <summary>Absolute clock after interrupt entry and the relocated JML, before the first handler.</summary>
    public long? FirstNmiEntry { get; private set; }

    /// <summary>Lowest cleared byte, or $1FDE before any word store has finished.</summary>
    public int FirstClearedAddress => ClearEnd - 2 * System.Math.Clamp(
        (intrinsic - ClearStart + ClearLoop - 38) / ClearLoop, 0, ClearEnd / 2);

    /// <summary>Advance through the next display edge. No controller read occurs during reset.</summary>
    public void AdvanceToDisplay()
    {
        if (Control != null || Clock.HorizontalMasterCycles != 0)
            throw new InvalidOperationException("The reset clock must own execution until task registration.");

        SnesCpuClockAdvance step;
        do
        {
            // Starting at H=0, the clock inserts the one 40-clock refresh itself.
            int work = Clock.MasterCyclesPerLine - 40;
            step = Clock.AdvanceCpuWork(work);
            intrinsic += work;
        }
        while (step.VBlankEdges == 0);

        if (intrinsic >= PollStart)
            Control = headerMatches is bool known ? new X2BootstrapControl(known) : new X2BootstrapControl();
    }

    /// <summary>
    /// Service the first normal NMI. The returned clock is ready for the first
    /// X2BootstrapGraphics.Advance, which charges the slot-zero pass and dispatch.
    /// </summary>
    public void BeginFirstPass(Keys sample)
    {
        if (Control is not { SlotState: 1, DisplaySignalPending: false } boot)
            throw new InvalidOperationException("The registered task must be waiting for its first interrupt.");

        int phase = FirstPollPhase!.Value;
        // NMI becomes pending during the taken BEQ, before its final idle cycle.
        // The already-taken branch resumes at $8100 following RTI.
        if (phase < 32 || phase > Poll - 6 - 6)
            throw new InvalidOperationException("Unexpected first interrupt position in the startup poll.");
        Clock.AdvanceCpuWork(Poll - phase + 62 + 32); // branch remainder, vector and JML
        FirstNmiEntry = Clock.MasterCycles;
        X2NormalNmiWorkPlanner.Run(Clock, [], []);
        Clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles);
        boot.PostNmi(sample);
        boot.TryRunPass();
    }
}
