using XSharp.Engine;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

// Values are the native $02 dispatch offsets, not animation frame indices.
public enum RideArmorState : byte
{
    Empty = 0, Idle = 2, Walk = 4, Punch = 6, Jump = 8, Land = 10,
    AirPunch = 12, Dash = 14, DashEnd = 16, DashPunch = 18, Mount = 20,
    Dismount = 22, Fall = 24
}

/// <summary>X1 USA $83:8000..898D. Signed 8.8 motion, native animation commands,
/// double-tap dash, variable-height jump and delayed overheat destruction.
/// The host supplies resolved floor/wall/ceiling contact and performs collision sweeps.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class RideArmorControl
{
    public const int WalkSpeed = 0x178, DashSpeed = 0x400, JumpSpeed = 0x553, Gravity = 0x40, FallLimit = 0x580;
    public RideArmorState State
    {
        get; private set;
    }
    public short VelocityX
    {
        get; private set;
    }
    public short VelocityY
    {
        get; private set;
    } // Positive is upward in the original.
    public int Facing { get; private set; } = -1;
    public int Health { get; private set; } = 16;
    public bool Mounted
    {
        get; private set;
    }
    public bool MoveThisFrame
    {
        get; private set;
    }
    // The last recoil step restores the stored speed after applying zero DX.
    public short MovementX { get; private set; }
    public bool LandingThisFrame { get; private set; }
    [field: XSharp.Serialization.NotSerializable]
    internal RideArmorEmission Emission { get; private set; }
    public bool EjectThisFrame
    {
        get; private set;
    }
    public bool Destroyed
    {
        get; private set;
    }
    public bool Overheating => Health == 0;
    public bool OverheatPulse
    {
        get; private set;
    }
    public int DamageCooldown
    {
        get; private set;
    }
    public byte RiderSelector
    {
        get; private set;
    }
    public bool PunchActive => (State is RideArmorState.Punch or RideArmorState.AirPunch or RideArmorState.DashPunch) && (Animation.Flags & 64) != 0;
    public int PunchKind => State == RideArmorState.DashPunch ? 0x1A : 0x19;
    public OriginalObjectAnimation Animation { get; private set; } = new();
    [XSharp.Serialization.NotSerializable]
    public List<byte> SoundCommands { get; } = [];
    private bool enter = true, buttonDash;
    internal bool BoardingContact => boardingContact;
    [field: XSharp.Serialization.NotSerializable]
    internal bool RiderPoseRequested { get; private set; }
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool boardingContact;
    private short airSpeed = WalkSpeed;
    private short knockback, savedX;
    private bool beginKnockback;
    private byte dashTimer, tapTimer, tapDirection, overheatInterval, overheatTimer, destroyTimer;

    public void Reset(int direction)
    {
        State = RideArmorState.Empty;
        Facing = direction < 0 ? -1 : 1;
        MovementX = VelocityX = VelocityY = 0;
        Health = 16;
        Emission = RideArmorEmission.None;
        Mounted = LandingThisFrame = MoveThisFrame = EjectThisFrame = Destroyed = OverheatPulse = false;
        enter = true;
        DamageCooldown = 0;
        tapTimer = tapDirection = dashTimer = overheatInterval = overheatTimer = destroyTimer = 0;
        RiderSelector = 0;
        RiderPoseRequested = false;
        buttonDash = beginKnockback = boardingContact = false;
        airSpeed = WalkSpeed;
        knockback = savedX = 0;
        Animation = new();
        Animation.Set(9, RideArmor.AnimationData);
    }
    public void Mount()
    {
        // $83:8170..8187 sets the pilot selector and the body dispatcher,
        // then returns from Empty. The body still holds the open cell.
        boardingContact = State == RideArmorState.Empty;
        Mounted = true;
        RiderSelector = 9;
        Change(RideArmorState.Mount);
    }
    public void Detach()
    {
        boardingContact = false;
        Mounted = false;
    }
    public void TakeDamage(int amount, int away = 1)
    {
        if (!Mounted || Health == 0 || DamageCooldown != 0 || amount <= 0)
            return;
        Health = System.Math.Max(0, Health - amount);
        DamageCooldown = 121;
        knockback = (short) (System.Math.Min(amount, 7) * 256 * (away < 0 ? -1 : 1));
        beginKnockback = true;
        if (Health == 0)
        {
            DamageCooldown = 0;
            overheatInterval = overheatTimer = 30;
            Change(VelocityY == 0 ? RideArmorState.Idle : RideArmorState.Fall);
        }
    }
    public void Step(Keys held, Keys pressed, bool landed, bool ceiling, bool wall)
    {
        SoundCommands.Clear();
        RiderPoseRequested = false;
        Emission = RideArmorEmission.None;
        LandingThisFrame = MoveThisFrame = EjectThisFrame = OverheatPulse = false;
        if (Destroyed)
            return;
        if (DamageCooldown > 0)
            DamageCooldown--;
        if (destroyTimer != 0)
        {
            if (--destroyTimer == 0)
                Destroyed = true;
            return;
        }
        if (Overheating && --overheatTimer == 0)
        {
            // $838830 stores the OLD interval before decrementing it: 30 + 30 + 29 + ... + 2.
            OverheatPulse = true;
            overheatTimer = overheatInterval;
            if (--overheatInterval == 0)
            {
                EjectThisFrame = Mounted;
                Mounted = false;
                destroyTimer = 30;
                return;
            }
        }
        if (boardingContact)
        {
            // $83:84DD enters on the next body visit. In particular its
            // initial $84:8EEA must not consume a tick on the overlap visit.
            boardingContact = false;
            return;
        }
        if (beginKnockback)
        {
            beginKnockback = false;
            Emission = RideArmorEmission.Hit;
            savedX = VelocityX;
            VelocityX = knockback;
            VelocityY = 0;
            return; // $8388CF initializes the overlay; movement starts on its next update.
        }
        if (knockback != 0)
        {
            knockback = (short) (knockback > 0 ? System.Math.Max(0, knockback - 0x40) : System.Math.Min(0, knockback + 0x40));
            VelocityX = knockback;
            Move(landed ? 0 : Gravity);
            if (landed)
                Emission = RideArmorEmission.RecoilDust;
            if (knockback == 0)
                VelocityX = savedX;
            return;
        }
        if (Mounted && !Overheating && CanDash())
        {
            byte direction = pressed.HasLeft() ? (byte) 2 : pressed.HasRight() ? (byte) 1 : (byte) 0;
            bool doubleTap = direction != 0 && direction == tapDirection && tapTimer != 0;
            if (doubleTap || pressed.HasDash())
            {
                buttonDash = !doubleTap;
                Change(RideArmorState.Dash);
            }
            if (direction != 0)
            {
                tapDirection = direction;
                tapTimer = 12;
            }
        }
        if (tapTimer != 0)
            tapTimer--;
        bool entering = enter;
        if (entering)
        {
            enter = false;
            Enter(landed);
            if (enter)
                return;
        }
        // $83:830A sets contact bit 04 on landing entry before testing support.
        // The previous collision result may still be airborne on this update.
        if (entering && State == RideArmorState.Land)
            landed = true;
        bool ended = (Animation.Flags & 128) != 0;
        bool action = Mounted && !Overheating;
        if (!Mounted && State is not (RideArmorState.Empty or RideArmorState.Fall or RideArmorState.Dismount))
            Change(RideArmorState.Empty);
        switch (State)
        {
            case RideArmorState.Empty:
                if (!entering && !landed)
                {
                    Change(RideArmorState.Fall);
                    return;
                }
                break;
            case RideArmorState.Mount:
                // $83:84FF checks bit zero before advancing the closing cell.
                if (!ended && (Animation.Flags & 1) != 0)
                    Emission = RideArmorEmission.Board;
                if (landed)
                    VelocityY = 0;
                if (ended)
                    Change(RideArmorState.Empty);
                if (!landed)
                    Move(Gravity);
                break;
            case RideArmorState.Idle:
                if (!landed)
                {
                    Change(RideArmorState.Fall);
                    return;
                }
                if (action && ExitRequested(held, pressed))
                    return;
                if (action && Turn(held))
                {
                    Change(RideArmorState.Walk);
                    return;
                }
                if (action && pressed.HasJump())
                {
                    Change(RideArmorState.Jump);
                    return;
                }
                if (action && pressed.HasShot())
                {
                    Change(RideArmorState.Punch);
                    return;
                }
                break;
            case RideArmorState.Walk:
                if (action && ExitRequested(held, pressed))
                    return;
                if (!landed)
                {
                    Change(RideArmorState.Fall);
                    return;
                }
                if (action && !Turn(held))
                {
                    Change(RideArmorState.Idle);
                    return;
                }
                if (action && pressed.HasJump())
                {
                    Change(RideArmorState.Jump);
                    return;
                }
                if (action && pressed.HasShot())
                {
                    Change(RideArmorState.Punch);
                    return;
                }
                if (action)
                {
                    VelocityX = (short) (Facing * WalkSpeed);
                    Move(0);
                }
                break;
            case RideArmorState.Punch:
                if (ended)
                {
                    Change(RideArmorState.Idle);
                    return;
                }
                break;
            case RideArmorState.Jump:
                if (action && pressed.HasShot())
                {
                    Change(RideArmorState.AirPunch);
                    return;
                }
                if (action && ExitRequested(held, pressed))
                    return;
                if (action)
                {
                    VelocityX = 0;
                    if (Turn(held))
                        VelocityX = (short) (Facing * airSpeed);
                    if (ceiling || VelocityY < 0 || !held.HasJump())
                    {
                        Change(RideArmorState.Fall);
                        return;
                    }
                    Move(Gravity);
                }
                break;
            case RideArmorState.Fall:
                if (Mounted && action && ExitRequested(held, pressed))
                    return;
                if (landed)
                {
                    Change(Mounted ? RideArmorState.Land : RideArmorState.Dismount);
                    return;
                }
                if (action)
                {
                    if (pressed.HasShot())
                    {
                        Change(RideArmorState.AirPunch);
                        return;
                    }
                    VelocityX = 0;
                    if (Turn(held))
                        VelocityX = (short) (Facing * airSpeed);
                }
                Move(Gravity);
                break;
            case RideArmorState.Land:
                if (action && ExitRequested(held, pressed))
                    return;
                if (ended)
                {
                    Change(RideArmorState.Idle);
                    return;
                }
                if (action && !Overheating)
                {
                    if (!landed)
                    {
                        Change(RideArmorState.Fall);
                        return;
                    }
                    if (pressed.HasShot())
                    {
                        Change(RideArmorState.Punch);
                        return;
                    }
                    if (Turn(held))
                    {
                        VelocityX = (short) (Facing * WalkSpeed);
                        Move(0);
                    }
                }
                break;
            case RideArmorState.AirPunch:
                if (landed)
                {
                    Change(RideArmorState.Land);
                    return;
                }
                VelocityX = 0;
                if (held.HasLeft())
                    VelocityX = (short) -airSpeed;
                else if (held.HasRight())
                    VelocityX = airSpeed;
                if (ceiling || VelocityY >= 0 && !held.HasJump())
                    VelocityY = 0;
                if (ended)
                {
                    State = VelocityY < 0 ? RideArmorState.Fall : RideArmorState.Jump;
                    return;
                }
                Move(Gravity);
                break;
            case RideArmorState.Dash:
                // $83:83EA attempts the puff before checking for jump, punch or exit.
                Emission = entering ? RideArmorEmission.StartDash : RideArmorEmission.Dash;
                if (action && ExitRequested(held, pressed))
                    return;
                if (action && pressed.HasJump())
                {
                    Change(RideArmorState.Jump);
                    return;
                }
                if (action && pressed.HasShot())
                {
                    Change(RideArmorState.DashPunch);
                    return;
                }
                if (!landed)
                {
                    Change(RideArmorState.Fall);
                    return;
                }
                bool release = buttonDash ? !held.HasDash() || (Facing < 0 ? held.HasRight() : held.HasLeft())
                    : !(Facing < 0 ? held.HasLeft() : held.HasRight());
                if (wall || release)
                {
                    Change(RideArmorState.DashEnd);
                    return;
                }
                Move(0);
                if (dashTimer-- == 0)
                    Change(RideArmorState.DashEnd);
                break;
            case RideArmorState.DashPunch:
                if (dashTimer != 0)
                    dashTimer--;
                if (!landed)
                {
                    Change(RideArmorState.Fall);
                    return;
                }
                if ((wall || ended) && dashTimer == 0)
                {
                    Change(RideArmorState.DashEnd);
                    return;
                }
                if (wall || ended)
                {
                    State = RideArmorState.Dash;
                    return;
                }
                Move(0);
                break;
            case RideArmorState.DashEnd:
                if (action && ExitRequested(held, pressed))
                    return;
                if (ended)
                {
                    Change(RideArmorState.Idle);
                    return;
                }
                if (action && pressed.HasJump())
                {
                    Change(RideArmorState.Jump);
                    return;
                }
                if (action && pressed.HasShot())
                {
                    Change(RideArmorState.Punch);
                    return;
                }
                if (action && Turn(held))
                {
                    Change(RideArmorState.Walk);
                    return;
                }
                break;
            case RideArmorState.Dismount:
                if (landed)
                    VelocityY = 0;
                Move(Gravity);
                if (ended)
                    Change(RideArmorState.Empty);
                break;
        }
        if (State == RideArmorState.Empty && Mounted && !Overheating)
            Change(RideArmorState.Idle);
        // Empty/idle/jump/fall handlers never call $848EEA. Advancing Empty closes an unoccupied cockpit.
        if (State is RideArmorState.Walk or RideArmorState.Punch or RideArmorState.Land or RideArmorState.AirPunch
            or RideArmorState.Dash or RideArmorState.DashEnd or RideArmorState.DashPunch or RideArmorState.Mount or RideArmorState.Dismount)
            Animation.Advance(RideArmor.AnimationData);
        if (State == RideArmorState.Walk && (Animation.Flags & 3) != 0)
            SoundCommands.Add((byte) (0x38 | (Animation.Flags & 3))); // $838242.
    }
    private void Enter(bool landed)
    {
        if (State == RideArmorState.Jump)
            SoundCommands.Add(0x38); // $83828E.
        LandingThisFrame = State == RideArmorState.Land;
        if (LandingThisFrame)
            Emission = RideArmorEmission.Land;
        else if (State == RideArmorState.Jump)
            Emission = RideArmorEmission.Jump;
        if (LandingThisFrame)
            SoundCommands.Add(0x39); // $8382FB.
        if (State == RideArmorState.Dash)
            SoundCommands.Add(0x3B); // $8383DB.
        if (State == RideArmorState.Dismount)
            SoundCommands.Add(0x17); // $838629.
        // $83:8535 branches to Fall before loading the grounded exit pose.
        if (State == RideArmorState.Dismount && !landed)
        {
            EjectThisFrame = Mounted;
            Mounted = false;
            VelocityX = VelocityY = 0;
            Change(RideArmorState.Fall);
            return;
        }
        int selector = State switch
        {
            RideArmorState.Empty => 9,
            RideArmorState.Idle => 0,
            RideArmorState.Walk => 1,
            RideArmorState.Punch => 2,
            RideArmorState.Jump or RideArmorState.Fall => 3,
            RideArmorState.Land => 4,
            RideArmorState.AirPunch => 5,
            RideArmorState.Dash => 6,
            RideArmorState.DashEnd => 7,
            RideArmorState.DashPunch => 8,
            RideArmorState.Mount => 9,
            _ => 10
        };
        Animation.Set(selector, RideArmor.AnimationData);
        RiderSelector = (byte) System.Math.Min(selector, 9);
        // $83:86EA clears the pilot's entry marker even when the selector
        // repeats. Both Mount ($84E5) and occupied Fall ($8597) do this.
        RiderPoseRequested = Mounted && State is not (RideArmorState.Empty or RideArmorState.Dismount);
        if (State is RideArmorState.Idle or RideArmorState.Walk or RideArmorState.Land)
            airSpeed = WalkSpeed;
        if (State is RideArmorState.Empty or RideArmorState.Idle or RideArmorState.Punch or RideArmorState.DashEnd)
            VelocityX = 0;
        if (State == RideArmorState.Jump)
        {
            VelocityX = 0;
            VelocityY = JumpSpeed;
        }
        if (State == RideArmorState.Fall)
            VelocityX = VelocityY = 0;
        if (State == RideArmorState.Dash)
        {
            airSpeed = DashSpeed;
            VelocityX = (short) (Facing * DashSpeed);
            dashTimer = 64;
        }
        if (State == RideArmorState.Dismount)
        {
            VelocityX = 0;
            VelocityY = 0;
            EjectThisFrame = Mounted;
            Mounted = false;
        }
    }
    private bool CanDash()
    {
        return State is RideArmorState.Idle or RideArmorState.Walk or RideArmorState.Land;
    }

    private bool ExitRequested(Keys held, Keys pressed)
    {
        if (!held.HasUp() || !pressed.HasJump())
            return false;
        Change(RideArmorState.Dismount);
        return true;
    }
    public int ExitHorizontalSpeed => airSpeed == WalkSpeed ? WalkSpeed : 0x375;
    private bool Turn(Keys held)
    {
        if (held.HasLeft())
        {
            Facing = -1;
            return true;
        }
        if (held.HasRight())
        {
            Facing = 1;
            return true;
        }
        return false;
    }
    private void Move(int gravity)
    {
        MoveThisFrame = true;
        MovementX = VelocityX;
        VelocityY = (short) System.Math.Max(-FallLimit, VelocityY - gravity);
    }
    private void Change(RideArmorState state)
    {
        State = state;
        enter = true;
    }
}
