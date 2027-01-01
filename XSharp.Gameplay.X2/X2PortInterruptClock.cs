using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// CPU instruction and blocked-NMI timing for the cold calls to $837B.
/// The existing transfer owns all counters, framing, tokens and comparisons.
/// The pending interval contains only instruction costs and port strobes.
/// </summary>
internal sealed class X2PortInterruptClock
{
    private enum Effect : byte { None, PortWrite, StoreMarker, CallNext, Return, ComparisonBranch }
    private readonly record struct Instruction(int Cycles, int Last, bool Implied = false,
        Effect Event = Effect.None, ushort NextPc = 0);

    private readonly X2GraphicsInterruptTiming timing;
    private readonly X2BootstrapControl? cold;
    private X2PortTransferWork transfer;
    private readonly Queue<Instruction> instructions = new(128);
    private int planned;
    private int source;

    public bool AwaitingNmi { get; private set; }
    public int CallerWork { get; private set; }
    internal X2GraphicsInterruptTiming Timing => timing;
    internal ushort InterruptedAt { get; private set; }
    internal long CallEntry { get; private set; }
    internal long LastComparisonBranch { get; private set; }
    internal long? FinalReturn { get; private set; }
    internal long InterruptWork { get; private set; }
    internal long? LastVector { get; private set; }
    internal X2BlockedNmiArrivals LastBlocked { get; private set; }
    public X2PortTransferPoll Boundary => transfer.Boundary;
    public X2PortComparison Comparison => AwaitingNmi
        ? throw new InvalidOperationException("Resume the interrupted transfer first.")
        : transfer.CompareAt(timing.Clock);

    public X2PortInterruptClock(SnesNtscCpuClock clock, X2PortTransferWork transfer,
        X2BootstrapControl? cold = null)
    {
        ArgumentNullException.ThrowIfNull(transfer);
        if (transfer.IntrinsicMasterCycles != transfer.EntryMasterCycles)
            throw new ArgumentException("Expected a fresh uploader at $837B.", nameof(transfer));
        this.transfer = transfer;
        this.cold = cold;
        timing = new(clock);
        Entry();
        Execute();
    }

    private X2PortInterruptClock(SnesNtscCpuClock clock, X2PortTransferWork active, ushort cursor, int debt)
    {
        timing = new(clock);
        transfer = active;
        source = cursor | 0x8000;
        Add(new(22 - debt, 6, NextPc: 0x83DF));
        Internal(20);
        ReadSource();
        Internal(20);
        Check(checked((int)active.IntrinsicMasterCycles));
        Execute();
    }

    internal static X2PortInterruptClock? ResumeLastBlock(SnesNtscCpuClock clock,
        X2PortTransferWork transfer, Engine.Demos.X2PortState state)
    {
        int debt = state.CpuDebt(clock.MasterCycles);
        return debt == 2 && transfer.ResumeLastBlock(state.Remaining, state.Cursor, state.Echo, debt)
            ? new X2PortInterruptClock(clock, transfer, state.Cursor, debt) : null;
    }

    private void Entry()
    {
        CallEntry = timing.Clock.MasterCycles;
        source = transfer.SourceAddress;

        // $837B..83A0. Selector zero branches past the queue and shadow.
        Bus(24);
        Internal(22);
        Bus(24, 32);
        Implied();
        Bus(32);
        Implied();
        Bus(48, 24);
        Implied();
        Bus(24, 32);
        Internal(22);
        Bus(40);
        Implied();
        Bus(16, 24);
        Implied();
        if (Boundary == X2PortTransferPoll.Ready)
        {
            Internal(22);
            ReadyWord();
        }
        else
        {
            Bus(16, 24);
            for (int index = 31; index >= 0; index--)
            {
                Bus(38);
                Implied();
                Branch(index != 0);
            }
            Bus(32, 32, 40);
        }
        Check(transfer.EntryMasterCycles);
    }

    public void ResumeInterrupt()
    {
        if (!AwaitingNmi)
            throw new InvalidOperationException("No blocked transfer interrupt is pending.");
        timing.Enter();
        LastVector = timing.LastEntry;
        var handler = X2BlockedNmiWorkPlanner.Run(timing.Clock, out var arrivals);
        LastBlocked = arrivals;
        timing.Return(handler);
        InterruptWork += 94 + handler.CpuMasterCycles + X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles;
        AwaitingNmi = false;
        Execute();
    }

