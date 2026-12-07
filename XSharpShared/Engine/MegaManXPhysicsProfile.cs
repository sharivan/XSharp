namespace XSharp.Engine;

/// <summary>X1-specific overrides of the shared player movement defaults.</summary>
public sealed record MegaManXPhysicsProfile : PlayerPhysicsProfile
{
    public override bool TopLadderClimbMovesBeforeTimer => true;
    public MegaManXPhysicsProfile()
    {
        Name = "x1";
        PauseAfterWalkingAnimation = false;
        CollisionBox = ((0, -1), (-7, -17), (7, 17));
        LadderMovementInputLatency = 0;
        LadderDescentInputLatency = 0;
        UseOriginalLadderTiming = true;
        LadderMountDuration = 7;
        TopLadderDescendOffset = 24;
    }
}
