namespace XSharp.Engine.Entities;

public partial class Player
{
    public readonly record struct X1RequestPose(byte Image, string Sequence, int Index);

    private byte? x1RequestImage;
    private int x1TiredStart;

    // Keep the saved field name for old demos. The three controllers
    // retain the outgoing image during a movement request.
    public X1RequestPose? MovementRequestPresentation =>
        Physics is (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) &&
        x1RequestImage is byte image && !EncounterHeld && !ScriptedWalking &&
        (Standing || Walking && initializeWalkingAfterTransition)
            ? RequestPose(image)
            : X1RequestPresentation;

    private void CaptureWalkingRequestImage(PlayerState next)
    {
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
                "Stand" => tick switch
                {
                    < 80 or >= 96 and < 144 or >= 156 and < 160 => 0,
                    >= 84 and < 92 or >= 148 and < 152 or >= 164 and < 168 => 2,
                    _ => 1
                },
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
        if (next == PlayerState.STAND)
            x1TiredStart = 0;
        if (WalkingOnly && next is PlayerState.STAND or PlayerState.FALL)
            x1RequestImage = (byte)((Shooting ? 0x0D : 3) + x1WalkGunFrame);
        else if (PreWalking && next is PlayerState.STAND or PlayerState.WALK or PlayerState.JUMP or PlayerState.FALL)
            x1RequestImage = 0x51;
        else if (Landing && next == PlayerState.STAND)
            x1RequestImage = Shooting ? (byte)0x26 : (byte)0x1D;
        else if (Standing && next is PlayerState.WALK or PlayerState.PRE_WALK or PlayerState.JUMP or PlayerState.FALL)
        {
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
                  Falling && initializeFallAfterTransition ||
                  NormalJumping && jumping && !immediateWalkingJump && jumpingFrames == 1))
                return null;

            // $81:9496 can select the firing sequence on the same update
            // as the request. $AF:A3E7 holds $31 for three ticks.
            if (Shooting && image is 0 or 0x1E or 0x1F or 0x51)
                image = shotFrameCounter < 3 ? (byte)0x31 : (byte)0x32;

            return RequestPose(image);
        }
    }

    private static X1RequestPose? RequestPose(byte image) => image switch
    {
        0 => new(image, "Stand", 0),
        1 => new(image, "Stand", 80),
        2 => new(image, "Stand", 84),
        >= 3 and <= 0x0C => new(image, "Walking", WalkAtlasFrames[image - 3]),
        >= 0x0D and <= 0x16 => new(image, "ShootWalking", WalkAtlasFrames[image - 0x0D]),
        0x1D => new(image, "Landing", 2),
        // X[small] stores the two tired cells in reverse image order.
        0x1E => new(image, "Tired", 20),
        0x1F => new(image, "Tired", 0),
        0x26 => new(image, "ShootLanding", 2),
        0x31 => new(image, "Shooting", 0),
        0x32 => new(image, "Shooting", 4),
        0x51 => new(image, "PreWalking", 0),
        _ => null
    };
}
