using XSharp.Engine;
using XSharp.Engine.Parity;
using SetupPhase = XSharp.Gameplay.X2.X2BootstrapListClock.SetupPhase;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA NTSC power-on through admission at $CE5B. Each call consumes
/// one physical input row. Startup list work is bounded across both
/// validation branches and every DMA alignment. The exact interrupting
/// instructions and master-clock phase still require X2BootstrapEntry.
/// </summary>
public sealed class X2BootstrapDisplayControl
{
    private readonly X2BootstrapReset reset;
    private SetupPhase setup;
    private int workerAdmissions;

    public X2BootstrapControl? Control => reset.Control;
    public int FirstClearedAddress => reset.FirstClearedAddress;
    public bool PalettePending { get; private set; }
    public byte FixedFillMask { get; private set; }
    public bool AtDiagnostic => setup == SetupPhase.Diagnostic;

    public X2BootstrapDisplayControl() : this(new X2BootstrapReset()) { }

    internal X2BootstrapDisplayControl(X2BootstrapReset reset)
    {
        ArgumentNullException.ThrowIfNull(reset);
        if (reset.Control is { SlotState: not 1 })
            throw new InvalidOperationException("Start before the first slot-zero admission.");
        this.reset = reset;
    }

    /// <summary>
    /// Reset consumes rows without sampling the controller. On reaching
    /// the diagnostic the current display post still belongs to slot zero.
    /// </summary>
    public void Advance(Keys sample)
    {
        if (AtDiagnostic)
            throw new InvalidOperationException("The diagnostic owns the current pass.");
        if (Control is not { } boot)
        {
            reset.AdvanceToDisplay();
            return;
        }

        ushort upload = boot.UploadBytes;
        bool fresh = boot.SlotState == 1;
        if (fresh)
            reset.BeginFirstPass(sample);
        else
        {
            boot.PostNmi(sample);
            if (boot.GraphicsRunning)
                boot.YieldGraphics(); // The bounds guarantee another $8186 poll.
            if (!boot.TryRunPass())
                throw new InvalidOperationException("Expected an ordinary startup pass.");
        }

        if (boot.GraphicsResource is byte resource)
        {
            if (workerAdmissions == 0)
                workerAdmissions = X2BootstrapListWork.For(resource).Admissions(fresh, upload);
            if (--workerAdmissions == 0)
                boot.CompleteGraphics(resource);
            return;
        }

        // Publication and the later setup visits each fit within a field.
        // Service the old queues before exposing any new requests.
        bool palette = false;
        byte fills = 0;
        int work = boot.UploadBytes != 0 ? X2BootstrapListClock.Publish
            : X2BootstrapListClock.SetupWork(boot, ref setup, out palette, out fills);
        X2BootstrapListWork.RequireSinglePass(upload, PalettePending, FixedFillMask, work);
        PalettePending = palette;
        FixedFillMask = fills;
    }
}

