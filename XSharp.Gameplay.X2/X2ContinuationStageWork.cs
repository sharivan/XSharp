namespace XSharp.Gameplay.X2;

/// <summary>
/// Nominal X2 USA foreground work on the accepted continuation route.
/// Both counts start after slot-zero resumption. Master clocks exclude
/// refresh, NMI, DMA, other task slots and wait time between admissions.
/// </summary>
public static class X2ContinuationStageWork
{
    // $EE04..EE06 PLD, PLP, RTS. $922F..9237 enters $9639 directly.
    private const int ReturnToMode = 36 + 28 + 42 + 16 + 3 * 24 + 24;
    // $9639 LDX and JSR (abs,X), $96AE LDX and JMP (abs,X),
    // $96BF LDX, untaken BNE and INC. D is aligned on all three loads.
    private const int DispatchMode = 24 + 62 + 24 + 46 + 24 + 16 + 38;

    /// <summary>$EE04 through the one-count wait at the end of $96CE.</summary>
    public const int GridReturn = ReturnToMode + DispatchMode + X2OpeningWorkClock.ResetWork;

    // $96D1 takes the nonzero branch to JMP $BC69. PHD, PEA and PLD
    // install D=$1E58. The next LDX $01 adds one six-clock internal cycle.
    private const int EnterSelector = 32 + 22 + 24 + 30 + 40 + 36 + (24 + 6) + 62;

    /// <summary>
    /// Open $96D1 gate through $BCA3, ending before the first list's LDY.
    /// $BC9C calls $DA55 again, then PHD, PEA and PLD install D zero.
    /// </summary>
    public const int OpenGate = EnterSelector + 46 + X2OpeningWorkClock.ClearActorWork + 30 + 40 + 36;
}
