using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Optional physical timing for X2 USA's ordinary slot-six dispatcher.
/// Dispatch and Advance each run the corresponding existing operation and
/// charge its CPU work once, interleaving the mode-zero NMI at instruction
/// boundaries. The host supplies the phase at $812B and any pending queues.
/// </summary>
public sealed class X2GraphicsDecodeClock
{
    private readonly X2GraphicsDecodeDispatcher slot;
    private readonly X2ObjectGraphicsLoader? loader;
    private readonly X2GraphicsInterruptTiming timing;
    private readonly X2GraphicsTransferQueue queue;
    private byte[] tiles = [];
    private X2NmiAudioState audio;
    private int source;
    private bool stopAtNmi;
    private int deferredWork;

    internal bool AwaitingNmi { get; private set; }

    public int NmiCount => timing.Count;
    internal (byte Offset, byte Units)? SubmittedQueue { get; private set; }
    public bool LastNmiReplacedIdle => timing.ReplacedIdle;
    public long LastNmiEntry => timing.LastEntry;
    public X2NmiWorkResult LastHandler => timing.LastHandler;

    public X2GraphicsDecodeClock(SnesNtscCpuClock clock, X2GraphicsDecodeDispatcher slot,
        X2GraphicsTransferQueue? queue = null)
    {
        ArgumentNullException.ThrowIfNull(slot);
        timing = new(clock);
        this.slot = slot;
        this.queue = queue ?? new();
    }

    /// <summary>Keep the object's Visit/Dispatch contract and shared upload queue.</summary>
    public X2GraphicsDecodeClock(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader)
        : this(clock, (loader ?? throw new ArgumentNullException(nameof(loader))).Decoder, loader.Queue)
    {
        this.loader = loader;
    }

    // A late edge on the BEQ reaching $812B is first eligible after
    // STZ $09CE clears the previous post. It must use the normal handler.
    internal X2GraphicsDecodeClock(X2ObjectGraphicsLoader loader, X2GraphicsInterruptTiming scan)
    {
        this.loader = loader;
        timing = scan.ContinueLine();
        slot = loader.Decoder;
        queue = loader.Queue;
    }

    /// <summary>Additional work for the next normal NMI. A blocked visit leaves it pending.</summary>
    public void SetNextNmi(ReadOnlySpan<byte> tileSizes, X2NmiAudioState audio = default)
    {
        tiles = tileSizes.ToArray();
        this.audio = audio;
    }

    public X2GraphicsDispatchWork Dispatch()
    {
        if (AwaitingNmi)
            throw new InvalidOperationException("Service the pending graphics interrupt before dispatch.");
        long start = timing.Intrinsic;
        var state = slot.State;
        var work = loader == null ? slot.Dispatch() : loader.DispatchDecoder();
        Bus(32, 30, 16); // $812B acknowledges the preceding display post.
        if (state == X2GraphicsSlotState.Registered)
        {
            Internal(22);
            Bus(24, 16, 30, 30);
            Internal(20);
            Bus(30);
            Implied();
            Bus(46);
        }
        else if (state == X2GraphicsSlotState.Suspended)
        {
            Bus(16);
            Internal(22);
            Bus(24, 16, 30);
            Internal(22);
            Bus(38);
            Implied();
            Bus(28, 36, 36);
        }
        else
            Bus(16, 16, 24);
        return Check(work, start);
    }

