using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Optional nominal work for the two X2 USA boot lists. Start one worker after
/// TryRunPass creates the request. Supply compressed source bytes at GraphicsSource
/// and the retained $7F:D000 word. The caller owns the clock and all NMI work.
/// A decoder step crossing a display edge is charged through its next boundary,
/// so this estimates task admissions, not instruction-level interrupt timing.
/// </summary>
public sealed class X2BootstrapGraphics
{
    private readonly X2BootstrapControl bootstrap;
    private readonly X2OpeningListWorker worker;

    public int ConsumedBytes => worker.ConsumedBytes;

    public X2BootstrapGraphics(X2BootstrapControl bootstrap, ReadOnlySpan<byte> compressed, ushort validationWord)
    {
        ArgumentNullException.ThrowIfNull(bootstrap);
        if (!bootstrap.GraphicsRunning || bootstrap.DisplaySignalPending ||
            bootstrap.GraphicsResource is not byte id || bootstrap.GraphicsSource is not { } source)
            throw new InvalidOperationException("Expected a fresh startup graphics request.");
        this.bootstrap = bootstrap;
        worker = new(id, source, compressed, source.OutputSize, validationWord);
    }

    /// <summary>
    /// Advance from a completed normal NMI to retirement (true) or the next
    /// VBlank crossing (false). Service the NMI before the next call.
    /// </summary>
    public bool Advance(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        int before = worker.Admissions;
        if (!bootstrap.GraphicsRunning || bootstrap.GraphicsResource != worker.Resource ||
            bootstrap.DisplaySignalPending == (before == 0))
            throw new InvalidOperationException("Unexpected startup graphics dispatch or missing display post.");

        if (before == 0)
            X2OpeningListWorker.ChargeDispatch(clock, worker.Resource == 0x0F
                ? X2OpeningListWorker.AdmitFresh : X2OpeningListWorker.AdmitResume);

        bool retired = worker.Advance(clock);
        if (before != 0 && worker.Admissions != before)
        {
            // The initial registration pass was already admitted. Count a
            // resumed requester only if the $8184 yield preserved its post.
            bootstrap.YieldGraphics();
            if (!bootstrap.TryRunPass())
                throw new InvalidOperationException("A graphics yield must preserve the display post.");
        }
        if (retired)
            bootstrap.CompleteGraphics(worker.Resource);
        return retired;
    }
}
