namespace XSharp.Engine.Entities;

public partial class Player
{
    // $1F36 is visible to the stage before $08:95DC requests player action
    // $1A. Its first handler ($08:B0C2) runs on the next player visit.
    private enum X2VictoryPhase { None, Request, Initialize, AwaitLanding, Grounded }
    [XSharp.Serialization.NamedSnapshotOnly] private X2VictoryPhase x2VictoryPhase;
    [XSharp.Serialization.NotSerializable] private bool x2VictoryFallStep;
    private bool X2VictoryActive => x2VictoryPhase != X2VictoryPhase.None;

    internal void BeginX2Victory()
    {
        if (X2VictoryActive) return;
        InputLocked = Invincible = true;
        victoryTimer = 0x1E0; // $00:9938 sets the room timeout without decrementing it.
        x2VictoryPhase = X2VictoryPhase.Request;
    }

    private void EndX2Victory()
    {
        if (!X2VictoryActive) return;
        x2VictoryPhase = X2VictoryPhase.None;
        x2VictoryFallStep = false;
        defeatControllerSpeed = null;
        victoryTimer = 0;
    }

    private void AdvanceX2Victory()
    {
        x2VictoryFallStep = false;
        if (Engine.Paused) return;

        // Under continuous admission $00:99EA precedes each player call.
        // The host still owns the later departure and teleport sequence.
        if (victoryTimer != 0) victoryTimer--;
        switch (x2VictoryPhase)
        {
            case X2VictoryPhase.Request:
                x2VictoryPhase = X2VictoryPhase.Initialize; // $08:C664, $1A/$00
                break;
            case X2VictoryPhase.Initialize:
                if (!HasFloorContact)
                {
                    // $08:B0F4 selects $02 and loads the stationary fall
                    // record. The first accelerated step belongs to $B13D.
                    StopMoving();
                    x2VictoryPhase = X2VictoryPhase.AwaitLanding;
                    break;
                }

                // $08:B104 selects $04. The horizontal register is written
                // without integrating a step or walking toward the center.
                bool right = Origin.X.Floor() - Engine.Camera.Left.Floor() < Consts.SCREEN_WIDTH / 2;
                Direction = right ? Direction.RIGHT : Direction.LEFT;
                defeatControllerSpeed = (right ? Physics.WalkingSpeed : -Physics.WalkingSpeed, ControllerVelocity.Y);
                StopMoving();
                x2VictoryPhase = X2VictoryPhase.Grounded;
                break;
            case X2VictoryPhase.AwaitLanding:
                // $08:B138 returns to $00. Setup runs on a later call.
                if (HasFloorContact)
                    x2VictoryPhase = X2VictoryPhase.Initialize;
                else
                    x2VictoryFallStep = true;
                break;
        }
    }
}
