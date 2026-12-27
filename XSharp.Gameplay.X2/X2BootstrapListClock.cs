using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>End of the interrupting CPU instruction, before native vector entry.</summary>
public readonly record struct X2BootstrapInterrupt(long MasterCycles, bool ReplacedIdle);

/// <summary>
/// Continues the power-on clock through list $20 and list $2C, including the
/// producer's return, intervening $8100 polls and consumption of the first
/// upload. AdvanceSetup then consumes the second upload and continues until
/// the external diagnostic owns the CPU.
/// </summary>
public sealed class X2BootstrapListClock
{
    internal enum SetupPhase : byte { Clear, Wait, StartRise, Rise, Diagnostic }

    // $8100 through the resumed task, the $81DC or $81E4 wait, five empty
    // ordinary slots, and empty slot six returning to $80F8.
    private const int EmptyTail = 1236 + 134;
    internal const int Publish = X2OpeningListWorker.AdmitResume + X2OpeningListWorker.Publish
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

    internal const byte FirstSelector = 0x20;
    internal const byte SecondSelector = 0x2C;

    private readonly X2BootstrapReset reset;
    private readonly X2BootstrapControl boot;
    private readonly X2OpeningListRequest? first;
    private readonly X2OpeningListRequest? second;
    private X2GraphicsDecodeDispatcher? slot;
    private X2GraphicsDecodeClock? timing;
    private int published;

    private SetupPhase setup;

    internal ushort ValidationWord { get; private set; }
    internal byte? PendingList { get; private set; }

    /// <summary>Both lists have been posted. The final upload is consumed by AdvanceSetup.</summary>
    public bool Completed => published == 2;
    public X2BootstrapInterrupt? PendingGraphicsInterrupt => timing is { AwaitingNmi: true }
        ? new(reset.Clock.MasterCycles, timing.LastNmiReplacedIdle) : null;
    public bool AtDiagnostic => setup == SetupPhase.Diagnostic;
    public bool PalettePending { get; private set; }
    public byte FixedFillMask { get; private set; }

    public X2BootstrapListClock(X2BootstrapReset reset, X2OpeningListRequest first,
        X2OpeningListRequest second, ushort validationWord) : this(reset)
    {
        ValidateList(first, initial: true);
        ValidateList(second, initial: false);
        this.first = first;
        this.second = second;
        ValidationWord = validationWord;
    }

    internal X2BootstrapListClock(X2BootstrapReset reset)
    {
        ArgumentNullException.ThrowIfNull(reset);
        if (reset.Control is not { SlotState: 1, DisplaySignalPending: false } registered)
            throw new InvalidOperationException("Begin with the registered startup slot before its first NMI.");
        this.reset = reset;
        boot = registered;
    }

    private static void ValidateList(X2OpeningListRequest request, bool initial)
    {
        if (request.Resource != (initial ? 0x0F : 0x24) ||
            request.Source != (initial ? X2BootstrapControl.FirstSource : X2BootstrapControl.SecondSource) ||
            request.Compressed.IsEmpty || request.UploadBytes != request.Source.OutputSize)
            throw new ArgumentException("Expected the full startup transfer for this selector.", nameof(request));
    }

    internal void SupplyList(X2OpeningListRequest request, ushort validationWord)
    {
        if (PendingList == null)
            throw new InvalidOperationException("No startup list has been requested.");
        ValidateList(request, published == 0);
        if (published != 0 && validationWord != ValidationWord)
            throw new ArgumentException("Both startup lists use the same retained word.", nameof(validationWord));
        ValidationWord = validationWord;
        PendingList = null;
        Dispatch(request);
    }

    /// <summary>
    /// One physical pad sample. The active decoder can stop at the next
    /// interrupting instruction. Vector entry and the pad poll then belong
    /// to the following call, even in the middle of a copy.
    /// </summary>
    public void Advance(Keys sample)
    {
        if (Completed)
            throw new InvalidOperationException("The two startup uploads have already been posted.");

        if (PendingList != null)
            throw new InvalidOperationException("Supply the pending startup list before the next controller sample.");
        if (timing is { AwaitingNmi: true })
        {
            // Only slot six is running. The previous upload, if any, was
            // consumed before this list was dispatched.
            timing.ResumeInterrupt();
            boot.PostNmi(sample);
            RunWorker(timing);
            return;
        }

        if (boot.SlotState == 1)
            reset.BeginFirstPass(sample);
        else
            ServiceDisplay(sample);

        if (boot.UploadBytes != 0)
        {
            PublishUpload(restart: false);
            return;
        }

        // The requester, its wait and the empty ordinary slots all precede
        // $812B. None of this work depends on the compressed bytes.
        int admission = published == 0 ? X2OpeningListWorker.AdmitFresh : X2OpeningListWorker.AdmitResume;
        X2OpeningListWorker.ChargeDispatch(reset.Clock, admission + X2OpeningListWorker.Start);
        if ((published == 0 ? first : second) is { } request)
            Dispatch(request);
        else
            PendingList = published == 0 ? FirstSelector : SecondSelector;
    }

