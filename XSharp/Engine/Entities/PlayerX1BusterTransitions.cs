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
        Engine.PlayerArmorEquipment.Body?.Game != Content.OriginalGame.X1 &&
        !IsCaptured && !EncounterHeld && !X1VictoryActive;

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

    // X1 and the unarmored X3 $3F:CFB3..CFCE row use identical
    // durations. The marker on the first tick of the final cell exits
    // recoil before any of its remaining three ticks can be consumed.
    private static X1AirPose? RecoilCell(int age)
    {
        if (age is < 1 or > 30)
            return null;
        System.ReadOnlySpan<byte> cells =
        [
            4, 0x33, 1, 0x34, 1, 0x34, 2, 0x35, 2, 0x34,
            2, 0x35, 2, 0x34, 2, 0x35, 13, 0x34, 4, 0x33
        ];
        int elapsed = age - 1;
        for (int i = 0; i < cells.Length; i += 2)
        {
            if (elapsed < cells[i])
            {
                int index = age == 30 ? 26 : System.Math.Min(age - 1, 25);
                return new(cells[i + 1], (byte)(cells[i] - elapsed), "TakingDamage", index);
            }
            elapsed -= cells[i];
        }
        return null;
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
