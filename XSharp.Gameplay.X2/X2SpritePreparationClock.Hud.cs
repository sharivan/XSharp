namespace XSharp.Gameplay.X2;

internal sealed partial class X2SpritePreparationClock
{
    // Keep the same HDMA request and pending NMI across both JSRs. These
    // clocks are observations returned to the caller, never inputs.
    internal (long PostMain, long EventScan, long Hud, long Lists) BeforeLists(
        ushort previousX, ushort previousY, ushort x, ushort y, byte life, byte maximumLife,
        ReadOnlySpan<byte> bank29, byte stage, ReadOnlySpan<ushort> linkedPlacements = default,
        X2TriggerPlacementBuffer? placements = null, bool afterSmall = false, X2SmallPoolPlan? pool = null,
        bool afterTriggers = false, X2PauseGate pause = X2PauseGate.NoStart, ReadOnlySpan<byte> itemSlots = default,
        byte? selectedEnergy = null)
    {
        Span<X2CameraEventScan.ColumnTiming> columns = stackalloc X2CameraEventScan.ColumnTiming[11];
        int expected = X2SpriteCommandWorkPlanner.BeforeLists(previousX, previousY, x, y, life, maximumLife,
            out _, out bool visitedRecords, bank29, stage, linkedPlacements, placements, columns, pause, itemSlots, selectedEnergy);
        if (visitedRecords && (hdma != null || afterSmall))
            throw new NotSupportedException("This X2 clock needs empty camera columns.");

        if (pool.HasValue)
            FinishSmallPool(pool.Value);
        if (afterSmall)
            EmptyTriggers();
        if (afterSmall || afterTriggers)
            UpdateArmor();
        long postMain = timing.Clock.MasterCycles;
        long start = timing.Intrinsic;
        Return(); // $CF4E
        Call(); // $9902 JSR $DC50
        long events = timing.Clock.MasterCycles;
        CameraScan(previousX, previousY, x, y, columns, placements);

        Call(); // $9905 JSR $9F3E
        RejectPause(pause);
        Call(); // $9908 JSR $D25A
        long hud = timing.Clock.MasterCycles;
        Hud(life & 127, maximumLife, selectedEnergy);
        if (timing.Intrinsic - start != expected)
            throw new InvalidOperationException("Instruction work disagrees with the X2 post-main interval.");
        return (postMain, events, hud, timing.Clock.MasterCycles);
    }

    internal void RejectPause(X2PauseGate gate)
    {
        int expected = X2SpriteCommandWorkPlanner.PauseMasterCycles(gate);
        long start = timing.Intrinsic;
        Bus(32); // $9F3E LDA $1F4F
        Branch(gate == X2PauseGate.Locked);
        if (gate != X2PauseGate.Locked)
        {
            Bus(32); // LDA $0A56
            Implied(); // LSR A
            Branch(gate == X2PauseGate.Inhibited);
            if (gate != X2PauseGate.Inhibited)
            {
                Bus(32, 16); // LDA $09FF, AND #$7F
                Branch(gate == X2PauseGate.NoLife);
                if (gate != X2PauseGate.NoLife)
                {
                    Bus(32, 16); // LDA $0A13, AND #$10
                    Branch(true); // $9F55 BEQ $9F9C
                }
            }
        }
        Return();
        if (timing.Intrinsic - start != expected)
            throw new InvalidOperationException("Instruction work disagrees with the X2 pause check.");
    }

    // $DC50..DCE8. The planner already checked the placement stream.
    private void CameraScan(ushort previousX, ushort previousY, ushort x, ushort y,
        ReadOnlySpan<X2CameraEventScan.ColumnTiming> columns, X2TriggerPlacementBuffer? placements)
    {
        bool right = unchecked((short) (previousX - x)) < 0;
        bool horizontal = previousX >> 5 != x >> 5;
        PushByte();
        PushWord();
        PushByte();
        Step(8, 8, 6); // REP
        Bus(24);
        Implied();
        Bus(40, 40);
        Branch(right);
        Bus(24, 32, 40, 24, 32);
        Branch(!horizontal);
        if (horizontal)
        {
            Bus(40);
            if (right)
            {
                Implied();
                Bus(24, 32);
            }
            else
            {
                Bus(32);
                Branch(true);
            }
            SetScanBand();
            ScanColumn(x + (right ? 256 : 0), columns[0], placements);
        }

        Bus(40, 40); // $DCA0
        Branch(previousY == y);
        if (previousY != y)
        {
            bool up = unchecked((short) (y - previousY)) < 0;
            Branch(!up);
            SetScanBand();
            if (up)
                Branch(true);
            SetScanBand(); // $DCC8 starts one column left of the camera.
            for (int i = 0; i < 10; i++)
            {
                ScanColumn(x - 32 + i * 32, columns[i + 1], placements);
                Bus(32);
                Implied();
                Bus(24, 32);
                ChangeWord(); // DEC $06
                Branch(i != 9);
            }
        }
        PullByte();
        PullWord();
        PullByte();
        Return();
    }

