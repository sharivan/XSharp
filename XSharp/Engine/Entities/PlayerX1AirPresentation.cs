namespace XSharp.Engine.Entities;

public partial class Player
{
    private const int X1RiseScriptAge = 8;

    public readonly record struct X1AirPose(byte Image, byte Ticks, string Sequence, int Index);

    // USA Rev 1 $AF:A3BE/$A46F (jump) and $AF:A3D1/$A47A (fall).
    // Both controllers count their initialization tick. A falling script
    // starts with the final rising image, then uses the two Falling cells.
    public X1AirPose? X1AirPresentation => Physics is StrictMegaManXPhysicsProfile ? AirPresentation : null;

    // X3 $3F:CF03/$CFD3 and $3F:CF24/$CFEC use the same three cells.
    internal X1AirPose? AirPresentation
    {
        get
        {
            // Wall physics remains locked for the transition update even
            // though the X1 rise script has already been selected.
            if (!UsesOriginalAscentExit || armorAirDashMotionPrepared || armorAirDashControl?.Active == true)
                return null;
            if (WallJumping && !(Physics is StrictMegaManXPhysicsProfile && GoingUp &&
                wallJumpFrameCounter == Physics.WallJumpDuration + 1 && PressingJump))
                return null;
            int age;
            if (Falling && !initializeFallAfterTransition)
                age = x1FallGunAge;
            else if (jumping && (NormalJumping || GoingUp))
                age = JumpScriptAge;
            else
                return null;
            if (age <= 0)
                return null;

            int pose = (Falling ? 2 : 0) + (age < 4 ? 0 : age < X1RiseScriptAge ? 1 : 2);
            (string sequence, int index) = pose switch
            {
                0 => (Shooting ? "ShootJumping" : "Jumping", 0),
                1 => (Shooting ? "ShootJumping" : "Jumping", 3),
                2 => (Shooting ? "ShootGoingUp" : "GoingUp", 0),
                3 => (Shooting ? "ShootFalling" : "Falling", 0),
                _ => (Shooting ? "ShootFalling" : "Falling", 4)
            };
            return new X1AirPose((byte)((Shooting ? 0x20 : 0x17) + pose), (byte)(4 - (age & 3)), sequence, index);
        }
    }
}