    // $8498 restores Y, skips the completed entry and checks for $FF.
    // The head uses the alternate path back through $8475. Both start
    // at the instruction after RTS and keep the existing NMI line.
    internal void ContinueSelection(X2PortTransferWork next, bool primary) =>
        ContinueSelection(next, primary, 0);

    // The unindexed overload covers low descriptors. The descriptor walker
    // itself increments Y before the next $8088,Y read, including page carry.
    internal void ContinueSelection(X2PortTransferWork next, bool primary, byte currentIndex)
    {
        if (Boundary != X2PortTransferPoll.Completed || AwaitingNmi || CallerWork != 0 || instructions.Count != 0 ||
            next.Boundary != X2PortTransferPoll.Shadow || next.IntrinsicMasterCycles != next.EntryMasterCycles)
            throw new InvalidOperationException("Expected a fresh selection after the previous RTS.");
        timing.CompleteCheckpoint(X2PortSelectorWork.AfterDependent +
            X2PortSelectorWork.Visit(currentIndex, primary));
        transfer = next;
        FinalReturn = null;
        Entry();
        Execute();
    }

    public void Advance(bool acknowledged)
    {
        if (AwaitingNmi || Boundary == X2PortTransferPoll.Completed)
            throw new InvalidOperationException("No transfer comparison is pending.");

        var previous = Boundary;
        bool dataLoop = previous == X2PortTransferPoll.Data && transfer.HasPrefetch;
        bool carryRetry = previous == X2PortTransferPoll.Data && !transfer.HasPrefetch &&
            acknowledged && Comparison.Token == 252;
        int work = transfer.Advance(acknowledged);
        // CMP always ends on a six-clock I/O read. $83C5 compares a word.
        Add(new(previous == X2PortTransferPoll.Ready ? 36 : 30, 6,
            NextPc: dataLoop ? (ushort)0x83EE : previous == X2PortTransferPoll.Ready ? (ushort)0x83C8 : (ushort)0));
        if (previous == X2PortTransferPoll.Ready)
            Add(new(22, 6, NextPc: 0x83CA)); // SEP before BNE
        // Preserve the exact branch entry even if service interrupted the
        // comparison or the SEP immediately after it.
        Add(new(acknowledged ? 16 : 22, acknowledged ? 8 : 6, Event: Effect.ComparisonBranch,
            NextPc: dataLoop && !acknowledged ? (ushort)0x83EB : (ushort)0));
        if (!acknowledged)
        {
            if (previous == X2PortTransferPoll.Ready)
                SubmitMode();
        }
        else
        {
            switch (previous)
            {
                case X2PortTransferPoll.Shadow:
                    SubmitMode();
                    break;
                case X2PortTransferPoll.Ready:
                    Bus(16);
                    Internal(22);
                    Header();
                    break;
                case X2PortTransferPoll.Header when Boundary == X2PortTransferPoll.Completed:
                    Bus(16); // untaken BVS
                    Internal(22);
                    Bus(16, 40);
                    Add(new(42, 6, Event: Effect.Return)); // $8456 RTS
                    break;
                case X2PortTransferPoll.Header:
                    Internal(22); // BVS to $83D0
                    ReadSource();
                    Internal(20); // XBA
                    Bus(16);
                    Internal(22);
                    StoreData();
                    break;
                case X2PortTransferPoll.Data when Boundary == X2PortTransferPoll.Data:
                    Implied(); // $83F0 INC
                    StoreData();
                    break;
                case X2PortTransferPoll.Data:
                    if (carryRetry)
                    {
                        Bus(16);
                        Internal(22); // $8402 adds four again after wrapping to zero.
                    }
                    Bus(16, 16);
                    Header();
                    break;
            }
        }
        Check(work);
        if (Boundary == X2PortTransferPoll.Completed)
        {
            // Both cold continuations chain directly into another $837B.
            // Keep the same NMI line across each RTS and JSR.
            if (cold?.Service == X2BootstrapService.Transfer00)
            {
                Bus(16, 40, 16);
                Add(new(40, 8, Event: Effect.StoreMarker)); // $8257
                Bus(16);
                Add(new(46, 8, Event: Effect.CallNext)); // $825D
                Check(174);
            }
            else if (cold?.Service == X2BootstrapService.Transfer01)
            {
                Bus(16, 16);
                Add(new(46, 8, Event: Effect.CallNext)); // $8264
                Check(78);
            }
        }
        Execute();
    }