/// <summary>Uninterrupted $B25E work and the number of $B2F7 comparisons.</summary>
internal readonly record struct X2BootstrapListWork(int UninterruptedCycles, int BackReferences)
{
    // Physical line 225 to line 225, subtracting one DRAM refresh per line.
    private const int LongField = 262 * (1364 - 40);
    private const int ShortField = LongField - 4;
    private const int PollAllowance = 32 + 22 + 22; // $8100 poll and possible BEQ after RTI.
    private const int Release = 268 + 56; // $B342 to $8125 and the jump at $8128.
    private const int Retry = 364 + X2OpeningListWorker.Retry + 360
        - X2GraphicsDecodeCpuTask.UninterruptedCheckpointPollMasterCycles;

    // Count metadata from docs/parity/native-resource-streams/x2.json.
    // No literal, source offset within a copy, or decoded byte is needed.
    internal static X2BootstrapListWork For(byte resource) => resource switch
    {
        0x0F => Measure(X2BootstrapControl.FirstSource, 126, 497, 506, 60, finalCopy: false),
        0x24 => Measure(X2BootstrapControl.SecondSource, 87, 497, 199, 25, finalCopy: true),
        _ => throw new ArgumentOutOfRangeException(nameof(resource))
    };

    internal static X2BootstrapListWork Measure(X2CompressedGraphicsResource source, int groups,
        int literals, int copies, int pairedPolls, bool finalCopy)
    {
        int input = groups + literals + 2 * copies;
        if ((source.SourceAddress & 0xFFFF) + input >= 0x10000)
            throw new NotSupportedException("Startup work assumes no source bank crossing.");

        // Sum X2GraphicsDecodeCpuTask.Resume across groups. A copy in
        // position eight can create an empty checkpoint before the next
        // group. A terminal copy has no following checkpoint.
        int partial = copies - pairedPolls - (finalCopy ? 1 : 0);
        int literalEnds = groups - 1 - pairedPolls;
        int work = X2GraphicsDecodeCpuTask.StartupMasterCycles
            + 338 * groups + 228 * partial + 382 * pairedPolls
            + 410 * literals + 1190 * copies + 164 * (source.OutputSize - literals)
            + 142 * literalEnds + (finalCopy ? -52 : 6);
        return new(work, copies);
    }

    internal int Admissions(bool fresh, ushort upload)
    {
        var initial = NmiBounds(upload);
        var retry = NmiBounds(0);
        int admit = fresh ? X2OpeningListWorker.AdmitFresh : X2OpeningListWorker.AdmitResume;
        int total = admit + X2OpeningListWorker.Start + 310 + UninterruptedCycles + Release;
        // An equal retained word saves eight clocks at every copy. The
        // unknown poll phase and DMA divider can only widen the interval.
        int earliest = total - 8 * BackReferences + initial.Min;
        int latest = total + initial.Max + PollAllowance;

        // At most seven literals and a 63-byte copy before a checkpoint.
        // Reserve two full checkpoints to cover an interrupt recognized
        // after BIT plus the complete next checkpoint and release.
        const int longestStep = 338 + 7 * 410 + 1190 + 63 * 164;
        for (int passes = 1; ; passes++)
        {
            earliest -= LongField;
            latest -= ShortField;
            if (latest < -X2BootstrapListClock.DisplayPollSetup)
                return passes;
            if (earliest <= 2 * longestStep + Release)
                throw new NotSupportedException("The final graphics poll requires instruction timing.");

            // The interrupted decoder instruction is already in total.
            // Replacing an implied idle can add two clocks to this NMI.
            earliest += Retry + retry.Min;
            latest += Retry + retry.Max + 2;
        }
    }

    internal static void RequireSinglePass(ushort upload, bool palette, byte fills, int work)
    {
        int latest = PollAllowance + NmiBounds(upload, palette, fills).Max + work;
        if (latest + X2BootstrapListClock.DisplayPollSetup >= ShortField)
            throw new NotSupportedException("Display setup requires instruction timing.");
    }

    private static (int Min, int Max) NmiBounds(ushort upload, bool palette = false, byte fills = 0)
    {
        // DMA observes only the low three master-clock bits. Probe every
        // even alignment. Refresh preserves those bits and is accounted
        // for in the field capacities, outside CPU and DMA work.
        int min = int.MaxValue, max = 0;
        for (int phase = 0; phase < 8; phase += 2)
        {
            var handler = X2NormalNmiWorkPlanner.Run(new SnesNtscCpuClock(phase, phase),
                upload == 0 ? [] : [upload], [], fixedFillMask: fills, palettePending: palette);
            int cycles = checked((int) (62 + 32 + handler.CpuMasterCycles + handler.DmaMasterCycles
                + X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles));
            min = System.Math.Min(min, cycles);
            max = System.Math.Max(max, cycles);
        }
        return (min, max);
    }
}
