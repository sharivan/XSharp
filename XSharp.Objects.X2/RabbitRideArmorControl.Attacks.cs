using XSharp.Engine;

namespace XSharp.Objects.X2;

public sealed partial class RabbitRideArmorControl
{
    public int DashRemaining { get; private set; }
    public int ChargeRemaining { get; private set; }
    public bool PunchRequestedThisFrame { get; private set; }

    private bool buttonDash, chargedDashRequested, charging;
    private int tapRemaining;
    private Keys tapMask;

    // $03:88A2 checks the original mask before $03:8902 sees the button.
    // A normal double tap replaces the action immediately. A charged one
    // only requests a dash and can still be changed to button mode.
    private void RecognizeDash(Keys pressed)
    {
        bool eligible = Attack == RabbitRideArmorAttack.None &&
            State is RabbitRideArmorState.Standing or RabbitRideArmorState.Walking or RabbitRideArmorState.Landing;
        bool charged = Attack == RabbitRideArmorAttack.Charging && AttackAge > 0;
        Keys direction = pressed & (Keys.LEFT | Keys.RIGHT);
        if (tapRemaining == 0)
        {
            if (direction != Keys.NONE)
            {
                tapMask = direction;
                tapRemaining = 12;
            }
        }
        else
        {
            if ((tapMask & direction) != 0 && (eligible || charged))
            {
                buttonDash = false;
                if (eligible)
                {
                    Queue(RabbitRideArmorState.Dashing);
                    return;
                }
                chargedDashRequested = true;
            }
            tapRemaining--;
        }
        if (!pressed.HasDash() || !(eligible || charged))
            return;
        buttonDash = true;
        if (eligible)
            Queue(RabbitRideArmorState.Dashing);
        else
            chargedDashRequested = true;
    }

    private bool Opposed(Keys held) => Facing > 0 ? held.HasLeft() : held.HasRight();

    private bool ContinueDash(Keys held) => buttonDash
        ? held.HasDash() && !Opposed(held)
        : Facing > 0 ? held.HasRight() : held.HasLeft();

    private void StartDash(bool release)
    {
        SpeedClass = release ? 0x600 : DashSpeed;
        VelocityX = Facing * SpeedClass;
        DashRemaining = release ? 16 : 64;
        SoundCommands.Add(0x30);
    }

    private void StepDash(Keys held, Keys pressed, bool landed, bool wall, bool entering)
    {
        bool ending = State == RabbitRideArmorState.DashEnd;
        if (entering)
        {
            if (ending)
                SpeedClass = WalkSpeed;
            else
                StartDash(false);
            SelectPose(ending ? Pose.Brake : Pose.Dash);
        }
        if (ExitRequested(held, pressed))
            return;
        if (!Hurt)
        {
            if (ending && PoseComplete)
            {
                Queue(RabbitRideArmorState.Standing);
                return;
            }
            if (pressed.HasJump())
            {
                Queue(RabbitRideArmorState.Jumping);
                return;
            }
            if (pressed.HasShot())
            {
                if (ending)
                    Queue(RabbitRideArmorState.Standing, RabbitRideArmorAttack.Punch);
                else
                    Queue(State, RabbitRideArmorAttack.DashPunch);
                return;
            }
            if (ending)
            {
                if (Direction(held) != 0)
                {
                    Queue(RabbitRideArmorState.Walking);
                    return;
                }
            }
            else
            {
                if (!landed)
                {
                    Queue(RabbitRideArmorState.Falling);
                    return;
                }
                if (wall || !ContinueDash(held))
                {
                    Queue(RabbitRideArmorState.DashEnd);
                    return;
                }
                MoveHorizontal();
                // Ordinary dash moves even on the 0 -> 255 visit.
                DashRemaining = (DashRemaining - 1) & 255;
                if (DashRemaining >= 128)
                {
                    Queue(RabbitRideArmorState.DashEnd);
                    return;
                }
            }
        }
        AdvancePose();
    }

    private void UpdateCharge(Keys held)
    {
        if (!held.HasShot())
            charging = false;
        else if (!charging)
        {
            charging = true;
            ChargeRemaining = 60;
        }
        else if (ChargeRemaining != 0)
            ChargeRemaining--;
    }

