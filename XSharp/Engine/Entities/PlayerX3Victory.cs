using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // S publishes a positive $1F36 after the player pass. S+1 installs
    // $1A/$00. Only S+2 dispatches $04:9D12. Preserve old positional saves.
    private enum X3VictoryPhase { None, Request, Initialize, AwaitLanding, Grounded, Wait, Command, Pose, Depart, Rise, Gone, Fade }
    [XSharp.Serialization.NamedSnapshotOnly] private X3VictoryPhase x3VictoryPhase;
    [XSharp.Serialization.NamedSnapshotOnly] private int x3VictoryDelay;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal bool X3VictoryBypass { get; set; }
    [XSharp.Serialization.NotSerializable] private bool x3VictoryFallStep;
    private bool X3VictoryActive => x3VictoryPhase != X3VictoryPhase.None;

    // Normal admission sets $1F39 at $00:9C24. Stage zero joins here
    // after the delayed fixed-slot handoff. Retest $1FAF for each decision.
    private bool X3VictoryPoseAllowed => !X3VictoryBypass &&
        Engine.GameManager?.Context is not CampaignContext { NativeStageVariant: 5 };

    internal void BeginX3Victory()
    {
        // $00:9C60 checks HP before looking at the completion status.
        if (X3VictoryActive || !Alive || Dying || Health <= 0) return;
        InputLocked = Invincible = true;
        victoryTimer = 0x1E0;
        x3VictoryPhase = X3VictoryPhase.Request;
    }

    private void EndX3Victory()
    {
        if (!X3VictoryActive) return;
        x3VictoryPhase = X3VictoryPhase.None;
        x3VictoryDelay = 0;
        X3VictoryBypass = false;
        x3VictoryFallStep = false;
        defeatControllerSpeed = null;
        victoryTimer = 0;
    }

    private void AdvanceX3Victory()
    {
        x3VictoryFallStep = false;
        if (Engine.Paused || x3VictoryPhase == X3VictoryPhase.Fade) return;
        if (x3VictoryPhase == X3VictoryPhase.Gone)
        {
            // $00:9DA2 starts the transition on the following dispatch.
            // Keep the existing 60-count fade and game-manager callback.
            x3VictoryPhase = X3VictoryPhase.Fade;
            Engine.OnPlayerTeleported();
            return;
        }

        // $00:9D61 decrements the room deadline first. Expiry skips both
        // update services, even if the player has yet to land.
        // Maoh's fixed slot signals before the player pass. That same
        // pass installs $1A while $D2 still holds 04. Only the following
        // dispatch runs the deadline at $00:9D61.
        bool openingSignal = Engine.CurrentStage == 0 && x3VictoryPhase == X3VictoryPhase.Request;
        if (!openingSignal && --victoryTimer == 0)
        {
            x3VictoryPhase = X3VictoryPhase.Gone;
            return;
        }
        switch (x3VictoryPhase)
        {
            case X3VictoryPhase.Request:
                // $04:81DD checks HP again before diverting to $04:A86C.
                if (Dying || Health <= 0)
                {
                    EndX3Victory();
                    return;
                }
                x3VictoryPhase = X3VictoryPhase.Initialize;
                break;
            case X3VictoryPhase.Initialize:
                WallJumping = jumping = false;
                ResetExternalVelocity();
                if (!HasFloorContact)
                {
                    // $04:9D46 loads the stationary $06:B2C0 row and
                    // animation $57. Only a later $02 dispatch can move.
                    Velocity = Vector.NULL_VECTOR;
                    SetState(PlayerState.FALL, 0);
                    x3VictoryPhase = X3VictoryPhase.AwaitLanding;
                    break;
                }

                // $04:9D64 samples integer coordinates. $04:9D7D changes
                // only VX. The next dispatch branches over the walk.
                bool right = Origin.X.Floor() - Engine.Camera.Left.Floor() < Consts.SCREEN_WIDTH / 2;
                Direction = right ? Direction.RIGHT : Direction.LEFT;
                defeatControllerSpeed = (right ? Physics.WalkingSpeed : -Physics.WalkingSpeed, ControllerVelocity.Y);
                Velocity = Vector.NULL_VECTOR;
                x3VictoryPhase = X3VictoryPhase.Grounded;
                break;
            case X3VictoryPhase.AwaitLanding:
                // $04:9D8A polls before moving. The engine exposes a single
                // floor contact for the ordinary room geometry.
                if (HasFloorContact)
                    x3VictoryPhase = X3VictoryPhase.Initialize;
                else
                    x3VictoryFallStep = true;
                break;
            case X3VictoryPhase.Grounded:
                // $04:9D98 branches directly to $04:9DB3, selecting idle $50.
                SetStandState();
                x3VictoryDelay = X3VictoryPoseAllowed ? 248 : 32;
                x3VictoryPhase = X3VictoryPhase.Command;
                break;
            case X3VictoryPhase.Command:
                // $04:9DF0 leaves the freshly loaded +$8B word intact.
                if (X3VictoryPoseAllowed) Engine.PlayVictorySound();
                x3VictoryPhase = X3VictoryPhase.Wait;
                break;
            case X3VictoryPhase.Wait:
                if (--x3VictoryDelay != 0) break;
                if (!X3VictoryPoseAllowed)
                {
                    BeginX3Departure();
                    break;
                }
                StartVictoryPosing();
                x3VictoryPhase = X3VictoryPhase.Pose;
                // $04:9E4A tests bit 7 before the script tick. Selector
                // $84 at $3F:CE0A spends 8 + 1 + 48 ticks before its marker.
                x3VictoryDelay = 8 + 1 + 48 + 1;
                break;
            case X3VictoryPhase.Pose:
                if (--x3VictoryDelay == 0) BeginX3Departure();
                break;
            case X3VictoryPhase.Depart:
                if (--x3VictoryDelay != 0) break;
                // $04:9E7A clears VX and installs VY before the first move.
                defeatControllerSpeed = null;
                Velocity = (0, -FixedSingle.FromSubpixels(0xAA6));
                CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
                SetState(PlayerState.TELEPORTING, 0);
                x3VictoryPhase = X3VictoryPhase.Rise;
                break;
            case X3VictoryPhase.Rise:
                PlaceWithoutCollision(Origin + Velocity);
                // $02:D58A compares both integer coordinates after the move.
                int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
                int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
                if (x is < -64 or >= 320 || y is < -64 or >= 288)
                {
                    Visible = false;
                    x3VictoryPhase = X3VictoryPhase.Gone;
                }
                break;
        }
    }

    private void BeginX3Departure()
    {
        StartTeleporting(false);
        x3VictoryPhase = X3VictoryPhase.Depart;
        // $04:9E68 reads selector $7F ($3F:CEA6) before its next tick.
        x3VictoryDelay = 5 + 2 + 1;
    }
}