    private void SubmitMode()
    {
        Bus(24);
        Write(30);
        ReadyWord();
    }

    private void ReadyWord()
    {
        Internal(22);
        Bus(24);
    }

    // $8404..8444. Advance the cursor after each byte. The last increment
    // occurs between the two destination strobes, including a possible carry.
    private void Header()
    {
        Bus(22); // PHA
        for (int index = 0; index < 3; index++)
        {
            Bus(48);
            Internal(20);
            if (index == 1)
                Implied(); // TAX
            NextByte();
        }
        Bus(48);
        Write(30);
        NextByte();
        Internal(20);
        Write(30);
        Bus(24, 16);
        Implied();
        Write(30);
        Bus(16, 28);
        Write(30);
    }

    private void ReadSource()
    {
        Bus(48);
        NextByte();
    }

    private void NextByte()
    {
        Implied(); // INY
        if (++source == 0x10000)
        {
            source = 0x8000;
            Bus(16, 24, 38);
        }
        else
            Internal(22);
    }

    private void StoreData()
    {
        Internal(22);
        Write(36); // $83F3 STA, sequence and opaque byte together
        Internal(22);
        Implied(); // DEX
        Branch(transfer.HasPrefetch);
        if (transfer.HasPrefetch)
        {
            Internal(20);
            ReadSource();
            Internal(20);
        }
    }

    private void Branch(bool taken)
    {
        if (taken)
            Internal(22);
        else
            Bus(16);
    }

    private void Implied() => Add(new(14, 6, Implied: true));
    private void Internal(int cycles) => Add(new(cycles, 6));
    private void Write(int cycles) => Add(new(cycles, 6, Event: Effect.PortWrite));

    private void Bus(params ReadOnlySpan<int> costs)
    {
        foreach (int cost in costs)
            Add(new(cost, 8));
    }

    private void Add(Instruction instruction)
    {
        instructions.Enqueue(instruction);
        planned += instruction.Cycles;
    }

    private void Check(int work)
    {
        if (planned != work || source != transfer.SourceAddress)
            throw new InvalidOperationException("CPU instructions disagree with the uploader interval.");
        planned = 0;
    }

    private void Execute()
    {
        while (instructions.TryDequeue(out var instruction))
        {
            if (instruction.Event == Effect.PortWrite)
                transfer.RecordWrite(timing.Clock);
            if (instruction.Event == Effect.ComparisonBranch)
                LastComparisonBranch = timing.Clock.MasterCycles;
            if (instruction.Event == Effect.Return)
                FinalReturn = timing.Clock.MasterCycles;
            bool interrupt = timing.Instruction(instruction.Cycles, instruction.Last, instruction.Implied);
            if (instruction.Event == Effect.StoreMarker)
                cold!.ColdMarker = 1;
            else if (instruction.Event == Effect.CallNext)
            {
                var owner = cold!;
                owner.CompleteService(owner.Service, markerStored: owner.Service == X2BootstrapService.Transfer00);
                transfer = X2PortTransferWork.ForBootstrapService(owner.Service);
                Entry();
            }
            if (interrupt)
            {
                InterruptedAt = instruction.NextPc;
                AwaitingNmi = true;
                return;
            }
        }

        // A transition too late for RTS is sampled by the first 16-clock
        // immediate load in each reviewed cold caller. Debit that instruction
        // here so the caller resumes at its second instruction after RTI.
        if (Boundary == X2PortTransferPoll.Completed && timing.AwaitingSample)
        {
            CallerWork = 16;
            if (!timing.Instruction(CallerWork))
                throw new InvalidOperationException("Expected a pending interrupt on return from $837B.");
            AwaitingNmi = true;
        }
    }
}
