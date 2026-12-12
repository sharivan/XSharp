using XSharp.Gameplay.X1;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private byte? jumpEntryGunPose;

    // X1 samples the shooting pose before dispatching jump preparation.
    private byte? GetX1JumpEntryGunPose()
    {
        if (Physics is not StrictMegaManXPhysicsProfile)
            return null;
        if (PreWalking)
            return X1ArmBusterControl.GunPose(0x1C, 0);
        if (Dashing)
            return X1ArmBusterControl.GunPose(0x13, (byte) (dashFrameCounter <= 1 ? 0 : 1));
        return null;
    }

    /// <summary>Bind the shared atlas's semantic poses to X1's native gun pairs.
    /// This preserves custom/base animation clocks; it does not pretend that
    /// the shared atlas timing is a complete native X1 player controller.</summary>
    internal byte X1ArmGunPose
    {
        get
        {
            if (jumpEntryGunPose is byte entry && NormalJumping && jumping && jumpingFrames <= 1)
                return entry;
            // X1 starts the three-update jump pose after the preparation tick.
            // The shared animation has already advanced on that tick.
            if (Physics is StrictMegaManXPhysicsProfile && NormalJumping && jumping && !immediateWalkingJump &&
                jumpingFrames is >= 1 and <= 4)
                return X1ArmBusterControl.GunPose(1, 0);
            if (OnLadder)
                return X1ArmBusterControl.GunPose(0x21, 0);
            if (PreWalking)
                return X1ArmBusterControl.GunPose(0x1C, 0);
            if (PostDashing)
                return X1ArmBusterControl.GunPose(0x16, 0);
            var animation = CurrentAnimation;
            if (animation == null)
                return 0;
            var sequence = animation.SpriteSheet.GetFrameSequence(animation.FrameSequenceName);
            if (animation.CurrentFrame < 0 || animation.CurrentFrame >= sequence.Count)
                return 0;
            var box = sequence[animation.CurrentFrame].SourceBox;
            (byte Base, byte Flag) pose = (box.Left.Floor(), box.Top.Floor()) switch
            {
                (201, 148) => (1, 0),
                (240, 148) => (1, 1),
                (271, 146) => (1, 2),
                (304, 150) => (4, 0),
                (341, 150) => (4, 2),
                (378, 151) => (7, 0),
                (413, 153) => (7, 1),
                (41, 107) => (9, 0),
                (76, 107) => (9, 1),
                (115, 108) => (9, 2),
                (159, 108) => (9, 3),
                (204, 108) => (9, 4),
                (246, 107) => (9, 5),
                (284, 107) => (9, 6),
                (326, 107) => (9, 7),
                (369, 108) => (9, 8),
                (413, 108) => (9, 9),
                (158, 200) => (0x17, 0),
                (201, 196) => (0x17, 1),
                (240, 196) => (0x17, 2),
                (276, 200) => (0x1A, 0),
                (315, 200) => (0x1A, 1),
                (76, 335) => (0x13, 0),
                (115, 341) => (0x13, 2),
                _ => (0, 0)
            };
            return X1ArmBusterControl.GunPose(pose.Base, pose.Flag);
        }
    }
}
