using System;
using XSharp.Gameplay.X1;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private byte? jumpEntryGunPose;

    // X1 USA Rev 1 $AF:A39E and $AF:A424. Each triplet contains duration,
    // gun flag and image. The shared atlas has a different animation clock.
    private static ReadOnlySpan<byte> X1WalkingDurations => [2, 2, 3, 3, 3, 2, 2, 3, 3, 3];
    private static ReadOnlySpan<byte> X1FiringWalkDurations => [3, 3, 3, 2, 3, 3, 3, 3, 2, 3];
    private byte x1WalkGunFrame;
    private byte x1WalkGunRemaining;
    private byte x1FallGunAge;
    [XSharp.Serialization.NotSerializable] private byte? x1ControllerGunPose;

    // $81:8336, $81:83C4 and $81:8434 fire before movement transitions.
    private byte? GetX1ControllerGunPose()
    {
        if (Physics is not StrictMegaManXPhysicsProfile)
            return null;
        // $81:8950 fires from the incoming $13 animation. The
        // first two visits select flags 0 and 1, then 2 repeats.
        if (Dashing && !PostDashing)
            return X1ArmBusterControl.GunPose(0x13, (byte)System.Math.Clamp(dashFrameCounter - 1, 0, 2));
        // $81:875F / $81:87A4 read the kick flags before the next
        // movement decision, including the stationary exit at $8806.
        if (UsesX1WallKickDispatch && WallJumpAge > 0 && WallJumpAge <= Physics.WallJumpDuration)
            return X1ArmBusterControl.GunPose(0x1A, (byte)(WallJumpAge < 5 ? 0 : 1));
        // $81:84BE fires before jump release and before $81:8516 ticks
        // the animation. $AF:A3BE and $AF:A46F both use four updates per
        // flag (0, 1, then 2 repeating). Launch consumes the first update.
        // Walking launches immediately, other ground jumps prepare first.
        if (jumping && !WallJumping && (NormalJumping || GoingUp))
        {
            int elapsed = jumpingFrames - (immediateWalkingJump ? 0 : 1);
            return X1ArmBusterControl.GunPose(1, (byte)(elapsed < 4 ? 0 : elapsed < 8 ? 1 : 2));
        }
        // $81:8567 uses base 4 before testing floor contact. Both fall
        // sequences ($AF:A3D1 and $AF:A47A) hold flags 0, 1 and 2 for
        // four updates apiece and repeat their last frame.
        if (Falling)
            return X1ArmBusterControl.GunPose(4, (byte)(x1FallGunAge / 4));
        // The beam touchdown shares the renderer but has no landing gun pair.
        if (Landing && X1LandingPresentation is { } landing)
            return X1ArmBusterControl.GunPose(7, (byte)(landing.Index == 0 ? 0 : 1));
        if (WalkingOnly)
            return X1ArmBusterControl.GunPose(9, x1WalkGunFrame);
        if (PreWalking)
            return X1ArmBusterControl.GunPose(0x1C, 0);
        if (Standing)
        {
            // $81:9A70 selects the tired gun pair at or below one quarter.
            return X1ArmBusterControl.GunPose(Tired ? (byte)0x1D : (byte)0, 0);
        }
        return null;
    }

    // X2 $2F:A4F7/A57D and X3 $3F:CEE3/CF88 share these durations.
    // Keep the serialized field names for existing XSharp demos.
    private bool UsesOriginalWalkClock => Physics is StrictMegaManXPhysicsProfile ||
        Physics is (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) && Engine.PlayerProfile.UsesLegacyVisualProjection;

    private void AdvanceOriginalGunClock()
    {
        // A direct X1 kick request ($81:9687) returns before ticking fall.
        // Preserve both the image and its remaining ticks until $81:871B.
        if (UsesOriginalAscentExit && Falling && !initializeFallAfterTransition &&
            (!WallJumping || Physics is not StrictMegaManXPhysicsProfile && x1FallGunAge == 0))
            x1FallGunAge = (byte)(x1FallGunAge == 11 ? 8 : x1FallGunAge + 1);
        if (!UsesOriginalWalkClock || !WalkingOnly || initializeWalkingAfterTransition)
            return;

        // X1 $81:940C/954F and X2 $08:B76F/B930 preserve +$13 across row switches.
        var durations = Shooting ? X1FiringWalkDurations : X1WalkingDurations;
        if (x1WalkGunRemaining == 0)
            x1WalkGunRemaining = durations[x1WalkGunFrame];
        if (--x1WalkGunRemaining == 0)
        {
            if (++x1WalkGunFrame == durations.Length)
                x1WalkGunFrame = 0;
            x1WalkGunRemaining = durations[x1WalkGunFrame];
        }
    }

    // $81:818A, $84:8FCA. The player submits its tiles before the
    // stage uploader tests $1F25. Count a reload even on a repeated image.
    internal (int Parts, int Tiles) X1HighwayPose()
    {
        bool newShot = Shooting && shotFrameCounter == 1;
        if (Standing && !Shooting && Tired)
        {
            // $AF:A3EF. The transition to idle keeps the previous pose.
            // Setup consumes the first of ten ticks on image $1E.
            int frame = CurrentAnimation?.CurrentFrame ?? 0;
            if (frame is >= 2 and <= 10)
                return (9, frame == 2 ? 30 : 0);
            if (frame == 11)
                return (8, 32);
        }
        if (PreWalking && Shooting)
            return (7, newShot ? 30 : 0); // $81:9496 selects $31 before the tile pass.
        if (WalkingOnly)
        {
            // OBJ headers at $8D:8210, tile lengths at $85:A597.
            ReadOnlySpan<byte> parts = Shooting ? [5, 7, 8, 6, 8, 7, 10, 7, 6, 8] : [5, 5, 6, 9, 7, 5, 9, 10, 9, 10];
            ReadOnlySpan<byte> tiles = Shooting ? [24, 28, 29, 31, 29, 27, 27, 31, 29, 28] : [23, 25, 31, 31, 28, 24, 25, 32, 31, 29];
            var durations = Shooting ? X1FiringWalkDurations : X1WalkingDurations;
            bool submit = newShot || x1WalkGunRemaining == durations[x1WalkGunFrame];
            return (parts[x1WalkGunFrame], submit ? tiles[x1WalkGunFrame] : 0);
        }
        if (Falling)
        {
            int parts = (x1FallGunAge / 4) switch { 0 => Shooting ? 11 : 10, 1 => Shooting ? 9 : 8, _ => Shooting ? 12 : 10 };
            return (parts, newShot || x1FallGunAge == 1 || (x1FallGunAge & 3) == 0 ? 32 : 0);
        }
        if (jumping && !WallJumping && (NormalJumping || GoingUp))
        {
            int age = jumpingFrames - (immediateWalkingJump ? 0 : 1);
            if (age == 0 && !immediateWalkingJump)
            {
                // $81:892E loads the first dash cell on a fresh dash+jump.
                // Images $36/$39 use five/six parts and both load 32 tiles.
                if (horizontalDashRequestPose == X2DashPose(0) && PressedDash)
                    return (Shooting ? 6 : 5, 32);
                return (7, 0); // $81:83C9 jumps to preparation without reloading the image.
            }
            int parts = age < 4 ? 7 : age < 8 ? (Shooting ? 9 : 8) : (Shooting ? 11 : 10);
            return (parts, newShot || age == 1 || age % 4 == 0 ? (age is >= 4 and < 8 ? 31 : 32) : 0);
        }
        return (8, 0);
    }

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
            if (x1ControllerGunPose is byte poseBeforeMotion)
                return poseBeforeMotion;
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
