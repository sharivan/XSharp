using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public sealed partial class ChimeraRideArmor : INativeWeaponAttack, IWeaponAttackIdentity
{
    private int recoil;
    [XSharp.Serialization.NamedSnapshotOnly] private FixedSingle? drillRecoilX;
    private bool DrillAction => Phase is ChimeraState.Drilling or ChimeraState.DrillDash
        or ChimeraState.DrillRelease or ChimeraState.DrillRecovery;
    private int warningInterval, warningTicks;
    public int DamageCooldown { get; private set; }
    public bool Overheating => warningInterval > 0;
    private EntityReference<SnesObjectPoolController> punchPool;
    private bool punchDenied;
    private int ActivePunchStage => punchDenied ? -1 : PunchStage(Phase, ticks);
    public bool PunchActive => ActivePunchStage >= 0;

    // The pose still runs when $03:A5D4 refuses a slot. The drill's
    // initial dispatch requests the fist, later drill phases keep that result.
    private void SelectPunch(ChimeraState phase)
    {
        if (phase is ChimeraState.DrillDash or ChimeraState.DrillRelease ||
            phase == ChimeraState.Drilling && Phase == ChimeraState.DrillDash)
            return;

        ReleasePunch();
        punchDenied = false;
        if (phase is ChimeraState.Punch or ChimeraState.AirPunch or ChimeraState.DashPunch)
            ReservePunch();
    }

    private void ReservePunch()
    {
        if (Engine.X3WeaponPool() is { } slots)
        {
            punchDenied = !slots.TryReserveUntilDeath(this, out _);
            if (!punchDenied) punchPool = Engine.Entities.GetReferenceTo(slots);
        }
    }

    private void UpdatePunchSlot()
    {
        if (punchPool?.Target is not { } slots) return;
        int stage = ActivePunchStage;
        if (stage < 0)
        {
            if (ticks > 0) ReleasePunch();
            return;
        }
        // $01:C0AF writes the box even if no enemy is in range.
        slots.Pool.WriteRetainedWord(Index, 0x20, (ushort)(0xBB0A + stage * 4));
    }

    private void ReleasePunch()
    {
        if (punchPool?.Target is { } slots && slots.Pool.TryGetOwnedSlot(Index, out var slot))
            slots.ReleaseSlot(this, slot.ApplyFractions(Origin));
        punchPool = null;
    }
    public OriginalGame WeaponGame => OriginalGame.X3;
    // $01:C0B6 selects $1A only for flag $08. Selectors 02, 05 and 08
    // all publish $40/$50/$60 without that bit, including the dash strike.
    public byte NativeWeaponIndex => 0x19;
    // The spinning fist still occupies slot $19. Only the extension uses $22.
    public WeaponAttackIdentity AttackIdentity => new("ride_armor", "punch");

    // $04:B94A advances the animation before the weapon slot samples it.
    // Tick zero selects the action. Its first dispatch consumes one tick.
    internal static int PunchStage(ChimeraState phase, int tick)
    {
        if (phase == ChimeraState.DrillRelease)
            return tick < 3 ? 3 : tick < 7 ? 0 : -1;
        if (phase == ChimeraState.DrillDash || phase == ChimeraState.Drilling && tick > 0)
            return 3;
        if (tick <= 0 || phase is not (ChimeraState.Punch or ChimeraState.AirPunch or ChimeraState.DashPunch))
            return -1;
        if (tick < 3) return 0;
        if (tick < 6) return 1;
        return tick < (phase == ChimeraState.DashPunch ? 9 : 12) ? 2 : -1;
    }

    internal static Box PunchBox(int stage, Vector position, Direction facing)
    {
        // $06:BB0A, indexed by (flags & $30) >> 2. The integer center
        // is mirrored, while the half extents remain unchanged.
        (int reach, int y, int height) = stage switch
        {
            0 => (7, 7, 15),
            1 => (32, 2, 15),
            2 => (40, 4, 19),
            3 => (11, 8, 16),
            _ => throw new System.ArgumentOutOfRangeException(nameof(stage))
        };
        var center = position.RoundToFloor() + (facing.GetHorizontalSignal() * reach, y);
        int width = stage == 3 ? 27 : 21;
        return new Box(center, (-width, -height), (width, height));
    }

    private void UpdatePunch()
    {
        bool air = Phase == ChimeraState.AirPunch;
        bool dash = Phase == ChimeraState.DashPunch;
        if (dash) dashRemaining--;
        if (air && Landed)
        {
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.Landing);
            PlayCue(0x32);
            return;
        }
        if (dash && !Landed)
        {
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.Falling);
            return;
        }

        int retract = dash ? 9 : 12;
        int facing = Direction.GetHorizontalSignal();
        if (ticks > retract + 6 || dash && (BlockedLeft || BlockedRight))
        {
            if (air)
                Enter(ChimeraState.Falling);
            else if (dash && dashRemaining >= 0)
                Enter(ChimeraState.Dashing);
            else
            {
                Velocity = Vector.NULL_VECTOR;
                Enter(dash ? ChimeraState.DashEnd : ChimeraState.Idle);
            }
            return;
        }

        ShowPose(air ? RidePose.AirPunch : dash ? RidePose.DashPunch : RidePose.Punch, ticks);
        if (air)
        {
            // $03:9B05 keeps the original facing while steering. Releasing
            // jump cancels ascent here, even on the standard model.
            int h = held.HasRight() ? 1 : held.HasLeft() ? -1 : 0;
            FixedSingle vy = Velocity.Y;
            if (vy < 0 && (BlockedUp || !held.HasJump())) vy = 0;
            Velocity = (FixedSingle.FromSubpixels(h * AirSpeed), FallStep(vy));
            move = true;
        }
        else if (dash && ContinueDash(facing))
        {
            Velocity = (FixedSingle.FromSubpixels(facing * DashSpeed), 0);
            move = true;
        }
    }

    private FixedSingle FallStep(FixedSingle vy)
    {
        var limit = FixedSingle.FromSubpixels(0x580);
        return (vy > limit ? limit : vy) + VehicleGravity;
    }

    private void ResolveCombat()
    {
        if (Rider == null || Phase == ChimeraState.Exploding) return;
        int stage = ActivePunchStage;
        bool attacking = stage >= 0;
        if (!attacking && (DamageCooldown > 0 || Overheating)) return;
        var punch = attacking ? PunchBox(stage, Origin, Direction) : default;
        var body = Hitbox.RoundOriginToFloor();
        // Removals are deferred by the entity factory. Ignore pending removals
        // and queued spawns while processing the current collision pass.
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, MarkedToRemove: false } enemy || enemy.Health <= 0) continue;
            if (attacking && ContactPart(punch, enemy) >= 0)
            {
                var hp = enemy.Health;
                Hurt(enemy, X3BusterDamageData.Common(NativeWeaponIndex));
                if (enemy.Health < hp)
                {
                    // $04:CF4D disables the weapon slot for the rest of this
                    // pass on a surviving hit. $01:C0AF rearms it next tick.
                    if (enemy.Health > 0) attacking = false;
                    continue;
                }
            }
            if (DamageCooldown == 0 && !Overheating && enemy.ContactDamage > 0 &&
                !enemy.OwnsPlayerCollisionPass && ContactPart(body, enemy) >= 0)
                enemy.Hurt(this, enemy.ContactDamage);
            if (!attacking && (DamageCooldown > 0 || Overheating)) break;
        }
    }

    internal int PunchContactPart(Entity target)
    {
        int stage = ActivePunchStage;
        return stage < 0 ? -1 : ContactPart(PunchBox(stage, Origin, Direction), target);
    }

    // The union is only a broad bound. Prefer the first component on a shared edge.
    internal static int ContactPart(Box source, Entity target)
    {
        for (int i = 0; i < target.HitboxPartCount; i++)
        {
            var part = target.GetHitboxPart(i).RoundOriginToFloor();
            if (part.Width > 0 && part.Height > 0 && Touches(source, part)) return i;
        }
        return -1;
    }

    private static bool Touches(Box a, Box b) =>
        a.Left <= b.Right && b.Left <= a.Right && a.Top <= b.Bottom && b.Top <= a.Bottom;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        !StationHeld && Rider != null && DamageCooldown == 0 && !Overheating && damage > 0 && damage < 128 &&
        base.OnTakeDamage(attacker, ref damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        // $04:CE8F stores a signed kick in whole pixels and a 121-tick guard.
        DamageCooldown = 0x79;
        int strength = System.Math.Min(7, damage.Ceil());
        int sourceX = attacker.Origin.X.Floor(), bodyX = Origin.X.Floor();
        bool fromLeft = sourceX < bodyX;
        if (DrillAction)
        {
            // $04:CE9D compares the integer words unsigned. A contact
            // from the same X sets the right-facing bit before the kick.
            fromLeft = unchecked((ushort)sourceX) < unchecked((ushort)bodyX);
            Direction = fromLeft ? Direction.LEFT : Direction.RIGHT;
        }
        recoil = (fromLeft ? strength : -strength) * 256;
        if (Health == 0) BeginOverheat();
        PlayCue(0x0D);
        base.OnTakeDamagePost(attacker, damage);
    }

    private void BeginOverheat()
    {
        warningInterval = warningTicks = 30;
        DamageCooldown = 0; // $03:9498 replaces the ordinary contact guard.
        foreach (var entity in Engine.Entities)
            if (entity is RideArmorStation station) station.Disabled = true;
    }

    protected override bool OnBreak() => !Overheating && base.OnBreak();

    private void UpdateRecoil()
    {
        bool drilling = DrillAction;
        if (drilling)
        {
            ticks++;
            UpdateDrill();
        }
        else if (Phase is ChimeraState.Punch or ChimeraState.AirPunch or ChimeraState.DashPunch)
        {
            ticks++;
            UpdatePunch();
        }
        else if (Phase is ChimeraState.Jumping or ChimeraState.FrogHop or ChimeraState.Swimming
            or ChimeraState.Falling or ChimeraState.Dismounting or ChimeraState.Opening)
        {
            // $03:94EA runs the airborne action before $94ED applies recoil.
            // A chord can queue or finish an exit while movement is inhibited.
            UpdateVehicle();
            // $03:99F0 may already have integrated the old jump stride.
            if (horizontalOnly)
                takeoffX = Velocity.X;
        }
        // $03:A56C snapshots the post-action speed before loading the
        // kick. A fatal contact replaces the guard with the warning clock.
        if (DamageCooldown == 0x78 || drilling && Overheating && drillRecoilX is null)
        {
            if (drilling) drillRecoilX = Velocity.X;
            Velocity = (FixedSingle.FromSubpixels(recoil), 0);
            move = takeoffX != 0;
            return;
        }
        if (takeoffX != 0)
            horizontalOnly = false; // Apply the old stride and the kick in one sweep.
        recoil -= System.Math.Sign(recoil) * 0x40;
        Velocity = (FixedSingle.FromSubpixels(recoil), Landed ? 0 : FallStep(Velocity.Y));
        move = true;
    }

    // $03:A4B7 counts only admitted vehicle updates. On expiry +$32
    // receives the old +$47 before $03:A4C7 decrements the interval.
    internal static bool AdvanceWarning(ref int countdown, ref int interval)
    {
        if (interval == 0 || --countdown > 0)
            return false;
        countdown = interval;
        interval--;
        return true;
    }

    [XSharp.Serialization.NamedSnapshotOnly] private int explosionAdjustment;

    private void UpdateWarning()
    {
        if (!AdvanceWarning(ref warningTicks, ref warningInterval) || Overheating)
            return;
        // $03:A4E9..A503 remembers occupancy before releasing the rider.
        explosionAdjustment = Rider != null ? 0 : Direction == Direction.RIGHT ? -13 : 13;

        // $03:9510 follows the current action and terrain adjustment. Complete
        // this last displacement here, before suppressing normal vehicle physics.
        if (move && Engine.EntityPhysicsEnabled(this)) DoPhysics();
        if (Rider is { } pilot)
        {
            // $03:A1E3 uses the post-motion integer position and +$34
            // speed class, preserving the pilot's own fraction bytes.
            SynchronizeRider();
            LaunchRider(pilot);
        }
        Velocity = Vector.NULL_VECTOR;
        move = false;
        Visible = false;
        Enter(ChimeraState.Exploding);
        PlayCue(0x29);
        X3RideArmorFragment.Emit(this);
    }

    private void UpdateExplosion()
    {
        // $03:A513 emits small bursts around the chassis before final removal.
        // $03:A51D requests main phase four. It clears the vehicle
        // on the next dispatcher visit, after the final blast.
        if (ticks > 30)
        {
            Kill();
            return;
        }
        if (ticks == 30)
        {
            // $04:D6E0 issues its command even when no effect slot is free.
            PlayCue(0x23);
            Engine.EmitX3SmallExplosion(Origin.RoundToFloor());
            return;
        }
        // $03:A549 gates only intermediate requests, after the countdown.
        if (!X3WeaponArea.Contains(Origin, Engine.Camera, 64)) return;
        // $04:D6FB gates sound and visual allocation separately.
        if ((Engine.FrameCounter & 15) == 0)
            PlayCue((byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26));
        if ((Engine.FrameCounter & 7) != 0) return;
        int dx = (int)(Engine.RNG.NextValue() & 31) + explosionAdjustment - 13;
        int dy = (int)(Engine.RNG.NextValue() & 31);
        Engine.EmitX3SmallExplosion(Origin.RoundToFloor() + (dx, dy));
    }
}
