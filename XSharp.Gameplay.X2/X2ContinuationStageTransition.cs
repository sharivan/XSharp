using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Bridges accepted route-one feedback to the X2 stage gate. Supply the
/// progression block already established by the external service. The
/// controller never infers any progress from the editable grid.
/// </summary>
public sealed class X2ContinuationStageTransition
{
    private readonly X2ContinuationGridControl grid;
    private readonly X2StageProgress progress;

    public ReadOnlySpan<byte> EntryBytes => progress.Bytes;
    public byte SetupDelay { get; private set; }
    public X2StageProgress? Handoff { get; private set; }

    public X2ContinuationStageTransition(X2ContinuationGridControl grid, ReadOnlySpan<byte> postEntry)
    {
        ArgumentNullException.ThrowIfNull(grid);
        if (grid.Boundary != X2ContinuationGridBoundary.ActiveYield || grid.Phase != 6)
            throw new InvalidOperationException("Expected externally accepted continuation feedback.");
        this.grid = grid;
        progress = X2StageProgress.Read(postEntry);
    }

    /// <summary>
    /// Advance instead of the grid on each admitted pass. Keep polling the
    /// pad separately and call grid.CompleteClear() when its $DA55 ends.
    /// No controller edges are consumed during the accepted path.
    /// </summary>
    public void Advance()
    {
        if (Handoff != null)
            throw new InvalidOperationException("The post-entry gate has already resumed.");
        if (SetupDelay != 0)
        {
            // $96D1 reads $1FD2 only on resumption from the $86CD wait.
            SetupDelay = 0;
            Handoff = progress;
            return;
        }

        grid.Advance(Keys.NONE);
        if (grid.Boundary == X2ContinuationGridBoundary.Returned)
        {
            // $922F enters $9639 with D0=2. $96BF marks D2 before setup.
            // There is no intervening $963E wait. $86D4 tail-calls $815F.
            SetupDelay = 1;
        }
    }

    /// <summary>
    /// Optional projection for a host that owns a low-WRAM shadow. Apply
    /// the reset after its synchronous work and before the gate resumes.
    /// Device registers, OAM staging, interrupt cost and the task stack
    /// remain host-owned. Existing progression is outside the clear.
    /// </summary>
    public void ApplySetup(Span<byte> lowWram)
    {
        if (SetupDelay == 0)
            throw new InvalidOperationException("No post-grid setup is pending.");
        if (lowWram.Length < 0x2000)
            throw new ArgumentException("Expected the X2 low-WRAM shadow.", nameof(lowWram));

        // $922F..9237 skips the fresh-game initializer at $9647.
        lowWram[0xD0] = 2;
        lowWram[0xD1] = 0;
        lowWram[0xD2] = 1; // $9235 clears, then $96C3 increments.

        // $96C5 calls $859D with D zero. Only shadows written here change.
        lowWram[0xB5..0xC1].Clear();
        lowWram[0xC5] = lowWram[0xC6] = 0;
        lowWram[0x1FA8] = lowWram[0x1FA9] = 0;
        lowWram[0xC9] = lowWram[0xCA] = 0;
        lowWram[0xCB..0xCE].Fill(0xE0);
        lowWram[0xC1] = 0x17;
        lowWram[0xC2] = 0;
        lowWram[0xCE] = 0x0A;

        // $96C8 calls $DA55 for $ACF words, then $96CB calls $87FC.
        lowWram[0x9D8..0x1F76].Clear();
        for (int channel = 0x8D1; channel <= 0x8FB; channel += 7)
            lowWram[channel] = 0;

        // $96CE calls $86CD. $86DB clears its counters before the mask.
        lowWram[0xE4] = lowWram[0xE6] = 0;
        lowWram[0xA3] |= 7;
    }
}
