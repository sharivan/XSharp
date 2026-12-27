namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $CF4E or $D36D through the JSL into $7E:2680. The old display
/// post stays set, so a sampled NMI runs the blocked handler. Keep the
/// same interrupt line for the event scan, HUD, packing, CX4 and the
/// ordinary task-zero return to the slot-one test.
/// </summary>
internal sealed partial class X2SpritePreparationClock
{
    private readonly X2GraphicsInterruptTiming timing;
    private readonly X2SpriteHdma? hdma;
    private readonly X2SpriteArmor armor;
    private ushort? continuation;
    private int? interruptedColumn;

    internal X2BlockedSpriteNmi? Interruption => timing.Count switch
    {
        0 => null,
        1 => new(timing.LastEntry, timing.LastHandler.ElapsedMasterCycles, continuation, interruptedColumn),
        _ => throw new NotSupportedException("Multiple displays interrupted one X2 sprite pass.")
    };

    internal X2SpritePreparationClock(X2GraphicsInterruptTiming timing, X2SpriteHdma? hdma = null,
        X2SpriteArmor armor = default)
    {
        this.timing = timing;
        this.hdma = hdma;
        this.armor = armor;
    }

    internal void Run(int beforePlayer, bool playerVisible, int afterPlayer, ReadOnlySpan<byte> counts)
    {
        if (hdma != null && counts.IsEmpty)
            throw new ArgumentException("Active HDMA requires all six queue counts.", nameof(counts));
        if (!counts.IsEmpty)
        {
            if (counts.Length != 6 || counts[0] + counts[1] + counts[2] != beforePlayer ||
                counts[3] + counts[4] + counts[5] != afterPlayer)
                throw new ArgumentException("Expected $E8..ED counts matching both sprite lists.", nameof(counts));
            foreach (byte count in counts)
                if (count > 32)
                    throw new ArgumentException("An X2 sprite priority queue holds at most 32 slots.", nameof(counts));
        }

        long start = timing.Intrinsic;
        Lists(counts, 0, beforePlayer);
        Call(); // $D294 JSR $D3F9. Publication order differs from $CF80.
        Publish(armor.Body);
        Publish(armor.Legs);
        Publish(armor.Arms);
        Return(); // $D429 RTS
        Call(); // JSR $D49C
        Bus(24); // LDX #$09D8
        ReadIndexedByte(); // LDA $0E,X
        if (playerVisible)
        {
            Bus(16); // BEQ not taken
            Call(); // JSR $D42A
            PackRecord();
        }
        else
            Step(8, 8, 6);
        Return(); // RTS
        Call(); // JSR $D3B3
        Lists(counts, 3, afterPlayer);
        Step(8, 6, 8); // $D29D PHP
        Step(8, 8, 6); // SEP
        Bus(16, 16, 16); // LDA, LDX, LDY
        Step(8, 8, 8, 8, 6, 8, 8, 8); // JSL $7E2680
        if (timing.Intrinsic - start !=
            X2SpriteCommandWorkPlanner.ListsToCommandMasterCycles(playerVisible, beforePlayer + afterPlayer) + armor.ListExtra)
            throw new InvalidOperationException("Instruction work disagrees with the sprite preparation interval.");
    }

    private void Publish(X2ArmorSlotWork slot)
    {
        Bus(32); // $D3F9, $D409, $D419
        Branch(!slot.Active);
        if (!slot.Active) return;
        Bus(32); // LDA slot+$0E
        Branch(!slot.Record.HasValue);
        if (!slot.Record.HasValue) return;
        Bus(24); // LDX #slot
        Call();
        PackRecord();
    }

    /// <summary>
    /// Return from command zero through the normal task-zero suspension.
    /// The scanner has not reached $812B, so an accepted NMI still sees
    /// the previous display post and cannot admit a second gameplay pass.
    /// </summary>
    internal void ReturnToSlotOne(bool knownCleanup = false)
    {
        if (hdma != null)
            throw new NotSupportedException("An X2 command return with active HDMA needs its own bus timing.");

        long start = timing.Intrinsic;
        // $D2AA..990B, ordinary cleanup and return to $963E. The same
        // preconditions as ReturnToSlotOneMasterCycles apply here.
        if (knownCleanup)
            Cleanup();
        else
            timing.CompleteCheckpoint(62 + 98 + 474 + 182,
                "An interrupt during X2 command cleanup needs its instruction path.");

        Call(); // $963E JSR $815F
        PushByte(); // PHX, PHY and PHP with byte-sized indices
        PushByte();
        PushByte();
        Step(8, 8, 6); // REP #$20
        Step(8, 8, 6); // SEP #$10
        Bus(24); // LDA #$0102
        Branch(true); // BRA $8175
        Bus(24); // LDX $A0
        Step(8, 8, 6, 8, 8); // STA $30,X
        StepTo(0x817A, 8, 6); // TSC
        StepTo(0x817C, 8, 8, 6, 8, 8); // STA $34,X
        StepTo(0x817E, 8, 8, 6); // $817C SEP #$30
        StepTo(0x8118, 8, 8, 6); // $817E BRA $8118

        StepTo(0x8119, 8, 6); // TXA
        Implied(); // CLC
        Bus(16); // ADC #$10
        Implied(); // TAX
        Bus(16, 16, 16); // CPX #$60, BEQ not taken, CPX #$70
        StepTo(0x810A, 8, 8, 6); // BNE $810A
        if (timing.Intrinsic - start != X2SpriteCommandWorkPlanner.ReturnToSlotOneMasterCycles)
            throw new InvalidOperationException("Instruction work disagrees with the X2 task-zero return.");
        if (timing.AwaitingSample)
            throw new NotSupportedException("An interrupt entering X2 slot one needs its instruction path.");
    }

