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

    private void EmptyPools()
    {
        long start = timing.Intrinsic;
        Bus(32); // $CF3C LDX $1F2A
        Branch(true);
        EmptyPool(16); // $CF46 JSR $D05E, $1D18..1E08 at stride $10
        EmptyPool(3); // $CF49 JSR $CF80, $0AE8..0B28 at stride $20
        PullWord(); // $CF4C PLD
        PullByte(); // $CF4D PLP

        int expected = X2GraphicsTriggerWorkPlanner.NormalPoolSelectionMasterCycles
            + X2GraphicsTriggerWorkPlanner.ScanNormal([])
            + X2GraphicsTriggerWorkPlanner.EmptyAuxiliaryMasterCycles;
        if (timing.Intrinsic - start != expected)
            throw new InvalidOperationException("Instruction work disagrees with the empty X2 pools.");
    }

    private void EmptyPool(int slots)
    {
        Call();
        Step(8, 8, 6); // REP
        Bus(24); // LDA #base
        for (int i = 0; i < slots; i++)
        {
            PoolHeader(active: false);
            PoolAdvance(i + 1 < slots);
        }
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
