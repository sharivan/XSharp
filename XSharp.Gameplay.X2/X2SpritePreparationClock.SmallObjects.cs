using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

internal readonly record struct X2EarlySmallSlot(X2RisingDustVisit Dust, X2PaletteGate Palette);

internal sealed partial class X2SpritePreparationClock
{
    private static X2EarlySmallSlot[] PlanEarlierSlots(ReadOnlySpan<byte> memory, int owner,
        ReadOnlySpan<byte> bank06, ushort cameraX, ushort cameraY, Span<byte> counts)
    {
        ushort playerX = BinaryPrimitives.ReadUInt16LittleEndian(memory[0x9DD..]);
        ushort playerY = BinaryPrimitives.ReadUInt16LittleEndian(memory[0x9E0..]);
        var earlier = new X2EarlySmallSlot[(owner - 0x1818) / 32];
        for (int i = 0; i < earlier.Length; i++)
        {
            var slot = memory.Slice(0x1818 + i * 32, 32);
            if (slot[0] == 0)
                continue;
            if (slot[10] != 0x33)
            {
                earlier[i] = new(PlanDust(slot, cameraX, cameraY, counts), default);
                continue;
            }

            // $F20A has a separate stage-eight gate. The weather plan
            // already requires stage two. No palette script is accessed
            // when the live player is outside the activation rectangle.
            if (slot[1] != 4 || slot[11] > 0x47 || bank06.Length != 0x8000)
                throw new NotSupportedException("Expected an active X2 palette program with bank 06 bounds.");
            var gate = X2PaletteUploadTask.Gate(bank06, slot[11], playerX, playerY, memory[0x9FF]);
            if (gate is X2PaletteGate.Open or X2PaletteGate.NoHealth)
                throw new NotSupportedException("Expected a live player outside the palette activation bounds.");
            earlier[i] = new(default, gate);
        }
        return earlier;
    }

    private long EarlierSlots(ReadOnlySpan<X2EarlySmallSlot> earlier, List<X2RisingDustTiming> effects,
        List<X2PaletteGateTiming> palettes)
    {
        long start = timing.Intrinsic;
        Bus(32); // $CF2F LDX $1F29
        Branch(true);
        long entry = timing.Clock.MasterCycles;
        Call(); // $CF39 JSR $D008
        Step(8, 8, 6);
        Bus(24); // LDA #$1818
        int expected = X2GraphicsTriggerWorkPlanner.NormalPoolSelectionMasterCycles + 92 + earlier.Length * 194;
        for (int i = 0; i < earlier.Length; i++)
        {
            var slot = earlier[i];
            bool palette = slot.Palette != X2PaletteGate.Open;
            bool active = palette || slot.Dust.Path != X2RisingDustPath.Inactive;
            PoolHeader(active);
            if (active)
            {
                CallSmallHandler();
                ushort address = (ushort) (0x1818 + i * 32);
                if (palette)
                {
                    long handler = timing.Clock.MasterCycles;
                    RejectedPalette(slot.Palette);
                    palettes.Add(new(address, handler, timing.Clock.MasterCycles));
                    expected += 76 + 70 + 46 + X2PaletteUploadTask.GateClocks(slot.Palette) + 66;
                }
                else
                {
                    effects.Add(RisingDust(address, slot.Dust));
                    expected += slot.Dust.IntrinsicMasterCycles;
                }
                Return(); // $F7DA or $F72F RTS
                expected += 174 + 104;
            }
            PoolAdvance(true); // At least the weather owner follows.
        }

        PoolHeader(active: true);
        CallSmallHandler(); // Leave the clock at $07:F6C9.
        expected += 82 + 180 + 62; // Active header, dispatch and JSL.
        if (timing.Intrinsic - start != expected)
            throw new InvalidOperationException("Instruction work disagrees with the X2 pre-weather slots.");
        return entry;
    }

    private void CallSmallHandler()
    {
        Bus(16); // $D014 LDA #$80
        ModifyByte(); // TRB $0E
        DirectByte();
        Implied(2);
        Step(8, 8, 8, 8, 8, 6, 8, 8); // JSR ($F653,X)
        LongCall(); // $F72B, $F754 or $F7D6
    }

    private void RejectedPalette(X2PaletteGate gate)
    {
        DirectByte(); // $01:F1BB
        Step(8, 8, 8, 6, 8, 8);
        Bus(32, 16); // $F20A
        Branch(true);
        Call();
        Step(8, 8, 6); // $F224
        Bus(32, 16);
        Branch(false);
        Step(8, 8, 6);
        DirectWord();
        Bus(24);
        Implied(4); // Selector times eight, TAX
        Bus(40);
        AbsoluteIndexedWord(); // $F23B CMP $EE5B,X
        Branch(gate == X2PaletteGate.BelowX);
        if (gate != X2PaletteGate.BelowX)
        {
            AbsoluteIndexedWord();
            Branch(gate == X2PaletteGate.AboveX);
            if (gate != X2PaletteGate.AboveX)
            {
                Bus(40);
                AbsoluteIndexedWord();
                Branch(gate == X2PaletteGate.BelowY);
                if (gate == X2PaletteGate.AboveY)
                {
                    AbsoluteIndexedWord();
                    Branch(true);
                }
            }
        }
        Step(8, 8, 6); // $F255 SEP
        Step(8, 8, 6); // REP
        Return();
        Branch(true); // $F219 BCC
        LongReturn();
    }
}
