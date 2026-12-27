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
         WallSliding && wallSlideFrameCounter == 0 || Falling && initializeFallAfterTransition)
            ? RequestPose(image)
            : X1RequestPresentation;

    private static byte StandingAtlasImage(int tick) => tick switch
    {
        < 80 or >= 96 and < 144 or >= 156 and < 160 => 0,
        >= 84 and < 92 or >= 148 and < 152 or >= 164 and < 168 => 2,
        _ => 1
    };

    // Only the rendered requests carry a held clock. Active sliding uses
    // the same controller age as WallSlideCell, including the kick request.
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x2MovementRequestTicks;

    internal byte? X1MovementRequestTicks => X1RequestPresentation is { } pose && pose.Image == x1RequestImage
        ? x1MovementRequestTicks : null;

    internal byte? X2MovementRequestTicks =>
        Physics is MegaManX2PhysicsProfile && MovementRequestPresentation.HasValue
            ? x2MovementRequestTicks : null;

    internal byte? X1WallSlideTicks => X1WallSlidePresentation.HasValue
        ? WallSlideTicks(wallSlideFrameCounter + WallJumpAge) : null;

    internal byte? X2WallSlideTicks => Physics is MegaManX2PhysicsProfile && WallSlidePresentation.HasValue
        ? WallSlideTicks(wallSlideFrameCounter + WallJumpAge) : null;

    // X1 $AF:A49D/A4B0 and X2 $2F:A5F6/A609 have three six-tick cells, looping the last one.
    // $08:9BEA advances the script before testing jump or wall release.
    private byte? WallSlideTicks(int age) =>
        Physics.UseOriginalWallSlideTiming && age > 0
            ? (byte)(6 - age % 6) : null;

    private void CaptureMovementRequestImage(PlayerState next)
    {
        x2MovementRequestTicks = null;
        CaptureX2GroundRequest(next);
        if (x2GroundRequest is { } held && (Walking || next is PlayerState.PRE_WALK or PlayerState.WALK))
        {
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
            if (Physics is MegaManX2PhysicsProfile { UseOriginalWallSlideTiming: true })
                x2MovementRequestTicks = air?.Ticks;
            return;
        }
        if (WallSliding && next == PlayerState.FALL)
        {
            int age = wallSlideFrameCounter + 1;
            x1RequestImage = WallSlideCell(age).Image;
            x2MovementRequestTicks = Physics is MegaManX2PhysicsProfile ? WallSlideTicks(age) : null;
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

    // $81:95D6, $81:95EC and $81:9662 update the controller before
    // initializing its new script. Save the outgoing cell while it is
    // still available, including on the last PRE_WALK animation callback.
    private void CaptureX1RequestImage(PlayerState next)
    {
        x1MovementRequestTicks = null;
        if (next == PlayerState.STAND)
            x1TiredStart = 0;
        // X1 $81:85B4 requests $12/00 after the falling cell advances.
        // $81:883D selects the slide script on the following update.
        if (Falling && next == PlayerState.WALL_SLIDE)
        {
            var air = AirPresentation;
            x1RequestImage = air?.Image;
            x1MovementRequestTicks = air?.Ticks;
        }
        else if (state == PlayerState.SPAWN_END && next == PlayerState.STAND)
        {
            // $AF:A35C retains the last landing image on the idle request.
            x1RequestImage = 0x3E;
            x1MovementRequestTicks = 0xFF;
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
            x1RequestImage = 0x51;
            x1MovementRequestTicks = X1PreWalkTicks;
        }
        else if (Landing && next == PlayerState.STAND)
        {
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
            if (!Shooting && !x1StandHeld && x1StandScript is StandScript.Idle or StandScript.Tired)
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
                    ticks = cells[2 * entry];
                }
                x1MovementRequestTicks = ticks;
                x1RequestImage = cells[2 * entry + 1];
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

            return RequestPose(image);
        }
    }

    // X[small] already draws the second and last cells facing away
    // from the wall. Mirror the entire row by the side of contact.
    internal Direction? WallAtlasDirection(X1RequestPose pose) =>
        pose.Sequence is "WallSliding" or "ShootWallSliding" ? stateDirection : null;

    private X1RequestPose WallSlideCell(int age) =>
        WallSlideCell((byte)((Shooting ? 0x2C : 0x27) + (age < 6 ? 0 : age < 12 ? 1 : 2)));

    private static X1RequestPose WallSlideCell(byte image) =>
        new(image, image >= 0x2C ? "ShootWallSliding" : "WallSliding",
            image switch { 0x27 or 0x2C => 0, 0x28 or 0x2D => 5, _ => 11 });

    public X1RequestPose? X1WallSlidePresentation => Physics is StrictMegaManXPhysicsProfile ? WallSlidePresentation : null;

    internal X1RequestPose? WallSlidePresentation =>
        UsesOriginalWallPresentation && WallSliding && WallJumpAge < 2 && (wallSlideFrameCounter > 0 || WallJumping)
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
        0x1D => new(image, "Landing", 2),
        // X[small] stores the two tired cells in reverse image order.
        0x1E => new(image, "Tired", 20),
        0x1F => new(image, "Tired", 0),
        0x22 => new(image, "ShootGoingUp", 0),
        0x23 or 0x24 => new(image, "ShootFalling", image == 0x23 ? 0 : 4),
        0x26 => new(image, "ShootLanding", 2),
        >= 0x27 and <= 0x29 or >= 0x2C and <= 0x2E => WallSlideCell(image),
        0x31 => new(image, "Shooting", 0),
        0x32 => new(image, "Shooting", 4),
        0x3E => new(image, "SpawnEnd", 7),
        0x49 => new(image, "TopLadderClimbing", 4),
        0x51 => new(image, "PreWalking", 0),
        _ => null
    };
}
