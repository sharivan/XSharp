namespace XSharp.Engine.Entities;

public partial class Player
{
    public readonly record struct X1RequestPose(byte Image, string Sequence, int Index);

    private byte? x1RequestImage;
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x1MovementRequestTicks;
    private int x1TiredStart;

    // Keep the saved field name for old demos. The three controllers
    // retain the outgoing image during a movement request.
    public X1RequestPose? MovementRequestPresentation =>
        Physics is (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) &&
        x1RequestImage is byte image && !EncounterHeld && !ScriptedWalking &&
        (Standing || Walking && initializeWalkingAfterTransition ||
         WallSliding && wallSlideFrameCounter == 0 || Falling && initializeFallAfterTransition ||
         UsesX3GroundPresentation && X3JumpScript && !immediateWalkingJump && JumpScriptAge == 0 &&
             !WallJumping && !horizontalDashRequestPose.HasValue)
            // $08:9BEA already serviced the slide. Weapon input can
            // still replace its row before the managed update completes.
            ? X2SlideIdleRequest ? WallSlideCell(wallSlideFrameCounter + 1) : OutgoingPose(image)
            : X1RequestPresentation;

    private bool X2SlideIdleRequest => Standing && UsesX2SlideFacing &&
        x1RequestImage is >= 0x27 and <= 0x29 or >= 0x2C and <= 0x2E;

    private static byte StandingAtlasImage(int tick) => tick switch
    {
        < 80 or >= 96 and < 144 or >= 156 and < 160 => 0,
        >= 84 and < 92 or >= 148 and < 152 or >= 164 and < 168 => 2,
        _ => 1
    };

    // Only the rendered requests carry a held clock. Active sliding uses
    // the same controller age as WallSlideCell, including the kick request.
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x2MovementRequestTicks;

    internal byte? X1MovementRequestTicks
    {
        get
        {
            if (X1RequestPresentation is not { } pose)
                return null;
            if (pose.Image == x1RequestImage)
                return x1MovementRequestTicks;
            // A fresh shot can replace the outgoing neutral cell on the
            // request itself. Only the advancing tail consumes one tick.
            return pose.Image == 0x31 && Shooting && shotFrameCounter is 0 or 1
                ? (byte)(3 - shotFrameCounter) : null;
        }
    }

    internal byte? X2MovementRequestTicks =>
        Physics is MegaManX2PhysicsProfile && MovementRequestPresentation.HasValue
            ? x2MovementRequestTicks : null;

    internal byte? X1WallSlideTicks => X1WallSlidePresentation.HasValue
        ? WallSlideTicks(wallSlideFrameCounter + WallJumpAge) : null;

    internal byte? X2WallSlideTicks => Physics is MegaManX2PhysicsProfile && WallSlidePresentation.HasValue
        ? WallSlideTicks(wallSlideFrameCounter + WallJumpAge) : null;

    private bool UsesX3WallSlideTiming =>
        Physics is MegaManX3PhysicsProfile { UseOriginalWallSlideTiming: true } &&
        Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3 && Engine.PlayerProfile.UsesLegacyVisualProjection;

    internal byte? X3WallSlideTicks => UsesX3WallSlideTiming && WallSlidePresentation.HasValue
        ? WallSlideTicks(wallSlideFrameCounter + WallJumpAge) : null;

    // X1 $AF:A49D/A4B0, X2 $2F:A5F6/A609 and X3 $3F:D033 (firing)
    // loop the last of three six-tick cells. $08:9BEA and $04:89A3
    // advance the script before testing jump or wall release.
    private byte? WallSlideTicks(int age) =>
        Physics.UseOriginalWallSlideTiming && age > 0
            ? (byte)(6 - age % 6) : null;

