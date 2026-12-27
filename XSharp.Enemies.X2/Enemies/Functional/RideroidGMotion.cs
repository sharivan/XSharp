using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum RideroidAction : byte
{
    Wait = 0, Board = 2, Enter = 4, Pause = 6, Punch = 8, Walk = 10, Jump = 12,
    AirPunch = 14, Dash = 16, DashPunch = 18, Shoot = 20, Fall = 22, Land = 24, Brake = 26
}

/// <summary>X2 event $2F, $03:98BF..9C9A. Contacts come from the previous terrain pass.
/// A transition changes the selector immediately but runs the new handler on the next tick.</summary>
[XSharp.Serialization.Serializable]
internal sealed class RideroidGMotion
{
    internal RideroidGAnimation Animation { get; } = new();
    internal RideroidAction Action { get; private set; }
    internal Direction Facing { get; private set; } = Direction.LEFT;
    internal bool Mounted { get; private set; }
    internal byte Timer { get; private set; }
    internal int Age { get; private set; }
    internal bool Fire { get; private set; }
    internal int ContactDamage { get; private set; } = 2;
    internal int FistOffset { get; private set; }
    internal byte Cue { get; private set; }
    internal Vector Delta { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));

    private short horizontal, upward;
    private bool entering = true, armorOnLeft, forcedJump;

    internal RideroidGMotion(bool mounted, bool armorOnLeft)
    {
        Mounted = mounted;
        this.armorOnLeft = armorOnLeft;
        Action = mounted ? RideroidAction.Pause : RideroidAction.Wait;
        Animation.Set(mounted ? (byte) 0 : (byte) 29);
    }

    private void Change(RideroidAction next)
    {
        Action = next;
        entering = true;
    }

    private void MoveArc()
    {
        upward = unchecked((short) (upward - 0x40));
        Delta = Velocity;
    }

    private void ShowFist()
    {
        FistOffset = (Animation.Flags & 0x70) switch
        {
            0x40 => 6,
            0x50 => 35,
            0x60 => 37,
            _ => 0
        };
        if (FistOffset != 0)
            ContactDamage = 3; // $03:9D88 restores 3 after the first fist check.
    }

    internal void Advance(Vector origin, Vector player, int health, bool occupied, bool floor, bool ceiling,
        bool wall, bool incomingShot, Func<ushort> random, int? armorX = null, Func<bool>? claimArmor = null)
    {
        Age++;
        Delta = Vector.NULL_VECTOR;
        Cue = 0;
        FistOffset = 0;
        Fire = false;
        bool first = entering;
        entering = false;
        int dx = player.X.Floor() - origin.X.Floor();
        int distance = System.Math.Abs(dx);
        switch (Action)
        {
            case RideroidAction.Wait:
                // $03:98F3 uses unsigned (dx + 96) < 192. The detecting tick does not decrement.
                if (Timer == 0)
                {
                    if (dx is >= -96 and < 96)
                        Timer = 60;
                }
                else if (--Timer == 0)
                    Change(RideroidAction.Board);
                if (health != 3)
                    Change(RideroidAction.Board);
                if (occupied)
                    Change(RideroidAction.Shoot);
                Animation.Advance();
                break;
            case RideroidAction.Board:
                if (first)
                {
                    // $03:9944 compares the shared vehicle position at takeoff.
                    if (armorX.HasValue)
                        armorOnLeft = armorX.Value < origin.X.Floor();
                    Facing = armorOnLeft ? Direction.LEFT : Direction.RIGHT;
                    horizontal = (short) (Facing.GetHorizontalSignal() * 0x100);
                    upward = 0x500;
                    Animation.Set(31);
                    floor = false;
                }
                if (!floor)
                    MoveArc();
                else if (occupied || claimArmor?.Invoke() == false)
                {
                    // The failed claim still falls through to $03:999A on this update.
                    Change(RideroidAction.Shoot);
                    MoveArc();
                }
                else
                {
                    Mounted = true;
                    Delta = (0, -8);
                    Change(RideroidAction.Enter);
                }
                break;
            case RideroidAction.Enter:
                if (first)
                {
                    Facing = Facing == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    Animation.Set(9);
                }
                if (Animation.EndMarker)
                    Change(RideroidAction.Pause);
                else
                    Animation.Advance();
                break;
            case RideroidAction.Pause:
                if (first)
                {
                    Timer = (byte) (random() & 63);
                    Animation.Set(0);
                }
                if (Countdown())
                    Change(RideroidAction.Walk);
                else if (!floor)
                    StartFall();
                break;
            case RideroidAction.Walk:
                if (first)
                    Animation.Set(1);
                if (!floor)
                {
                    StartFall();
                    break;
                }
                Facing = dx >= 0 ? Direction.RIGHT : Direction.LEFT;
                horizontal = (short) (Facing.GetHorizontalSignal() * 0x178);
                Delta = (Velocity.X, 0);
                distance = System.Math.Abs(player.X.Floor() - (origin.X + Delta.X).Floor());
                if (distance >= 112)
                    Change(RideroidAction.Dash);
                else if (origin.Y.Floor() - player.Y.Floor() >= 24 || wall || incomingShot)
                {
                    // Height is checked before the weapon pulse, then the wall.
                    // A shot at the wall still allows the jump's RNG draw.
                    forcedJump = origin.Y.Floor() - player.Y.Floor() >= 24 || wall && !incomingShot;
                    Change(RideroidAction.Jump);
                }
                else if (distance < 53)
                    Change(RideroidAction.Punch);
                else
                {
                    Animation.Advance();
                    if ((Animation.Flags & 3) != 0)
                        Cue = (byte) (0x31 + (Animation.Flags & 3));
                }
                break;
            case RideroidAction.Punch:
                if (first)
                    Animation.Set(2);
                if (Animation.EndMarker)
                    Change(RideroidAction.Pause);
                else
                {
                    ShowFist();
                    Animation.Advance();
                }
                break;
            case RideroidAction.Jump:
                if (first)
                {
                    if (!forcedJump && (random() & 1) == 0)
                        horizontal = (short) -horizontal;
                    forcedJump = false;
                    upward = 0x553;
                    Cue = 0x31;
                    Animation.Set(3);
                }
                if (upward < 0 || ceiling)
                    Change(RideroidAction.Fall);
                else if (distance < 53)
                    Change(RideroidAction.AirPunch);
                else
                    MoveArc();
                break;
            case RideroidAction.AirPunch:
                if (first)
                    Animation.Set(5);
                if (ceiling)
                    upward = 0;
                if (floor)
                    Change(RideroidAction.Land);
                else if (Animation.EndMarker)
                    // $03:9B11 retains the entry flag, resuming flight without a new jump impulse.
                    Action = upward < 0 ? RideroidAction.Jump : RideroidAction.Fall;
                else
                {
                    ShowFist();
                    MoveArc();
                    Animation.Advance();
                }
                break;
            case RideroidAction.Dash:
            case RideroidAction.DashPunch:
                bool punching = Action == RideroidAction.DashPunch;
                if (first && !punching)
                {
                    horizontal = (short) (Facing.GetHorizontalSignal() * 0x400);
                    Timer = 64;
                    Cue = 0x30;
                    Animation.Set(6);
                }
                else if (first)
                    Animation.Set(8);
                if (Countdown())
                    Change(RideroidAction.Brake);
                else if (!floor)
                    StartFall();
                else if (wall)
                {
                    forcedJump = !punching;
                    Change(punching ? RideroidAction.Brake : RideroidAction.Jump);
                }
                else if (!punching && distance < 80)
                    Change(RideroidAction.DashPunch);
                else
                {
                    if (punching)
                        ShowFist();
                    Delta = (Velocity.X, 0);
                    Animation.Advance();
                }
                break;
            case RideroidAction.Brake:
            case RideroidAction.Land:
                if (first)
                {
                    bool landing = Action == RideroidAction.Land;
                    Animation.Set(landing ? (byte) 4 : (byte) 7);
                    if (landing)
                        Cue = 0x32;
                }
                if (Animation.EndMarker)
                    Change(RideroidAction.Walk);
                else
                    Animation.Advance();
                break;
            case RideroidAction.Fall:
                if (first)
                    Animation.Set(3);
                if (floor)
                    Change(RideroidAction.Land);
                else
                {
                    if (upward <= -0x580)
                        upward = -0x580;
                    MoveArc();
                }
                break;
            case RideroidAction.Shoot:
                if (first)
                    Timer = 0;
                if (Timer > 0 && !Countdown())
                    break;
                if (first || Animation.Id != 30)
                {
                    Facing = dx >= 0 ? Direction.RIGHT : Direction.LEFT;
                    Animation.Set(30);
                }
                Fire = (Animation.Flags & 0x40) != 0;
                if (Animation.EndMarker)
                {
                    Timer = 60;
                    Animation.Set(29);
                }
                Animation.Advance();
                break;
        }
    }

    private bool Countdown()
    {
        Timer = unchecked((byte) (Timer - 1));
        return Timer == 0;
    }

    private void StartFall()
    {
        upward = 0;
        Change(RideroidAction.Fall);
    }
}
