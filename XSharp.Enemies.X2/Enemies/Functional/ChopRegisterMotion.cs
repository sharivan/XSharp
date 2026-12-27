using XSharp.Math.Fixed;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum ChopPhase
{
    Waiting, Loading, Countdown, Growing, Braking, Aligning, Settling, Resting, Choosing,
    Windup, Winding, Vertical, Pausing, AimHorizontal, TurnHorizontal, Horizontal,
    StartSpin, Spinning, Approaching, Holding, AimDash, Dashing, AimSlash, SlashReady, Slashing, Dying
}

internal enum ChopZone { None, Hub, Blade }

/// <summary>X2 event 08. The source moves a pivot and projects seven samples around it.</summary>
[XSharp.Serialization.Serializable]
internal sealed class ChopRegisterMotion
{
    internal ChopPhase Phase { get; private set; }
    internal int Age { get; private set; }
    internal int Timer { get; private set; }
    internal int Scale { get; private set; }
    internal int Speed { get; private set; }
    internal int SpinSpeed { get; private set; }
    internal int TurnTicks { get; private set; }
    internal int Angle => (baseAngle + (spin >> 8)) & 127;
    internal int Pitch => 32 + tilt;
    internal int Yaw => roll >> 8;
    internal Vector Anchor { get; private set; }
    internal Vector Center => Anchor + Sample(2);
    internal Vector Velocity { get; private set; }
    internal Vector Tip { get; private set; }
    internal int Frame { get; private set; }

    private int baseAngle, turn, spin, spinSign, tilt, roll, rollSpeed;
    private int choice, heading, targetX;
    private bool positive, slash;
    private double axisX, axisY;

    internal ChopRegisterMotion(Vector anchor)
    {
        Anchor = anchor;
    }

    internal void StartDeath()
    {
        Phase = ChopPhase.Dying;
        Timer = 255;
        Velocity = Vector.NULL_VECTOR;
    }