    public X2GraphicsDispatchWork Advance()
    {
        if (AwaitingNmi)
            throw new InvalidOperationException("Service the pending graphics interrupt before advancing.");
        var boundary = slot.Boundary;
        bool posted = slot.DisplaySignalPending;
        source = slot.SourceAddress + slot.ConsumedBytes;
        long start = timing.Intrinsic;
        var work = slot.Advance();
        switch (boundary)
        {
            case X2GraphicsDispatchBoundary.DecoderEntry:
                Startup();
                break;
            case X2GraphicsDispatchBoundary.Poll:
                Internal(22); // $8184 SEP. A delivered NMI can affect the following BIT.
                break;
            case X2GraphicsDispatchBoundary.ReadSignal when posted:
                // $8186..819D. The pending signal survives this suspension.
                Bus(32);
                Internal(22);
                Bus(30, 30, 22);
                Internal(22);
                Internal(22);
                Bus(24, 24, 38);
                Implied();
                Bus(38, 24);
                break;
            case X2GraphicsDispatchBoundary.ReadSignal:
                // IRQ recognition during BIT cannot change its saved flags.
                Bus(32, 16);
                Decode(work.Decode);
                break;
            case X2GraphicsDispatchBoundary.Resume:
                Decode(work.Decode);
                break;
            case X2GraphicsDispatchBoundary.Release:
                // $B342, $8157 and the last slot at $8118.
                Bus(24, 24);
                Internal(22);
                Bus(24, 30);
                Internal(22);
                Implied(2);
                Bus(16);
                Implied();
                Bus(16, 16, 16, 16);
                break;
            case X2GraphicsDispatchBoundary.ClearSignal:
                Bus(32, 24); // $8125..8128. A new post after this STZ survives.
                break;
            default:
                throw new InvalidOperationException("Unexpected graphics boundary.");
        }
        return Check(work, start);
    }

    private void Startup()
    {
        // $B25E..B28A. The 16-bit indexed ROM reads each include an idle.
        Internal(22);
        Bus(24);
        Implied();
        Bus(32, 24, 32);
        Implied(3);
        Bus(32);
        Implied();
        Bus(32, 48);
        Implied();
        Bus(46);
        Implied();
        Bus(46, 32, 32, 46, 32, 22, 32);
        SaveAndPoll();
    }

    private void Decode(X2GraphicsDecodeWork work)
    {
        Internal(42); // RTS from $818B or $8156.
        Bus(28, 28);
        if (work.ControlBytes != 0)
        {
            Internal(22);
            Bus(16, 24, 48, 24);
            NextByte();
        }
        else
        {
            Bus(38);
            if (work.LiteralBytes == 0 && work.BackReferences == 0)
            {
                Bus(16, 24); // $B312..314 after an eighth-token copy.
                SaveAndPoll();
                return;
            }
            Internal(22);
        }

        bool finished = slot.Boundary == X2GraphicsDispatchBoundary.Release;
        for (int i = 0; i < work.LiteralBytes; i++)
        {
            bool last = i + 1 == work.LiteralBytes && work.BackReferences == 0;
            // $B2A7..B2A9 and $B317..B334.
            Bus(38);
            Internal(22);
            Bus(48, 38);
            Implied();
            NextByte();
            Internal(22);
            Bus(54);
            Internal(22);
            if (last && finished)
            {
                Internal(22);
                Finish();
                return;
            }
            Bus(16);
            Internal(22);
            Bus(38);
            if (last)
            {
                Internal(22);
                Bus(24);
                SaveAndPoll();
                return;
            }
            Bus(16, 24);
        }
        Copy(work.CopiedBytes, finished);
    }

    // Each source increment has its own bank check. A boundary can occur
    // in the control byte, a literal, or either byte of a back-reference.
    private void NextByte()
    {
        Implied();
        if ((++source & 0x7FFF) == 0)
            Bus(16, 24, 38);
        else
            Internal(22);
    }

    private void Copy(int length, bool finished)
    {
        // $B2A7..B2D5.
        Bus(38, 16, 48);
        Implied(2);
        Bus(24, 24, 48, 16, 24);
        NextByte();
        Bus(48, 24);
        NextByte();
        Bus(30);
        Internal(22);
        Implied(2);
        Bus(32);
        Implied();
        Internal(22);

        // $B2D7..B2E1. Sample the final bus or idle of each instruction.
        for (int i = 0; i < length; i++)
        {
            Bus(38, 38);
            Implied(2);
            Bus(38);
            if (i + 1 < length)
                Internal(22);
            else
                Bus(16);
        }

        // $B2E3..B301. A matching retained word takes BEQ around NOP.
        Bus(36, 24);
        Internal(22);
        Bus(32);
        Implied();
        Bus(32, 32, 30);
        Implied(2);
        Bus(32);
        Implied();
        Bus(32, 48);
        if (slot.MatchingValidationWord)
            Internal(22);
        else
        {
            Bus(16);
            Implied();
        }
        Bus(36);
        Internal(22);
        if (finished)
        {
            Internal(22);
            Finish();
            return;
        }
        Bus(16);
        Internal(22);
        SaveAndPoll();
    }

