using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private bool sceneControlPrepared;
    private Vector sceneControlMotion;
    private PlayerState sceneControlPose;
    [XSharp.Serialization.NamedSnapshotOnly] private bool sceneProbeFromSupport;
    private Vector? capsuleFloorPosition;

    internal bool HasFloorContact => doorLanding && doorFloorReached || HasSolidContact(Direction.DOWN) ||
        CheckCollisionWithWorld && WorldCollider.Landed || CheckCollisionWithSolidSprites && SpriteCollider.Landed;

    internal void RestartIdleAfterX3Wait()
    {
        // $04:D1EF posts $00/00. On release $04:82F4 selects a fresh
        // idle cell and returns. A grounded wait already projects STAND,
        // so SetState alone would retain the previous animation clock.
        if (!Standing || Shooting || Physics is not MegaManX3PhysicsProfile ||
            Engine.PlayerProfile.SourceGame != Content.OriginalGame.X3)
            return;
        CurrentAnimation?.Start(0);
        x3IdleInitializing = true;
    }

    private bool UpdateSceneControl()
    {
        if (NoClip || spawning || teleporting || Dying || TakingDamage ||
            Engine.GetPlayerControlSource(this) is not { } source) return false;
        sceneProbeFromSupport = false;
        if (Engine.Paused)
        {
            sceneControlPrepared = true;
            sceneControlMotion = Vector.NULL_VECTOR;
            sceneControlPose = MovementState;
            return true;
        }
        // Restore the retained pose for the actual movement and animation
        // transition, then commit the action selected by this player visit.
        EndX1CapsuleAction();
        var frame = source.AdvancePlayerControl(this);
        var previous = Velocity;
        if (frame.ResetMovement)
        {
            // This visit selects the scene's pose. The ordinary shot clock
            // will not run during the walk or wait (X2 $08:B643, $B672).
            // Preserve projectiles and any stock the controller retains.
            EndFiringPose();
            StopMoving();
            armorAirDashControl?.Cancel();
        }
        sceneControlPrepared = true;
        sceneControlMotion = frame.Motion;
        sceneControlPose = frame.Pose;
        sceneProbeFromSupport = frame.ProbeFromSupport;
        capsuleFloorPosition = source is Objects.X1CapsulePlayerScene { Phase: Objects.X1CapsulePlayerScene.ScenePhase.Waiting }
            && frame.Pose == PlayerState.STAND && frame.Motion == Vector.NULL_VECTOR ? Origin : null;
        Velocity = frame.Velocity;
        LastVelocity = previous;
        SetState(frame.Pose, frame.AnimationStart);
        if (frame.HoldStandingCell && Physics is MegaManX3PhysicsProfile)
            RestartIdleAfterX3Wait();
        // The X2 alignment scene skips the ordinary player dispatcher.
        // Enter the walking row without consuming time, then tick on motion.
        if (Physics is MegaManX2PhysicsProfile && UsesOriginalWalkClock)
        {
            if (frame.Pose == PlayerState.WALK && WalkingOnly)
            {
                if (frame.AnimationStart == 0)
                {
                    initializeWalkingAfterTransition = false;
                    x1WalkGunFrame = 0;
                    x1WalkGunRemaining = X1WalkingDurations[0];
                }
                else AdvanceOriginalGunClock();
            }
            else if (frame.HoldStandingCell && Standing && CurrentAnimation != null)
            {
                // The scene binds idle immediately. A normal walk stop
                // would keep the outgoing image for one more visit.
                x2GroundRequest = null;
                x1RequestImage = null;
                x2MovementRequestTicks = null;
                HoldX2StandingCell();
            }
        }
        if (source is Objects.X1CapsulePlayerScene { SelectedAction: { } action })
            SelectX1CapsuleAction(action);
        return true;
    }

    private void CompleteSceneMotion()
    {
        var speed = Velocity;
        var previous = LastVelocity;
        var before = Origin;
        bool applyIce = Physics is MegaManX2PhysicsProfile && !Engine.Paused &&
            sceneControlPose is PlayerState.DASH or PlayerState.FALL or PlayerState.JUMP or PlayerState.POST_DASH;
        if (applyIce)
        {
            IntegratePlayerMotion();
            SampleIce(FootMaterial());
        }
        else
            base.DoPhysics();
        // $00:CF12 marks the player sweep. With +$2F clear, $08:CDE4
        // adds six to the foot offset. The down collider already includes
        // the first pixel. A fresh wait entered in mid-jump has no extension.
        if (sceneProbeFromSupport && sceneControlPose == PlayerState.FALL &&
            !HasSolidContact(Direction.DOWN) && !(CheckCollisionWithSolidSprites && SpriteCollider.Landed))
        {
            if (Physics is MegaManX2PhysicsProfile)
                ResolveExtendedFloorSnap(Physics.WallSlideFloorSnapDistance - 1);
            else if (PlayingX3Zero && Physics is MegaManX3PhysicsProfile)
                // $04:C0F7 visits Zero's extended foot probe during his scripted arrival.
                ResolveExtendedFloorSnap(5);
        }
        // X2 $08:9499 still visits the water controller after a scripted
        // player dispatch, including a stationary gate wait.
        if (Physics is MegaManX2PhysicsProfile && Engine.CurrentGame == Content.OriginalGame.X2)
            AdvanceWaterEffects(before);
        if (!Dying && !TakingDamage)
        {
            if (Velocity != speed) Velocity = speed;
            LastVelocity = previous;
            SetState(sceneControlPose);
            // A stationary scene may never enter the moving collision pass
            // that latches support. Remember it before returning to locomotion.
            if (sceneControlPose == PlayerState.STAND && HasFloorContact)
                WasLanded = true;
            // X2 $5E moves only in X, but the floor probe still writes +5E:04.
            // The following $20 controller can jump immediately on that support.
            if (Physics is MegaManX2PhysicsProfile && sceneControlPose is PlayerState.DASH or PlayerState.POST_DASH)
                WasLanded = HasFloorContact;
        }
    }
}