    internal bool Advance(Vector player, int logicCounter, Func<ushort> random)
    {
        Age++;
        var previousPhase = Phase;
        bool slashCue = false;
        Vector previous = Anchor;
        int x = player.X.Floor(), y = player.Y.Floor();

        switch (Phase)
        {
            case ChopPhase.Waiting:
                if (x >= 0xE20)
                    Phase = ChopPhase.Loading;
                break;
            case ChopPhase.Loading:
                Timer = 126;
                Phase = ChopPhase.Countdown;
                break;
            case ChopPhase.Countdown:
                if (--Timer == 0)
                {
                    SpinSpeed = -0x600;
                    Phase = ChopPhase.Growing;
                }
                // $80FE refreshes the projection without integrating angular velocity.
                return false;
            case ChopPhase.Growing:
                if (++Scale == 72)
                    Phase = ChopPhase.Braking;
                break;
            case ChopPhase.Braking:
                SpinSpeed += 0x10;
                if (SpinSpeed >= -0x100)
                {
                    SpinSpeed = 0;
                    // $812D ADC leaves carry clear for SBC #$40.
                    TurnTicks = (Angle - 65) & 127;
                    turn = -1;
                    Phase = ChopPhase.Aligning;
                }
                break;
            case ChopPhase.Aligning:
                if (TurnTicks == 0)
                {
                    baseAngle = 64;
                    spin = 0;
                    Timer = 63;
                    Phase = ChopPhase.Settling;
                }
                break;
            case ChopPhase.Settling:
                if (--Timer == 0)
                    Phase = ChopPhase.Resting;
                break;
            case ChopPhase.Resting:
                Timer = 32;
                Phase = ChopPhase.Choosing;
                break;
            case ChopPhase.Choosing:
                if (--Timer == 0)
                {
                    // $818F and $06:C101. Every third choice skips the RNG call.
                    int move = ++choice == 3 ? 6 : (random() & 15) switch
                    {
                        <= 4 or 11 or 12 => 2,
                        <= 7 or 13 => 4,
                        _ => 6
                    };
                    if (choice == 3)
                        choice = 0;
                    slash = move == 6;
                    Phase = move == 2 ? ChopPhase.Windup : ChopPhase.StartSpin;
                }
                break;

            // $81C8. Track vertical position, spin to a stop and charge across.
            case ChopPhase.Windup:
                spinSign = x < Center.X.Floor() ? 1 : -1;
                positive = y > Center.Y.Floor();
                Timer = 189;
                Phase = ChopPhase.Winding;
                break;
            case ChopPhase.Winding:
                if (--Timer == 0)
                    Phase = ChopPhase.Vertical;
                break;
            case ChopPhase.Vertical:
                Anchor += (0, FixedSingle.FromSubpixels(positive ? 640 : -640));
                if (ClampArena() != 0 || (positive ? Anchor.Y.Floor() > y : Anchor.Y.Floor() <= y))
                {
                    Timer = 20;
                    Phase = ChopPhase.Pausing;
                }
                break;
            case ChopPhase.Pausing:
                if (--Timer == 0)
                    Phase = ChopPhase.AimHorizontal;
                break;
            case ChopPhase.AimHorizontal:
                SpinSpeed = 0;
                positive = x >= Anchor.X.Floor();
                heading = positive ? 0 : 256;
                Aim();
                Phase = ChopPhase.TurnHorizontal;
                break;
            case ChopPhase.TurnHorizontal:
                if (TurnTicks == 0)
                {
                    spin = 0;
                    baseAngle = positive ? 32 : 96;
                    Phase = ChopPhase.Horizontal;
                }
                break;
            case ChopPhase.Horizontal:
                Anchor += (positive ? 4 : -4, 0);
                if (ClampArena() == 1 || (positive ? Anchor.X.Floor() > x : Anchor.X.Floor() <= x))
                    Phase = ChopPhase.Resting;
                break;

            // $828C/$8340 share the ramp, approach and delay.
            case ChopPhase.StartSpin:
                tilt = 16;
                rollSpeed = 0;
                Phase = ChopPhase.Spinning;
                break;
            case ChopPhase.Spinning:
                if (rollSpeed == 0x800)
                {
                    Track(x, y);
                    Speed = 0;
                    Phase = ChopPhase.Approaching;
                }
                break;
            case ChopPhase.Approaching:
                Speed = System.Math.Min(0x260, Speed + 0x20);
                MoveAlongHeading();
                if (ClampArena() == 1 || System.Math.Abs(Anchor.X.Floor() - targetX) < 48)
                {
                    Timer = 20;
                    Phase = ChopPhase.Holding;
                }
                break;
            case ChopPhase.Holding:
                if (--Timer == 0)
                    Phase = slash ? ChopPhase.AimSlash : ChopPhase.AimDash;
                break;
            case ChopPhase.AimDash:
                tilt = 0;
                Track(x, y);
                Aim();
                Timer = 22;
                Speed = 0x500;
                Phase = ChopPhase.Dashing;
                break;
            case ChopPhase.Dashing:
                if (TurnTicks == 0)
                {
                    MoveAlongHeading();
                    if (ClampArena() == 1 || --Timer == 0)
                        Phase = ChopPhase.Resting;
                }
                break;
            case ChopPhase.AimSlash:
                tilt = roll = rollSpeed = spin = SpinSpeed = 0;
                bool left = x < Center.X.Floor();
                baseAngle = left ? 48 : 80;
                turn = left ? 4 : -4;
                Timer = 15;
                Phase = ChopPhase.SlashReady;
                break;
            case ChopPhase.SlashReady:
                if (--Timer == 0)
                {
                    slashCue = true;
                    TurnTicks = 24;
                    Timer = 15;
                    Phase = ChopPhase.Slashing;
                }
                break;
            case ChopPhase.Slashing:
                if (TurnTicks == 0 && --Timer == 0)
                    Phase = ChopPhase.Resting;
                break;
            case ChopPhase.Dying:
                Timer--;
                return false;
        }

        // $87DA runs the secondary rotation after the primary branch.
        if (previousPhase is ChopPhase.Winding or ChopPhase.Vertical or ChopPhase.Pausing)
            SpinSpeed = spinSign * System.Math.Min(0x800, System.Math.Abs(SpinSpeed) + 8);
        if (previousPhase is ChopPhase.Spinning or ChopPhase.Approaching or ChopPhase.Holding)
        {
            if (Phase == ChopPhase.Spinning && rollSpeed != 0x800 && (logicCounter & 15) == 0)
            {
                Track(x, y);
                Aim();
            }
            rollSpeed = System.Math.Min(0x800, rollSpeed + 6);
        }
        if (TurnTicks > 0)
        {
            TurnTicks--;
            baseAngle = (baseAngle + turn) & 127;
        }
        spin = (spin + SpinSpeed) & 0x7FFF;
        roll = (roll + rollSpeed) & 0x7FFF;
        Velocity = Anchor - previous;
        Project();
        return slashCue;
    }

