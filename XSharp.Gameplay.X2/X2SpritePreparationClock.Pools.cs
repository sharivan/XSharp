namespace XSharp.Gameplay.X2;

internal sealed partial class X2SpritePreparationClock
{
    internal static void ValidatePostSmall(ReadOnlySpan<byte> memory)
    {
        if (memory[0x9CE] == 0)
            throw new NotSupportedException("The post-small X2 clock requires an occupied display post.");
        if (memory[0x1F29] != 0 || memory[0x1F2A] != 0)
            throw new NotSupportedException("Expected ordinary X2 small-object and trigger pool gates.");
        // $D066 checks only the activation byte, even when the adjacent
        // byte still holds a value from the preceding occupant.
        for (int slot = 0x1D18; slot < 0x1E18; slot += 0x10)
            if (memory[slot] != 0)
                throw new NotSupportedException("An active X2 trigger needs its handler instruction path.");
    }

    private void EmptyTriggers()
    {
        long start = timing.Intrinsic;
        Bus(32); // $CF3C LDX $1F2A
        Branch(true);
        BeginPool(); // $CF46 JSR $D05E, $1D18..1E08 at stride $10
        for (int i = 0; i < 16; i++)
        {
            PoolHeader(active: false);
            PoolAdvance(i != 15);
        }
        EndPool();

        int expected = X2GraphicsTriggerWorkPlanner.NormalPoolSelectionMasterCycles
            + X2GraphicsTriggerWorkPlanner.ScanNormal([]);
        if (timing.Intrinsic - start != expected)
            throw new InvalidOperationException("Instruction work disagrees with the empty X2 trigger pool.");
    }

    internal void UpdateArmor()
    {
        long start = timing.Intrinsic;
        BeginPool(); // $CF49 JSR $CF80, $0AE8..0B28 at stride $20
        Follow(armor.Arms, true);
        Follow(armor.Body, true);
        Follow(armor.Legs, false);
        EndPool();
        PullWord(); // $CF4C PLD
        PullByte(); // $CF4D PLP
        if (timing.Intrinsic - start != X2GraphicsTriggerWorkPlanner.EmptyAuxiliaryMasterCycles + armor.UpdateExtra)
            throw new InvalidOperationException("Instruction work disagrees with the X2 armor update.");
    }

    private void Follow(X2ArmorSlotWork slot, bool more)
    {
        PoolHeader(slot.Active);
        if (slot.Active)
        {
            DirectByte(); // $CF8C LDA $0A
            Implied(2); // ASL, TAX
            Step(8, 8, 8, 8, 8, 6, 8, 8); // JSR ($F831,X)
            LongCall(); // $F833 JSL $0182FA
            DirectByte(); // LDX $01
            Branch(!slot.Initialize);
            if (slot.Initialize)
            {
                ModifyByte(); // INC $01
                DirectByte(); // STZ $18
                DirectByte(); // LDA $0B
                Implied(); // CLC
                DirectByte(); // ADC $10
                DirectByte(); // STA $16
            }
            for (int i = 0; i < 4; i++)
            {
                Bus(32);
                DirectByte(); // $8309..831B draw, image, attributes, +$19
            }
            Step(8, 8, 6); // REP #$20
            Bus(40);
            DirectWord(); // Only the integer X and Y words are copied.
            Bus(40);
            DirectWord();
            LongReturn();
            Return();
        }
        PoolAdvance(more);
    }

    private void BeginPool()
    {
        Call();
        Step(8, 8, 6); // REP
        Bus(24); // LDA #base
    }

    private void EndPool()
    {
        Step(8, 8, 6); // SEP
        Return();
    }

    private void PoolHeader(bool active)
    {
        Implied(); // TCD
        Step(8, 8, 6); // SEP
        Step(8, 8, 6, 8); // LDA $00. Every direct page is unaligned.
        Branch(!active); // BEQ skips the handler.
    }

    private void PoolAdvance(bool more)
    {
        Step(8, 8, 6); // REP, clear carry
        Implied(); // TDC
        Bus(24, 24); // ADC #stride, CMP #end
        Branch(more);
    }
}