    private void Dispatch(X2OpeningListRequest request)
    {
        if (!boot.GraphicsRunning || request.Source != boot.GraphicsSource ||
            request.Resource != boot.GraphicsResource)
            throw new InvalidOperationException("Unexpected startup list descriptor.");
        slot = new X2GraphicsDecodeDispatcher();
        slot.Register(request.Source, request.Compressed.Span, validationWord: ValidationWord);
        slot.PostDisplaySignal();
        timing = new X2GraphicsDecodeClock(reset.Clock, slot);
        timing.Dispatch();
        RunWorker(timing);
    }

    private void RunWorker(X2GraphicsDecodeClock timing)
    {
        while (!timing.RunToInterrupt())
        {
            if (slot!.State == X2GraphicsSlotState.Inactive)
            {
                // $8125 consumes a post after the last BIT. A later post,
                // including one after STZ itself, admits the requester now.
                boot.CompleteGraphics(boot.GraphicsResource!.Value, slot.DisplaySignalPending);
                if (slot.DisplaySignalPending)
                {
                    if (!boot.TryRunPass() || boot.UploadBytes == 0)
                        throw new InvalidOperationException("Expected the retired requester to publish.");
                    PublishUpload(restart: true);
                }
                return;
            }

            if (slot.State != X2GraphicsSlotState.Suspended || !slot.DisplaySignalPending)
                throw new InvalidOperationException("Expected the slot-six suspension to preserve the post.");
            boot.YieldGraphics();
            if (!boot.TryRunPass())
                throw new InvalidOperationException("Expected an admitted requester after the yield.");
            X2OpeningListWorker.ChargeDispatch(reset.Clock, X2OpeningListWorker.Retry);
            timing.Dispatch();
        }
    }

    private void PublishUpload(bool restart)
    {
        X2OpeningListWorker.ChargeDispatch(reset.Clock, (restart ? 82 : 0) + Publish);
        slot = null;
        timing = null;
        published++;
    }

    /// <summary>Advance one subsequent display, stopping before the diagnostic at $CE5B.</summary>
    public void AdvanceSetup(Keys sample)
    {
        if (!Completed || AtDiagnostic)
            throw new InvalidOperationException("Display setup runs between list publication and the diagnostic.");

        ServiceDisplay(sample);
        int cycles = SetupWork(boot, ref setup, out bool palette, out byte fills);
        PalettePending = palette;
        FixedFillMask = fills;
        X2OpeningListWorker.ChargeDispatch(reset.Clock, cycles);
    }

    internal static int SetupWork(X2BootstrapControl boot, ref SetupPhase setup, out bool palette, out byte fills)
    {
        palette = false;
        fills = 0;
        int cycles = X2OpeningListWorker.AdmitResume;
        switch (setup)
        {
            case SetupPhase.Clear:
                cycles += PrepareDisplay;
                palette = true;
                fills = 7;
                setup = SetupPhase.Wait;
                break;
            case SetupPhase.Wait:
                cycles += 360; // Separate $81FE JSR $815F after $86CD.
                setup = SetupPhase.StartRise;
                break;
            case SetupPhase.StartRise:
                cycles += StartRise + RiseStep;
                palette = true;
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

        return setup == SetupPhase.Diagnostic ? cycles : cycles + EmptyTail;
    }

    private void ServiceDisplay(Keys sample)
    {
        SnesNtscCpuClock clock = reset.Clock;
        // Preserve any interrupt already in flight at the last $8128 jump.
        int afterReturn = timing?.WaitAfterRelease() ?? WaitForDisplay(clock);
        timing = null;
        slot = null;
        clock.AdvanceCpuWork(62 + 32);
        X2NormalNmiWorkPlanner.Run(clock, boot.UploadBytes == 0 ? [] : [boot.UploadBytes], [],
            fixedFillMask: FixedFillMask, palettePending: PalettePending);
        clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles + afterReturn);
        PalettePending = false;
        FixedFillMask = 0;
        boot.PostNmi(sample);
        if (!boot.TryRunPass())
            throw new InvalidOperationException("Expected slot zero to resume after display service.");
    }

    internal const int DisplayPollSetup = 82; // $80F8..80FE

    internal static int WaitForDisplay(SnesNtscCpuClock clock)
    {
        X2OpeningListWorker.ChargeDispatch(clock, DisplayPollSetup);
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
