namespace XSharp.Engine.Entities;

public partial class Player
{
    private const int X1RiseScriptAge = 8;

    private bool UsesOriginalWallPresentation => Physics is StrictMegaManXPhysicsProfile ||
        Physics is (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) && Engine.PlayerProfile.UsesLegacyVisualProjection;

    // X2 and X3 preserve the same outgoing kick cell. Keep the
    // original field names for existing named snapshots.
    [XSharp.Serialization.NamedSnapshotOnly] private byte x3RepeatedKickAge;
    [XSharp.Serialization.NamedSnapshotOnly] private bool x3RepeatedKickShooting;

    [XSharp.Serialization.Serializable]
    public readonly record struct X1AirPose(byte Image, byte Ticks, string Sequence, int Index);

    // X1 $AF:A495/$A4A8, X2 $2F:A5EE/$A601, X3 $3F:D018/$D02B. The impulse step
    // ($10/02 -> $10/04) preserves the timer of the newly selected cell.
    internal static X1AirPose WallKickPose(int age, bool shooting)
    {
        bool launching = age >= 5;
        int ticks = launching ? 255 - System.Math.Max(0, age - 6) : 5 - age;
        return new X1AirPose((byte)((shooting ? 0x2F : 0x2A) + (launching ? 1 : 0)), (byte)ticks,
            shooting ? "ShootWallJumping" : "WallJumping", launching ? 3 : 0);
    }

    // USA Rev 1 $AF:A3BE/$A46F (jump) and $AF:A3D1/$A47A (fall).
    // Both controllers count their initialization tick. A falling script
    // starts with the final rising image, then uses the two Falling cells.
    public X1AirPose? X1AirPresentation => Physics is StrictMegaManXPhysicsProfile ? AirPresentation : null;

    // X3 $3F:CF03/$CFD3 and $3F:CF24/$CFEC use the same three cells.
    internal X1AirPose? AirPresentation
    {
        get
        {
            // Rev 1 $81:8B70 selects $28. $81:8B99 moves without
            // advancing its animation, including on the floor snap.
            if (CrossingBossDoor && doorLanding && doorLandingInitialized && Falling && UsesX1ActionHolds)
            {
                var cell = Players.X1CapsulePlayerData.Air[0];
                return new X1AirPose(cell.Image, cell.Duration, "Falling", 4);
            }
            if (!UsesOriginalAscentExit || armorAirDashMotionPrepared || armorAirDashControl?.Active == true)
                return null;
            if (WallJumping)
            {
                // X1 $81:871B, X2 $08:9AC4 and X3 $04:8876 select the wall row
                // one visit after the request. X1 $81:875A spends the first tick.
                if ((X1WallKickRequest || X23WallKickRequest) && x1RequestImage is byte entry &&
                    (X1WallKickRequest ? x1MovementRequestTicks : x2MovementRequestTicks) is byte ticks &&
                    RequestPose(entry) is { } cell)
                    return new X1AirPose(entry, ticks, cell.Sequence, cell.Index);
                if (UsesOriginalWallPresentation && X2WallKickFallRequest)
                    return WallKickPose(WallJumpAge - 1, Shooting);
                if (UsesOriginalWallPresentation && WallJumpAge == 1 && x3RepeatedKickAge != 0)
                    return WallKickPose(x3RepeatedKickAge, x3RepeatedKickShooting);
                if (UsesOriginalWallPresentation && WallJumpAge >= 2 && WallJumpAge <= Physics.WallJumpDuration)
                    return WallKickPose(WallJumpAge, Shooting);
                // The physics lock still holds when the rise row is selected.
                if (!(GoingUp && wallJumpFrameCounter == Physics.WallJumpDuration + 1 && PressingJump) &&
                    !(UsesOriginalWallPresentation && WallJumpAge == 1 && Falling))
                    return null;
            }
            // ConsumeCeilingContact returns before either air clock advances.
            // The next update clears the request and starts the falling row.
            bool heldRise = false;
            if (Physics is (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile) &&
                Falling && !initializeFallAfterTransition &&
                x1FallGunAge == 0 && Velocity.Y < 0 && x1RequestImage is byte held)
            {
                if (held is 0x2A or 0x2B or 0x2F or 0x30)
                    return WallKickPose(wallJumpFrameCounter, Shooting);
                heldRise = held is >= 0x17 and <= 0x19 or >= 0x20 and <= 0x22;
            }

            // The ceiling request keeps the outgoing rise cell for one
            // update. Its first falling visit starts a fresh four-tick cell.
            bool ceilingRequest = Physics is MegaManX3PhysicsProfile && Falling && initializeFallAfterTransition &&
                WasBlockedUp && Velocity.Y < 0;
            int age;
            if (Falling && !initializeFallAfterTransition && !heldRise)
                age = x1FallGunAge;
            else if (heldRise || ceilingRequest || jumping && (NormalJumping || GoingUp))
                age = JumpScriptAge;
            else
                return null;
            // $04:8505 selects the fall row before testing the kick.
            // Airborne recoil recovery also binds this row before its
            // first advance. Both requests keep the full four ticks.
            if (age <= 0 && !(Falling && Physics is MegaManX3PhysicsProfile &&
                Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3 &&
                (WallJumpAge == 1 || startedRecoilProtection && UsesX3RecoilClock)))
                return null;

            int pose = (Falling && !heldRise && !ceilingRequest ? 2 : 0) + (age < 4 ? 0 : age < X1RiseScriptAge ? 1 : 2);
            bool shooting = Shooting && !UsesX2DashRecoveryFallRow && !UsesX3DashRecoveryFallRow && !x3RecoilFallRow;
            (string sequence, int index) = pose switch
            {
                0 => (shooting ? "ShootJumping" : "Jumping", 0),
                1 => (shooting ? "ShootJumping" : "Jumping", 3),
                2 => (shooting ? "ShootGoingUp" : "GoingUp", 0),
                3 => (shooting ? "ShootFalling" : "Falling", 0),
                _ => (shooting ? "ShootFalling" : "Falling", 4)
            };
            return new X1AirPose((byte)((shooting ? 0x20 : 0x17) + pose), (byte)(4 - (age & 3)), sequence, index);
        }
    }
}
