using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Continues the power-on clock through list $20 and list $2C, including the
/// producer's return, intervening $8100 polls and consumption of the first
/// upload. AdvanceSetup then consumes the second upload and continues until
/// the external diagnostic owns the CPU.
/// </summary>
public sealed class X2BootstrapListClock
{
    private enum SetupPhase : byte { Clear, Wait, StartRise, Rise, Diagnostic }

    // $8100 through the resumed task, the $81DC or $81E4 wait, five empty
    // ordinary slots, and empty slot six returning to $80F8.
    private const int EmptyTail = 1236 + 134;
    private const int Publish = X2OpeningListWorker.AdmitResume + X2OpeningListWorker.Publish
        + 360 + EmptyTail;

    // $01:8011..806D. Record includes the six-clock saving on the last word.
    private const int Palette = 16 + 62 + 424 + 248; // LDY, JSL, prologue and terminator
    private const int Record = 548;
    private const int Word = 56 + 46 + 4 * 14 + 54 + 22;
    private const int PrepareDisplay = Palette + 2 * Record + (16 + 64) * Word
        + 2 * (16 + 46 + X2OpeningWorkClock.Setup) + 16 + 24 + X2OpeningWorkClock.Refresh;
    private const int StartRise = 30 + 16 + 22 + Palette + Record + 32 * Word
        + 46 + 16 + 16 + 46; // NTSC $8201..822A and $CE54..CE58
    internal const int RiseStep = 22 + 24 + 16 + 16 + 14 + 24 + 16 + 16 + 22 + 24 + 14
        + 46 + 304; // $85FD..8613 with $816B
    internal const int RiseReturn = 22 + 24 + 16 + 22 + 42; // $85FD..8603 to $8618

    private readonly X2BootstrapReset reset;
    private readonly X2BootstrapControl boot;
    private readonly X2OpeningListRequest first;
    private readonly X2OpeningListRequest second;
    private readonly ushort validationWord;
    private X2BootstrapGraphics? worker;
    private int published;

    private SetupPhase setup;

    /// <summary>Both lists have been posted. The final upload is consumed by AdvanceSetup.</summary>
    public bool Completed => published == 2;
    public bool AtDiagnostic => setup == SetupPhase.Diagnostic;
    public bool PalettePending { get; private set; }
    public byte FixedFillMask { get; private set; }

    public X2BootstrapListClock(X2BootstrapReset reset, X2OpeningListRequest first,
        X2OpeningListRequest second, ushort validationWord)
    {
        ArgumentNullException.ThrowIfNull(reset);
        if (reset.Control is not { SlotState: 1, DisplaySignalPending: false } registered)
            throw new InvalidOperationException("Begin with the registered startup slot before its first NMI.");
        if (first.Resource != 0x0F || second.Resource != 0x24 ||
            first.Source != X2BootstrapControl.FirstSource || second.Source != X2BootstrapControl.SecondSource ||
            first.Compressed.IsEmpty || second.Compressed.IsEmpty ||
            first.UploadBytes != first.Source.OutputSize || second.UploadBytes != second.Source.OutputSize)
            throw new ArgumentException("Expected the two full-resource startup transfers.");
        this.reset = reset;
        boot = registered;
        this.first = first;
        this.second = second;
        this.validationWord = validationWord;
    }

    /// <summary>
    /// One physical input. No captured timings or graphics-completion flags are used.
    /// The worker's scheduling granularity is a decoder step.
    /// </summary>
    public void Advance(Keys sample)
    {
        if (Completed)
            throw new InvalidOperationException("The two startup uploads have already been posted.");

        SnesNtscCpuClock clock = reset.Clock;
        if (boot.SlotState == 1)
            reset.BeginFirstPass(sample);
        else
            ServiceDisplay(sample);

        if (boot.UploadBytes != 0)
        {
            X2OpeningListWorker.ChargeDispatch(clock, Publish);
            published++;
            return;
        }

        if (worker == null)
        {
            var request = published == 0 ? first : second;
            if (request.Source != boot.GraphicsSource || request.Resource != boot.GraphicsResource)
                throw new InvalidOperationException("Unexpected startup list descriptor.");
            worker = new X2BootstrapGraphics(boot, request.Compressed.Span, validationWord);
        }
        if (worker.Advance(clock))
            worker = null;
    }