    private void SetScanBand()
    {
        Bus(40);
        Implied();
        Bus(24, 32, 24, 32);
    }

    private void ScanColumn(int edge, X2CameraEventScan.ColumnTiming visit, X2TriggerPlacementBuffer? placements)
    {
        int prior = timing.Count;
        Call(); // JSR $DCE9
        PushByte();
        Step(8, 8, 6);
        Bus(16);
        PushByte();
        PullByte();
        Step(8, 8, 6);
        Bus(32, 24, 24);
        bool valid = unchecked((ushort) edge) < 0x2000;
        Branch(valid);
        if (valid)
        {
            Implied(5); // $DCFF four shifts and CLC
            Bus(24, 32, 48, 32);
            ChangeWord();
            ChangeWord(); // INC $10 twice
            Bus(48); // $DD11 LDA ($10)
            StepTo(0xDD15, 8, 8, 8, 8); // STA $10
            StepTo(0xDD18, 8, 8, 8); // LDY #$0001
            StepTo(0xDD1A, 8, 8, 8, 8); // LDA $14
            Bus(32); // CMP $10
            for (int i = 0; i < visit.Misses; i++)
            {
                Branch(true); // $DD1C
                ReadPlacementHeight();
                Branch(false); // $DD28
                NextPlacement();
                Branch(true); // $DD32 BRA $DD1A
                Bus(32);
            }

            Branch(visit.Hits != 0); // $DD1C
            if (visit.Hits != 0)
                MatchedRun(visit, placements);
        }
        if (visit.Hits == 0)
            Bus(24); // JMP $DDB3 from $DCFC or $DD1E
        PullByte();
        Return();
        if (timing.Count != prior)
            interruptedColumn = unchecked((ushort) edge) >> 5;
    }

    // $DD21 and $DDA7. With word Y, LDA ($14),Y always pays the
    // index penalty. The SEC that follows can lose its idle to NMI.
    private void ReadPlacementHeight()
    {
        Step(8, 8, 8, 8, 6, 8, 8);
        Implied();
        Bus(32, 32);
    }

    private void NextPlacement()
    {
        Bus(32);
        Implied();
        Bus(24, 32);
    }

    private void MatchedRun(X2CameraEventScan.ColumnTiming visit, X2TriggerPlacementBuffer? placements)
    {
        ReadPlacementHeight();
        Branch(true); // $DD28 BCC $DD34
        int next = visit.FirstAllocation;
        int limit = next + visit.AllocationCount;
        for (int i = 0; i < visit.Hits; i++)
        {
            Bus(48, 24); // $DD34 LDA ($14) and marker mask
            if (next < limit && placements!.Attempt(next).Hit == i)
                AllocatePlacement(placements.Attempt(next++));
            else
                Branch(true); // $DD39 BNE $DD98
            NextPlacement();
            Bus(32);
            bool end = i == visit.Hits - 1;
            Branch(end && !visit.TrailingMiss); // $DDA2 BEQ $DDB3
            if (end && !visit.TrailingMiss)
                break;

            Bus(24); // $DDA4 LDY #$0001
            ReadPlacementHeight();
            Branch(end); // $DDAE BCS $DDB3
            if (!end)
                Bus(24); // $DDB0 JMP $DD34
        }
    }

