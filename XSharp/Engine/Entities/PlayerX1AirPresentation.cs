namespace XSharp.Engine.Entities;

public partial class Player
{
    public readonly record struct X1AirPose(byte Image, byte Ticks, string Sequence, int Index);

    // USA Rev 1 $AF:A3BE/$A46F (jump) and $AF:A3D1/$A47A (fall).
    // Both controllers count their initialization tick. A falling script
    // starts with the final rising image, then uses the two Falling cells.
    public X1AirPose? X1AirPresentation
    {
        get
        {
            if (Physics is not StrictMegaManXPhysicsProfile || WallJumping)
                return null;
            int age;
            if (Falling && !initializeFallAfterTransition)
                age = x1FallGunAge;
            else if (jumping && (NormalJumping || GoingUp))
                age = jumpingFrames - (immediateWalkingJump ? 0 : 1);
            else
                return null;
            if (age <= 0)
                return null;

            int pose = (Falling ? 2 : 0) + (age < 4 ? 0 : age < 8 ? 1 : 2);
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