    private void CaptureMovementRequestImage(PlayerState next)
    {
        x2MovementRequestTicks = null;
        CaptureX2GroundRequest(next);
        if (next == PlayerState.WALL_SLIDE && NativeRecoilPresentation is { } recoil)
        {
            x1RecoilEntry = recoil;
            x1RequestImage = recoil.Image;
            x2MovementRequestTicks = recoil.Ticks;
            return;
        }
        // X3 $04:9230 tests the terminal marker before $9248. The
        // checkpoint path at $9241 leaves that cell on the idle request.
        if (next == PlayerState.STAND && state == PlayerState.SPAWN_END &&
            X3LandingPresentation is { Image: 0, Ticks: 255 } idle)
        {
            x1RequestImage = idle.Image;
            x2MovementRequestTicks = idle.Ticks;
            x3WalkIdlePending = true;
            return;
        }
        // $08:A624 -> $B9B4 clears the action and substate. The marker's
        // image and timer remain bound until the next idle dispatch.
        if (next == PlayerState.STAND && state == PlayerState.SPAWN_END &&
            X2LandingPresentation is { Image: 62, Ticks: 255 } terminal)
        {
            x1RequestImage = terminal.Image;
            x2MovementRequestTicks = terminal.Ticks;
            return;
        }
        if ((x2GroundRequest ?? ReadX3GroundRequest(next)) is { } held &&
            (Walking || next is PlayerState.PRE_WALK or PlayerState.WALK ||
             Landing && next == PlayerState.STAND && x2GroundRequest.HasValue ||
             UsesX3GroundPresentation && Standing && next == PlayerState.JUMP))
        {
            // A collision can also request idle during the movement pass.
            // Bind the new row on the next dispatch, as on a side stop.
            if (UsesX3GroundPresentation && (WalkingOnly || PlayingX3Zero && PreWalking) && next == PlayerState.STAND)
                x3WalkIdlePending = true;
            x1RequestImage = held.Image;
            x2MovementRequestTicks = held.Ticks;
            return;
        }
        // $12/00 is requested after the falling script advances. Leaving
        // the wall advances that script once more before the $08/00 request.
        if (Falling && next == PlayerState.WALL_SLIDE)
        {
            var air = AirPresentation;
            x1RequestImage = air?.Image;
            if (Physics is MegaManX2PhysicsProfile { UseOriginalWallSlideTiming: true } || UsesX3WallSlideTiming)
                x2MovementRequestTicks = air?.Ticks;
            return;
        }
        // $08:9C29 also exits after the slide tick. Keep this separate
        // from a ground request, which would suppress the +$50 decrement.
        if (WallSliding && (next == PlayerState.FALL ||
            next == PlayerState.STAND && (PlayingX3Zero || UsesX2SlideFacing && UsesX2BaseCharge) && Landed &&
            !IsCaptured && !EncounterHeld && !ScriptedWalking))
        {
            int age = wallSlideFrameCounter + 1;
            x1RequestImage = WallSlideCell(age).Image;
            x2MovementRequestTicks = Physics is MegaManX2PhysicsProfile || UsesX3WallSlideTiming ? WallSlideTicks(age) : null;
            return;
        }
        // X2/X3: the last pre-walk tick keeps $51 or its firing
        // counterpart $31 even after the regular walk was requested.
        if (PreWalking && next == PlayerState.WALK)
            x1RequestImage = Shooting ? (byte)0x31 : (byte)0x51;
        else if (WalkingOnly && next == PlayerState.STAND)
            x1RequestImage = (byte)((Shooting ? 0x0D : 3) + x1WalkGunFrame);
        else if (Standing && next is PlayerState.PRE_WALK or PlayerState.WALK)
        {
            int tick = CurrentAnimation?.CurrentFrame ?? 0;
            x1RequestImage = CurrentAnimationName switch
            {
                "Shooting" => tick < 4 ? (byte)0x31 : (byte)0x32,
                "Stand" => StandingAtlasImage(tick),
                _ => null
            };
        }
        else
            x1RequestImage = null;
    }

    // A newly initialized idle controller and a same-update firing
    // change both start at the first script cell. Direct movement and
    // pose underflow skip the ordinary decrement at $81:957B.
    private void StartX1StandingRequest(PlayerState next)
    {
        var script = Shooting ? StandScript.Firing : Tired ? StandScript.Tired : StandScript.Idle;
        var cells = StandCells(script);
        x1RequestImage = cells[1];
        x1MovementRequestTicks = (byte)(cells[0] - (Shooting && next == PlayerState.PRE_WALK ? 1 : 0));
    }

