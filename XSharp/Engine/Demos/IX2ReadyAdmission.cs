namespace XSharp.Engine.Demos;

/// <summary>The optional X2 gameplay module owns the hardware clock for
/// a supported stage entrance. The first post includes the interrupt that
/// releases the blocked transfer. Subsequent visits each consume one input.</summary>
public interface IX2ReadyAdmission
{
    int FirstPost { get; }
    /// <summary>Completed interrupts when the stalled stage clears its original post.</summary>
    int? InitialPostRelease => null;
    /// <summary>$09CB increments at each new scheduler admission, including READY.</summary>
    byte? TaskCounter => null;
    X2StageOpening Ready { get; }
    bool PlayerRequested { get; }
    void Advance();
    IX2StageAdmission? DispatchPlayer(BaseEngine engine, BizHawkStart start, Keys pad);
}

/// <summary>The continuation only owns display admission while its work
/// is known. A covered display can spend its post inside the prior task.</summary>
public interface IX2StageAdmission
{
    bool Held { get; }
    /// <summary>True if the preceding task has not yet acknowledged its display post.</summary>
    bool? DisplayPostPending => null;
    /// <summary>The same admission counter after the entrance handoff.</summary>
    byte? TaskCounter => null;
    /// <summary>Return false when stage work exceeds the supported path.</summary>
    bool Advance(Keys pad);
}
