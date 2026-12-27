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
    // Intrinsic master clocks for the supported slot-zero paths. The dispatcher
    // charges $812B onward, including the full 16-bit slot-six stack restore.
    private const int Admit = 110;          // $8100..8108, posted
    private const int Fresh = 278;          // $810A..8145
    private const int Resume = 430;         // $810A..8156, delay 1 and byte indexes
    private const int List = 468 + 702;     // LDY/JSR..$AFD4 and $B23F registration
    private const int RequestWait = 46 + 314; // $AFD7 JSR and $815F..817E
    private const int EmptyTail = 5 * 228 + 96; // $8118 through slots 1..5 to $812B
    private const int FirstPass = Admit + Fresh + List + RequestWait + EmptyTail;
    private const int SecondPass = Admit + Resume + List + RequestWait + EmptyTail;
    private const int BusyPass = 82 + Admit + Resume + 54 + RequestWait + EmptyTail;
    // The last path includes $80F8..80FE and the taken $AFDA..AFDC busy check.

    private readonly X2BootstrapControl bootstrap;
    private readonly X2GraphicsDecodeDispatcher slot = new();
    private readonly byte resource;

    public int ConsumedBytes => slot.ConsumedBytes;

    public X2BootstrapGraphics(X2BootstrapControl bootstrap, ReadOnlySpan<byte> compressed, ushort validationWord)
    {
        ArgumentNullException.ThrowIfNull(bootstrap);
        if (!bootstrap.GraphicsRunning || bootstrap.DisplaySignalPending ||
            bootstrap.GraphicsResource is not byte id || bootstrap.GraphicsSource is not { } source)
            throw new InvalidOperationException("Expected a fresh startup graphics request.");
        this.bootstrap = bootstrap;
        resource = id;
        slot.Register(source, compressed, validationWord: validationWord);
    }

    /// <summary>
    /// Advance from a completed normal NMI to retirement (true) or the next
    /// VBlank crossing (false). After a crossing, service the NMI and post the
    /// new pad sample before this method visits the suspended requester again.
    /// </summary>
    public bool Advance(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        bool fresh = slot.State == X2GraphicsSlotState.Registered;
        if (!bootstrap.GraphicsRunning || bootstrap.GraphicsResource != resource ||
            bootstrap.DisplaySignalPending == fresh)
            throw new InvalidOperationException("Unexpected startup graphics dispatch or missing display post.");

        slot.PostDisplaySignal();
        if (!fresh)
        {
            // The first signal test after the crossing yields. A final copy may
            // have no remaining checkpoint, in which case $8125 discards the post.
            while (slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
                ChargePrefix(clock, slot.Advance().IntrinsicMasterCycles);
            if (slot.State == X2GraphicsSlotState.Inactive)
            {
                bootstrap.CompleteGraphics(resource);
                return true;
            }
            bootstrap.YieldGraphics();
            if (!bootstrap.TryRunPass())
                throw new InvalidOperationException("A graphics yield must preserve the display post.");
        }

        int scheduler = fresh ? (resource == 0x0F ? FirstPass : SecondPass) : BusyPass;
        ChargePrefix(clock, scheduler + slot.Dispatch().IntrinsicMasterCycles);
        while (slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
        {
            var elapsed = clock.AdvanceCpuWork(slot.Advance().IntrinsicMasterCycles);
            if (elapsed.VBlankEdges != 0)
                return false;
        }
        bootstrap.CompleteGraphics(resource);
        return true;
    }

    private static void ChargePrefix(SnesNtscCpuClock clock, int cycles)
    {
        if (clock.AdvanceCpuWork(cycles).VBlankEdges != 0)
            throw new InvalidOperationException("Expected a post-NMI clock with time for startup task dispatch.");
    }
}
