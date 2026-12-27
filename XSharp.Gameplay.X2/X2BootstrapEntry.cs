using XSharp.Engine;
using XSharp.Engine.Parity;
using Resume = XSharp.Gameplay.X2.X2BootstrapControl.Resume;

namespace XSharp.Gameplay.X2;

/// <summary>The next required input or terminal boundary of the X2 USA cold clock.</summary>
public enum X2BootstrapStop : byte
{
    ResetDisplay, StartupLists, Field, Diagnostic, ReadMarker, RecheckMarker,
    Header, CommandReady, PortComparison, Opening, Transferred, UnsupportedMarker, ClockChanged,
    ListRequest, MaskedDisplay, DiagnosticCommand, DiagnosticRegisters
}

/// <summary>
/// The jump at $835C enters $8815 in the same slot-zero pass. The opening
/// receives the live absolute clock, pad and counters. Pending commands
/// are ordered from the oldest unsent command to the newest.
/// </summary>
public sealed class X2BootstrapOpening
{
    private int claimed;
    public SnesNtscCpuClock Clock { get; }
    public X2BootstrapControl Control { get; }
    public ushort ValidationWord { get; }
    public ReadOnlyMemory<byte> PendingCommands { get; }

    internal X2BootstrapOpening(SnesNtscCpuClock clock, X2BootstrapControl control,
        ushort validationWord, ReadOnlyMemory<byte> pendingCommands)
    {
        if (!control.OpeningReady || !control.DisplaySignalPending || !control.HeaderKnown ||
            control.GraphicsRunning || control.UploadBytes != 0)
            throw new InvalidOperationException("Expected a posted, admitted opening handoff.");
        Clock = clock;
        Control = control;
        ValidationWord = validationWord;
        PendingCommands = pendingCommands;
    }

    internal void Claim()
    {
        if (Interlocked.Exchange(ref claimed, 1) != 0)
            throw new InvalidOperationException("The opening has already claimed this pass.");
    }
}

/// <summary>
/// Optional X2 USA cold path from the NTSC power-on origin to $8815.
/// Inspect Stop before supplying work. No movie index, device echo,
/// retained byte or elapsed external service time is inferred. The host
/// may advance Clock and Control only at Diagnostic, DiagnosticCommand
/// or DiagnosticRegisters when taking over the rest of the service.
/// </summary>
public sealed class X2BootstrapEntry : IX2PortTransferOwner
{
    private readonly X2BootstrapReset reset = new();
    private X2BootstrapListClock? lists;
    private X2BootstrapColdClock? cold;
    private long expectedClock;
    private bool markerSupplied;
    private bool unsupportedMarker;
    private bool transferred;

    public SnesNtscCpuClock Clock => reset.Clock;
    public X2BootstrapControl? Control => reset.Control;
    public X2BootstrapDiagnosticClock? DiagnosticClock { get; private set; }
    public int FirstClearedAddress => reset.FirstClearedAddress;
    public int? FirstPollPhase => reset.FirstPollPhase;
    public long? FirstNmiEntry => reset.FirstNmiEntry;
    /// <summary>List selector at the pending $812B dispatch. Control describes the resource.</summary>
    public byte? PendingList => Stop == X2BootstrapStop.ListRequest ? lists!.PendingList : null;
    /// <summary>CPU instruction that accepted the next display while a startup worker was running.</summary>
    public X2BootstrapInterrupt? PendingGraphicsInterrupt =>
        Stop == X2BootstrapStop.Field ? lists?.PendingGraphicsInterrupt : null;
    public X2PortComparison? PortComparison =>
        Stop == X2BootstrapStop.PortComparison ? cold!.PortComparison : null;
    public X2PortTransferPoll? PortPoll => Stop == X2BootstrapStop.PortComparison ? cold!.PortPoll : null;
    public byte? PendingCommand => Stop == X2BootstrapStop.CommandReady ? cold!.PendingCommand : null;