    private void Track(int x, int y)
    {
        targetX = x;
        heading = X2Cx4Geometry.Heading(x - Anchor.X.Floor(), y - Anchor.Y.Floor());
    }

    private void MoveAlongHeading()
    {
        // $874E adds the second result directly to screen Y.
        Vector delta = X2Cx4Geometry.Velocity(heading, Speed);
        Anchor += (delta.X, -delta.Y);
    }

    private void Aim()
    {
        int target = (31 - (heading >> 2)) & 127;
        int forward = (target - baseAngle) & 127;
        int reverse = (baseAngle - target) & 127;
        turn = reverse < forward ? -4 : 4;
        TurnTicks = System.Math.Min(forward, reverse) >> 2;
    }

    private int ClampArena()
    {
        int x = Anchor.X.Floor(), y = Anchor.Y.Floor();
        int boundedX = x < 0xE20 ? 0xE21 : x >= 0xEE0 ? 0xEDF : x;
        int boundedY = y < 0x138 ? 0x139 : y >= 0x1D8 ? 0x1D7 : y;
        Anchor += (boundedX - x, boundedY - y);
        return (boundedX != x ? 1 : 0) + (boundedY != y ? 1 : 0);
    }

    private void Project()
    {
        // Floating-point adapter for command 2D, with the pivot at local Z=-128.
        double pitch = Pitch / 64.0;
        double yaw = Yaw / 64.0;
        double angle = Angle / 64.0;
        double x = -double.CosPi(pitch) * double.SinPi(yaw);
        double y = double.SinPi(pitch);
        axisX = (x * double.CosPi(angle) + y * double.SinPi(angle)) * Scale / 256.0;
        axisY = (y * double.CosPi(angle) - x * double.SinPi(angle)) * Scale / 256.0;
        Tip = Sample(0);
        // Select the closest available inclination in the supplied three-pose atlas.
        double dx = System.Math.Abs(axisX), dy = System.Math.Abs(axisY);
        Frame = dx <= dy * double.TanPi(0.125) ? 0 : dx <= dy * double.TanPi(52.5 / 180) ? 1 : 2;
    }

    private Vector Sample(int i)
    {
        int z = 64 - 32 * i;
        return new Vector((int) (axisX * z) - (int) (axisX * -128),
            (int) (axisY * z) - (int) (axisY * -128));
    }

    internal Box Part(int index)
    {
        if ((uint) index >= 7)
            throw new ArgumentOutOfRangeException(nameof(index));
        return Anchor + Sample(index) + new Box(-6, -6, 12, 12);
    }

    internal bool TouchesBlade(Box other)
    {
        for (int i = 2; i >= 0; i--)
            if (Part(i).RoundOriginToFloor().IsOverlaping(other.RoundOriginToFloor()))
                return true;
        return false;
    }

    internal ChopZone Zone(Box other)
    {
        // $8649 scans the damageable hub before the reflecting/contact blade.
        for (int i = 6; i >= 3; i--)
            if (Part(i).RoundOriginToFloor().IsOverlaping(other.RoundOriginToFloor()))
                return ChopZone.Hub;
        return TouchesBlade(other) ? ChopZone.Blade : ChopZone.None;
    }
}