    // Only after validating the short $08:E48E path, no OAM staging,
    // no extra command, nonzero HP and no stage transfer.
    private void Cleanup()
    {
        LongCall(); // $D2AA
        Bus(32);
        Branch(true); // $1F69 clear
        LongReturn();
        PullByte(); // $D2AE PLP
        Bus(32);
        Branch(true); // $1F6A low byte clear
        Bus(32);
        Branch(true); // $1F6C clear
        Step(8, 8, 6); // $D2F6 REP
        Bus(32, 32, 32, 32, 32, 32, 32); // Save $E4 and clear the queue counts
        Step(8, 8, 6);
        PullByte();
        Return();
        Bus(32, 32); // $990B STZ $1F71, LDA $09FF
        Branch(true); // BNE $9929
        Bus(32);
        Branch(true); // BEQ $9947
        Return();
    }

    private void Lists(ReadOnlySpan<byte> counts, int first, int entries)
    {
        if (counts.IsEmpty && entries != 0)
        {
            // The aggregate cost is invariant. The sample point depends
            // on which of the three cursor resets precedes the record.
            timing.CompleteCheckpoint(X2SpriteCommandWorkPlanner.ThreeListsMasterCycles(entries),
                "An interrupt in queued X2 sprites requires the six $E8..ED counts.");
            return;
        }

        for (int i = first; i < first + 3; i++)
        {
            int count = counts.IsEmpty ? 0 : counts[i];
            Bus(24); // STZ $0E
            for (int slot = 0; ; slot++)
            {
                Bus(16);
                Step(8, 6, 6); // LDA #0, XBA
                Bus(24, 24); // LDA $0E, CMP count
                if (slot == count)
                {
                    Step(8, 8, 6); // BCS to next list or RTS
                    break;
                }
                Bus(16);
                Implied(2); // ASL, TAY
                AbsoluteIndexedWord(); // LDX abs,Y
                Call(); // JSR $D42A
                PackRecord();
                Step(8, 8, 8, 6, 8); // INC $0E
                Step(8, 8, 6); // BRA
            }
        }
        Return(); // $D3B2 or $D3F8
    }

    internal void PackRecord()
    {
        // $D42A..D43D. Reserve one record and multiply its index by 16.
        Bus(16);
        Step(8, 6, 6);
        Bus(32);
        Step(8, 8, 8, 8, 6, 8); // INC $6620
        Step(8, 8, 6);
        Bus(24);
        Implied(5);
        Step(8, 8, 6);

        // $D43F..D45E. Attributes, coordinates and PHX.
        for (int attribute = 0; attribute < 3; attribute++)
        {
            ReadIndexedByte();
            if (attribute < 2)
                Bus(16); // AND
            Step(8, 8, 8, 6, 8); // STA abs,Y
        }
        Step(8, 8, 6);
        ReadIndexedWord();
        AbsoluteIndexedWord();
        ReadIndexedWord();
        AbsoluteIndexedWord();
        PushWord();

        // $D45F..D478. The group selects two overlapping long reads.
        PointerIndex();
        Bus(48, 32, 48, 32);
        PullWord();
        PushWord();

        // $D479..D49B. TAY at $D484 precedes the first frame read.
        PointerIndex();
        Bus(56, 32);
        Implied(); // INY
        Bus(56, 32);
        PullWord();
        Bus(32);
        AbsoluteIndexedWord();
        Bus(32);
        AbsoluteIndexedWord();
        Step(8, 8, 6);
        Return();
    }

    private void PointerIndex()
    {
        ReadIndexedWord(); // LDA dp,X
        Bus(24, 32); // AND, STA $14
        Implied(2); // ASL, CLC
        Bus(32); // ADC $14
        Implied(); // TAX or TAY
    }

    // The position of each six-clock idle matters when HDMA halts the CPU.
    private void Call() => Step(8, 8, 8, 6, 8, 8);
    private void Return() => Step(8, 6, 6, 8, 8, 6);
    private void PushWord() => Step(8, 6, 8, 8);
    private void PullWord() => Step(8, 6, 6, 8, 8);
    private void ReadIndexedByte() => Step(8, 8, 6, 8);
    private void ReadIndexedWord() => Step(8, 8, 6, 8, 8);
    private void AbsoluteIndexedWord() => Step(8, 8, 8, 6, 8, 8);

    private void Bus(params ReadOnlySpan<int> costs)
    {
        ReadOnlySpan<byte> slow = [8, 8, 8, 8, 8, 8, 8];
        foreach (int cost in costs)
        {
            if ((cost & 7) != 0)
                throw new InvalidOperationException("Provide the idle cycles for this instruction.");
            Step(slow[..(cost / 8)]);
        }
    }

    private void Implied(int count = 1)
    {
        for (int i = 0; i < count; i++)
            Step(8, 6);
    }

    // A saved PC points to the next instruction, including a taken target.
    // Only expose it for the instrumented portions of the CPU path.
    private void StepTo(ushort next, params ReadOnlySpan<byte> cycles)
    {
        int prior = timing.Count;
        Step(cycles);
        if (timing.Count != prior)
            continuation = next;
    }

    private void Step(params ReadOnlySpan<byte> cycles)
    {
        int work = 0;
        foreach (byte cost in cycles)
            work += cost;
        hdma?.BeforeInstruction(timing.Clock, cycles, work);
        if (!timing.Instruction(work, cycles[^1], implied: work == 14))
            return;
        timing.Enter();
        timing.Return(X2BlockedNmiWorkPlanner.Run(timing.Clock));
    }
}
