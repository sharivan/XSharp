namespace XSharp.Engine.Demos;

/// <summary>The optional X2 gameplay module owns the hardware clock for
/// a supported stage entrance. The first post includes the interrupt that
/// releases the blocked transfer. Subsequent visits each consume one input.</summary>
public interface IX2ReadyAdmission
{
    int FirstPost { get; }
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
    /// <summary>Return false when stage work exceeds the supported path.</summary>
    bool Advance(Keys pad);
}