    /// <summary>Advance one subsequent display, stopping before the diagnostic at $CE5B.</summary>
    public void AdvanceSetup(Keys sample)
    {
        if (!Completed || AtDiagnostic)
            throw new InvalidOperationException("Display setup runs between list publication and the diagnostic.");

        ServiceDisplay(sample);
        int cycles = X2OpeningListWorker.AdmitResume;
        switch (setup)
        {
            case SetupPhase.Clear:
                cycles += PrepareDisplay;
                PalettePending = true;
                FixedFillMask = 7;
                setup = SetupPhase.Wait;
                break;
            case SetupPhase.Wait:
                cycles += 360; // Separate $81FE JSR $815F after $86CD.
                setup = SetupPhase.StartRise;
                break;
            case SetupPhase.StartRise:
                cycles += StartRise + RiseStep;
                PalettePending = true;
                setup = SetupPhase.Rise;
                break;
            case SetupPhase.Rise:
                cycles += 22; // $8616 BRA after the preceding delay
                if (boot.Service == X2BootstrapService.Diagnostic)
                {
                    cycles += RiseReturn;
                    setup = SetupPhase.Diagnostic;
                }
                else
                    cycles += RiseStep + (boot.Brightness == 15 ? 10 : 0); // $860C clamp
                break;
        }

        if (!AtDiagnostic)
            cycles += EmptyTail;
        X2OpeningListWorker.ChargeDispatch(reset.Clock, cycles);
    }

    private void ServiceDisplay(Keys sample)
    {
        SnesNtscCpuClock clock = reset.Clock;
        // A continuing worker has already crossed VBlank. A retired one
        // returned to the poll, as did the preceding upload publication.
        int afterReturn = worker == null ? WaitForDisplay(clock) : 0;
        clock.AdvanceCpuWork(62 + 32);
        X2NormalNmiWorkPlanner.Run(clock, boot.UploadBytes == 0 ? [] : [boot.UploadBytes], [],
            fixedFillMask: FixedFillMask, palettePending: PalettePending);
        clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles + afterReturn);
        PalettePending = false;
        FixedFillMask = 0;
        boot.PostNmi(sample);
        if (worker == null && !boot.TryRunPass())
            throw new InvalidOperationException("Expected slot zero to resume after display service.");
    }

    internal static int WaitForDisplay(SnesNtscCpuClock clock)
    {
        X2OpeningListWorker.ChargeDispatch(clock, 82); // $80F8..80FE
        // Stop at the edge and recover the poll phase from intrinsic work.
        // This skips whole iterations without counting refresh as CPU time.
        int field = clock.LinesPerField * 1364;
        int remaining = field;
        if (X2OpeningWorkClock.RunUntilVBlank(clock, ref remaining))
            throw new InvalidOperationException("The display poll did not reach VBlank.");
        const int load = 32, period = load + 22;
        int phase = (field - remaining) % period;

        // NMI becomes visible at H=6. Sampling precedes the load's final
        // eight-clock read or the taken branch's final six-clock idle.
        if (phase <= load - 6 - 8)
        {
            clock.AdvanceCpuWork(load - phase);
            return 22; // Taken BEQ follows RTI after the interrupted load.
        }
        if (phase <= period - 6 - 6)
        {
            clock.AdvanceCpuWork(period - phase);
            return 0;
        }
        clock.AdvanceCpuWork(period + load - phase); // Interrupt after the next LDA.
        return 22;
    }
}
