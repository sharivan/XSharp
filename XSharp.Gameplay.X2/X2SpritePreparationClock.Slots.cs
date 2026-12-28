namespace XSharp.Gameplay.X2;

internal sealed partial class X2SpritePreparationClock
{
    // The old $09CE post is still live while slot one can register a
    // decoder. Visit has already performed the registration exactly once.
    // Only replay the instruction costs here, on the same interrupt line.
    internal void ScanToDecoder(X2ObjectGraphicsPhase phase, X2ObjectGraphicsVisit visit)
    {
        long start = timing.Intrinsic;
        if (phase == X2ObjectGraphicsPhase.Inactive)
            InactiveSlot();
        else if (phase == X2ObjectGraphicsPhase.Requested && visit.RegisteredDecoder)
            FirstObjectLoad();
        else
            timing.CompleteCheckpoint(visit.IntrinsicMasterCycles,
                "An interrupted X2 object transfer requires the live slot-one instruction path.");
        if (timing.Intrinsic - start != visit.IntrinsicMasterCycles)
            throw new InvalidOperationException("Instruction work disagrees with X2 slot one.");

        start = timing.Intrinsic;
        for (int slot = 2; slot <= 5; slot++)
        {
            NextSlot(decoder: false);
            InactiveSlot();
        }
        NextSlot(decoder: true);
        if (timing.Intrinsic - start != X2ObjectGraphicsLoader.ScanInactiveSlotsToDecoderMasterCycles)
            throw new InvalidOperationException("Instruction work disagrees with the X2 task scan.");
    }

    private void InactiveSlot()
    {
        StepTo(0x810C, 8, 8, 6, 8); // LDA $30,X
        StepTo(0x810E, 8, 8);
        StepTo(0x8110, 8, 8);
        StepTo(0x8112, 8, 8);
        StepTo(0x8118, 8, 8, 6);
    }

    private void NextSlot(bool decoder)
    {
        StepTo(0x8119, 8, 6); // TXA
        StepTo(0x811A, 8, 6); // CLC
        StepTo(0x811C, 8, 8); // ADC #$10
        StepTo(0x811D, 8, 6); // TAX
        StepTo(0x811F, 8, 8); // CPX #$60
        if (decoder)
        {
            StepTo(0x812B, 8, 8, 6);
            return;
        }
        StepTo(0x8121, 8, 8);
        StepTo(0x8123, 8, 8); // CPX #$70
        StepTo(0x810A, 8, 8, 6);
    }

    private void YieldTask(bool wordIndices)
    {
        // $815F pushes the original index widths before setting X8.
        if (wordIndices)
        {
            StepTo(0x8160, 8, 6, 8, 8);
            StepTo(0x8161, 8, 6, 8, 8);
        }
        else
        {
            StepTo(0x8160, 8, 6, 8);
            StepTo(0x8161, 8, 6, 8);
        }
        StepTo(0x8162, 8, 6, 8);
        StepTo(0x8164, 8, 8, 6);
        StepTo(0x8166, 8, 8, 6);
        StepTo(0x8169, 8, 8, 8); // LDA #$0102
        StepTo(0x8175, 8, 8, 6);
        StepTo(0x8177, 8, 8, 8);
        StepTo(0x8179, 8, 8, 6, 8, 8);
        StepTo(0x817A, 8, 6); // TSC
        StepTo(0x817C, 8, 8, 6, 8, 8);
        StepTo(0x817E, 8, 8, 6); // SEP #$30
        StepTo(0x8118, 8, 8, 6);
    }

