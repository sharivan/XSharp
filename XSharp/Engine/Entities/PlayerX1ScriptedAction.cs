namespace XSharp.Engine.Entities;

public partial class Player
{
    internal readonly record struct X1ScriptAction(byte Action, byte Step);

    // $81:8B57 and $81:8BB1 run independently of the outgoing locomotion
    // row. Report the selected action without changing Player.State or
    // inferring a handler from the displayed cell.
    internal X1ScriptAction? X1ScriptedAction
    {
        get
        {
            if (!UsesX1ActionHolds || IsX1OwnedAction(state) || introExitCenter.HasValue)
                return null;

            if (CrossingBossDoor)
            {
                if (!doorLanding)
                    return new(0x1C, 2);
                if (!doorLandingInitialized)
                    return new(0x1E, 0);
                // A fall can acquire floor contact after the action read.
                // The following dispatch switches to the standing handler.
                return new(0x1E, doorFloorReached && Standing ? (byte)4 : (byte)2);
            }
            // The panel can release after X's pass. The following player
            // visit binds idle again after the boss introduction starts.
            if (HoldDoorLanding)
                return new(0x1E, x1StandDuringDoorClose ? (byte)0 : (byte)4);

            return victoryPhase switch
            {
                X1VictoryPhase.Initialize => new(0x1A, 0),
                X1VictoryPhase.FallSetup or X1VictoryPhase.AwaitLanding => new(0x1A, 2),
                X1VictoryPhase.Walk => new(0x1A, 4),
                X1VictoryPhase.Centered => new(0x1A, 6),
                X1VictoryPhase.Wait => new(0x1A, 8),
                X1VictoryPhase.Pose => new(0x1A, 10),
                X1VictoryPhase.Depart => new(0x1A, 12),
                X1VictoryPhase.Rise => new(0x1A, 14),
                X1VictoryPhase.Gone or X1VictoryPhase.Fade => new(0x18, 0),
                // $84:A76D releases the boss hold after the player pass.
                // A pending victory leaves the incoming wait intact.
                X1VictoryPhase.Request when Standing && x1StandHeld => new(0x1E, 4),
                _ when X1ForcedWait && Standing => new(0x1E, x1StandHeld ? (byte)4 : (byte)0),
                _ => null
            };
        }
    }
}
