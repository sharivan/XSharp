using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $1F36 is visible to the stage before $08:95DC requests player action
    // $1A. Its first handler ($08:B0C2) runs on the next player visit.
    private enum X2VictoryPhase { None, Request, Initialize, AwaitLanding, Grounded, Command, Wait, Pose, Depart, Rise, Gone, Fade }
    [XSharp.Serialization.NamedSnapshotOnly] private X2VictoryPhase x2VictoryPhase;
    [XSharp.Serialization.NamedSnapshotOnly] private int x2VictoryDelay;
    [XSharp.Serialization.NamedSnapshotOnly] private X2CapsulePlayerAnimation x2VictoryPose;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal bool X2VictoryBypass { get; set; }
    [XSharp.Serialization.NotSerializable] private bool x2VictoryFallStep;
    internal bool X2VictoryActive => x2VictoryPhase != X2VictoryPhase.None;
    internal bool X2VictoryScanning => x2VictoryPhase is not (X2VictoryPhase.None or X2VictoryPhase.Fade);
    private bool X2VictoryPoseAllowed => !X2VictoryBypass &&
        Engine.GameManager?.Context is not CampaignContext { NativeStageVariant: 5 };

    internal void BeginX2Victory()
    {
        if (X2VictoryActive || !Alive || Dying || Health <= 0) return;
        InputLocked = Invincible = true;
        victoryTimer = 0x1E0; // $00:9938 sets the room timeout without decrementing it.
        x2VictoryPhase = X2VictoryPhase.Request;
    }

    private void EndX2Victory()
    {
        if (!X2VictoryActive) return;
        x2VictoryPhase = X2VictoryPhase.None;
        x2VictoryDelay = 0;
        x2VictoryPose = null;
        X2VictoryBypass = false;
        x2VictoryFallStep = false;
        defeatControllerSpeed = null;
        victoryTimer = 0;
    }

    private void AdvanceX2Victory()
    {
        x2VictoryFallStep = false;
        if (Engine.Paused || x2VictoryPhase == X2VictoryPhase.Fade) return;
        if (x2VictoryPhase == X2VictoryPhase.Gone)
        {
            x2VictoryPhase = X2VictoryPhase.Fade;
            Engine.OnPlayerTeleported();
            return;
        }
        // $00:99EA counts the room timeout before dispatching the player,
        // even when the floor has not yet appeared.
        if (--victoryTimer == 0)
        {
            x2VictoryPhase = X2VictoryPhase.Gone;
            return;
        }
        switch (x2VictoryPhase)
        {
            case X2VictoryPhase.Request:
                x2VictoryPhase = X2VictoryPhase.Initialize; // $08:C664, $1A/$00
                break;
            case X2VictoryPhase.Initialize:
                // $08:B0C4 copies the previous scroll, including the pulse,
                // to both requested limits before this camera pass. The
                // existing bounds controller advances the effective pair.
                if (Engine.CurrentStage == 12 && Engine.CurrentCheckpoint?.Point == 1)
                {
                    var camera = Engine.Camera;
                    var bounds = Engine.CameraConstraintsBox;
                    var pin = new Box(bounds.Left, camera.EventScroll.Y, bounds.Width, camera.Height);
                    if (NativeCameraBoundsController.FindX2(Engine)?.TrySetSceneBounds(pin, out _) != true)
                        Engine.CameraConstraintsBox = pin;
                }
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
            case X2VictoryPhase.Grounded:
                // $08:B15B, B198 and B1C0 read the variant independently.
                SetStandState();
                x2VictoryDelay = X2VictoryPoseAllowed ? 0x128 : 0x20;
                x2VictoryPhase = X2VictoryPhase.Command;
                break;
            case X2VictoryPhase.Command:
                if (X2VictoryPoseAllowed) Engine.PlayVictorySound();
                x2VictoryPhase = X2VictoryPhase.Wait;
                break;
            case X2VictoryPhase.Wait:
                if (--x2VictoryDelay != 0) break;
                if (!X2VictoryPoseAllowed)
                {
                    BeginX2Departure();
                    break;
                }
                EnterVictoryPose();
                // Selector $76 is also used by the armor capsule. $B1EC
                // selects its first cell on this visit.
                x2VictoryPose = new();
                x2VictoryPose.Advance();
                x2VictoryPhase = X2VictoryPhase.Pose;
                break;
            case X2VictoryPhase.Pose:
                var step = x2VictoryPose.Advance();
                if (step.Finished)
                    BeginX2Departure();
                else if (step.CrystalAndSound)
                {
                    // $08:B206 issues the cue even when $BFD0 finds no slot.
                    if (!Engine.PlayNativeSound(OriginalGame.X2, 0x1D, "Boss victory pose", GetType().FullName))
                        PlaySound("X Upgrade Complete");
                    if (Engine.GetSpriteSheetByName(X2CapsulePresentation.CrystalKey) != null)
                        X2CapsuleCrystalEffect.TrySpawn(this, out _);
                }
                break;
            case X2VictoryPhase.Depart:
                if (--x2VictoryDelay != 0) break;
                // $08:B21C installs the velocity and ticks selector $6F.
                // Integration starts on the next visit at $08:B234.
                if (!Engine.PlayNativeSound(OriginalGame.X2, 0x11, "Boss departure", GetType().FullName))
                    PlaySound("X Fade Out");
                defeatControllerSpeed = null;
                Velocity = (0, -FixedSingle.FromSubpixels(0xAA6));
                CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
                SetState(PlayerState.TELEPORTING, 0);
                x2VictoryPhase = X2VictoryPhase.Rise;
                break;
            case X2VictoryPhase.Rise:
                PlaceWithoutCollision(Origin + Velocity);
                int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
                int y = Origin.Y.Floor() - Engine.Camera.EventScroll.Y.Floor();
                if (x is < -64 or >= 320 || y is < -64 or >= 288)
                {
                    Visible = false;
                    x2VictoryPhase = X2VictoryPhase.Gone;
                }
                break;
        }
    }

    private void BeginX2Departure()
    {
        x2VictoryPose = null;
        StartTeleporting(false, playDepartureSound: false);
        x2VictoryDelay = 5 + 2 + 1; // $08:B210, selector $71
        x2VictoryPhase = X2VictoryPhase.Depart;
    }

    // Project the same script cell to the legacy sheet, armor followers and
    // transfer requests. Sampling this property never advances the script.
    private (X2SceneImage Pose, string Sequence, int Index)? X2VictoryPresentation
    {
        get
        {
            switch (x2VictoryPhase)
            {
                case X2VictoryPhase.Command:
                case X2VictoryPhase.Wait:
                    // $08:B198 and B1C0 hold the first idle cell.
                    var idle = X2CapsulePlayerData.Ground[0];
                    return (new(idle.Image, idle.Duration), "Stand", 0);
                case X2VictoryPhase.Pose:
                    var state = x2VictoryPose.Snapshot;
                    var cell = X2CapsulePlayerData.Celebration[state.Entry];
                    return (new(cell.Image, state.Remaining, state.Entry > 0 && state.Remaining == cell.Duration),
                        "Victory", 0);
                case X2VictoryPhase.Depart:
                    // $2F:A4BA..CC. The first five images last one tick
                    // each. The terminal flag repeats $3D for one more visit.
                    int age = 8 - x2VictoryDelay;
                    if (age < 5)
                        return (new((byte)(0x3E + age), 1), "PreTeleporting", age == 0 ? 0 : age + 2);
                    return (age == 7 ? new(0x3D, 255, true) : new X2SceneImage(0x3D, (byte)(7 - age)),
                        "PreTeleporting", 7);
                case X2VictoryPhase.Rise:
                    return (new(0x3C, 254), "Spawn", 0);
                default:
                    return null;
            }
        }
    }
}