    public X2BootstrapStop Stop
    {
        get
        {
            if (transferred)
                return X2BootstrapStop.Transferred;
            if (unsupportedMarker)
                return X2BootstrapStop.UnsupportedMarker;
            if (lists is { AtDiagnostic: true } && cold == null)
            {
                if (DiagnosticClock == null)
                    return X2BootstrapStop.Diagnostic;
                if (DiagnosticClock.PendingCommand.HasValue)
                    return X2BootstrapStop.DiagnosticCommand;
                if (DiagnosticClock.PendingRegisters)
                    return X2BootstrapStop.DiagnosticRegisters;
                if (Clock.MasterCycles != expectedClock)
                    return X2BootstrapStop.ClockChanged;
                return DiagnosticClock.Masked ? X2BootstrapStop.MaskedDisplay : X2BootstrapStop.Field;
            }
            if (Clock.MasterCycles != expectedClock)
                return X2BootstrapStop.ClockChanged;
            if (Control == null)
                return X2BootstrapStop.ResetDisplay;
            if (lists == null)
                return X2BootstrapStop.StartupLists;
            if (lists.PendingList.HasValue)
                return X2BootstrapStop.ListRequest;
            if (cold == null)
                return X2BootstrapStop.Field;
            if (cold.Boundary == X2BootstrapBoundary.Opening)
                return X2BootstrapStop.Opening;
            if (cold.Boundary == X2BootstrapBoundary.Port)
                return X2BootstrapStop.PortComparison;
            if (!markerSupplied && cold.WillResume(Resume.ReadMarker))
                return X2BootstrapStop.ReadMarker;
            if (!markerSupplied && cold.WillResume(Resume.CheckTransfers))
                return X2BootstrapStop.RecheckMarker;
            if (!Control.HeaderKnown && cold.WillResume(Resume.CheckHeader))
                return X2BootstrapStop.Header;
            return cold.PendingCommand.HasValue ? X2BootstrapStop.CommandReady : X2BootstrapStop.Field;
        }
    }

