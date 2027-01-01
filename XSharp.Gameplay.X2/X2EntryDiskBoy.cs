namespace XSharp.Gameplay.X2;

/// <summary>$05:8C53 reserves a shield in the enemy pool. A later
/// header can initialize in this scan. A shield in an earlier slot
/// waits for the next pass.</summary>
internal sealed class X2EntryDiskBoy(X2PendingEnemy placement, byte fractionX, byte fractionY)
{
    private bool right;
    private X2PlayerAnimationState pose, shieldPose;

    internal X2PendingEnemy Placement => placement;
    internal int XRaw { get; } = (placement.X << 8) | fractionX;
    internal int YRaw { get; } = (placement.Y << 8) | fractionY;
    internal int ShieldSlot { get; private set; } = -1;
    internal byte Timer { get; private set; }
    internal X2PlayerAnimationState Pose => pose;
    internal X2PlayerAnimationState ShieldPose => shieldPose;
    internal X2Cx4SpriteRecord? Body { get; private set; }
    internal X2Cx4SpriteRecord? Shield { get; private set; }

    internal int Visit(X2NormalGameplayClock clock, ushort occupied, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        X2DiskBoyGuardWork work;
        if (pose.Remaining == 0)
        {
            right = (clock.Player.Motion.XRaw >> 8) >= placement.X;
            work = X2DiskBoyGuardWork.Initialize([], occupied, out int child);
            if (child < 0) throw new NotSupportedException("An X2 entrance guard could not claim its shield.");
            ShieldSlot = child;
        }
        else
        {
            work = X2DiskBoyGuardWork.Guard(placement.X, placement.Y, right, Body.HasValue,
                clock.CameraX, clock.CameraY, Timer, pose, [], clock.Player, weapons);
            // $8CBF immediately dispatches the selected wait.
            Timer = Timer == 0 ? (byte)59 : (byte)(Timer - 1);
        }
        pose = work.Animation;
        Body = work.Sprite?.InEnemySlot(placement.Slot);
        return work.HandlerMasterCycles;
    }

    internal int VisitShield(X2NormalGameplayClock clock, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        var work = shieldPose.Remaining == 0
            ? X2DiskBoyGuardWork.InitializeShield([])
            : X2DiskBoyGuardWork.Follow(placement.X, placement.Y, right, Shield.HasValue,
                clock.CameraX, clock.CameraY, shieldPose, clock.Player, weapons);
        shieldPose = work.Animation;
        Shield = work.Sprite?.InEnemySlot(ShieldSlot);
        return work.HandlerMasterCycles;
    }
}
