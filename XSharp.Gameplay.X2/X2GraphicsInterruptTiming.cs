using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA graphics and cold upload work on the BSNESv115+ NTSC clock. The CPU's
/// I flag is set throughout these paths. H/V IRQ cannot vector, even with
/// NMITIMEN = $B1. Only the VBlank transition can interrupt this work.
/// Begin outside an outstanding interrupt, with NMI enabled.
/// </summary>
internal sealed class X2GraphicsInterruptTiming
{
    private long? edge;
    private long? withdraw;
    private bool line;
    private bool pending;
    private bool enabled = true;

    public SnesNtscCpuClock Clock { get; }
    public long Intrinsic { get; private set; }
    public bool ReplacedIdle { get; private set; }
    internal bool AwaitingSample => pending || edge.HasValue;
    public long LastEntry { get; private set; }
    public int Count { get; private set; }
    public X2NmiWorkResult LastHandler { get; private set; }

    public X2GraphicsInterruptTiming(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        Clock = clock;
        if (clock.Scanline == 225 && clock.HorizontalMasterCycles < 6)
            edge = clock.MasterCycles - clock.HorizontalMasterCycles;
    }

    // Begin a new accounting interval without losing an edge sampled on
    // the final cycle of the previous instruction. A serviced NMI belongs
    // only to the preceding interval, even if both share the same line.
    internal X2GraphicsInterruptTiming ContinueLine() => new(Clock)
    {
        edge = edge,
        withdraw = withdraw,
        line = line,
        pending = pending,
        enabled = enabled
    };

    // BSNES polls on H = 2 mod 4. The V counter is delayed two clocks,
    // then the transition is held for four more. A $4200 rising enable
    // during a still asserted line immediately exposes the pending NMI.
    private void Tick(int cycles)
    {
        var step = Clock.AdvanceCpuWork(cycles);
        if (step.FieldEdges != 0)
            withdraw = Clock.MasterCycles - Clock.HorizontalMasterCycles + 2;
        if (withdraw.HasValue && Clock.MasterCycles >= withdraw.Value)
        {
            line = false;
            withdraw = null;
        }
        if (step.VBlankEdges != 0)
            edge = Clock.MasterCycles - Clock.HorizontalMasterCycles;
        if (edge is not long origin)
            return;
        if (Clock.MasterCycles >= origin + 2)
            line = true;
        if (Clock.MasterCycles >= origin + 6)
        {
            pending |= enabled;
            edge = null;
        }
    }

    /// <summary>
    /// Charge one instruction. Sample before its final cycle. For two-cycle
    /// implied operations an interrupt replaces the idle with a slow PC read.
    /// A $4200 write takes effect after that sample.
    /// </summary>
    public bool Instruction(int cycles, int last = 8, bool implied = false, bool? writeEnable = null)
    {
        Intrinsic += cycles;
        Tick(cycles - last);
        bool take = pending;
        if (take)
            ReplacedIdle = implied;
        Tick(implied && take ? 8 : last);
        if (writeEnable is bool next)
        {
            if (next && !enabled && line)
                pending = true;
            enabled = next;
        }
        return take;
    }

    /// <summary>Long LDA $007F5E. The I/O read occurs four clocks before its end.</summary>
    public bool ReadStatus(out long strobe)
    {
        Intrinsic += 40;
        Tick(32);
        bool take = pending;
        if (take)
            ReplacedIdle = false;
        Tick(4);
        strobe = Clock.MasterCycles;
        Tick(4);
        return take;
    }

    // Use aggregate work only when no interrupt needs an exact instruction
    // sample. This also covers the decoder's deferred suffix after RTI.
    internal void CompleteCheckpoint(int cycles,
        string unsupported = "A second display interrupt occurred within one decoder checkpoint.")
    {
        if (AwaitingSample || Clock.AdvanceCpuWork(cycles).VBlankEdges != 0)
            throw new NotSupportedException(unsupported);
        Intrinsic += cycles;
    }

    public void Enter()
    {
        Clock.AdvanceCpuWork(62 + 32); // Native vector and $1FEF JML.
        LastEntry = Clock.MasterCycles;
        Count++;
        // $7E:2017 acknowledges RDNMI. $22E9 restores the enabled shadow.
        line = pending = false;
        enabled = true;
        edge = withdraw = null;
    }

    public void Return(X2NmiWorkResult handler)
    {
        LastHandler = handler;
        if (handler.VBlankEdges != 0 ||
            Clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles).VBlankEdges != 0)
            throw new NotSupportedException("An overlapping display interrupt requires additional scheduling.");
    }
}