    // $81:95D6, $81:95EC and $81:9662 update the controller before
    // initializing its new script. Save the outgoing cell while it is
    // still available, including on the last PRE_WALK animation callback.
    private void CaptureX1RequestImage(PlayerState next)
    {
        x1MovementRequestTicks = null;
        if (next == PlayerState.PRE_WALK)
            x1PreWalkRestartOffset = 0;
        if (next == PlayerState.STAND)
            x1TiredStart = 0;
        // X1 $81:85B4 requests $12/00 after the falling cell advances.
        // Rev 1 $81:9691 requests $10/00 before the fall clock advances.
        // In both cases the outgoing cell survives until the next visit.
        if (Falling && (next == PlayerState.WALL_SLIDE ||
            next == PlayerState.WALL_JUMP && UsesX1WallKickDispatch && WallJumpAge == 1))
        {
            var air = AirPresentation;
            x1RequestImage = air?.Image;
            x1MovementRequestTicks = air?.Ticks;
        }
        else if (TakingDamage && next == PlayerState.WALL_SLIDE && X1RecoilPresentation is { } recoil)
        {
            // $81:86CB advances the recoil script before the slide request.
            x1RecoilEntry = recoil;
            x1RequestImage = recoil.Image;
            x1MovementRequestTicks = recoil.Ticks;
        }
        else if (WallSliding && next == PlayerState.FALL)
        {
            // $81:88D3 requests fall after advancing the wall script.
            int age = wallSlideFrameCounter + 1;
            x1RequestImage = WallSlideCell(age).Image;
            x1MovementRequestTicks = WallSlideTicks(age);
        }
        else if (TakingDamage && next == PlayerState.STAND && startedRecoilProtection && UsesX1RecoilScript)
        {
            // $81:86A3 exits on the first tick of the terminal cell.
            x1RequestImage = RecoilInitialImage;
            x1MovementRequestTicks = 4;
        }
        else if (state == PlayerState.SPAWN_END && next == PlayerState.STAND)
        {
            // $AF:A35C retains the last landing image on the idle request.
            x1RequestImage = 0x3E;
            x1MovementRequestTicks = 0xFF;
            x1StandResumeTimer = 0;
        }
        else if (WalkingOnly && next is PlayerState.STAND or PlayerState.FALL)
        {
            x1RequestImage = (byte)((Shooting ? 0x0D : 3) + x1WalkGunFrame);
            // An immediate release initializes the first walk cell but
            // returns before the first decrement at $81:954F.
            x1MovementRequestTicks = x1WalkGunRemaining != 0 ? x1WalkGunRemaining :
                (Shooting ? X1FiringWalkDurations : X1WalkingDurations)[x1WalkGunFrame];
        }
        else if (PreWalking && next is PlayerState.STAND or PlayerState.WALK or PlayerState.JUMP or PlayerState.FALL)
        {
            var firing = X1PreWalkFiringPresentation;
            x1RequestImage = firing?.Image ?? 0x51;
            x1MovementRequestTicks = firing?.Ticks ?? X1PreWalkTicks;
        }
        else if (Landing && next == PlayerState.STAND)
        {
            if (x1DefeatWaitRequested && X1LandingPresentation is { } landing)
            {
                x1RequestImage = landing.Image;
                x1MovementRequestTicks = landing.Ticks;
                return;
            }
            // Directional landing selects the first walk cell before
            // the old wall contact requests idle. No walk tick is consumed.
            if (landingFramesRemaining > 0 && Physics.UseOriginalWalkingStopTiming &&
                (PressingLeft && (PreviousHorizontalContact & Direction.LEFT) != 0 ||
                 PressingRight && (PreviousHorizontalContact & Direction.RIGHT) != 0))
            {
                x1RequestImage = Shooting ? (byte)0x0D : (byte)3;
                x1MovementRequestTicks = (Shooting ? X1FiringWalkDurations : X1WalkingDurations)[0];
                return;
            }
            x1RequestImage = Shooting ? (byte)0x26 : (byte)0x1D;
            // $81:8609 returns before advancing the second three-tick cell.
            if (Physics.LandingDuration == 4 && landingFramesRemaining == 0)
                x1MovementRequestTicks = 3;
        }
        else if (TopLadderClimbing && topLadderClimbPhase == TopLadderClimbPhase.FINISH && next == PlayerState.STAND)
        {
            // $81:8DAA (Rev 1) requests idle before another animation tick.
            // The terminal $AF:A319 record still shows the second climb cell.
            x1RequestImage = 0x49;
            x1MovementRequestTicks = 0xFF;
        }
        else if (Standing && next is PlayerState.WALK or PlayerState.PRE_WALK or PlayerState.JUMP or PlayerState.FALL)
        {
            if (!x1StandHeld && x1StandScript != StandScript.None &&
                Shooting == (x1StandScript == StandScript.Firing))
            {
                // Rev 1 $81:8366 continues into the idle animation tail for
                // pre-walk. Direct walk, jump and support loss exit early.
                // Read the outgoing script before the new state clears it.
                var cells = StandCells(x1StandScript);
                int entry = x1StandEntry;
                byte ticks = x1StandRemaining;
                if (next == PlayerState.PRE_WALK && --ticks == 0)
                {
                    entry = (entry + 1) % (cells.Length / 2);
                    if (entry == 0 && x1StandScript == StandScript.Firing)
                        entry = 1;
                    ticks = cells[2 * entry];
                }
                x1MovementRequestTicks = ticks;
                x1RequestImage = cells[2 * entry + 1];
                return;
            }

            if (!x1StandHeld && x1StandScript == StandScript.None &&
                (next is PlayerState.WALK or PlayerState.JUMP ||
                 next == PlayerState.PRE_WALK && (Shooting || x1StandResumeTimer == 0)))
            {
                StartX1StandingRequest(next);
                return;
            }

            // $AF:A3EF cycles tired / neutral / tired / neutral with
            // ten ticks per cell. The third cycle ends in a blink.
            int tick = (CurrentAnimation?.CurrentFrame ?? 0) - x1TiredStart;
            if (tick < 0)
                tick += 120;
            x1RequestImage = Tired && !Shooting ? (byte)((tick % 40) switch
            {
                < 10 => 0x1E,
                >= 20 and < 30 => 0x1F,
                _ => 0
            }) : (byte)0;
        }
        else
            x1RequestImage = null;
    }

