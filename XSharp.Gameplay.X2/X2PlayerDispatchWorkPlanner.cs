using XSharp.Engine.Players;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2PlayerDispatchMotion(int XRaw, int YRaw, short VelocityX, short VelocityY,
    short AirSpeed, short TerminalY, byte GravityY, short SurfaceDrift = 0);

[Serializable]
public readonly record struct X2PlayerDispatchTimers(byte Sequence, byte SequenceTime, byte Tap, byte TapTime,
    byte DashTime, byte DustCount, byte StepTime = 0, byte WalkGrace = 0,
    byte TapDirection = 0);

[Serializable]
public readonly record struct X2JumpShotState(byte Timer50, byte Charge57, byte ChargeMode58, byte Active35);

[Serializable]
public readonly record struct X2PlayerDispatchState(X2PlayerDispatchMotion Motion, X2PlayerDispatchTimers Timers,
    X2PlayerAnimationState Animation, byte CachedFrame, byte Mode, byte Substate,
    ushort Descriptor20, byte Flags11, byte Contacts2B, byte Slope2E,
    byte DashBoost55 = 0, byte FallFlags87 = 0, byte SideTile2D = 0, X2PlayerWallState Wall = default,
    bool AirDashEquipped = false, X2PlayerLadderState Ladder = default, X2JumpShotState Shot = default)
{
    [field: XSharp.Serialization.NamedSnapshotOnly] public X2ArmDispatchState Arm { get; init; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public bool HelmetEquipped { get; init; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public byte Contact2C { get; init; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public byte DamageGate8A { get; init; }

    // $08:B32E..B35E requires both arms and boots to double climb
    // speed. Equipment changes leave the live ladder counters intact.
    internal X2PlayerDispatchState WithEquipment(byte mask) => this with
    {
        HelmetEquipped = (mask & 1) != 0,
        AirDashEquipped = (mask & 8) != 0,
        Ladder = Ladder with { FastClimb = (mask & 0x0A) == 0x0A }
    };

    // The airborne second shot releases +$7E before the last charged parts
    // leave the weapon pool. Stock and charge mode distinguish it from shot one.
    internal bool SecondArmInFlight =>
        Arm is { Weapon33: 0, Active7E: 0 or 0x40, Stock8E: 0, Stock8F: 0, PaletteTimer5B: 0, Charged7D: >= 1 and <= 3 } &&
        Shot is { Timer50: 255, ChargeMode58: 2 } && Shot.Active35 == Arm.Charged7D;

    // $08:98DC can switch to a slide or kick without cancelling +$7D.
    // The scheduler sees the new mode before visiting the remaining parts.
    internal bool MovingWithSecondArm => SecondArmInFlight && SupportsArmMotion;

    // +$A5 retains the two arm flags after both counters reach zero.
    // Bit zero belongs to the charge particle and may stay set after a
    // failed allocation. Ordinary single shots do not have these flags.
    internal bool ResumingArmCharge =>
        (SupportsArmMotion || Mode is 0 or 4 && Substate is 0 or 2 || Mode == 10 && Substate == 2 ||
            Mode == 0x14 && Substate == 1 || Mode == 0x20 && Substate is 0 or 1) &&
        Arm is { Weapon33: 0, Active7E: 0 or 0x40, Charged7D: 0, TriggerA5: 0x0A or 0x0B } &&
        Shot is { Timer50: 255, Active35: 0 } &&
        (Shot.ChargeMode58, Arm.Stock8E, Arm.Stock8F) is (2 or 4 or 6, 0, 0) or (8, 1, 1) or (10, 2, 2);

    internal SnesBusterChargeControl.State ArmCharge =>
        new(Shot.Charge57, Shot.ChargeMode58, Arm.PaletteTimer5B, Arm.PaletteCountdown5A,
            Arm.PaletteSelector82, Arm.Stock8E, Arm.Stock8F);

    private bool SupportsArmMotion => Mode switch
    {
        6 or 8 or 0x12 => Substate is 0 or 2,
        0x10 => Substate is 0 or 2 or 4,
        0x54 => Substate == 1,
        0x56 => Substate is 0 or 1,
        _ => false
    };
}

/// <summary>
/// Live native held and pressed words, incremented $09CC and occupied two-byte
/// slot headers starting at $1818. Bit zero is the first of 40 small slots.
/// Seed is the post-admission seed. Only an actual slide particle requires it.
/// CanStartDashShot certifies the ordinary weapon, charge and vacant-slot gates.
/// WeaponSlots is the live occupancy of the nine $10D8 entries, low bit first.
/// The stored arm marker requires a known mask, including when it is zero.
/// </summary>
public readonly record struct X2PlayerDispatchInput(ushort Held, ushort Pressed, byte LogicCounter, ulong SmallSlots,
    ushort? Seed = null, bool CanStartDashShot = false, ushort? WeaponSlots = null);

public readonly record struct X2PlayerDispatchWork(int IntrinsicMasterCycles, X2PlayerDispatchState Player,
    ulong SmallSlots, int? DustSlot, int? SparkSlot, IReadOnlyList<X2SpriteTileTransfer> Transfers,
    X2WallKickFlash? WallKick = null, X2WallSlideParticle? WallDust = null, byte? FiredPose = null,
    X2ArmDispatchRequest? ArmRequest = null)
{
    public X2ArmDisplayWork ArmDisplay { get; init; }
    internal bool HeldByHeart { get; init; }
    internal bool RefreshArmor { get; init; }
    internal bool ChargeParticleRequested { get; init; }
    internal byte? SelectionSound { get; init; }
}

/// <summary>
/// Optional X2 USA $00:CEA4 JSL $08:9428 through return to $00:CEA8.
/// Supports the ordinary dry, healthy sprite-00 player with no status
/// overrides, damage, external impulse or forced DMA. A single uncharged
/// dash shot during a rising jump requires explicit weapon admission. The
/// airborne arm shots have separate slot scans and charge clocks.
/// Includes standing, the first step, flat walking, manual dash, dash jump, free fall,
/// a supported slide and wall kick, airborne ladder entry, climbing and release.
/// The caller owns admission, interrupts, refresh and late terrain resolution.
/// </summary>
public static partial class X2PlayerDispatchWorkPlanner
{
    private const int Right = 0x100;
    private const int Left = 0x200;
    private const int Dash = 0x80;
    private const int FireButton = 0x4000;
    private const int JumpButton = 0x8000;

    /// <summary>
    /// Positions use unsigned 16.8 units. Positive native Y velocity moves up.
    /// Supply a read-only terrain lookup in whole world pixels. The returned
    /// transfers and new slots describe the work for this visit. A host that
    /// already advances animation or effects must not post those events twice.
    /// </summary>
    public static X2PlayerDispatchWork MeasureNormal(X2PlayerDispatchState player, X2PlayerDispatchInput input,
        Func<ushort, ushort, byte> readTile)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        if (player.Mode == 0x4E)
            return MeasureFirstAirborneArm(player, input, readTile);
        if ((player.Mode == 0x54 && (input.Pressed & FireButton) != 0) || (player.Mode == 0x50 && player.Substate == 0))
            return BeginSecondArm(player, input, readTile);
        if (player.Mode == 0x50)
            return MeasureAirborneArm(player, input, readTile);
        if (player.ResumingArmCharge)
            return ResumeArmCharge(player, input, readTile);
        return Move(player, input, readTile, inactiveShot: false);
    }

    private static X2PlayerDispatchWork Move(X2PlayerDispatchState player, X2PlayerDispatchInput input,
        Func<ushort, ushort, byte> readTile, bool inactiveShot, byte? firingTimer = null, bool useArmDirection = false)
    {
        bool firingPose = firingTimer.HasValue;
        // $9436 samples tile and actor contact together, before +2C
        // is cleared for this visit's solid actor pass.
        bool actorFloor = (player.Contact2C & 4) != 0;
        // +$2B can contain floor contact while the jump still owns
        // dispatch. On the next visit $986C falls through to $98DC.
        bool landedJump = player is { Mode: 6, Substate: 2, Contacts2B: 4, Motion.VelocityY: < 0 };
        int direction = input.Held & (Left | Right);
        bool standing = player.Mode == 0 && player.Substate is 0 or 2;
        bool idleDash = standing && player.Substate == 2 && player.Timers is { WalkGrace: 0, Tap: 0 } &&
            (input.Pressed == Dash || input.Pressed == (Dash | direction));
        bool strideDash = player.Mode == 2 && player.Substate is 0 or 2 && input.Pressed == Dash;
        // $BB8D changes walking to a dash before $9CBD tests
        // the jump edge. Both presses can arrive on the same pass.
        bool immediateLaunch = player.Mode == 4 && player.Substate == 2 && input.Pressed == (Dash | JumpButton);
        bool walkDash = player.Mode == 4 && player.Substate == 2 &&
            (input.Pressed == Dash || input.Pressed == (Dash | direction) && player.Timers.Tap == 0);
        bool fresh = idleDash || strideDash || immediateLaunch || walkDash;
        bool strideJump = player.Mode == 4 && player.Substate == 2 && input.Pressed == JumpButton;
        bool dash = fresh || (player.Mode == 0x14 && player.Substate == 1);
        bool airRecovery = player.Mode == 0x56 && player.Substate is 0 or 1;
        bool recovering = player.Mode == 0x20 && player.Substate is 0 or 1;
        bool ground = !dash && (standing || player.Mode is 2 or 4 && player.Substate is 0 or 2);
        // A walk can stop when the +$50 shooting countdown is known.
        bool walking = (inactiveShot || firingPose) && ground &&
            player is { Mode: 4, Substate: 2 } && input.Pressed is 0 or Down;
        bool right = (player.Flags11 & 0x40) != 0;
        bool settling = inactiveShot && player is { Mode: 10, Substate: 2, Contacts2B: 4, Descriptor20: 0xA153 } &&
            player.Timers.StepTime is >= 1 and <= 3 && (direction == 0 || direction == (right ? Right : Left));
        bool falling = player.Mode == 8 && player.Substate is 0 or 2;
        // $98DC probes headroom and the tile even when +$2B still
        // describes the wall. A cleared side is not a prerequisite.
        bool airKick = falling && player.Substate == 2 && player.Contacts2B is 0 or 1 or 2 &&
            player.Descriptor20 == 0xA153 && (input.Pressed == JumpButton || input.Pressed == (JumpButton | Dash));
        bool mounting = player.Mode == 0x24 && player.Substate is 0 or 1;
        bool climbing = player.Mode == 0x2A && player.Substate is 0 or 1;
        bool ladder = mounting || climbing;
        bool jumping = player.Mode == 6 && player.Substate is 0 or 2;
        bool rising = jumping && player.Motion.VelocityY >= 0 && (input.Held & JumpButton) != 0;
        bool seek = (falling || rising) && player.Substate == 2 && player.Contacts2B == 0 &&
            (input.Held & Up) != 0 && (input.Pressed & ~(Up | Left | Right)) == 0;
        bool sliding = player.Mode == 0x12 && player.Substate is 0 or 2;
        bool kicking = player.Mode == 0x10 && player.Substate is 0 or 2 or 4;
        bool launch = immediateLaunch || (dash && !fresh && input.Pressed == JumpButton);
        // The +35/+7D counts can still describe the first arm projectile
        // after +7E releases the player's action. The +50 dash shot uses a separate timer.
        bool manual = falling && player.Substate == 2 && input.Pressed == Dash && player.AirDashEquipped &&
            player.Motion.AirSpeed != 0x375 && player.Descriptor20 is 0xA153 or 0xB045;
        bool buttonDash = manual || (player.Arm.Active7E & 0x40) != 0;
        int airButtons = Left | Right | JumpButton | (buttonDash ? Dash : 0);
        bool stored = (falling || player.Mode == 0x54 || airRecovery) && player.Contacts2B == 0 &&
            player.Arm is { Weapon33: 0, Active7E: 0 or 0x40, Stock8E: 0, Stock8F: 2, PaletteTimer5B: 1, Charged7D: <= 1 } &&
            player.Shot is { ChargeMode58: 0, Timer50: 255 } && player.Shot.Active35 == player.Arm.Charged7D &&
            (input.Held & ~airButtons) == 0;
        bool second = player.MovingWithSecondArm && (player.Contacts2B is 0 or 1 or 2 || kicking) &&
            (input.Pressed == 0 || manual || airKick || sliding && input.Pressed == JumpButton) &&
            (input.Held & FireButton) != 0 &&
            (input.Held & ~(airButtons | FireButton)) == 0;
        bool dashTap = (jumping || falling) && player.Substate == 2 && direction != 0 && input.Pressed == direction &&
            player.Timers.Tap == 2 && player.Timers.TapTime != 0 &&
            player.Timers.TapDirection == (direction >> 8) && player.AirDashEquipped && player.Motion.AirSpeed != 0x375;
        // $BB3D clears the button-origin bit before $9D51 tests
        // whether the dash is sustained by the button or direction.
        if (dashTap)
        {
            player = player with { Arm = player.Arm with { Active7E = (byte)(player.Arm.Active7E & ~0x40) } };
            buttonDash = false;
        }
        bool startAirDash = dashTap || manual;
        bool airDash = startAirDash || player.Mode == 0x54;
        // $08:96C3, $9C85 and $9D16 issue $B97C before a second
        // action can replace the visible result in the same pass.
        bool releaseAir = player.Mode == 0x54 && buttonDash && (input.Held & Dash) == 0 && firingPose;
        bool refreshArmor = (standing && player.Substate == 0) || fresh || startAirDash;
        if (airDash && (direction != (right ? Right : Left) || player.Contacts2B != 0 ||
            player.Motion.SurfaceDrift != 0 || (!stored && !second && player.Shot != default) ||
            (!releaseAir && ((input.Held & Dash) != 0) != buttonDash) ||
            (!startAirDash && (player.Substate != 1 || player.Descriptor20 != 0xB045 || input.Pressed != 0 ||
                player.Timers.DashTime > 15 || player.Motion.VelocityX != (right ? 0x375 : -0x375)))))
            throw new NotSupportedException("Expected an unobstructed X2 air dash with the original heading.");
        if (airRecovery && (player.Contacts2B != 0 || player.Motion.SurfaceDrift != 0 || input.Pressed != 0 ||
            player.Descriptor20 != (player.Substate == 0 ? 0xB045 : 0xA153) || (!stored && !second && player.Shot != default)))
            throw new NotSupportedException("Expected unobstructed X2 air dash recovery.");
        bool fire = input.Pressed == FireButton && input.CanStartDashShot && player.Shot == default;
        bool shooting = fire || (!stored && !second && player.Shot != default);
        if (shooting && (!jumping || player.Substate != 2 || player.Motion.VelocityY < 0 ||
            player.DashBoost55 == 0 || !right || player.Contacts2B != 0 || direction != Right ||
            (fire && player.Timers.Sequence == 6) || (player.FallFlags87 & 0x40) != 0 ||
            (input.Held & (FireButton | JumpButton)) != (FireButton | JumpButton) ||
            (!fire && (input.Pressed != 0 || player.Shot is not
                { Timer50: > 0 and <= 15, Charge57: < 19, ChargeMode58: 2, Active35: 1 }))))
            throw new NotSupportedException("Expected a single X2 dash shot during a rising jump.");
        int buttons = Dash | Left | Right;
        if (shooting || second) buttons |= FireButton;
        if (seek || ladder) buttons |= Up | Down;
        // Down can end the horizontal walk. $C52E still sees the
        // direction nibble before $9803 samples the horizontal bits.
        bool stopOnDown = walking && direction == 0 && input.Pressed == Down;
        if (stopOnDown) buttons |= Down;
        // $97DB tests a new press. A held jump can survive a walking landing.
        if (airDash || airRecovery || strideJump || launch || jumping || falling || sliding || kicking || ladder ||
            (player.Mode == 4 && ground && (input.Pressed & JumpButton) == 0))
            buttons |= JumpButton;
        if ((input.Held & ~buttons) != 0 || direction == (Right | Left) ||
            (!ground && !settling && !dash && !airDash && !airRecovery && !recovering && !falling && !jumping && !sliding && !kicking && !ladder) ||
            (input.Pressed & ~input.Held) != 0)
            throw new NotSupportedException("Expected normal ground controls, a manual dash, jump or free fall.");
        if (player.Ladder.Skip64 != (climbing && player.Substate == 1 ? 1 : 0))
            throw new NotSupportedException("Unexpected X2 terrain bypass outside active climbing.");
        if ((seek || ladder) && ((input.Held & (Up | Down)) == (Up | Down) ||
            player.Descriptor20 != 0xA153 || player.Contacts2B != 0 ||
            (mounting && player.Timers.StepTime != 0x2A) ||
            (player.Timers.Tap != 0 && (player.Timers.TapDirection & (input.Pressed >> 8) & 3) != 0)))
            throw new NotSupportedException("Unsupported X2 ladder input, contact or mount target.");
        // $4F is reused by the wall kick. Neither the held-direction
        // landing at $99C2 nor $9803..9826 reads or resets that byte.
        // After $9DCA selects walking the button can still be held.
        bool coast = inactiveShot && player.Mode == 4 && buttonDash && input.Pressed == 0;
        bool resumeWalk = (inactiveShot || firingPose) && standing && direction != 0 && player.Timers.WalkGrace != 0;
        if (ground && (((input.Held & Dash) != 0 && !coast) || (!standing && !walking && direction == 0) ||
            (input.Pressed != 0 && !stopOnDown && !strideJump && (!standing || player.Timers.Tap != 0)) ||
            (!resumeWalk && standing && direction != 0 && player.Timers.WalkGrace != 0) || player.Descriptor20 != 0xA153))
            throw new NotSupportedException("An X2 ground turn, stop or double tap requires a different path.");
        // $BAE7 records the first horizontal tap even when $9847, rather
        // than a ground routine, receives control after the kick.
        bool kickMotion = kicking && player.Substate == 4 && player.Motion.VelocityY > 0;
        bool kickSide = kickMotion && player.Motion.VelocityX != 0 &&
            player.Contacts2B == (player.Motion.VelocityX > 0 ? 1 : 2);
        bool lateDash = input.Pressed == Dash &&
            ((kicking && player.Substate == 0) || (sliding && player.Substate == 2 && player.Contacts2B != 0));
        bool airTap = (((jumping || falling || kicking) && player.Substate == 2 && player.Contacts2B == 0) || kickMotion) &&
            direction != 0 && input.Pressed == direction && player.Timers.Tap == 0;
        if (recovering && (player.Contacts2B != 4 || player.Descriptor20 != (player.Substate == 0 ? 0xB045 : 0xA153) ||
            (input.Pressed != 0 && (input.Pressed != direction || player.Timers.Tap != 0))))
            throw new NotSupportedException("Unexpected X2 dash recovery contact, box or input.");
        bool landingPress = inactiveShot && (settling || falling && player.Contacts2B == 4) &&
            input.Pressed == direction && player.Timers.Tap == 0;
        if (!ground && !idleDash && !walkDash && !recovering && !landingPress && !launch && !startAirDash && !airKick && !airTap && !seek && !ladder && !lateDash && !fire &&
            !(sliding && input.Pressed == JumpButton) &&
            input.Pressed != (fresh ? Dash : 0))
            throw new NotSupportedException("Unexpected new button while dashing or airborne.");
        // $C2FC tests the opposite direction before reading the dash
        // button. Even a fresh manual dash can enter recovery in place.
        bool reverseDash = (idleDash || walkDash) && direction == (right ? Left : Right);
        bool releaseDash = reverseDash || dash && (input.Held & Dash) == 0;
        if (releaseDash && !reverseDash && (launch || player.Descriptor20 != 0xB045))
            throw new NotSupportedException("Unsupported X2 jump or descriptor during dash release.");
        bool walkEntry = player.Mode == 4 && player.Substate == 0;
        int leadingSide = walkEntry ? direction >> 8 : right ? 1 : 2;
        if ((ground || dash) && ((!resumeWalk && !walkEntry && !reverseDash && direction != 0 && direction != (right ? Right : Left)) ||
            ((player.Contacts2B & 4) == 0 && !actorFloor && !(walking && player.Contacts2B == 0) && (!launch || fresh)) ||
            (player.Contacts2B & leadingSide) != 0 && !(walking && direction == 0)))
            throw new NotSupportedException("Turn, collision or support loss requires another path.");
        if (falling && player.Substate == 0 && (player.Contacts2B != 0 ||
            (player.Descriptor20 != 0xA153 && !((stored || second) && player.Descriptor20 == 0xB045))))
            throw new NotSupportedException("Unexpected contact at the start of an X2 fall.");
        // $98DC tests the floor bit. $BA31 clears +55 unconditionally.
        // Slopes 01..0C and flat supports both set the floor bit.
        // Reject a retained contact with an air tile.
        bool landing = falling && player.Contacts2B == 4 &&
            (player.Slope2E & 63) is >= 1 and <= 12 or 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D &&
            (direction == (right ? Right : Left) || inactiveShot && direction == 0) && player.Descriptor20 == 0xA153;
        bool fallSlide = falling && player.Substate == 2 && player.Contacts2B == (right ? 1 : 2) &&
            direction == (right ? Right : Left) && player.SideTile2D != 0x36 && player.Descriptor20 == 0xA153;
        if (falling && !landing && !fallSlide && (player.Contacts2B & (4 | (direction >> 8))) != 0)
            throw new NotSupportedException("Unreviewed X2 landing or wall contact.");
        // The equipped arm can resume on the first airborne pass after
        // jumping out of a cancelled charge. No contact side is retained.
        bool turnOnEntry = useArmDirection && jumping && player.Substate == 0 && player.Contacts2B == 0 &&
            !actorFloor && player.Motion.VelocityY >= 0 && (input.Held & JumpButton) != 0;
        // $9938 tests the retained side bit after jump release. The next
        // slide visit requires the same contact and held direction.
        if (jumping && ((player.Contacts2B != 0 && !landedJump && !(player.Substate == 2 && player.Contacts2B == 8) &&
            (player.Contacts2B != (right ? 1 : 2) ||
            player.SideTile2D == 0x36)) ||
            ((player.Substate == 0 && !turnOnEntry || player.Contacts2B != 0) && direction != (right ? Right : Left)) ||
            player.Descriptor20 != 0xA153 || player.Motion.GravityY != 64))
            throw new NotSupportedException("Unsupported X2 jump contact or turn.");
        // $9BED can turn the pose away from the wall. The retained side
        // is +4E until the kick or fall, irrespective of the pose bit.
        bool wallRight = player.Substate == 0 ? right : player.Timers.StepTime == 0x40;
        if (sliding && ((player.Contacts2B != (wallRight ? 1 : 2) &&
            (player.Substate != 2 || player.Contacts2B != 0)) || direction != (wallRight ? Right : Left) ||
            player.SideTile2D == 0x36 || player.Descriptor20 != 0xA153))
            throw new NotSupportedException("Expected a supported X2 wall slide.");
        bool ceiling = player.Substate == 4 && player.Contacts2B == 8;
        if (kicking && ((player.Contacts2B != 0 && !ceiling && !kickSide) || player.Descriptor20 != 0xA153 ||
            player.Timers.WalkGrace is not (0 or 0x40)))
            throw new NotSupportedException("Unexpected X2 wall kick contact or facing.");
        var motion = player.Motion;
        if ((uint) motion.XRaw > 0xFFFFFF || (uint) motion.YRaw > 0xFFFFFF || motion.AirSpeed < 0 ||
            player.Animation.Remaining == 0 || input.SmallSlots >> 40 != 0)
            throw new ArgumentOutOfRangeException(nameof(player));
        if (readTile((ushort) (motion.XRaw >> 8), unchecked((ushort) ((motion.YRaw >> 8) + 8))) == 0x0E)
            throw new NotSupportedException("Water entry requires bubble and splash work.");

        var animation = new X2PlayerAnimationClock();
        animation.ImportInitialState(player.Animation.ScriptAddress, player.Animation.Remaining, player.Animation.FrameFlags);
        if (animation.State.Flags != player.Animation.Flags)
            throw new ArgumentException("Player animation flags disagree with the script.", nameof(player));

        // $9428..947B includes the facing helper and one $C327 floor query.
        // $BECC has no weapon-select input and $C43E/$C452/$C475 return early.
        int clocks = 654 + Facing(motion.VelocityX, player.Slope2E, right) + 318 + 2792 + 138 + 714 + 694 + 330;
        // The initial surface query reads +$11. The command timers and
        // neutral jump use +$69 before $B96A updates it for a held side.
        if (turnOnEntry)
        {
            right = player.Arm.Direction69 != 0;
            player = player with { Flags11 = (byte)((player.Flags11 & ~64) | player.Arm.Direction69) };
        }
        // $95CB dispatch, normal health, weapon and charge gates.
        var timers = player.Timers;
        if (dashTap)
        {
            // $BB24 branches to the dash instead of decrementing +51.
            var sequence = timers with { Tap = 0 };
            clocks += DirectionTimers(ref sequence, direction, right, 0);
            timers = timers with { Sequence = sequence.Sequence, SequenceTime = sequence.SequenceTime };
        }
        else clocks += DirectionTimers(ref timers, input.Held & 0xF00, right, input.Pressed);
        clocks += 562 + 854 + 110 + 158 + 206;
        if (ladder && (input.Pressed & Dash) != 0)
            clocks += 622 + (player.AirDashEquipped ? 88 : 0); // $BB8D, $BB49 and $BB65 reject the ladder.
        if (player.Wall.DashWindow56 != 0)
        {
            player = player with { Wall = player.Wall with { DashWindow56 = (byte) (player.Wall.DashWindow56 - 1) } };
            clocks += 38; // $95F9..95FF.
        }
        if (lateDash)
        {
            // $BB8D reaches $BBA2 for a kick. A slide also compares
            // against $12 at $BBA6, adding 16 + 16 + 16 - 22 clocks.
            // $9A99 refreshes the window only once kick startup runs.
            clocks += (sliding ? 786 : 760) + (player.AirDashEquipped ? 88 : 0) +
                ProbeWall(motion, readTile, out byte height, out _, out _);
            player = player with { Wall = player.Wall with { Probe81 = height, DashWindow56 = 10 } };
        }
        ulong slots = input.SmallSlots;
        X2WallKickFlash? flash = null;
        int? dust = null, spark = null;
        int animationEntry = 212;
        byte? pose = null;
        X2ArmDisplayWork display = default;
        if (stored || second)
        {
            var arm = player.Arm;
            // $08:BBD9 and the +$7D test take the short branches while
            // charged parts are live. Only the stored shot still blinks.
            // Compared with the standard arm, $BBD1 adds 108 clocks
            // and $BE73 saves 40 with the arm upgrade present.
            clocks += 68 + ArmDisplay(ref arm, input.LogicCounter, out display);
            if (player.Shot.Active35 != 0) clocks -= 454;
            if (arm.Charged7D != 0) clocks -= 354;
            player = player with { Arm = arm };
        }
        if (shooting)
            clocks += JumpShot(ref player, animation, fire, out pose);
        if (landing || settling)
        {
            clocks += Land(ref player, ref motion, ref timers, direction, right, animation, readTile, out animationEntry,
                firingPose);
        }
        else if (releaseAir)
        {
            // $9D6D -> $BA79. Releasing a manual air dash exits before
            // $C610, both countdowns and the stationary spark request.
            player = player with { Mode = 0x56, Substate = 0 };
            animationEntry = 0;
            clocks += 928 + (right ? 0 : 26);
        }
        else if (airDash)
        {
            if (startAirDash && falling)
            {
                // $BB0C and $BBAA test the saved contact before calling
                // $D673. A latched wall opens +56 without another probe.
                var wall = player.Wall;
                if ((player.Contact2C & 128) != 0)
                {
                    clocks += 124;
                    wall = wall with { DashWindow56 = 10 };
                }
                else
                {
                    clocks += 154 + ProbeWall(motion, readTile, out byte height, out _, out int tile, allowClear: true);
                    if (tile != -1)
                        throw new NotSupportedException("The X2 falling dash found a wall.");
                    wall = wall with { Probe81 = height };
                }
                player = player with { Wall = wall };
            }
            clocks += AirDash(ref player, ref motion, ref timers, startAirDash, manual, right, animation, readTile, ref slots, out spark);
            if (player.Mode == 0x56) animationEntry = 0;
        }
        else if (airRecovery)
        {
            clocks += RecoverAirDash(ref player, ref motion, ref timers, direction, animation, out animationEntry,
                firingPose);
        }
        else if (strideJump)
        {
            clocks += LaunchFromWalk(ref player, ref motion, right, readTile);
            clocks += Jump(ref player, ref motion, direction, true, animation, ref timers, ref animationEntry);
        }
        else if (ground)
        {
            clocks += Ground(ref player, ref motion, ref timers, direction, right, animation, readTile, out animationEntry,
                inactiveShot, firingPose);
        }
        else if (recovering)
        {
            clocks += RecoverDash(ref player, ref motion, ref timers, direction, animation, out animationEntry);
        }
        else if (dash)
        {
            if (fresh)
            {
                if (strideDash)
                {
                    // $BB8D takes the wall test on action two. The same
                    // button on action four jumps directly to $BB49.
                    clocks += ProbeWall(motion, readTile, out byte probe, out _, out int tile, allowClear: true);
                    if (tile != -1)
                        throw new NotSupportedException("An obstructed stride dash needs the wall contact path.");
                    player = player with { Wall = player.Wall with { Probe81 = probe } };
                }
                clocks += StartDash(motion, player.Descriptor20, right, readTile) + HelmetSelection(player);
                // $BB4B reaches the leading-edge check without the two
                // extra CMP/BEQ pairs for a dash out of standing.
                if (idleDash) clocks -= 64;
                motion = motion with { VelocityX = (short) (right ? 0x375 : -0x375), VelocityY = 0,
                    GravityY = 0, AirSpeed = 0x375 };
                timers = timers with { DashTime = 32, DustCount = 0 };
                // $BBBF preserves the lower weapon bits on a manual dash.
                player = player with
                {
                    Mode = 0x14, Substate = 1, Descriptor20 = 0xB045, DashBoost55 = 16,
                    Arm = player.Arm with { Active7E = (byte)(player.Arm.Active7E | 0x40) }
                };
                animation.Set(firingPose ? (byte)0x13 : (byte)0x5C);
            }
            if (timers.DashTime > 128)
                throw new NotSupportedException("Expected a continuing dash.");
            clocks += DashDust(input.LogicCounter, motion, readTile, ref timers, ref slots, out dust);
            if (launch)
            {
                clocks += Launch(ref player, ref motion, right, readTile);
                animationEntry = 0;
            }
            else if (releaseDash || timers.DashTime == 0)
            {
                // $9CEA tests the manual dash button before moving.
                // $9CF4 instead expires after $C610 and the decrement.
                clocks += (releaseDash ? 966 : 830 + 254) + (right ? 0 : 20);
                if (reverseDash) clocks -= 24; // $C30D returns with A = 0.
                if (!releaseDash)
                {
                    clocks += 478 + (motion.VelocityX < 0 ? 6 : 0);
                    motion = motion with { XRaw = (motion.XRaw + motion.VelocityX) & 0xFFFFFF };
                    timers = timers with { DashTime = 255 };
                }
                player = player with { Mode = 0x20, Substate = 0 };
                animationEntry = 0;
            }
            else
            {
                // $9C70..9D01, button-held $C2FC and horizontal $00:D9E3.
                clocks += 728 + 254 + (right ? 0 : 20) + 478 + (motion.VelocityX < 0 ? 6 : 0);
                clocks += DashSpark(animation, ref slots, out spark);
                timers = timers with { DashTime = (byte) (timers.DashTime - 1) };
                motion = motion with { XRaw = (motion.XRaw + motion.VelocityX) & 0xFFFFFF };
            }
        }
        else if (mounting)
        {
            clocks += Mount(ref player, ref motion, animation, out animationEntry);
        }
        else if (climbing)
        {
            clocks += Climb(ref player, ref motion, input, animation, readTile, out animationEntry);
        }
        else if (sliding)
        {
            clocks += Slide(ref player, ref motion, ref timers, right, input, animation, readTile);
        }
        else if (kicking)
        {
            clocks += Kick(ref player, ref motion, ref timers, input, animation, ref slots, out flash, out animationEntry);
        }
        else if (jumping)
        {
            clocks += Jump(ref player, ref motion, direction, (input.Held & JumpButton) != 0, animation,
                ref timers, ref animationEntry, firingPose, actorFloor || landedJump, seek ? readTile : null);
            if ((actorFloor || landedJump) && player.Mode == 8)
                clocks += Land(ref player, ref motion, ref timers, direction, right, animation, readTile,
                    out animationEntry, firingPose);
        }
        else if (airKick)
        {
            clocks += KickFromFall(ref player, motion, ref timers, input, readTile);
            animationEntry = 0;
        }
        else
        {
            if (player.Substate == 0)
                clocks += InitializeFall(ref player, ref motion, right, animation, firingPose);
            if (fallSlide)
                clocks += BeginSlide(ref player);
            clocks += Fall(ref motion, direction);
            if (seek)
                clocks += FindLadder(ref player, motion, ref timers, readTile, ref animationEntry);
            if (direction != 0)
                player = player with { Flags11 = (byte) ((player.Flags11 & ~0x40) | (direction == Right ? 0x40 : 0)) };
        }

        // $947E..94C5 includes $C029, $C624/$C640 with zero impulse, $C12D
        // and the $949C cached-frame check. Charge a reload only if taken.
        clocks += 996 + 148 + 500 + 116;
        if (firingTimer is byte countdown)
        {
            // $B930 handles moving poses and $B957 handles standing.
            // Both decrement +50 before the frame advance.
            if (animationEntry is 212 or 180)
            {
                if (countdown == 0)
                {
                    // $B937 changes banks before advancing. Keep the
                    // remaining duration, even on the looping pose.
                    int phase = animation.State.Flags & 15;
                    byte id = player.Mode switch
                    {
                        6 when phase <= 2 => (byte)(0x4A + phase),
                        8 when phase <= 2 => (byte)(0x4D + phase),
                        0x14 or 0x54 when phase <= 3 => (byte)(0x5C + phase),
                        4 when phase <= 9 => (byte)(0x52 + phase),
                        _ => throw new NotSupportedException("Unreviewed X2 shot expiration pose.")
                    };
                    clocks += 1752 - 108;
                    animation.Set(id);
                    animation.RestorePreviousCountdown();
                }
                else
                    clocks += 60;
                countdown = unchecked((byte)(countdown - 1));
            }
            player = player with { Shot = player.Shot with { Timer50 = countdown } };
        }
        clocks += Animate(animation, player.CachedFrame, animationEntry, out var transfers);
        if (sliding)
        {
            // $9BF9 stores the animated facing in +$69 before +$11,
            // even when this visit has already requested a kick.
            byte facing = (byte)(timers.StepTime ^ (animation.State.Flags & 0x40));
            player = player with
            {
                Flags11 = (byte)((player.Flags11 & 0x3F) | facing),
                Arm = player.Arm with { Direction69 = facing }
            };
        }
        player = player with { Motion = motion, Timers = timers, Animation = animation.State, Contact2C = 0,
            CachedFrame = (byte) (animation.State.FrameFlags & 127) };
        X2WallSlideParticle? particle = null;
        if (sliding && player.Mode == 0x12)
            clocks += SlideDust(player, input, ref slots, out particle);
        return new(clocks, player, slots, dust, spark, transfers, flash, particle, pose)
        {
            ArmDisplay = display, RefreshArmor = refreshArmor
        };
    }

    private static int JumpShot(ref X2PlayerDispatchState player, X2PlayerAnimationClock animation,
        bool fresh, out byte? pose)
    {
        // $B930 decrements the active posture even on the shot visit.
        // The existing $B930 entry already includes the inactive branch.
        int clocks = 60;
        if (fresh)
        {
            byte phase = (byte) (animation.State.Flags & 15);
            if (phase > 2 || animation.State.ScriptAddress != 0xA517 + 3 * phase)
                throw new NotSupportedException("Expected the unarmed X2 rising script.");
            // $BC19 resets +57. $9847 enters $B6E7 and $DB02 finds
            // the first vacancy. $B837 selects the boosted buster and
            // $C4E9 enqueues the ordinary command via $8549.
            clocks += 70 + 326 + 180 + 708 + 1048;
            // $B731..B799 includes $C65A. The pose comes from the new
            // script flags, before restoring the old phase and advancing.
            clocks += 1388 + 1282;
            animation.Set((byte) (phase + 1));
            pose = (byte) (2 * (1 + (animation.State.Flags & 15)));
            animation.RestorePreviousCountdown();
            player = player with { Shot = new(15, 0, 2, 1) };
        }
        else
        {
            // $BECC exits at +35. $BC26 charges while held.
            clocks += (240 - 694) + (222 - 110);
            pose = null;
            var shot = player.Shot;
            player = player with { Shot = shot with
                { Timer50 = (byte) (shot.Timer50 - 1), Charge57 = (byte) (shot.Charge57 + 1) } };
        }
        return clocks;
    }

    private static int Facing(short vx, byte slope, bool right) => Facing(vx, slope, right, out _);

    private static int Facing(short vx, byte slope, bool right, out int surface)
    {
        // $D71C uses velocity if nonzero and +11 otherwise. $D6FA advances
        // through CPX/BPL thresholds, testing the sign of each byte result.
        int level = 4, clocks = 122;
        if (slope != 0)
        {
            level = 0;
            clocks = 16 + 30 + 22 + 44;
            ReadOnlySpan<byte> limits = [3, 5, 9, 13];
            foreach (byte limit in limits)
            {
                if (unchecked((sbyte) (slope - limit)) < 0)
                {
                    clocks += 32;
                    break;
                }
                clocks += 52;
                level++;
            }
        }
        bool positive = vx == 0 ? right : vx > 0;
        // $06:B08F permutes the two slope pairs on positive travel.
        surface = level == 4 ? (positive ? 4 : 5) : (positive ? level ^ 1 : level);
        return clocks + 266 + (vx == 0 ? 6 : 0) + (level == 4 ? (positive ? 0 : 10) : (positive ? 46 : 6));
    }

    // $08:BE9B calls $D71C before reading $06:AF11. The old velocity
    // selects a magnitude. The requested direction at +$69 sets the sign.
    internal static (short Velocity, int MasterCycles) WalkStep(short vx, byte slope, bool right, bool moveRight)
    {
        int clocks = Facing(vx, slope, right, out int surface) + 314;
        int speed = surface switch { 0 => 0x1C8, 2 => 0x198, _ => 0x178 };
        return ((short)(moveRight ? speed : -speed), clocks + (moveRight ? 0 : 32));
    }

    internal static int DirectionTimers(ref X2PlayerDispatchTimers state, int direction, bool right,
        ushort pressed)
    {
        // $C52E input sequence and $BAE7 horizontal tap window.
        int clocks;
        if (state.Sequence == 0)
        {
            clocks = 318 + (right ? 0 : 10);
            if (direction == (right ? Right : Left))
            {
                state = state with { Sequence = 2, SequenceTime = 20 };
                clocks += 86;
            }
        }
        else if (state.Sequence is 2 or 4 or 6)
        {
            // $C558, $C56F and $C592 compare the complete D-pad nibble.
            // This unarmed path has no fire press or release at $C598.
            byte phase = state.Sequence;
            byte remaining = unchecked((byte) (state.SequenceTime - 1));
            clocks = phase switch { 2 => 268, 4 => right ? 384 : 394, _ => 374 };
            if (remaining == 0) clocks += 24;
            bool next = (phase == 2 && direction == Down) ||
                (phase == 4 && direction == (Down | (right ? Right : Left)));
            if (next)
            {
                clocks += 86;
                state = state with { Sequence = (byte) (phase + 2), SequenceTime = 20 };
            }
            else
                state = state with { SequenceTime = remaining, Sequence = (byte) (remaining == 0 ? 0 : phase) };
        }
        else
            throw new NotSupportedException("Unsupported directional sequence.");
        if (state.Tap == 0)
        {
            int tap = (pressed >> 8) & 3;
            if (tap == 0) return clocks + 234;
            state = state with { TapDirection = (byte) tap, Tap = 2, TapTime = 12 };
            return clocks + 350;
        }
        if (state.Tap != 2)
            throw new NotSupportedException("Unsupported direction tap phase.");
        byte time = unchecked((byte) (state.TapTime - 1));
        state = state with { TapTime = time, Tap = (byte) (time == 0 ? 0 : 2) };
        return clocks + (time == 0 ? 338 : 314);
    }

    // $98E2..$BA31 clears the boost before $9982 starts a four-count
    // delay. $99AA decrements it even on entry. Direction can cut the
    // pose short until the last tick, which always returns to idle.
    private static int Land(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, int direction, bool right, X2PlayerAnimationClock animation,
        Func<ushort, ushort, byte> readTile, out int animationEntry, bool firingPose = false)
    {
        int clocks = 190;
        if (player.Mode == 8)
        {
            clocks += 108 + 354 + 2332;
            animation.Set(firingPose ? (byte)7 : (byte)0x50);
            motion = motion with { AirSpeed = 0x178 };
            timers = timers with { StepTime = 4 };
            player = player with { Mode = 10, Substate = 2, DashBoost55 = 0 };
        }
        timers = timers with { StepTime = (byte)(timers.StepTime - 1) };
        if (timers.StepTime == 0)
        {
            timers = timers with { WalkGrace = 0 };
            player = player with { Mode = 0, Substate = 0 };
            animationEntry = 0;
            return clocks + 114 + 184;
        }
        clocks += 66 + 68;
        if (direction == 0)
        {
            animationEntry = 212;
            return clocks + 68 + 40;
        }
        // $99C2 walks immediately, overwriting the landing animation.
        player = player with { Mode = 4, Substate = 0 };
        return clocks + 62 + 46 + 218 +
            Ground(ref player, ref motion, ref timers, direction, right, animation, readTile, out animationEntry,
                firingPose: firingPose);
    }

    // $969A, $974A and $97B1. The first directional press selects a
    // different routine for the next pass and still advances the idle script.
    private static int Ground(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, int direction, bool right, X2PlayerAnimationClock animation,
        Func<ushort, ushort, byte> readTile, out int animationEntry, bool inactiveShot = false, bool firingPose = false)
    {
        animationEntry = 180; // $B957..B967, then $C65F.
        int readDirection = direction == Right ? 188 : direction == Left ? 134 : 148; // $B96A.
        if (player.Mode == 0)
        {
            int idle = 424 + readDirection + 242;
            if (player.Substate == 0)
            {
                // $969A initializes velocity and script before $B96A.
                // With +$50 negative $B957 advances the standing image
                // immediately. Expiring at zero reinstalls it instead.
                motion = motion with { VelocityX = 0, VelocityY = 0, GravityY = 0, AirSpeed = 0x178 };
                animation.Set(firingPose ? (byte)0 : (byte)0x49);
                player = player with { Substate = 2 };
                if (inactiveShot || firingPose)
                    idle += 2942 + HelmetSelection(player) + (right ? 0 : 32);
                else
                {
                    animationEntry = 0;
                    idle += 4474;
                }
            }
            if (timers.WalkGrace != 0)
            {
                // $96FF runs before sampling the direction.
                timers = timers with { WalkGrace = (byte)(timers.WalkGrace - 1) };
                idle += 38;
            }
            if (direction == 0)
                return idle;
            // $9706 uses the incoming facing. Even a blocked step
            // keeps the new direction from $B96A for the next visit.
            int probe = StandingEdge(motion, right, readTile, out bool blocked);
            player = player with { Flags11 = (byte)((player.Flags11 & ~64) | (direction == Right ? 64 : 0)) };
            if (blocked)
            {
                if (!inactiveShot && !firingPose)
                    throw new NotSupportedException("A blocked standing step needs the X2 shooting timer.");
                return idle + 16 + 62 + probe;
            }
            if (timers.WalkGrace != 0)
            {
                // $9717 changes to walking via $C664 and skips $B957.
                animationEntry = 0;
                player = player with { Mode = 4, Substate = 0 };
                return idle - 242 + 446 + probe;
            }
            player = player with { Mode = 2, Substate = 0 };
            return idle - 22 + 310 + probe;
        }

        // $97FA tests support before $9803 samples the D-pad. Neither
        // transition moves the player or advances the walking script.
        bool supported = ((player.Contacts2B | player.Contact2C) & 4) != 0;
        if (player.Mode == 4 && (!supported || direction == 0))
        {
            animationEntry = 0;
            if (!supported)
            {
                player = player with { Mode = 8, Substate = 0 };
                return 190 + 166 + 86 + 274;
            }
            player = player with { Mode = 0, Substate = 0, DashBoost55 = 0 };
            timers = timers with { WalkGrace = 10 };
            return 190 + 234 + 46 + readDirection + 86 + 184;
        }

        int clocks = readDirection;
        if (player.Substate == 0)
        {
            // $BE74 reads the six-byte velocity record. $C65A sets the
            // animation before the first movement. Walking resets +5C.
            bool step = player.Mode == 2;
            int speed = step ? 0x100 : 0x178;
            motion = motion with { VelocityX = (short) (right ? speed : -speed), VelocityY = 0,
                GravityY = 0, AirSpeed = step ? motion.AirSpeed : (short) 0x178 };
            if (step)
                timers = timers with { StepTime = 5 };
            player = player with { Substate = 2 };
            animation.Set((byte) (step ? 0x66 : firingPose ? 9 : 0x52));
            clocks += (step ? 2026 : 2174) + (right ? 0 : 32);
        }

        if (player.Mode == 2)
        {
            if (timers.StepTime is 0 or > 5)
                throw new NotSupportedException("Expected a running X2 walk-start timer.");
            clocks += 492;
            timers = timers with { StepTime = (byte) (timers.StepTime - 1) };
            if (timers.StepTime == 0)
            {
                // $97A6 JMP $C664 returns without reaching $C610 or $B957.
                animationEntry = 0;
                player = player with { Mode = 4, Substate = 0 };
                return clocks + 202;
            }
            clocks += 630;
        }
        else
        {
            // $9803 updates +69 after $97C1 has read the old facing.
            bool moveRight = direction == Right;
            var step = WalkStep(motion.VelocityX, player.Slope2E, right, moveRight);
            clocks += 1170 + step.MasterCycles;
            motion = motion with { VelocityX = step.Velocity };
            player = player with { Flags11 = (byte) ((player.Flags11 & ~0x40) | (moveRight ? 0x40 : 0)) };
            animationEntry = 212; // $B930..B954, then $C65F.
        }
        motion = motion with { XRaw = (motion.XRaw + motion.VelocityX) & 0xFFFFFF };
        return clocks + (motion.VelocityX < 0 ? 6 : 0);
    }

    // $9D85. Recovery replaces the dash box and air speed before
    // checking the direction, but does not yet replace the velocity.
    private static int RecoverDash(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, int direction, X2PlayerAnimationClock animation, out int animationEntry,
        bool jump = false)
    {
        animationEntry = 0;
        int clocks = 0;
        if (player.Substate == 0)
        {
            clocks += 1772;
            player = player with { Substate = 1, Descriptor20 = 0xA153 };
            motion = motion with { AirSpeed = 0x178 };
            timers = timers with { StepTime = 8 };
            animation.Set(0x60);
        }
        if (timers.StepTime is 0 or > 8)
            throw new NotSupportedException("Unexpected X2 dash recovery timer.");
        timers = timers with { StepTime = (byte) (timers.StepTime - 1) };
        if (timers.StepTime == 0)
        {
            // $9DB6..9DB8 and $B9B4.
            player = player with { Mode = 0, Substate = 0, DashBoost55 = 0 };
            timers = timers with { WalkGrace = 0 };
            return clocks + 464;
        }
        if (jump)
        {
            // $9DC1 jumps straight to $B9C8 after restoring the normal box.
            TakeDashJump(ref player, ref motion);
            return clocks + (1824 - 1772) + 266 + 476 + ((player.Flags11 & 0x40) != 0 ? 500 : 532);
        }
        if (direction != 0)
        {
            // $9DCA jumps to $B9BF. The walk first reads direction on
            // the following visit, after loading its velocity record.
            player = player with { Mode = 4, Substate = 0, DashBoost55 = 0 };
            return clocks + 580;
        }
        animationEntry = 180;
        return clocks + 408;
    }

    private static int CheckLeadingEdge(X2PlayerDispatchMotion motion, bool right,
        Func<ushort, ushort, byte> readTile)
    {
        int probe = StandingEdge(motion, right, readTile, out bool blocked);
        if (blocked)
            throw new NotSupportedException("The leading edge found a blocking tile.");
        return probe;
    }

    internal static int StandingEdge(X2PlayerDispatchMotion motion, bool right,
        Func<ushort, ushort, byte> readTile, out bool blocked)
    {
        // $D60C with descriptor $06:A153. Negative offsets take the
        // sign-extension branch in both $CB60 calls.
        ushort x = unchecked((ushort) ((motion.XRaw >> 8) + (right ? 7 : -7)));
        int y = motion.YRaw >> 8;
        if ((readTile(x, unchecked((ushort) (y + 8))) & 63) >= 0x33)
        {
            blocked = true;
            return 2854 + (right ? 0 : 24 + 32);
        }
        blocked = (readTile(x, unchecked((ushort) (y - 10))) & 63) >= 0x33;
        return 868 + 2284 + 2316 + (right ? 0 : 24 + 64) + (blocked ? 6 : 0);
    }

    // $08:B981 tests $1FD0 bit zero. Selecting sheet $18 takes
    // one LDX immediate in place of the taken branch (+16 - 6).
    private static int HelmetSelection(X2PlayerDispatchState player) => player.HelmetEquipped ? 10 : 0;

    private static int StartDash(X2PlayerDispatchMotion motion, ushort descriptor, bool right,
        Func<ushort, ushort, byte> readTile)
    {
        // Walk descriptor $06:A153. $D60C checks both sides of the leading
        // edge in sequence. A negative probe offset adds 32 clocks to $CB60.
        if (descriptor != 0xA153)
            throw new NotSupportedException("Expected the standard walk box.");
        // Replace the ordinary $BB8D return. $9C74 initializes motion, sound
        // request, sprite, animation and descriptor before continuing at $9CAB.
        int admission = 584 + 252 + CheckLeadingEdge(motion, right, readTile) - 158;
        // $9C74 takes the shared route to $9CAB for both entry actions.
        // Its cost is independent of the earlier $BB8D wall probe.
        return admission + 718 + 500 + (right ? 0 : 32) + 466 + 366 + 104 + 1178 - 6;
    }

    private static int DashDust(byte counter, X2PlayerDispatchMotion motion, Func<ushort, ushort, byte> readTile,
        ref X2PlayerDispatchTimers timers, ref ulong slots, out int? slot)
    {
        slot = null;
        if (timers.DustCount >= 6) return 130 + 64;
        if ((counter & 3) != 0) return 194 + 64;
        // $C1D0 checks water level then $C219 samples +34 and +16.
        ushort x = (ushort) (motion.XRaw >> 8);
        int y = motion.YRaw >> 8;
        if (readTile(x, unchecked((ushort) (y + 34))) == 0x11)
            return 404 + 2576 + 132;
        if (readTile(x, unchecked((ushort) (y + 16))) == 0x11)
            return 404 + 5052 + 132;
        int clocks = 404 + 5052 + Allocate(ref slots, out slot);
        if (!slot.HasValue) return clocks + 210;
        timers = timers with { DustCount = (byte) (timers.DustCount + 1) };
        return clocks + 140 + 534;
    }

    private static int Allocate(ref ulong slots, out int? slot)
    {
        // $00:DA97 checks both header bytes of each slot.
        for (int i = 0; i < 40; i++)
        {
            if ((slots & (1UL << i)) != 0) continue;
            slots |= 1UL << i;
            slot = i;
            return 46 + 174 * i + 68 + 66;
        }
        slot = null;
        return 46 + 40 * 174 - 6 + 82;
    }

    // $9CFA (ground) and $9D7B (air) both call $C232 before advancing
    // the script. Only the subtype of the new spark differs.
    private static int DashSpark(X2PlayerAnimationClock animation, ref ulong slots, out int? spark)
    {
        spark = null;
        if ((animation.State.Flags & 0x40) == 0) return 0;
        return 166 + Allocate(ref slots, out spark) + (spark.HasValue ? 338 : 70);
    }

    // $BAE7 accepts a matching second tap before decrementing $51,
    // including when only one visit remains. $BB65 tests the equipped
    // legs, the previous air speed and the original leading edge before
    // $BA6B replaces the current action. $9D04 changes only the high
    // byte of vertical speed. $C610 advances X without gravity.
    private static int AirDash(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, bool start, bool manual, bool right, X2PlayerAnimationClock animation,
        Func<ushort, ushort, byte> readTile, ref ulong slots, out int? spark)
    {
        int clocks = 0;
        if (start)
        {
            // $BB24 replaces the inactive tap visit. The button path
            // finishes $BAE7 normally, then $BBCB sets bit 6 of +7E.
            clocks += CheckLeadingEdge(motion, right, readTile) + (manual ? 1094 : right ? 1268 : 1214);
            if (manual)
                player = player with { Arm = player.Arm with { Active7E = (byte)(player.Arm.Active7E | 0x40) } };
            clocks += 2878 + HelmetSelection(player) + (right ? 0 : 18);
            animation.Set(0x5C);
            timers = timers with { DashTime = 16, DustCount = 0 };
            motion = motion with { AirSpeed = 0x375, VelocityX = right ? (short)0x375 : (short)-0x375,
                VelocityY = (short)((motion.VelocityY & 255) - 256) };
            player = player with { Mode = 0x54, Substate = 1, Descriptor20 = 0xB045, DashBoost55 = 16 };
        }
        else if ((player.Arm.Active7E & 0x40) != 0)
        {
            // On further visits $C2ED tests the held dash button.
            // The initial $BBCB path already includes this test.
            clocks += 68;
        }
        motion = motion with { XRaw = (motion.XRaw + motion.VelocityX) & 0xFFFFFF };
        timers = timers with { DashTime = unchecked((byte)(timers.DashTime - 1)) };
        // $9D70 moves before DEC. BMI goes straight to $BA79 before
        // the spark and animation calls even if the cue is already set.
        if (timers.DashTime == 255)
        {
            spark = null;
            player = player with { Mode = 0x56, Substate = 0 };
            return clocks + 1456 + (right ? 0 : 26);
        }
        clocks += DashSpark(animation, ref slots, out spark);
        // The common dispatch already includes $9611..9631.
        return clocks + (1420 - 128) + (right ? 0 : 26);
    }

    // $9DD2. Recovery always installs the standing box, cancels both
    // velocity words and restores gravity. It keeps the unsigned speed
    // at +$5C. Steering or expiry hands the next movement to $98AB.
    private static int RecoverAirDash(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        ref X2PlayerDispatchTimers timers, int direction, X2PlayerAnimationClock animation, out int animationEntry,
        bool firingPose)
    {
        int clocks = 0;
        if (player.Substate == 0)
        {
            player = player with { Substate = 1, Descriptor20 = 0xA153 };
            motion = motion with { VelocityX = 0, VelocityY = 0, GravityY = 64 };
            timers = timers with { StepTime = 8 };
            animation.Set(firingPose ? (byte)0x17 : (byte)0x60);
            clocks += 1730; // $9DD6..9DF4 instead of the taken branch
        }

        if (timers.StepTime is 0 or > 8)
            throw new NotSupportedException("Unexpected X2 air dash recovery timer.");
        timers = timers with { StepTime = (byte)(timers.StepTime - 1) };
        if (timers.StepTime == 0 || direction != 0)
        {
            // $9E0A..$9E10 precedes the movement call and bypasses
            // animation. The last neutral visit retains its velocity.
            animationEntry = 0;
            timers = timers with { WalkGrace = 0 };
            player = player with { Mode = 8, Substate = 0, FallFlags87 = (byte)(player.FallFlags87 | 4) };
            return clocks + 614 + (timers.StepTime != 0 ? 74 : 0);
        }

        // $9E19..$9E1E advances gravity only on the ordinary airborne
        // path. The trailing jump enters the animation at $B957.
        if (motion.VelocityX != 0 || motion.GravityY != 64 || motion.VelocityY > 0 || motion.VelocityY <= motion.TerminalY)
            throw new NotSupportedException("Expected an ordinary vertical X2 dash recovery.");
        short vy = (short)(motion.VelocityY - motion.GravityY);
        motion = motion with { VelocityY = vy, YRaw = (motion.YRaw - vy) & 0xFFFFFF };
        animationEntry = 180;
        return clocks + 1676;
    }

    // $97DB..$97EA enters $9827 immediately. The ordinary walking
    // path at $B9E3 copies the magnitude of +1A to +5C before looking
    // up the launch velocity. The two faster slopes have their own
    // records and bypass $BE74's direction check.
    private static int LaunchFromWalk(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        bool right, Func<ushort, ushort, byte> readTile)
    {
        int speed = System.Math.Abs((int)motion.VelocityX);
        if (speed is not (0x178 or 0x198 or 0x1C8) || motion.VelocityX > 0 != right ||
            player.DashBoost55 != 0 || player.Contacts2B != 4)
            throw new NotSupportedException("Expected forward X2 walking speed on a clear floor.");
        int head = CheckHead(motion, readTile);
        (int launch, int work) = speed switch
        {
            0x198 => (0x5C9, 724),
            0x1C8 => (0x621, 706),
            _ => (0x553, right ? 1092 : 1124)
        };
        player = player with { Mode = 6, Substate = 0 };
        motion = motion with { VelocityY = (short)launch, GravityY = 64, AirSpeed = (short)speed };
        return 292 + 62 + head + work + (right ? 0 : 32);
    }

    // $9CBD calls $D5B5 with the dash descriptor still active. The
    // velocity table at $06:AE6F is read after $C3BF restores $A153.
    private static int Launch(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion, bool right,
        Func<ushort, ushort, byte> readTile)
    {
        if (player.Descriptor20 != 0xB045 || player.DashBoost55 == 0)
            throw new NotSupportedException("Expected the active X2 dash box and speed latch.");
        int checks = CheckHead(motion, readTile);
        TakeDashJump(ref player, ref motion);
        return 422 + checks + 148 + 476 + (right ? 500 : 532);
    }

    private static void TakeDashJump(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion)
    {
        // $B9C8 changes +2F but leaves +2B/+2E to the late terrain pass.
        player = player with { Mode = 6, Substate = 0, Descriptor20 = 0xA153 };
        motion = motion with { VelocityX = 0, VelocityY = 0x553, GravityY = 64, AirSpeed = 0x375 };
    }

    // $D5B5 tests the same three coordinates for $B045 and $A153.
    private static int CheckHead(X2PlayerDispatchMotion motion, Func<ushort, ushort, byte> readTile)
    {
        int x = motion.XRaw >> 8;
        ushort y = unchecked((ushort) ((motion.YRaw >> 8) - 20));
        if ((readTile((ushort) x, y) & 63) >= 0x33 ||
            (readTile(unchecked((ushort) (x + 6)), y) & 63) >= 0x33 ||
            (readTile(unchecked((ushort) (x - 6)), y) & 63) >= 0x33)
            throw new NotSupportedException("The X2 jump encountered a ceiling.");
        return 948 + 2316 + 2316 + 2348;
    }

    private static int Jump(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        int direction, bool held, X2PlayerAnimationClock animation, ref X2PlayerDispatchTimers timers,
        ref int animationEntry, bool firingPose = false, bool actorFloor = false,
        Func<ushort, ushort, byte>? ladderProbe = null)
    {
        // $985F clears both bytes of +1A. $BEB3 leaves them at zero
        // without a direction. A turn instead updates +69 via $B96A.
        bool right = direction == Right || (direction == 0 && (player.Flags11 & 0x40) != 0);
        int horizontal = direction == 0 ? 330 : right ? 522 : 500; // $BEB3.
        if (direction != 0)
            player = player with { Flags11 = (byte) ((player.Flags11 & ~0x40) | (right ? 0x40 : 0)) };
        int clocks = 76; // $9827.
        if ((player.Contacts2B & 8) != 0)
        {
            // $9856 reaches $BA25 before clearing either velocity.
            player = player with { Mode = 8, Substate = 0 };
            animationEntry = 0;
            return clocks + 200 + 274;
        }
        if (player.Substate == 0)
        {
            // $9832 initializes the animation and calls $BEB3 once before
            // the ordinary $9847 path clears velocity and calls it again.
            player = player with { Substate = 2 };
            animation.Set(firingPose ? (byte)1 : (byte)0x4A);
            clocks += 2024 + horizontal;
        }
        clocks += horizontal;
        if (!held || motion.VelocityY < 0)
        {
            // The early release ($9878) and apex ($986C) both reach the
            // $98A2 fall dispatcher with a fresh mode and zero substate.
            clocks += motion.VelocityY < 0 ? 708 : 776;
            clocks += InitializeFall(ref player, ref motion, right, animation, firingPose);
            // $98DC enters $BA31 before the vertical movement call.
            if (actorFloor) return clocks;
            if ((player.Contacts2B & (direction >> 8)) != 0)
            {
                clocks += BeginSlide(ref player);
            }
            return clocks + Fall(ref motion, direction);
        }
        short vx = direction == 0 ? (short) 0 : right ? motion.AirSpeed : (short) -motion.AirSpeed;
        // $9882 checks the incoming position. A successful mount keeps
        // $BEB3's velocity and bypasses both $C61A and $C2D3 this visit.
        if (ladderProbe != null)
        {
            clocks += FindLadder(ref player, motion, ref timers, ladderProbe, ref animationEntry);
            if (player.Mode == 0x24)
            {
                motion = motion with { VelocityX = vx };
                return clocks + 516;
            }
        }
        short vy = unchecked((short) (motion.VelocityY - motion.GravityY));
        motion = motion with { VelocityX = vx, VelocityY = vy,
            XRaw = (motion.XRaw + vx + motion.SurfaceDrift) & 0xFFFFFF,
            YRaw = (motion.YRaw - vy) & 0xFFFFFF };
        return clocks + 608 + 1256 + (vx < 0 ? 8 : 0) + (vy < 0 ? 40 : 0) +
            354 + (motion.SurfaceDrift < 0 ? 56 : 0);
    }

    private static int InitializeFall(ref X2PlayerDispatchState player, ref X2PlayerDispatchMotion motion,
        bool right, X2PlayerAnimationClock animation, bool firingPose = false)
    {
        // $98AB follows a jump release immediately. A wall kick hitting
        // a ceiling returns through $BA25 and reaches $98AB a visit later.
        player = player with { Mode = 8, Substate = 2 };
        if ((player.FallFlags87 & 4) != 0)
        {
            // $98BA bypasses $BE74. Keep the velocity and acceleration
            // until $9952 applies this visit's gravity.
            player = player with { FallFlags87 = (byte)(player.FallFlags87 & ~4) };
            animation.Set(0x4F);
            return 1540;
        }
        animation.Set(firingPose ? (byte)4 : (byte)0x4D);
        motion = motion with { VelocityX = 0, VelocityY = 0, GravityY = 64 };
        return 1564 + (right ? 500 : 532);
    }

    private static int Fall(ref X2PlayerDispatchMotion motion, int direction)
    {
        // $98CD..9976. $BEB3 applies signed horizontal speed from +5C,
        // then $9952 compares before $00:D919 subtracts gravity.
        int clocks = 880 + (direction == Right ? 522 : direction == Left ? 500 : 330);
        short vx = direction == Right ? motion.AirSpeed : direction == Left ? (short) -motion.AirSpeed : (short) 0;
        short vy = motion.VelocityY;
        if (unchecked((short) (motion.TerminalY - vy)) >= 0)
        {
            vy = motion.TerminalY;
            clocks += 32;
        }
        vy = unchecked((short) (vy - motion.GravityY));
        clocks += 1256 + (vx < 0 ? 8 : 0) + (vy < 0 ? 40 : 0);
        clocks += 354 + (motion.SurfaceDrift < 0 ? 56 : 0); // $C2D3.
        motion = motion with { XRaw = (motion.XRaw + vx + motion.SurfaceDrift) & 0xFFFFFF,
            YRaw = (motion.YRaw - vy) & 0xFFFFFF, VelocityX = vx, VelocityY = vy };
        return clocks;
    }

    private static int Animate(X2PlayerAnimationClock animation, byte cachedFrame, int entry,
        out IReadOnlyList<X2SpriteTileTransfer> transfers)
    {
        // $B930 or $B957 and $C673. A marker pays for the signed jump even
        // when it selects a frame whose tiles are already resident.
        var previous = animation.State;
        int clocks = entry;
        if (entry != 0)
        {
            animation.Advance();
            clocks += 232;
        }
        if (entry != 0 && previous.Remaining == 1)
        {
            int low = animation.State.ScriptAddress & 255;
            clocks = entry + 806 + ((previous.Flags & 128) != 0 ? 108 : 0) +
                (low == 255 ? 12 : low == 254 ? 6 : 0);
        }

        return clocks + LoadFrame(animation, cachedFrame, out transfers);
    }

    internal static int LoadFrame(X2PlayerAnimationClock animation, byte cachedFrame,
        out IReadOnlyList<X2SpriteTileTransfer> transfers)
    {
        byte flags = animation.State.FrameFlags;
        var graphics = new X2SpriteGraphicsControl();
        graphics.Reset(cachedFrame);
        var update = graphics.Step(flags, false, 0, 0x9609, 0, X2PlayerGraphicsData.Bank05);
        animation.ApplyGraphicsUpdate(update.FrameFlags);
        transfers = update.Transfers;
        if ((flags & 127) == cachedFrame) return 0;
        // $08:C9B8 plus the untaken cache branch and JSL. The scan includes
        // metadata only. A later NMI is responsible for the physical DMA.
        if ((flags & 128) == 0) return 224;
        if (transfers.Count == 0) return 936;
        return 56 + 774 + (transfers.Count - 1) * 1060 + 840 + 308;
    }
}
