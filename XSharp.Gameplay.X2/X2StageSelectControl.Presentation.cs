namespace XSharp.Gameplay.X2;

public sealed partial class X2StageSelectControl
{
    private int selectorIndex, selectorWait, fadeDelay;
    public byte PresentationStage { get; private set; }
    public byte PresentationPhase { get; private set; }
    public byte PresentationStep { get; private set; }
    public byte PresentationTimer { get; private set; }

    private void CompletePresentationWork(X2StageWork work)
    {
        switch (work.Service)
        {
            case X2StageService.DisplayList:
                if (++listIndex < PresentationLists.Length)
                    PendingWork = new X2StageWork(X2StageService.DisplayList, PresentationLists[listIndex]);
                else
                {
                    // $BA4E saves the stage only after the fourth yield.
                    PresentationStage = Stage;
                    Stage = 13;
                    PendingWork = new X2StageWork(X2StageService.ObjectGraphics, (byte) (PresentationStage - 1));
                }
                break;
            case X2StageService.ObjectGraphics:
                PendingWork = new X2StageWork(X2StageService.SetupCommand, 0x20);
                break;
            case X2StageService.SetupCommand:
                PresentationPhase = 2;
                break;
        }
    }

    // $B9DB..BC68 has no input skip. The $1F timers count down through
    // zero and take their transition only on the following negative test.
    private void AdvancePresentation()
    {
        switch (PresentationPhase)
        {
            case 2:
                if (PresentationTimer < 32)
                    Brightness = (byte) (PresentationTimer++ >> 1);
                else
                {
                    PresentationTimer = 28;
                    PresentationPhase = 4;
                }
                break;
            case 4:
            case 8:
                if (--PresentationTimer == 0)
                {
                    PresentationTimer = 31;
                    PresentationPhase += 2;
                }
                break;
            case 6:
            case 10:
            case 14:
                if (PresentationTimer != 0xFF)
                    PresentationTimer = unchecked((byte) (PresentationTimer - 1));
                else
                {
                    if (PresentationPhase == 6)
                        PresentationTimer = 60;
                    else if (PresentationPhase == 14)
                        PresentationTimer = 90;
                    PresentationPhase += 2;
                }
                break;
            case 12:
                AdvanceSelectors();
                break;
            case 16:
                if (PresentationTimer != 0 && --PresentationTimer != 0)
                    return;
                if (fadeDelay != 0 && --fadeDelay != 0)
                    return;

                // $BC49 blocks in $8619, including the final forced blank
                // yield. The original stage is unavailable until it returns.
                if (Brightness == 0x80)
                {
                    Stage = PresentationStage;
                    Submode = 4;
                    PresentationPhase = PresentationStep = 0;
                }
                else if (Brightness == 0)
                {
                    Brightness = 0x80;
                    fadeDelay = 1;
                }
                else
                {
                    Brightness--;
                    fadeDelay = 2;
                }
                break;
        }
    }

    private void AdvanceSelectors()
    {
        var waits = PresentationWaits(PresentationStage);
        switch (PresentationStep)
        {
            case 0:
                PresentationTimer = 31;
                selectorWait = waits[0];
                PresentationStep = 2;
                break;
            case 2:
                if (PresentationTimer == 0xFF)
                    PresentationStep = 4;
                else
                    PresentationTimer = unchecked((byte) (PresentationTimer - 1));
                break;
            case 4:
                // $BBB1 tests bit 7 before advancing. A selector already
                // flagged at assignment still takes one visit to consume.
                if (selectorWait != 0)
                    selectorWait--;
                else if (++selectorIndex < waits.Length)
                    selectorWait = waits[selectorIndex];
                else
                {
                    PresentationTimer = 20;
                    PresentationStep = 6;
                }
                break;
            case 6 when --PresentationTimer == 0:
                PresentationTimer = 31;
                PresentationPhase = 14;
                break;
        }
    }

    // Timing only. For each selector in the $06:98D7 lists, sum $08:C673
    // durations before the first negative flag. The source test walks the
    // stage tables and the original scripts independently.
    internal static ReadOnlySpan<byte> PresentationWaits(byte stage) => stage switch
    {
        1 => [24, 44],
        2 => [9, 9, 9, 9, 9, 9, 9, 9, 0],
        3 => [116],
        4 => [12, 12, 6, 6, 6, 6, 6, 14, 14, 6],
        5 => [37],
        6 => [12, 93],
        7 => [42, 0, 18],
        8 => [79, 92],
        _ => throw new ArgumentOutOfRangeException(nameof(stage))
    };
}