    public X1RequestPose? X1RequestPresentation
    {
        get
        {
            if (Physics is not StrictMegaManXPhysicsProfile || x1RequestImage is not byte image ||
                EncounterHeld || X1VictoryActive || ScriptedWalking ||
                !(Standing || Walking && initializeWalkingAfterTransition ||
                  WallSliding && wallSlideFrameCounter == 0 && !WallJumping ||
                  Falling && initializeFallAfterTransition ||
                  NormalJumping && jumping && !immediateWalkingJump && jumpingFrames == 1))
                return null;

            // $81:9496 can select the firing sequence on the same update
            // as the request. $AF:A3E7 holds $31 for three ticks.
            if (Shooting && image is 0 or 1 or 2 or 0x1E or 0x1F or 0x51)
                image = shotFrameCounter < 3 ? (byte)0x31 : (byte)0x32;

            return OutgoingPose(image);
        }
    }

    private X1RequestPose? OutgoingPose(byte image) =>
        WallSliding && (image is >= 0x33 and <= 0x35 or >= 0x4D and <= 0x4F) &&
        x1RecoilEntry is { Sequence: "TakingDamage" } recoil && recoil.Image == image
            ? new(image, recoil.Sequence, recoil.Index) : RequestPose(image);

    // X[small] already draws the second and last cells facing away
    // from the wall. Mirror the entire row by the side of contact.
    internal Direction? WallAtlasDirection(X1RequestPose pose)
    {
        if (pose.Sequence is not ("WallSliding" or "ShootWallSliding"))
            return null;
        // $08:9C01 has applied the cell flip before the idle request.
        // SetStandState records that facing, while the atlas needs the wall.
        return X2SlideIdleRequest && pose.Index != 0 ? stateDirection.Oposite() : stateDirection;
    }

