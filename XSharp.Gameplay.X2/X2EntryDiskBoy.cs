namespace XSharp.Gameplay.X2;

/// <summary>$05:8C53 reserves a shield in the enemy pool. A later
/// header can initialize in this scan. A shield in an earlier slot
/// waits for the next pass.</summary>
internal sealed class X2EntryDiskBoy(X2PendingEnemy placement, byte fractionX, byte fractionY)
{
    private bool right, shieldReceiver;
    private byte guardStep;
    internal bool Frozen { get; private set; }
    internal bool ShieldPendingRemoval { get; private set; }
    internal bool ShieldLost => guardStep != 0;
    internal short ShieldUpward { get; private set; }
    internal int ShieldYRaw { get; private set; }
    private X2DiskBoyHopWork? departure;
    private X2PlayerAnimationState pose, shieldPose;

    internal X2PendingEnemy Placement => placement;
    internal int XRaw { get; } = (placement.X << 8) | fractionX;
    internal int YRaw { get; private set; } = (placement.Y << 8) | fractionY;
    internal int ShieldSlot { get; private set; } = -1;
    internal bool Retiring => departure.HasValue;
    internal bool Hopping { get; private set; }
    internal bool Recovering { get; private set; }
    internal bool Landed { get; private set; }
    internal short Upward { get; private set; }
    internal byte Timer { get; private set; }
    internal X2PlayerAnimationState Pose => pose;
    internal X2PlayerAnimationState ShieldPose => shieldPose;
    internal X2Cx4SpriteRecord? Body { get; private set; }
    internal X2Cx4SpriteRecord? Shield { get; private set; }

    internal int Visit(X2NormalGameplayClock clock, ushort occupied, ReadOnlySpan<X2ArmFlightActor> weapons,
        Func<ushort, ushort, byte> tile, byte floorState, byte launch,
        X2CrystalHunterTask? crystal = null)
    {
        X2DiskBoyGuardWork work;
        Landed = false;
        ushort y = (ushort)(YRaw >> 8);
        if (pose.Remaining == 0)
        {
            right = (clock.Player.Motion.XRaw >> 8) >= placement.X;
            work = X2DiskBoyGuardWork.Initialize([], occupied, out int child);
            if (child < 0) throw new NotSupportedException("An X2 entrance guard could not claim its shield.");
            ShieldSlot = child;
        }
        else if (crystal is { Captured: true } && crystal.TargetSlot == placement.Slot)
        {
            Frozen = true;
            work = X2DiskBoyGuardWork.Frozen(placement.X, y, right, clock.CameraX, clock.CameraY, []);
        }
        else if (X2DiskBoyHopWork.BeginRetirement(placement.X, y, clock.CameraX, clock.CameraY) is { } exit)
        {
            // $8C79 tests the old origin before movement or a random draw.
            departure = exit;
            Body = null;
            return exit.BodyMasterCycles;
        }
        else if (ShieldLost)
        {
            // $8D65 freezes the waiting timer as soon as the owner
            // observes the shield's write on the following pass.
            if (crystal == null)
                throw new NotSupportedException("The unshielded X2 guard needs a live crystal task.");
            work = X2DiskBoyGuardWork.Unshielded(placement.X, y, right, Body.HasValue, clock.CameraX,
                clock.CameraY, guardStep, pose, [], clock.Player, crystal.Weapon, out bool hit);
            if (hit) crystal.CaptureBody(placement.Slot, new(placement.X, y));
            guardStep = (byte)((work.Animation.Flags & 128) == 0 ? 4 : 6);
        }
        else if (Recovering)
        {
            work = X2DiskBoyHopWork.Recover(placement.X, y, right, Body.HasValue,
                clock.CameraX, clock.CameraY, clock.Player, weapons, pose, []);
            // $8E44 immediately enters the guard when the marker is
            // reached. The new wait has already consumed one tick.
            if ((work.Animation.Flags & 128) != 0)
            {
                Hopping = Recovering = false;
                Timer = 59;
            }
        }
        else if (Hopping)
        {
            Upward = (short)(Upward - 64);
            YRaw = (YRaw - Upward) & 0xFFFFFF;
            var hop = X2DiskBoyHopWork.Move(placement.X, YRaw, Upward, right, Body.HasValue,
                0, clock.CameraX, clock.CameraY, clock.Player, weapons, tile, out var landing);
            if (landing is { } ground)
            {
                YRaw = (ground.Y << 8) | (YRaw & 255);
                pose = ground.Pose;
                Recovering = Landed = true;
            }
            work = new(hop.BodyMasterCycles, pose, hop.Sprite);
        }
        else if (Timer == 1)
        {
            // $8CF7 reads the current weapon-allocation pulse and X's
            // floor state. A player outside the band consumes no draw.
            int dx = unchecked((short)((clock.Player.Motion.XRaw >> 8) - placement.X));
            if (System.Math.Abs(dx) >= 128)
                throw new NotSupportedException("An X2 guard needs a new distant wait.");
            byte band = launch != 0 ? (byte)1 : floorState != 0 ? (byte)2 : (byte)3;
            int threshold = band == 2 ? 6 : 12;
            if ((clock.NextRandom() & 15) < threshold)
                throw new NotSupportedException("The X2 guard chose a wait or throw.");
            work = X2DiskBoyGuardWork.StartHop(placement.X, y, right, Body.HasValue,
                clock.CameraX, clock.CameraY, Timer, band, [], clock.Player, weapons);
            Timer = 0;
            Hopping = true;
            Upward = 0x507;
        }
        else
        {
            work = X2DiskBoyGuardWork.Guard(placement.X, y, right, Body.HasValue,
                clock.CameraX, clock.CameraY, Timer, pose, [], clock.Player, weapons);
            // $8CBF immediately dispatches the selected wait.
            Timer = Timer == 0 ? (byte)59 : (byte)(Timer - 1);
        }
        pose = work.Animation;
        Body = work.Sprite?.InEnemySlot(placement.Slot);
        return work.HandlerMasterCycles;
    }

