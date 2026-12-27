namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NamedSnapshotOnly] private X1AirPose? x1RecoilEntry;
    [XSharp.Serialization.NamedSnapshotOnly] private X1AirPose? x1EncounterFiringEntry;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction? x1RecoilEntryFacing;
    [XSharp.Serialization.NamedSnapshotOnly] private byte x1PreWalkRestartOffset;

    // $81:9496 loads +$50 with 16. The active controller counts down
    // through zero. A neutral pose can have stale storage after import.
    internal int? X1BusterPoseTimer => UsesStrictX1BusterControl && Shooting
        ? Consts.SHOT_DURATION - shotFrameCounter : null;

    private bool UsesX1RecoilScript => Physics is StrictMegaManXPhysicsProfile &&
        !IsCaptured && !EncounterHeld && !X1VictoryActive;

    private bool UsesNativeRecoil => UsesX1RecoilScript || UsesX23RecoilClock;
    private bool UsesBodyRecoil => Engine.PlayerArmorEquipment.Body?.Game switch
    {
        Content.OriginalGame.X1 => Physics is StrictMegaManXPhysicsProfile,
        Content.OriginalGame.X2 => Physics is MegaManX2PhysicsProfile,
        Content.OriginalGame.X3 => Physics is MegaManX3PhysicsProfile,
        _ => false
    };

    // $AF:A2D3 holds the penultimate cell for twelve ticks. $2F:A42C
    // and $3F:CE18 hold it for four. All three ordinary rows hold thirteen.
    private int RecoilTerminalAge => !UsesBodyRecoil ? 30 : Physics is StrictMegaManXPhysicsProfile ? 29 : 21;
    private byte RecoilInitialImage => UsesBodyRecoil ? (byte)0x4D : (byte)0x33;

    internal X1AirPose? NativeRecoilPresentation => X1RecoilPresentation ??
        (TakingDamage && UsesX23RecoilClock ? RecoilCell(TakingDamageFrameCounter) : null);

    // An actor hit selects $0E/00 after the player has already submitted
    // the current cell. The first recoil dispatch loads its own script.
    private void CaptureX1RecoilEntry()
    {
        x1RecoilEntry = null;
        x1RecoilEntryFacing = null;
        if (!UsesX1RecoilScript)
            return;

        x1RecoilEntryFacing = Direction;
        if (X1RequestPresentation is { } request && X1MovementRequestTicks is { } remaining)
            x1RecoilEntry = new(request.Image, remaining, request.Sequence, request.Index);
        else if (X1StandPresentation is { } stand)
            x1RecoilEntry = new(stand.Image, stand.Ticks, stand.Sequence, stand.Index);
        else if (X1WalkingPresentationTicks is byte ticks)
            x1RecoilEntry = new((byte)((Shooting ? 0x0D : 3) + x1WalkGunFrame), ticks,
                Shooting ? "ShootWalking" : "Walking", WalkAtlasFrames[x1WalkGunFrame]);
        else
            x1RecoilEntry = X1AirPresentation ?? X1PreWalkFiringPresentation;
    }

    internal Direction? X1RecoilFacing => !TakingDamage || !UsesX1RecoilScript
        ? null : TakingDamageFrameCounter == 0 ? x1RecoilEntryFacing : Direction;

    // $AF:A44F. Preserve separate adjacent cells even when both use
    // image $34. The existing atlas combines the spark with the body.
    internal X1AirPose? X1RecoilPresentation
    {
        get
        {
            if (!TakingDamage || !UsesX1RecoilScript)
                return null;
            int age = TakingDamageFrameCounter;
            if (age == 0)
                return x1RecoilEntry;
            return RecoilCell(age);
        }
    }

    // The first tick of the terminal cell posts the exit marker.
    // Use the corresponding pose from the existing atlas even for the
    // short row, whose terminal tick arrives before the atlas ends.
    private X1AirPose? RecoilCell(int age)
    {
        int terminal = RecoilTerminalAge;
        if (age < 1 || age > terminal)
            return null;
        int first = RecoilInitialImage;
        (int offset, int ticks) = age switch
        {
            <= 4 => (0, 5 - age),
            <= 6 => (1, 1),
            <= 16 => ((age - 7) % 4 < 2 ? 2 : 1, 1 + age % 2),
            _ when age == terminal => (0, 4),
            _ => (1, terminal - age)
        };
        int index = age == terminal ? 26 : System.Math.Min(age - 1, 25);
        return new((byte)(first + offset), (byte)ticks, "TakingDamage", index);
    }

    // $81:83AD initializes $31 on entry with the firing selector. A
    // later shot restarts the same script without resetting the five
    // movement updates. $AF:A3E7 loops only the second cell.
    internal X1AirPose? X1PreWalkFiringPresentation
    {
        get
        {
            if (x1EncounterFiringEntry.HasValue && EncounterHeld && Standing && !IsCaptured && !ScriptedWalking)
                return x1EncounterFiringEntry;
            if (!UsesStrictX1BusterControl || !PreWalking || !Shooting || initializeWalkingAfterTransition ||
                IsCaptured || EncounterHeld || ScriptedWalking || CurrentAnimationName != "PreWalking" ||
                CurrentAnimation.CurrentFrame is < 0 or > 4)
                return null;
            int age = System.Math.Min(CurrentAnimation.CurrentFrame, shotFrameCounter);
            return age < 3 ? new X1AirPose(0x31, (byte)(3 - age), "Shooting", 0)
                : new X1AirPose(0x32, (byte)(2 - ((age - 3) & 1)), "Shooting", 4);
        }
    }
}