    private void StepAttack(Keys held, Keys pressed, bool landed, bool ceiling, bool wall, bool entering)
    {
        if (entering)
        {
            // Four constructors attempt one allocation. The script still
            // runs when the host has no free weapon record.
            PunchRequestedThisFrame = true;
            SelectPose(Attack switch
            {
                RabbitRideArmorAttack.Punch => Pose.Punch,
                RabbitRideArmorAttack.AirPunch => Pose.AirPunch,
                RabbitRideArmorAttack.DashPunch => Pose.DashPunch,
                _ => Pose.Charge
            });
        }
        switch (Attack)
        {
            case RabbitRideArmorAttack.Punch:
            case RabbitRideArmorAttack.ChargedRecovery:
                if (PoseComplete)
                    Queue(RabbitRideArmorState.Standing);
                else
                    AdvancePose();
                break;
            case RabbitRideArmorAttack.AirPunch:
                StepAirPunch(held, landed, ceiling);
                break;
            case RabbitRideArmorAttack.DashPunch:
                StepDashPunch(held, landed, wall);
                break;
            case RabbitRideArmorAttack.Charging:
                StepCharge(held, pressed);
                break;
            case RabbitRideArmorAttack.ChargedDash:
            case RabbitRideArmorAttack.ChargedPunch:
                StepChargedTravel(held, pressed, landed);
                break;
        }
    }

    private void StepAirPunch(Keys held, bool landed, bool ceiling)
    {
        if (landed)
        {
            Queue(RabbitRideArmorState.Landing);
            return;
        }
        if (!Hurt)
        {
            // $03:8864 steers without changing the facing of the fist.
            VelocityX = Direction(held) * SpeedClass;
            if (ceiling || VelocityY <= 0 && !held.HasJump())
                VelocityY = 0;
            if (PoseComplete)
            {
                Queue(VelocityY > 0 ? RabbitRideArmorState.Falling : RabbitRideArmorState.Jumping, resume: true);
                return;
            }
            VelocityY = System.Math.Min(VelocityY, FallLimit);
            MoveBoth();
        }
        AdvancePose();
    }

    private void StepDashPunch(Keys held, bool landed, bool wall)
    {
        DashRemaining = (DashRemaining - 1) & 255;
        if (!landed)
        {
            Queue(RabbitRideArmorState.Falling);
            return;
        }
        if (!Hurt)
        {
            if (wall || PoseComplete)
            {
                Queue(DashRemaining < 128 ? RabbitRideArmorState.Dashing : RabbitRideArmorState.DashEnd, resume: true);
                return;
            }
            if (ContinueDash(held))
                MoveHorizontal();
        }
        AdvancePose();
    }

    // Nested action $1A never requests a second weapon while changing substate.
    private void ChangeCharge(RabbitRideArmorAttack next, Pose pose)
    {
        Attack = next;
        AttackAge = 1;
        State = next is RabbitRideArmorAttack.ChargedDash or RabbitRideArmorAttack.ChargedPunch
            ? RabbitRideArmorState.Dashing : RabbitRideArmorState.Standing;
        SelectPose(pose);
    }

    private void ReleaseCharge(bool fromDash)
    {
        ThrustThisFrame = true;
        StartDash(true);
        ChangeCharge(RabbitRideArmorAttack.ChargedPunch, fromDash ? Pose.ReleaseFromDash : Pose.Release);
    }

    private void StepCharge(Keys held, Keys pressed)
    {
        if ((frame & 15) == 0)
            SoundCommands.Add(0x35);
        if (ExitRequested(held, pressed))
            return;
        if (!Hurt)
        {
            Turn(held);
            if (chargedDashRequested)
            {
                chargedDashRequested = false;
                StartDash(false);
                ChangeCharge(RabbitRideArmorAttack.ChargedDash, Pose.ChargeDash);
                return;
            }
            if (!charging)
                ReleaseCharge(false);
        }
        AdvancePose();
    }

    private void StepChargedTravel(Keys held, Keys pressed, bool landed)
    {
        if (ExitRequested(held, pressed))
            return;
        bool beforeRelease = Attack == RabbitRideArmorAttack.ChargedDash;
        if (!Hurt)
        {
            if (!landed)
            {
                Queue(RabbitRideArmorState.Falling);
                return;
            }
            // $03:86AF / $03:86FA move before testing continuation. A
            // cancellation skips the decrement but can still release below.
            MoveHorizontal();
            if (beforeRelease)
            {
                if (!ContinueDash(held) || --DashRemaining == 0)
                    ChangeCharge(RabbitRideArmorAttack.Charging, Pose.Charge);
            }
            else if (Opposed(held) || --DashRemaining == 0)
                ChangeCharge(RabbitRideArmorAttack.ChargedRecovery, Pose.Recover);
        }
        if (beforeRelease && !charging)
            ReleaseCharge(true);
        AdvancePose();
    }
}