    // $8FD8 checks the actual owner header. The negative hit on
    // the preceding pass only scheduled attachment to this body.
    internal int RetireFrozenShield()
    {
        Shield = null;
        bool release = ShieldPendingRemoval;
        if (release) ShieldSlot = -1;
        ShieldPendingRemoval = !release;
        return X2DiskBoyGuardWork.FrozenOwnerShield(release);
    }

    internal int VisitShield(X2NormalGameplayClock clock, ReadOnlySpan<X2ArmFlightActor> weapons,
        X2CrystalHunterTask? crystal = null, byte shieldFraction = 0)
    {
        if (departure is { } exit)
        {
            Shield = null;
            return exit.ShieldMasterCycles;
        }
        if (Hopping)
        {
            // $8EBA skips submission but retains receiver bit +0E:0.
            Shield = null;
            return X2DiskBoyHopWork.HiddenShieldMasterCycles;
        }
        ushort y = (ushort)(YRaw >> 8);
        X2DiskBoyGuardWork work;
        if (shieldPose.Remaining == 0)
            work = X2DiskBoyGuardWork.InitializeShield([]);
        else if (ShieldLost)
        {
            // $8F3D sets the launch velocity first. Gravity starts
            // on the next visit and the shield keeps its own fraction.
            byte step = ShieldUpward == 0 ? (byte)0 : (byte)2;
            if (step == 0)
            {
                ShieldYRaw = (y << 8) | shieldFraction;
                ShieldUpward = 0x480;
            }
            else
            {
                ShieldUpward -= 0x18;
                if (ShieldUpward <= 0)
                    throw new NotSupportedException("The X2 guard shield reached its apex.");
                ShieldYRaw = (ShieldYRaw - ShieldUpward) & 0xFFFFFF;
            }
            ushort x = unchecked((ushort)(placement.X + (right ? 12 : -12)));
            work = X2DiskBoyGuardWork.LiftShield(x, (ushort)(ShieldYRaw >> 8), right,
                clock.CameraX, clock.CameraY, step, shieldPose, []);
        }
        else if (crystal != null)
        {
            work = X2DiskBoyGuardWork.ShieldContact(placement.X, y, right, shieldReceiver,
                clock.CameraX, clock.CameraY, shieldPose, clock.Player, crystal.Weapon, out bool lost);
            if (lost)
            {
                crystal.DepleteShield(placement.X, y, right);
                guardStep = 2;
            }
        }
        else
            work = X2DiskBoyGuardWork.Follow(placement.X, y, right, shieldReceiver,
                clock.CameraX, clock.CameraY, shieldPose, clock.Player, weapons);
        shieldPose = work.Animation;
        Shield = work.Sprite?.InEnemySlot(ShieldSlot);
        shieldReceiver = Shield.HasValue;
        return work.HandlerMasterCycles;
    }
}
