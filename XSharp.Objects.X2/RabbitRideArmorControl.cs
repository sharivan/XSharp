using XSharp.Engine;

namespace XSharp.Objects.X2;

public enum RabbitRideArmorState
{
    Idle, Mounting, Standing, Walking, Jumping, Falling, Landing, Dashing, DashEnd,
    Dismounting, Exploding, Destroyed
}

public enum RabbitRideArmorAttack
{
    None, Punch, AirPunch, DashPunch, Charging, ChargedDash, ChargedPunch, ChargedRecovery
}

/// <summary>
/// X2 USA singleton at $03:8000. Each step consumes the previous terrain contacts.
/// The host sweeps MovementX/Y and supplies new contacts on the next step. Velocities
/// and displacements use 1/256 pixels, positive right and down. Ground travel can
/// preserve a nonzero vertical velocity without requesting vertical movement.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed partial class RabbitRideArmorControl
{
    public const int MaxHealth = 32, WalkSpeed = 0x178, DashSpeed = 0x400, JumpSpeed = 0x553;
    public const int Gravity = 0x40, FallLimit = 0x580, HoverDuration = 40;

    public RabbitRideArmorState State { get; private set; }
    public RabbitRideArmorAttack Attack { get; private set; }
    public int Age { get; private set; }
    public int AttackAge { get; private set; }
    public int Facing { get; private set; }
    public int SpeedClass { get; private set; }
    public int ExitHorizontalSpeed => SpeedClass == WalkSpeed ? WalkSpeed : 0x375;
    public int VelocityX { get; private set; }
    public int VelocityY { get; private set; }
    public int MovementX { get; private set; }
    public int MovementY { get; private set; }
    public bool MoveThisFrame { get; private set; }
    public bool LandingThisFrame { get; private set; }
    public bool ThrustThisFrame { get; private set; }
    public int HoverRemaining { get; private set; }
    public bool Hovering { get; private set; }
    public bool Mounted { get; private set; }
    // $03:817C installs the occupied hull. $03:8130 restores the sensor
    // on idle entry, including after an unoccupied fall and settling.
    public bool OpenSensorShape { get; private set; }
    public bool CanMount => State == RabbitRideArmorState.Idle && Age >= 2 && !Overheating && !Hurt;
    public bool EjectThisFrame { get; private set; }
    internal bool OccupiedAtBreakup { get; private set; }
    public bool Destroyed => State == RabbitRideArmorState.Destroyed;
    public int Health { get; private set; }
    public bool Overheating => Health == 0;
    public bool OverheatPulse { get; private set; }
    public bool Flashing { get; private set; }
    public bool Visible => State is not (RabbitRideArmorState.Exploding or RabbitRideArmorState.Destroyed)
        && (DamageCooldown & 1) == 0;
    public int DamageCooldown { get; private set; }
    public bool Hurt { get; private set; }
    public bool CanTakeDamage => Mounted && State != RabbitRideArmorState.Mounting
        && !Overheating && DamageCooldown == 0;

    [XSharp.Serialization.NotSerializable]
    public List<byte> SoundCommands { get; } = [];

    private int gravity, pendingRecoil, savedX, savedGravity, pulseDelay, pulseInterval, frame;

    public RabbitRideArmorControl() => Reset(-1);

    public void Reset(int facing)
    {
        Facing = facing < 0 ? -1 : 1;
        Health = MaxHealth;
        gravity = Gravity;
        Mounted = Hurt = OccupiedAtBreakup = false;
        OpenSensorShape = true;
        VelocityX = VelocityY = SpeedClass = HoverRemaining = 0;
        pendingRecoil = savedX = savedGravity = DamageCooldown = pulseDelay = pulseInterval = frame = 0;
        DashRemaining = tapRemaining = ChargeRemaining = 0;
        tapMask = Keys.NONE;
        buttonDash = chargedDashRequested = charging = false;
        RiderPose = 0;
        BeginStep();
        Queue(RabbitRideArmorState.Idle);
        SelectPose(Pose.Board);
    }

    public bool Mount()
    {
        if (!CanMount)
            return false;
        Mounted = true;
        OpenSensorShape = false;
        RiderPose = (byte)Pose.Board;
        Queue(RabbitRideArmorState.Mounting);
        SoundCommands.Add(3);
        return true;
    }

    public void Detach()
    {
        // An ordinary launch already dropped the mounted flag. Its callback
        // must not restart settling or interrupt terminal retirement.
        if (!Mounted)
            return;
        Mounted = false;
        Queue(RabbitRideArmorState.Dismounting);
    }

    public bool TakeDamage(int damage, int recoilDirection = 1)
    {
        if (!CanTakeDamage || damage <= 0)
            return false;
        Health = System.Math.Max(0, Health - damage);
        DamageCooldown = 121;
        Facing = recoilDirection < 0 ? 1 : -1;
        pendingRecoil = -Facing * System.Math.Min(damage, 7) * 256;
        return true;
    }

    private void BeginStep()
    {
        SoundCommands.Clear();
        MoveThisFrame = EjectThisFrame = LandingThisFrame = ThrustThisFrame = Hovering = false;
        PunchRequestedThisFrame = OverheatPulse = Flashing = false;
        MovementX = MovementY = 0;
    }

    public void Step(Keys held, Keys pressed, bool landed, bool blockedUp, bool blockedSide, int frameCounter = -1)
    {
        BeginStep();
        if (Destroyed)
            return;
        frame = frameCounter >= 0 ? frameCounter : frame + 1;
        if (pendingRecoil != 0)
        {
            Hurt = Flashing = true;
            SoundCommands.Add(0x0D);
            if (Overheating)
            {
                DamageCooldown = 0;
                pulseDelay = pulseInterval = 30;
            }
        }
        if (DamageCooldown > 0)
            DamageCooldown--;
        if (State == RabbitRideArmorState.Exploding)
        {
            // $03:89F0 changes the outer phase at +30. The slot clears at +31.
            if (++Age == 31)
                Queue(RabbitRideArmorState.Destroyed);
            return;
        }

        if (!Hurt)
        {
            RecognizeDash(pressed);
            UpdateCharge(held);
        }

        bool entering = Age++ == 0;
        if (Attack != RabbitRideArmorAttack.None)
        {
            AttackAge++;
            StepAttack(held, pressed, landed, blockedUp, blockedSide, entering);
        }
        else
            StepMotion(held, pressed, landed, blockedUp, blockedSide, entering);

        if (Hurt)
            ApplyRecoil(landed);
        if (Overheating && --pulseDelay == 0)
        {
            // $03:899A reloads the old interval before reducing it: 30, 30, 29, ... 2.
            Flashing = OverheatPulse = true;
            pulseDelay = pulseInterval;
            if (--pulseInterval == 0)
            {
                // $03:87B4 can already have launched the rider in StepExit.
                // $03:89D0 sees an empty body then, but the launch still applies.
                OccupiedAtBreakup = Mounted;
                EjectThisFrame |= Mounted;
                Mounted = false;
                DamageCooldown = 255;
                Queue(RabbitRideArmorState.Exploding);
            }
        }
    }

    // $03:8838 queues a handler with an empty entry latch. Some strike returns
    // write only the action, preserving both motion and the current animation.
    private void Queue(RabbitRideArmorState state, RabbitRideArmorAttack attack = RabbitRideArmorAttack.None,
        bool resume = false)
    {
        State = state;
        Attack = attack;
        Age = resume ? 1 : 0;
        AttackAge = 0;
    }

    private bool ExitRequested(Keys held, Keys pressed)
    {
        if (!Mounted || !held.HasUp() || !pressed.HasJump())
            return false;
        Queue(RabbitRideArmorState.Dismounting);
        return true;
    }

    private void StepMotion(Keys held, Keys pressed, bool landed, bool ceiling, bool wall, bool entering)
    {
        switch (State)
        {
            case RabbitRideArmorState.Idle:
                if (entering)
                {
                    OpenSensorShape = true;
                    SelectPose(Pose.Board);
                }
                else if (!landed)
                    Queue(RabbitRideArmorState.Falling);
                break;

            case RabbitRideArmorState.Mounting:
                if (entering)
                    SelectPose(Pose.Board);
                if (PoseComplete)
                    Queue(RabbitRideArmorState.Standing);
                else
                    AdvancePose();
                break;

            case RabbitRideArmorState.Standing:
            case RabbitRideArmorState.Walking:
                StepGround(held, pressed, landed, entering);
                break;

            case RabbitRideArmorState.Jumping:
                if (entering)
                {
                    VelocityX = 0;
                    VelocityY = -JumpSpeed;
                    gravity = Gravity;
                    ThrustThisFrame = true;
                    SoundCommands.Add(0x31);
                    SelectPose(Pose.Air);
                }
                if (pressed.HasShot())
                {
                    Queue(State, RabbitRideArmorAttack.AirPunch);
                    return;
                }
                if (ExitRequested(held, pressed) || Hurt)
                    return;
                Steer(held);
                if (ceiling || VelocityY > 0 || !held.HasJump())
                    Queue(RabbitRideArmorState.Falling);
                else
                    MoveBoth();
                break;

            case RabbitRideArmorState.Falling:
                StepFall(held, pressed, landed, entering);
                break;

            case RabbitRideArmorState.Landing:
                if (entering)
                {
                    LandingThisFrame = true;
                    SpeedClass = WalkSpeed;
                    SoundCommands.Add(0x32);
                    SelectPose(Pose.Land);
                    landed = true;
                }
                if (ExitRequested(held, pressed))
                    return;
                if (PoseComplete)
                {
                    Queue(RabbitRideArmorState.Standing);
                    return;
                }
                if (!Hurt)
                {
                    if (!landed)
                    {
                        Queue(RabbitRideArmorState.Falling);
                        return;
                    }
                    if (pressed.HasShot())
                    {
                        Queue(RabbitRideArmorState.Standing, RabbitRideArmorAttack.Punch);
                        return;
                    }
                    if (Turn(held))
                        Walk();
                }
                AdvancePose();
                break;

            case RabbitRideArmorState.Dashing:
            case RabbitRideArmorState.DashEnd:
                StepDash(held, pressed, landed, wall, entering);
                break;

            case RabbitRideArmorState.Dismounting:
                StepExit(landed, entering);
                break;
        }
    }

    private void StepGround(Keys held, Keys pressed, bool landed, bool entering)
    {
        bool walking = State == RabbitRideArmorState.Walking;
        if (entering)
        {
            SpeedClass = WalkSpeed;
            SelectPose(walking ? Pose.Walk : Pose.Stand);
        }
        if (charging && ChargeRemaining == 0)
        {
            Queue(RabbitRideArmorState.Standing, RabbitRideArmorAttack.Charging);
            return;
        }
        if (ExitRequested(held, pressed))
            return;
        if (!landed)
        {
            Queue(RabbitRideArmorState.Falling);
            return;
        }
        if (!Hurt)
        {
            // $03:81CC / $03:8228 test a change of gait before either edge.
            if (Turn(held) != walking)
            {
                Queue(walking ? RabbitRideArmorState.Standing : RabbitRideArmorState.Walking);
                return;
            }
            if (pressed.HasJump())
            {
                Queue(RabbitRideArmorState.Jumping);
                return;
            }
            if (pressed.HasShot())
            {
                Queue(RabbitRideArmorState.Standing, RabbitRideArmorAttack.Punch);
                return;
            }
            if (walking)
                Walk();
        }
        if (walking)
        {
            AdvancePose();
            if (CurrentFrame.Command != 0)
                SoundCommands.Add(CurrentFrame.Command);
        }
    }

    private void StepFall(Keys held, Keys pressed, bool landed, bool entering)
    {
        if (entering)
        {
            VelocityX = VelocityY = 0;
            gravity = Gravity;
            HoverRemaining = HoverDuration;
            SelectPose(Pose.Air);
        }
        if (ExitRequested(held, pressed))
            return;
        if (landed)
        {
            LandingThisFrame = !Mounted;
            Queue(Mounted ? RabbitRideArmorState.Landing : RabbitRideArmorState.Dismounting);
            return;
        }
        if (Hurt)
            return;
        if (Mounted)
        {
            if (pressed.HasShot())
            {
                Queue(State, RabbitRideArmorAttack.AirPunch);
                return;
            }
            Steer(held);
            if (held.HasJump() && HoverRemaining > 0)
            {
                Hovering = true;
                ThrustThisFrame = (HoverRemaining-- & 3) == 0;
                VelocityY = -0x100;
            }
        }
        // $03:85FB clamps before gravity. The integrated maximum is $05C0.
        VelocityY = System.Math.Min(VelocityY, FallLimit);
        MoveBoth();
    }

    private void StepExit(bool landed, bool entering)
    {
        if (entering)
        {
            savedX = 0;
            savedGravity = Gravity;
            if (!Hurt)
            {
                VelocityX = 0;
                VelocityY = Mounted ? 0 : -0x1DC;
                gravity = Mounted ? 0 : Gravity;
            }
            EjectThisFrame = Mounted;
            Mounted = false;
            if (!landed)
            {
                Queue(RabbitRideArmorState.Falling);
                return;
            }
            SelectPose(Pose.Settle);
        }
        if (landed)
            VelocityY = 0;
        if (PoseComplete)
            Queue(RabbitRideArmorState.Idle);
        if (!Hurt)
            MoveBoth();
        AdvancePose();
    }

    private void ApplyRecoil(bool landed)
    {
        // $03:8A38 saves motion on the hit visit. From the next update, the
        // impulse falls by a quarter pixel before each displacement.
        if (pendingRecoil != 0)
        {
            savedX = VelocityX;
            savedGravity = gravity;
            VelocityX = pendingRecoil;
            VelocityY = pendingRecoil = 0;
            gravity = Gravity;
            return;
        }
        VelocityX -= System.Math.Sign(VelocityX) * Gravity;
        MoveBoth();
        if (System.Math.Abs(VelocityX) < Gravity)
        {
            Hurt = false;
            VelocityX = savedX;
            gravity = savedGravity;
        }
        if (landed)
            VelocityY = 0;
    }

    private static int Direction(Keys held) => held.HasLeft() ? -1 : held.HasRight() ? 1 : 0;

    private bool Turn(Keys held)
    {
        int direction = Direction(held);
        if (direction == 0)
            return false;
        Facing = direction;
        return true;
    }

    private void Steer(Keys held) => VelocityX = Turn(held) ? Facing * SpeedClass : 0;

    private void Walk()
    {
        VelocityX = Facing * WalkSpeed;
        MoveHorizontal();
    }

    private void MoveHorizontal()
    {
        MoveThisFrame = true;
        MovementX = VelocityX;
    }

    private void MoveBoth()
    {
        MoveHorizontal();
        VelocityY += gravity;
        MovementY = VelocityY;
    }
}