    private void SaveAndPoll() => Bus(40, 28, 22, 46); // $B28B or $B306
    private void Finish() => Bus(28, 24, 16, 32); // $B33A..B340

    // A host consuming one sample at a time must be able to stop at the
    // instruction that accepted the interrupt, before vectoring. The private
    // decoder has already calculated its current checkpoint. Its remaining
    // CPU work is resumed before any later signal access or task visit.
    internal bool RunToInterrupt()
    {
        if (AwaitingNmi)
            throw new InvalidOperationException("Service the pending graphics interrupt first.");
        stopAtNmi = true;
        try
        {
            while (!AwaitingNmi && slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
                Advance();
            return AwaitingNmi;
        }
        finally
        {
            stopAtNmi = false;
        }
    }

    internal void ResumeInterrupt()
    {
        if (!AwaitingNmi)
            throw new InvalidOperationException("No graphics interrupt is pending.");
        Service();
        timing.CompleteCheckpoint(deferredWork);
        AwaitingNmi = false;
        deferredWork = 0;
    }

    // Keep the interrupt line alive across $8128. A VBlank too late for
    // the JMP can still be recognized during the $80F8 stack restart.
    // On return the caller owns vectoring, service and the residual work.
    internal int WaitAfterRelease()
    {
        if (AwaitingNmi || slot.State != X2GraphicsSlotState.Inactive ||
            slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses || slot.DisplaySignalPending)
            throw new InvalidOperationException("Expected the completed $8125 clear and jump.");
        if (timing.Instruction(22, last: 6))
            return 24 + 14 + 22;
        if (timing.Instruction(24))
            return 14 + 22;
        if (timing.Instruction(14, last: 6, implied: true))
            return 22;
        if (timing.Instruction(22, last: 6))
            return 0;
        while (true)
        {
            if (timing.Instruction(32))
                return 22; // $8100 loaded zero. The BEQ remains taken after RTI.
            if (timing.Instruction(22, last: 6))
                return 0;
        }
    }

    private void Instruction(int cycles, int last = 8, bool implied = false)
    {
        if (AwaitingNmi)
            deferredWork += cycles;
        else if (timing.Instruction(cycles, last, implied))
        {
            if (stopAtNmi)
                AwaitingNmi = true;
            else
                Service();
        }
    }

    private void Bus(params ReadOnlySpan<int> cycles)
    {
        foreach (int cost in cycles)
            Instruction(cost);
    }

    private void Internal(int cycles) => Instruction(cycles, last: 6);

    private void Implied(int count = 1)
    {
        for (int i = 0; i < count; i++)
            Instruction(14, last: 6, implied: true);
    }

    private void Service()
    {
        timing.Enter();
        if (slot.DisplaySignalPending)
            timing.Return(X2BlockedNmiWorkPlanner.Run(timing.Clock));
        else
        {
            // The display boundary precedes acknowledgement of $A4
            // and $1F38. Save both counters before the transfer runs.
            SubmittedQueue = ((byte)(queue.Transfers.Length * 8), queue.UsedUnits);
            timing.Return(queue.ServiceNormalNmi(timing.Clock, tiles, audio, loader));
            tiles = [];
            audio = default;
            slot.PostDisplaySignal();
        }
    }

    private X2GraphicsDispatchWork Check(X2GraphicsDispatchWork work, long start)
    {
        if (timing.Intrinsic - start + deferredWork != work.IntrinsicMasterCycles)
            throw new InvalidOperationException("Instruction work disagrees with the decoder checkpoint.");
        return work;
    }
}