    // X1 USA $81:8887 applies the cell flip to the saved contact side.
    // +$11 changes on the second cell, while +$4F and the atlas retain
    // the side of the wall through the kick request.
    internal Direction? X1WallFacing =>
        X1WallSlidePresentation is { } pose && WallAtlasDirection(pose) is { } side
            ? (pose.Index == 0 ? side : side.Oposite()) : null;

    private X1RequestPose WallSlideCell(int age)
    {
        byte image = (byte)((Shooting ? 0x2C : 0x27) + (age < 6 ? 0 : age < 12 ? 1 : 2));
        // $01:BED4..BEE6 rewrites the player's +$17 on drill sustain,
        // after $04:89A3 selected the firing row. The first slide cell,
        // original facing, countdown and other weapons remain unchanged.
        if (image is 0x2D or 0x2E && UsesX3WallSlideTiming && PressingShot &&
            Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId &&
            Engine.ActiveTornadoFangPose(this, sustainOnly: true).HasValue)
            image -= 5;
        return WallSlideCell(image);
    }

    private static X1RequestPose WallSlideCell(byte image) =>
        new(image, image >= 0x2C ? "ShootWallSliding" : "WallSliding",
            image switch { 0x27 or 0x2C => 0, 0x28 or 0x2D => 5, _ => 11 });

    public X1RequestPose? X1WallSlidePresentation => Physics is StrictMegaManXPhysicsProfile ? WallSlidePresentation : null;

    // X2 $08:9C20 and X3 $04:890B request $10/00 after the slide
    // handles its gun and clock. A kick from fall keeps the air cell.
    // Write both fields on a re-kick so an old fall cannot leak.
    private void RequestX23WallKick(Direction wall)
    {
        var air = Falling ? AirPresentation : null;
        bool fromSlide = WallSliding;
        SetState(PlayerState.WALL_JUMP, wall, 0);
        if (!X23WallKickRequest)
            return;
        // X2 $08:9BED..9C01 and X3 $04:89B2..89BA apply the outgoing
        // slide cell's flip. Preparation restores the saved wall next.
        if (fromSlide)
            Direction = NextX23WallFacing(wall);
        x1RequestImage = air?.Image;
        x2MovementRequestTicks = air?.Ticks;
    }

    internal X1RequestPose? WallSlidePresentation =>
        UsesOriginalWallPresentation && (WallSliding ||
            wallKickFromSlide && (X1WallKickRequest || X23WallKickRequest && x3RepeatedKickAge == 0)) &&
        WallJumpAge < 2 && (wallSlideFrameCounter > 0 || WallJumping)
            ? WallSlideCell(wallSlideFrameCounter + WallJumpAge) : null;

    private static X1RequestPose? RequestPose(byte image) => image switch
    {
        0 => new(image, "Stand", 0),
        1 => new(image, "Stand", 80),
        2 => new(image, "Stand", 84),
        >= 3 and <= 0x0C => new(image, "Walking", WalkAtlasFrames[image - 3]),
        >= 0x0D and <= 0x16 => new(image, "ShootWalking", WalkAtlasFrames[image - 0x0D]),
        0x19 => new(image, "GoingUp", 0),
        0x1A or 0x1B => new(image, "Falling", image == 0x1A ? 0 : 4),
        0x1C or 0x1D => new(image, "Landing", image == 0x1C ? 0 : 2),
        // X[small] stores the two tired cells in reverse image order.
        0x1E => new(image, "Tired", 20),
        0x1F => new(image, "Tired", 0),
        0x22 => new(image, "ShootGoingUp", 0),
        0x23 or 0x24 => new(image, "ShootFalling", image == 0x23 ? 0 : 4),
        0x25 or 0x26 => new(image, "ShootLanding", image == 0x25 ? 0 : 2),
        >= 0x27 and <= 0x29 or >= 0x2C and <= 0x2E => WallSlideCell(image),
        0x31 => new(image, "Shooting", 0),
        0x32 => new(image, "Shooting", 4),
        0x33 or 0x4D => new(image, "TakingDamage", 26),
        0x3E => new(image, "SpawnEnd", 7),
        0x49 => new(image, "TopLadderClimbing", 4),
        0x51 => new(image, "PreWalking", 0),
        _ => null
    };
}
