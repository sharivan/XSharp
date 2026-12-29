namespace XSharp.Gameplay.X2;

internal sealed partial class X2SpritePreparationClock
{
    // $DD39 falls through for a free marker. The camera planner has already
    // attempted the reservation. Replaying the header scan from the mutated
    // bank here would consume a second slot and delay the next column.
    private void AllocatePlacement(X2TriggerPlacementBuffer.Allocation allocation)
    {
        StepTo(0xDD3B, 8, 8);
        StepTo(0xDD3C, 8, 6);
        StepTo(0xDD3D, 8, 6);
        StepTo(0xDD3F, 8, 8, 8, 8, 6, 8, 8);
        StepTo(0xDD41, 8, 8, 8, 8);
        StepTo(0xDD42, 8, 6, 8); // PHB
        StepTo(0xDD44, 8, 8, 6);
        StepTo(0xDD46, 8, 8);
        StepTo(0xDD47, 8, 6, 8);
        StepTo(0xDD48, 8, 6, 6, 8);
        StepTo(0xDD4A, 8, 8, 6);
        StepTo(0xDD4C, 8, 8, 8, 8, 8, 8);
        StepTo(0xDD4F, 8, 8, 8);
        StepTo(0xDD50, 8, 6);
        StepTo(0xDD51, 8, 6);
        StepTo(0xDA70, 8, 8, 8, 8, 6, 8, 8, 8); // JSL
        StepTo(0xDA72, 8, 8, 6);

        // The four handlers share a word-header loop. Only the base,
        // stride and end operands differ. SEP on success preserves Z.
        ushort start = allocation.Pool switch
        {
            0 => 0xDA7D, 1 => 0xDA97, 2 => 0xDACB, 3 => 0xDAE5,
            _ => throw new NotSupportedException("Unknown X2 placement pool.")
        };
        StepTo(start, 8, 8, 8, 6, 8, 8);
        StepTo((ushort)(start + 2), 8, 8, 6);
        StepTo((ushort)(start + 5), 8, 8, 8);
        for (int i = 0; i < allocation.Skipped; i++)
        {
            StepTo((ushort)(start + 8), 8, 8, 8, 6, 8, 8);
            StepTo((ushort)(start + 10), 8, 8);
            StepTo((ushort)(start + 11), 8, 6);
            StepTo((ushort)(start + 12), 8, 6);
            StepTo((ushort)(start + 15), 8, 8, 8);
            StepTo((ushort)(start + 16), 8, 6);
            StepTo((ushort)(start + 19), 8, 8, 8);
            if (!allocation.Success && i == allocation.Skipped - 1)
                StepTo((ushort)(start + 21), 8, 8);
            else
                StepTo((ushort)(start + 5), 8, 8, 6);
        }

        if (allocation.Success)
        {
            StepTo((ushort)(start + 8), 8, 8, 8, 6, 8, 8);
            StepTo(0xDAFF, 8, 8, 6);
            StepTo(0xDB01, 8, 8, 6);
        }
        else
        {
            StepTo((ushort)(start + 23), 8, 8, 6);
            StepTo((ushort)(start + 25), 8, 8);
        }

        StepTo(0xDD55, 8, 6, 6, 8, 8, 8); // RTL
        if (allocation.Success)
            PublishPlacement();
        else
            StepTo(0xDD95, 8, 8, 6);
        StepTo(0xDD97, 8, 8, 6);
        StepTo(0xDD98, 8, 6, 6, 8);
    }

    private void PublishPlacement()
    {
        StepTo(0xDD57, 8, 8);
        StepTo(0xDD59, 8, 8, 6);
        StepTo(0xDD5A, 8, 6, 8);
        StepTo(0xDD5C, 8, 8);
        StepTo(0xDD5D, 8, 6, 8);
        StepTo(0xDD5E, 8, 6, 6, 8);
        StepTo(0xDD60, 8, 8);
        StepTo(0xDD62, 8, 8, 8, 8, 8); // Mark the row in bank $7E.
        StepTo(0xDD63, 8, 6, 6, 8);
        StepTo(0xDD66, 8, 8, 8);

        for (int pc = 0xDD66; pc < 0xDD84; pc += 6)
        {
            StepTo((ushort)(pc + 2), 8, 8, 8, 8, 6, 8);
            StepTo((ushort)(pc + 3), 8, 6);
            StepTo((ushort)(pc + 6), 8, 8, 8, 6, 8);
        }
        StepTo(0xDD86, 8, 8, 8, 8, 6, 8);
        StepTo(0xDD88, 8, 8);
        StepTo(0xDD8B, 8, 8, 8, 6, 8);
        StepTo(0xDD8E, 8, 8, 8, 6, 8, 6, 8); // INC $0000,X
        StepTo(0xDD90, 8, 8, 6);
        StepTo(0xDD92, 8, 8, 8, 8);
        StepTo(0xDD95, 8, 8, 8, 6, 8, 8);
    }
}
