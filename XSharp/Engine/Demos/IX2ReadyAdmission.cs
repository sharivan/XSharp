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
    void DispatchPlayer(BizHawkStart start, Keys pad);
}