    private void Hud(int health, int maximum, byte? selectedEnergy)
    {
        PushByte(); // $D25A
        Step(8, 8, 6);
        Step(8, 8, 6);
        DispatchHud(); // $D25F -> $D4A7 -> $D4BB
        Bus(16, 24, 24, 16, 24, 16);
        Step(8, 8, 8, 8, 6, 8); // TSB $09FF
        Bus(16, 32, 32, 32, 16, 32, 24);
        for (int i = 0; i < 16; i++)
        {
            for (int field = 0; field < 4; field++)
            {
                Bus(16);
                StoreByte();
            }
            Implied(4);
            Bus(24);
            Branch(i != 15);
        }

        Bus(16, 32, 16, 32, 16, 24, 24, 16, 24, 32);
        Branch(true); // $D511 BMI, TSB forced a redraw
        Bus(16, 32);
        Branch(health < maximum);
        if (health >= maximum)
        {
            Bus(32, 32); // $D51D writes the capacity even on equality.
            health = maximum;
        }
        Bus(24, 16, 24, 24);
        Segments(health, filled: true);
        Bus(16);
        Step(8, 8, 8, 8, 6, 8); // $D566 TRB $09FF
        Bus(32);
        Implied();
        Bus(32, 24);
        Segments(maximum - health, filled: false);
        Bus(24);
        StoreByte();
        Bus(16);
        StoreByte();
        Return();

        DispatchHud(); // $D262 -> $D5D1
        if (selectedEnergy is byte stored)
            DrawWeaponBar(stored & 63);
        else
        {
            Bus(24); // $D6D1
            for (int i = 0; i < 8; i++)
            {
                Bus(16);
                StoreByte();
                Implied(4);
                Branch(i != 7);
            }
            Bus(16, 32);
            Return();
        }
        Call(); // $D265 JSR $D6E5 with $1F1F clear
        Bus(40);
        Branch(true);
        Return();

        Bus(40, 40, 40, 40, 24, 32, 24, 32); // $D268
        Step(8, 8, 6);
        Bus(32);
        Implied(2);
        Bus(40);
        Step(8, 8, 6);
        Bus(24, 32, 32);
        Call(); // $D291 JSR $D36D
    }

    // $D5E3 with a nonzero weapon selector. The second bar uses nine
    // initial entries and the same segment loops as the life bar.
    private void DrawWeaponBar(int energy)
    {
        Bus(32);
        Branch(true);
        Implied();
        StoreByte(); // LDA abs,Y has the same bus shape as STA abs,X here.
        Bus(16);
        StoreByte();
        Bus(24);
        for (int i = 0; i < 9; i++)
        {
            for (int field = 0; field < 4; field++)
            {
                Bus(16);
                StoreByte();
            }
            Implied(4);
            Bus(24);
            Branch(i != 8);
        }
        Bus(16, 32, 16, 32, 32);
        Implied();
        StoreByte();
        Branch(true);
        Bus(16, 16);
        Branch(energy < 28);
        if (energy >= 28)
        {
            Bus(16);
            StoreByte();
            Bus(16);
            energy = 28;
        }
        Bus(24, 16, 24, 24);
        Segments(energy, filled: true);
        StoreByte();
        Bus(16, 16);
        StoreByte();
        Bus(16, 24, 16);
        Implied();
        Bus(24, 24);
        Segments(28 - energy, filled: false);
        Bus(24);
        StoreByte();
        Bus(16);
        StoreByte();
        Return();
    }

    private void DispatchHud()
    {
        Call();
        Bus(16);
        Step(8, 6, 6); // XBA
        Bus(32);
        Implied();
        Step(8, 8, 8, 6, 8, 8); // JMP (abs,X)
    }

    // $D52C and $D572 share the full and partial component shapes.
    // Only the filled loop can finish before drawing a partial segment.
    private void Segments(int remaining, bool filled)
    {
        for (; ; remaining -= 8)
        {
            Bus(24);
            if (filled)
            {
                Branch(remaining == 0);
                if (remaining == 0)
                    return;
            }
            Implied();
            Bus(16, 24);
            Branch(remaining < 8);
            if (remaining < 8)
            {
                Step(8, 8, 8, 6, 8); // ASL $00
                Bus(24);
                Implied();
            }
            Bus(24);
            StoreByte();
            Implied();
            Bus(16, 24, 16);
            StoreByte();
            Implied(4);
            if (remaining < 8)
                return;
            Branch(true);
        }
    }

    private void Branch(bool taken)
    {
        if (taken)
            Step(8, 8, 6);
        else
            Bus(16);
    }

    private void PushByte() => Step(8, 6, 8);
    private void PullByte() => Step(8, 6, 6, 8);
    private void ChangeWord() => Step(8, 8, 8, 8, 6, 8, 8);
    private void StoreByte() => Step(8, 8, 8, 6, 8);
}