    /// <summary>Advance to a display edge while reset has not polled the pad.</summary>
    public void AdvanceReset()
    {
        Require(X2BootstrapStop.ResetDisplay);
        reset.AdvanceToDisplay();
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>Use the opening's list reader with the bootstrap list selectors in request order.</summary>
    public void SupplyLists(Func<byte, X2OpeningListRequest> readList, ushort validationWord)
    {
        Require(X2BootstrapStop.StartupLists);
        ArgumentNullException.ThrowIfNull(readList);
        SupplyLists(readList(X2BootstrapListClock.FirstSelector), readList(X2BootstrapListClock.SecondSelector),
            validationWord);
    }

    /// <summary>Bind $20 and $2C together, including the retained $7F:D000 word.</summary>
    public void SupplyLists(X2OpeningListRequest first, X2OpeningListRequest second, ushort validationWord)
    {
        Require(X2BootstrapStop.StartupLists);
        lists = new X2BootstrapListClock(reset, first, second, validationWord);
    }

    /// <summary>
    /// Start with deferred list bodies. Consume the first normal NMI and
    /// pad poll, then stop at $812B for PendingList.
    /// </summary>
    public void BeginLists(Keys sample)
    {
        Require(X2BootstrapStop.StartupLists);
        lists = new X2BootstrapListClock(reset);
        lists.Advance(sample);
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>
    /// Continue the pending dispatch with no further poll. Both requests
    /// must use the same retained $7F:D000 word.
    /// </summary>
    public void SupplyList(X2OpeningListRequest request, ushort validationWord)
    {
        Require(X2BootstrapStop.ListRequest);
        lists!.SupplyList(request, validationWord);
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>
    /// Opt into the ordinary diagnostic with immediate, faithful readback
    /// of local writes. No new pad sample is consumed at $CE5B. The second
    /// controller's B state comes from the same poll as the current pad.
    /// </summary>
    public void BeginDiagnosticReadback(bool secondPadBHeld)
    {
        Require(X2BootstrapStop.Diagnostic);
        if (Clock.MasterCycles != expectedClock)
            throw new InvalidOperationException("The external diagnostic has already advanced the clock.");
        if (secondPadBHeld)
            throw new NotSupportedException("The detailed diagnostic requires its own label and wait services.");
        DiagnosticClock = new X2BootstrapDiagnosticClock(Clock, Control!);
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>Consume one physical display interval without polling either controller.</summary>
    public void AdvanceMaskedDisplay()
    {
        Require(X2BootstrapStop.MaskedDisplay);
        DiagnosticClock!.AdvanceRam();
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>
    /// At DiagnosticCommand supply the pending command, all $7F5E reads
    /// in order and the comparison outcome. At DiagnosticRegisters supply
    /// a null command, no status reads and the repeated register result.
    /// Only complete, matching checks that finish before the next display
    /// poll are supported. False leaves the host at the original stop.
    /// </summary>
    public bool TryAdvanceDiagnosticCheck(byte? command, ReadOnlySpan<byte> statusReads, bool? matched)
    {
        if (Stop is not (X2BootstrapStop.DiagnosticCommand or X2BootstrapStop.DiagnosticRegisters))
            throw new InvalidOperationException($"Bootstrap requires {Stop}.");
        if (Clock.MasterCycles != expectedClock ||
            Control is not { Service: X2BootstrapService.Diagnostic, DisplaySignalPending: true })
            throw new InvalidOperationException("Expected the original diagnostic pass and clock.");
        if (!DiagnosticClock!.TryAdvanceCheck(command, statusReads, matched))
            return false;
        expectedClock = Clock.MasterCycles;
        return true;
    }

    /// <summary>
    /// The host must account for the external service, any yields and all
    /// elapsed work on the same clock. Return at $CE63 in an active pass.
    /// Without that information the clock stays stopped at the diagnostic.
    /// </summary>
    public void ResumeDiagnostic()
    {
        if (Stop is not (X2BootstrapStop.Diagnostic or X2BootstrapStop.DiagnosticCommand or X2BootstrapStop.DiagnosticRegisters))
            throw new InvalidOperationException($"Bootstrap requires {Stop}.");
        if (Clock.MasterCycles <= expectedClock ||
            Control is not { Service: X2BootstrapService.Diagnostic, DisplaySignalPending: true } boot)
            throw new InvalidOperationException("Expected the external return in a live pass on this clock.");
        EnterCold(boot);
    }

    private void EnterCold(X2BootstrapControl boot)
    {
        if (boot.ColdMarker != 0)
        {
            unsupportedMarker = true;
            return;
        }
        cold = new X2BootstrapColdClock(boot, Clock, header: null);
        DiagnosticClock = null;
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>
    /// Supply $7E:FFFF separately before the admissions reaching $822D and
    /// $8246. The cold clock stops before either alternate path is run.
    /// </summary>
    public void SupplyMarker(byte value)
    {
        if (Stop is not (X2BootstrapStop.ReadMarker or X2BootstrapStop.RecheckMarker))
            throw new InvalidOperationException("No retained marker read is due.");
        Control!.ColdMarker = value;
        unsupportedMarker = value != 0;
        markerSupplied = true;
    }

    /// <summary>Supply the $828E comparison count and resulting $82B9 setting.</summary>
    public void SupplyHeader(int differences, byte settingCommand)
    {
        Require(X2BootstrapStop.Header);
        cold!.SupplyHeader(differences, settingCommand);
    }

    /// <summary>Consume exactly one pad poll. Readiness is required only at CommandReady.</summary>
    public void AdvanceField(Keys sample, bool? commandReady = null)
    {
        Require(commandReady.HasValue ? X2BootstrapStop.CommandReady : X2BootstrapStop.Field);
        if (cold != null)
            cold.AdvanceField(sample, commandReady);
        else if (DiagnosticClock != null)
        {
            if (DiagnosticClock.AdvanceField(sample))
                EnterCold(Control!);
        }
        else if (lists!.Completed)
            lists.AdvanceSetup(sample);
        else
            lists.Advance(sample);
        markerSupplied = false;
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>Supply the current comparison, stopping again for any subsequent comparison.</summary>
    public void AdvancePort(bool acknowledged)
    {
        Require(X2BootstrapStop.PortComparison);
        cold!.AdvancePort(acknowledged);
        expectedClock = Clock.MasterCycles;
    }

    /// <summary>Transfer the admitted pass once, without advancing time or sampling again.</summary>
    public X2BootstrapOpening TakeOpening()
    {
        Require(X2BootstrapStop.Opening);
        if (cold!.PalettePending || cold.FixedFillsPending || !cold.PendingTiles.IsEmpty)
            throw new InvalidOperationException("Unexpected outstanding display work at the opening jump.");
        var handoff = new X2BootstrapOpening(Clock, Control!, lists!.ValidationWord, cold.SnapshotCommands());
        transferred = true;
        return handoff;
    }

    private void Require(X2BootstrapStop expected)
    {
        if (Stop != expected)
            throw new InvalidOperationException($"Bootstrap requires {Stop}.");
    }
}