    private void FirstObjectLoad()
    {
        StepTo(0x810C, 8, 8, 6, 8);
        StepTo(0x810E, 8, 8);
        StepTo(0x8139, 8, 8, 6);
        StepTo(0x813B, 8, 8, 8);
        StepTo(0x813D, 8, 8);
        StepTo(0x813F, 8, 8, 6, 8);
        StepTo(0x8141, 8, 8, 6, 8);
        StepTo(0x8142, 8, 6, 6); // XBA
        StepTo(0x8144, 8, 8, 6, 8);
        StepTo(0x8145, 8, 6);
        StepTo(0xAD38, 8, 8, 8, 6, 8, 8);

        // Select the first resource using the stage and the side of
        // the graphics splitter. Index registers stay 16-bit at $AD66.
        StepTo(0xAD3A, 8, 8, 6);
        StepTo(0xAD3D, 8, 8, 8);
        StepTo(0xAD3E, 8, 6);
        StepTo(0xAD41, 8, 8, 8, 8, 8);
        StepTo(0xAD42, 8, 6, 6, 8);
        StepTo(0xAD44, 8, 8, 8, 8);
        StepTo(0xAD46, 8, 8, 8, 8);
        StepTo(0xAD48, 8, 8, 8, 8);
        StepTo(0xAD4B, 8, 8, 8, 8, 8);
        StepTo(0xAD4E, 8, 8, 8);
        StepTo(0xAD4F, 8, 6);
        StepTo(0xAD51, 8, 8, 8, 8);
        StepTo(0xAD54, 8, 8, 8, 8, 8);
        StepTo(0xAD57, 8, 8, 8);
        StepTo(0xAD58, 8, 6);
        StepTo(0xAD59, 8, 6);
        StepTo(0xAD5C, 8, 8, 8, 6, 8, 8);
        StepTo(0xAD5D, 8, 6);
        StepTo(0xAD5F, 8, 8, 8, 8);
        StepTo(0xAD60, 8, 6);
        StepTo(0xAD63, 8, 8, 8, 6, 8, 8);
        StepTo(0xAD64, 8, 6);
        StepTo(0xAD66, 8, 8, 6);
        StepTo(0xAD69, 8, 8, 8, 6, 8);
        StepTo(0xAD6B, 8, 8);
        StepTo(0xAD6D, 8, 8);
        StepTo(0xAD6F, 8, 8, 8);
        StepTo(0xB23F, 8, 8, 8, 6, 8, 8);

        // Register $B25E in slot six and set the busy latch at $F5.
        StepTo(0xB240, 8, 6, 8, 8);
        StepTo(0xB241, 8, 6, 8, 8);
        StepTo(0xB242, 8, 6, 8);
        StepTo(0xB243, 8, 6, 8, 8);
        StepTo(0xB245, 8, 8, 6);
        StepTo(0xB247, 8, 8, 6);
        StepTo(0xB24A, 8, 8, 8);
        StepTo(0xB24B, 8, 6);
        StepTo(0xB24E, 8, 8, 8);
        StepTo(0xB250, 8, 8);
        StepTo(0x81A0, 8, 8, 8, 6, 8, 8);
        StepTo(0x81A1, 8, 6, 8);
        StepTo(0x81A3, 8, 8, 6);
        StepTo(0x81A5, 8, 8, 6, 8, 8);
        StepTo(0x81A8, 8, 8, 8);
        StepTo(0x81AA, 8, 8, 6, 8, 8);
        StepTo(0x81AB, 8, 6, 6, 8);
        StepTo(0xB253, 8, 6, 6, 8, 8, 6);
        StepTo(0xB255, 8, 8, 6);
        StepTo(0xB257, 8, 8);
        StepTo(0xB259, 8, 8, 8);
        StepTo(0xB25A, 8, 6, 6, 8, 8);
        StepTo(0xB25B, 8, 6, 6, 8);
        StepTo(0xB25C, 8, 6, 6, 8, 8);
        StepTo(0xB25D, 8, 6, 6, 8, 8);
        StepTo(0xAD72, 8, 6, 6, 8, 8, 6);
        StepTo(0xADC9, 8, 8, 8, 6, 8, 8);
        StepTo(0xADCA, 8, 6, 8);
        StepTo(0xADCC, 8, 8);
        StepTo(0xADCD, 8, 6, 8);
        StepTo(0xADCE, 8, 6, 6, 8);
        StepTo(0x815F, 8, 8, 8, 6, 8, 8);
        YieldTask(wordIndices: true);
    }
}
