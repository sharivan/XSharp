using StateId = XSharp.Bosses.X1.ArmoredArmadilloState;

namespace XSharp.Bosses.X1;

public enum ArmoredArmadilloState : byte
{
    Admission, Delay, Drop, Rebound, Settle, Fill, Ready,
    Jump, Curl, BallDrop, BallRebound, Roll, Ricochet, Open, Land,
    WaitStart, Wait, WaitGuard, VolleyStart, Volley, VolleyGuard,
    CounterStart, Counter, CounterRecovery, HurtStart, ShockStart,
    HurtFall, HurtSlide, ShockFall, ShockHold, ShockSlide, Defeated, Retired
}

[Flags]
public enum ArmoredArmadilloContacts : byte
{
    None = 0, Wall = 1, Floor = 2, Ceiling = 4
}

public enum ArmoredArmadilloWeapon : byte
{
    None, Buster, ElectricSpark, ChargedElectricSpark, Other, Piercing
}

// Supply the first eligible unclaimed player projectile in slot order, using its mirrored hit center.
public readonly record struct ArmoredArmadilloThreat(int DeltaX, int DeltaY)
{
    public bool InRange => DeltaX is > -80 and < 80 && DeltaY is > -36 and < 36;
}

/// <summary>Integer pixel positions. Contacts are the resolved flags at the current branch.
/// GuardRoll and DecisionRoll are separate low-nibble samples. The caller handles pool reservations.</summary>
public readonly record struct ArmoredArmadilloInput(
    int X, int Y, int PlayerX,
    ArmoredArmadilloContacts Contacts = ArmoredArmadilloContacts.None,
    bool OddGameplayTick = false, bool ClearedStage = false, bool Refight = false,
    ArmoredArmadilloThreat? Threat = null, byte GuardRoll = 0, byte DecisionRoll = 0,
    ArmoredArmadilloWeapon Weapon = ArmoredArmadilloWeapon.None, int OtherDamage = 0,
    bool HitFromRight = false, int FreeShotSlots = 8)
{
    internal IArmadilloFrame Frame { get; init; }
    internal int Decide() => (Frame?.Draw() ?? DecisionRoll) & 15;
    internal ArmoredArmadilloContacts Move(in ArmoredArmadilloResult step) => Frame?.Move(step) ?? Contacts;
}

// Per-update services. Roll impacts consume debris RNG before the decision,
// while floor contacts in a ricochet consume the decision first.
internal interface IArmadilloFrame
{
    byte Draw();
    ArmoredArmadilloContacts Move(in ArmoredArmadilloResult step);
    void ImpactCue();
    void Impact(int dx, int dy);
    void Shake(bool vertical, byte ticks);
    ArmoredArmadilloInput CheckWeapons(in ArmoredArmadilloInput input, in ArmoredArmadilloResult step);
}

/// <summary>Position uses 1/256 pixels with screen Y down. Stored velocity uses positive Y up.</summary>
public readonly record struct ArmoredArmadilloShot(int X, int Y, int VelocityX, int VelocityY, bool Radial)
{
    public int Damage => Radial ? 6 : 4;
    public int Selector => Radial ? 3 : 2;

    // $83:B9AD runs on the initialization update as well. Supply the post-motion contact result.
    public ArmoredArmadilloShot? Advance(int cameraX, int cameraY, bool hitTarget)
    {
        var next = this with { X = X + VelocityX, Y = Y - VelocityY };
        int x = (next.X >> 8) - cameraX, y = (next.Y >> 8) - cameraY;
        return hitTarget || x is < -32 or >= 288 || y is < -16 or >= 240 ? null : next;
    }
}

public struct ArmoredArmadilloResult
{
    public int MoveX { get; internal set; }
    public int MoveY { get; internal set; }
    public bool ProbeTerrain { get; internal set; }
    public bool UsedDecisionRoll { get; internal set; }
    public bool ClaimedThreat { get; internal set; }
    public bool Reflected { get; internal set; }
    public bool ShedArmor { get; internal set; }
    public bool Fired { get; internal set; }
    public bool Radial { get; internal set; }
    public int ShotCount { get; internal set; }
    internal int LaunchX, LaunchY, Facing;

    public readonly ArmoredArmadilloShot Shot(int index)
    {
        if ((uint) index >= (uint) ShotCount)
            throw new ArgumentOutOfRangeException(nameof(index));

        // $83:B7D7 attempts directions 8 down to 1. A partial allocation retains that order.
        const int diagonal = 0x169 * 4;
        var (vx, vy) = index switch
        {
            _ when !Radial => (Facing * 0x300, 0),
            0 => (-diagonal, diagonal),
            1 => (-0x800, 0),
            2 => (-diagonal, -diagonal),
            3 => (0, -0x800),
            4 => (diagonal, -diagonal),
            5 => (0x800, 0),
            6 => (diagonal, diagonal),
            _ => (0, 0x800)
        };
        return new(LaunchX << 8, LaunchY << 8, vx, vy, Radial);
    }
}

/// <summary>X1 USA event 14, $83:B144. One Step per admitted gameplay update.
/// The host applies signed 8.8 movement (positive Y up) and owns world collision and allocation.</summary>
[XSharp.Serialization.Serializable]
public sealed class ArmoredArmadilloControl
{
    public ArmoredArmadilloState State { get; private set; }
    public int Health { get; private set; }
    public int Facing { get; private set; } = -1;
    public int VelocityX { get; private set; }
    public int VelocityY { get; private set; }
    public int Selector { get; private set; }
    // AI marker progress only. The renderer's independent frame clock is outside this controller.
    public int PoseAge { get; private set; }
    public bool Ball { get; private set; }
    public bool ArmorLost { get; private set; }
    public int Delay { get; private set; }
    public int GuardTicks { get; private set; }
    public int Invulnerability { get; private set; }
    public int ShotsLeft { get; private set; }
    public bool Guarding => State is StateId.WaitGuard or StateId.VolleyGuard;
    public bool Deflects => Guarding || !ArmorLost && (Ball || State is StateId.CounterStart or StateId.Counter);
    public bool RoundBounds { get; private set; }
    private bool lastWasVolley, repeated, reboundPose;
    private int pushTicks;

    // All state is scalar. The snapshot has no dependency on the host, graphics or an RNG instance.
    public ArmoredArmadilloControl Snapshot() => (ArmoredArmadilloControl) MemberwiseClone();

    public ArmoredArmadilloResult Step(in ArmoredArmadilloInput input)
    {
        ArmoredArmadilloResult output = default;
        if (State is StateId.Retired or StateId.Defeated)
            return output;
        if ((byte) State < (byte) StateId.Jump)
        {
            EnterRoom(input, ref output);
            return output;
        }

        switch (State)
        {
            case StateId.Jump or StateId.Curl or StateId.BallDrop or StateId.BallRebound or
                StateId.Roll or StateId.Ricochet or StateId.Open or StateId.Land:
                Roll(input, ref output);
                break;
            case StateId.WaitStart:
                Delay = 30;
                Pose(7, 0);
                State = StateId.Wait;
                break;
            case StateId.Wait:
                Face(input);
                if (!TryGuard(input, false, ref output) && (Delay == 0 || --Delay == 0))
                    Decide(input, ref output);
                break;
            case StateId.VolleyStart:
                output.UsedDecisionRoll = true;
                int roll = input.Decide();
                ShotsLeft = roll == 15 ? 5 : (roll & 3) switch { 1 => 5, 3 => 3, _ => 4 };
                Pose(12, 5);
                State = StateId.Volley;
                break;
            case StateId.Volley:
                // Selectors 12/5 mark fire after 24 ticks, the turn after 28, then loop after 40.
                PoseAge = (PoseAge + 1) % 40;
                if (PoseAge == 24)
                {
                    ShotsLeft--;
                    Fire(input, false, ref output);
                }
                else if (PoseAge == 28)
                {
                    Face(input);
                    if (ShotsLeft == 0)
                        State = StateId.WaitStart;
                }
                TryGuard(input, true, ref output);
                break;
            case StateId.WaitGuard:
            case StateId.VolleyGuard:
                bool volley = State == StateId.VolleyGuard;
                if (volley)
                    Face(input);
                else if (Delay != 0)
                    Delay--;
                Push(ref output);
                if (output.ProbeTerrain) input.Move(output);
                if (--GuardTicks == 0)
                {
                    State = !volley ? StateId.Wait :
                        ShotsLeft == 0 ? StateId.WaitStart : StateId.Volley;
                    if (State == StateId.Volley)
                        Pose(12, 5);
                    else
                        Pose(7, 0);
                }
                break;
            case StateId.CounterStart:
                Pose(14);
                ShotsLeft = 0;
                State = StateId.Counter;
                break;
            case StateId.Counter:
                Push(ref output);
                if (output.ProbeTerrain) input.Move(output);
                if (++PoseAge == 108)
                {
                    Fire(input, true, ref output);
                    Delay = 30;
                    State = StateId.CounterRecovery;
                }
                break;
            case StateId.CounterRecovery:
                if (--Delay == 0)
                {
                    Pose(7, 0);
                    State = StateId.WaitStart;
                }
                break;
            default:
                React(input, ref output);
                break;
        }

        // $83:B30D decrements immunity before the weapon collision, even on an attack transition.
        if (Invulnerability != 0)
            Invulnerability--;
        Hit(input.Frame?.CheckWeapons(input, output) ?? input, ref output);
        return output;
    }

    private void EnterRoom(in ArmoredArmadilloInput input, ref ArmoredArmadilloResult output)
    {
        switch (State)
        {
            case StateId.Admission:
                if (input.ClearedStage && !input.Refight)
                {
                    State = StateId.Retired;
                    return;
                }
                Delay = 60;
                State = StateId.Delay;
                goto case StateId.Delay;
            case StateId.Delay:
                if (--Delay == 0)
                {
                    Pose(0, ball: true);
                    RoundBounds = true;
                    State = StateId.Drop;
                }
                break;
            case StateId.Drop:
                Move(ref output);
                if ((input.Move(output) & ArmoredArmadilloContacts.Floor) != 0)
                {
                    VelocityY = (-VelocityY & 0xFFFF) >> 1;
                    RoundBounds = false;
                    Pose(10);
                    State = StateId.Rebound;
                }
                break;
            case StateId.Rebound:
                if (!reboundPose && ++PoseAge >= 52 && VelocityY < 0)
                {
                    reboundPose = true;
                    Pose(2);
                }
                Move(ref output);
                if ((input.Move(output) & ArmoredArmadilloContacts.Floor) != 0)
                {
                    Pose(11);
                    State = StateId.Settle;
                }
                break;
            case StateId.Settle:
                if (++PoseAge == 25)
                {
                    Pose(21);
                    State = StateId.Fill;
                }
                break;
            case StateId.Fill:
                if (PoseAge < 60)
                    PoseAge++;
                else if (input.OddGameplayTick && ++Health == 32)
                {
                    Delay = 10;
                    Pose(7);
                    State = StateId.Ready;
                }
                break;
            case StateId.Ready:
                if (--Delay == 0)
                    State = StateId.Jump;
                break;
        }
    }

    // $83:B3E4. The rebound handler reads the floor latch without calling the terrain routine.
    private void Roll(in ArmoredArmadilloInput input, ref ArmoredArmadilloResult output)
    {
        switch (State)
        {
            case StateId.Jump:
                Face(input);
                VelocityX = 0;
                VelocityY = 0x506;
                Pose(9, 2);
                State = StateId.Curl;
                break;
            case StateId.Curl:
                Face(input);
                Move(ref output);
                input.Move(output);
                if (++PoseAge == 42)
                {
                    Pose(0, ball: true);
                    RoundBounds = true;
                    State = StateId.BallDrop;
                }
                break;
            case StateId.BallDrop:
                Face(input);
                Move(ref output);
                if ((input.Move(output) & ArmoredArmadilloContacts.Floor) != 0)
                {
                    VelocityY = -VelocityY;
                    State = StateId.BallRebound;
                }
                break;
            case StateId.BallRebound:
                Face(input);
                Move(ref output);
                output.ProbeTerrain = false;
                if ((input.Move(output) & ArmoredArmadilloContacts.Floor) != 0)
                {
                    VelocityX = Facing * 0x600;
                    VelocityY = 0;
                    State = StateId.Roll;
                }
                break;
            case StateId.Roll:
                Move(ref output, horizontalOnly: true);
                if ((input.Move(output) & ArmoredArmadilloContacts.Wall) != 0)
                {
                    // $83:B4C4 consumes the burst draws before $83:B4CD can skip the shake.
                    input.Frame?.ImpactCue();
                    input.Frame?.Impact(Facing * 16, 0);
                    if (Uncurl(input, -System.Math.Sign(VelocityX), ref output))
                        return;
                    input.Frame?.Shake(vertical: false, ticks: 8);
                    VelocityY = 3 * 0x169;
                    VelocityX = VelocityX > 0 ? -VelocityY : VelocityY;
                    State = StateId.Ricochet;
                }
                break;
            case StateId.Ricochet:
                Facing = System.Math.Sign(VelocityX);
                Move(ref output, gravity: false);
                var ricochet = input.Move(output);
                bool floor = (ricochet & ArmoredArmadilloContacts.Floor) != 0;
                if (floor && Uncurl(input, Facing, ref output))
                {
                    // $83:B53A..B541 queues the cue after the floor burst only when opening.
                    input.Frame?.Impact(0, 16);
                    input.Frame?.ImpactCue();
                    return;
                }
                if (floor || (ricochet & ArmoredArmadilloContacts.Ceiling) != 0)
                {
                    input.Frame?.ImpactCue();
                    input.Frame?.Impact(0, floor ? 16 : -16);
                    VelocityY = -VelocityY;
                    input.Frame?.Shake(vertical: true, ticks: 8);
                }
                else if ((ricochet & ArmoredArmadilloContacts.Wall) != 0)
                {
                    input.Frame?.ImpactCue();
                    input.Frame?.Impact(Facing * 16, 0);
                    VelocityX = -VelocityX;
                    input.Frame?.Shake(vertical: false, ticks: 8);
                }
                break;
            case StateId.Open:
                RoundBounds = false;
                Move(ref output);
                var opening = input.Move(output);
                if ((opening & ArmoredArmadilloContacts.Wall) != 0)
                    VelocityX = -VelocityX;
                if ((opening & ArmoredArmadilloContacts.Floor) != 0)
                {
                    Pose(11, 4);
                    State = StateId.Land;
                }
                break;
            case StateId.Land:
                output.ProbeTerrain = true;
                input.Move(output);
                if (++PoseAge == (ArmorLost ? 29 : 25))
                    State = StateId.WaitStart;
                break;
        }
    }

    private bool Uncurl(in ArmoredArmadilloInput input, int direction, ref ArmoredArmadilloResult output)
    {
        output.UsedDecisionRoll = true;
        if ((input.Decide()) >= 6)
            return false;
        VelocityX = direction * 0x100;
        VelocityY = 0x506;
        Pose(10, 3);
        State = StateId.Open;
        return true;
    }

    private void Decide(in ArmoredArmadilloInput input, ref ArmoredArmadilloResult output)
    {
        // $83:B630. The first forced roll counts as a previous choice.
        if (repeated)
        {
            lastWasVolley = !lastWasVolley;
            repeated = false;
        }
        else
        {
            output.UsedDecisionRoll = true;
            int roll = input.Decide();
            bool nextVolley = System.Math.Abs(input.PlayerX - input.X) switch
            {
                < 80 => roll != 5,
                < 128 => roll is not (1 or 4 or 11 or 14),
                _ => roll is not (1 or 2 or 6 or 8 or 11 or 12)
            };
            repeated = lastWasVolley == nextVolley;
            lastWasVolley = nextVolley;
        }
        State = lastWasVolley ? StateId.VolleyStart : StateId.Jump;
    }

    private bool TryGuard(in ArmoredArmadilloInput input, bool volley, ref ArmoredArmadilloResult output)
    {
        if (ArmorLost || input.Threat is not { InRange: true })
            return false;
        output.ClaimedThreat = true;
        if (((input.Frame?.Draw() ?? input.GuardRoll) & 15) < 4)
            return false;
        pushTicks = 0;
        GuardTicks = 30;
        Pose(15);
        State = volley ? StateId.VolleyGuard : StateId.WaitGuard;
        return true;
    }

    private void Push(ref ArmoredArmadilloResult output)
    {
        if (pushTicks == 0)
            return;
        pushTicks--;
        output.MoveX = -Facing * 0x200;
        output.ProbeTerrain = true;
    }

    private void Fire(in ArmoredArmadilloInput input, bool radial, ref ArmoredArmadilloResult output)
    {
        output.Fired = true;
        output.Facing = Facing;
        output.Radial = radial;
        output.ShotCount = System.Math.Clamp(input.FreeShotSlots, 0, radial ? 8 : 1);
        output.LaunchX = input.X + (radial ? 0 : Facing * 15);
        output.LaunchY = input.Y - (radial ? 0 : 14);
    }

    private void Hit(in ArmoredArmadilloInput input, ref ArmoredArmadilloResult output)
    {
        if (input.Weapon == ArmoredArmadilloWeapon.None)
            return;
        if (Deflects && input.Weapon != ArmoredArmadilloWeapon.Piercing)
        {
            output.Reflected = true;
            pushTicks = (pushTicks + 2) & 255;
            GuardTicks = 1;
            if (Guarding && input.Weapon == ArmoredArmadilloWeapon.Buster)
                State = StateId.CounterStart;
            return;
        }
        if (Invulnerability != 0)
            return;

        int damage = input.Weapon switch
        {
            ArmoredArmadilloWeapon.Buster => 1,
            ArmoredArmadilloWeapon.ElectricSpark => 3,
            ArmoredArmadilloWeapon.ChargedElectricSpark => 6,
            _ => input.OtherDamage
        };
        if (damage <= 0)
            return;
        Health = System.Math.Max(0, Health - damage);
        Invulnerability = 60;
        if (Health == 0)
        {
            Pose(22, 6);
            State = StateId.Defeated;
            return;
        }
        // The launch and closed-ball phases keep their attack even when damage gets through.
        if (State is StateId.Jump or StateId.Curl or StateId.BallDrop or StateId.BallRebound or StateId.Roll or StateId.Ricochet)
            return;
        Facing = input.HitFromRight ? 1 : -1;
        bool shock = !ArmorLost && input.Weapon is
            ArmoredArmadilloWeapon.ElectricSpark or ArmoredArmadilloWeapon.ChargedElectricSpark;
        State = shock ? StateId.ShockStart : StateId.HurtStart;
        if (shock)
            Invulnerability = 180;
    }

    private void React(in ArmoredArmadilloInput input, ref ArmoredArmadilloResult output)
    {
        switch (State)
        {
            case StateId.HurtStart:
            case StateId.ShockStart:
                bool shock = State == StateId.ShockStart;
                if (shock)
                    Pose(13);
                else
                    Pose(22, 6);
                Delay = shock ? 90 : 20;
                VelocityX = -Facing * 0x100;
                VelocityY = 0x100;
                RoundBounds = false;
                State = shock ? StateId.ShockFall : StateId.HurtFall;
                break;
            case StateId.HurtFall:
            case StateId.ShockFall:
                Move(ref output);
                if ((input.Move(output) & ArmoredArmadilloContacts.Floor) != 0)
                    State = State == StateId.ShockFall ?
                        StateId.ShockHold : StateId.HurtSlide;
                if (Delay != 0)
                    Delay--;
                break;
            case StateId.ShockHold:
                if (Delay == 0)
                {
                    State = StateId.ShockSlide;
                    Delay = 20;
                }
                Delay--;
                break;
            case StateId.ShockSlide:
            case StateId.HurtSlide:
                Move(ref output, horizontalOnly: true);
                input.Move(output);
                if (Delay != 0)
                {
                    Delay--;
                    return;
                }
                if (State == StateId.ShockSlide)
                {
                    ArmorLost = true;
                    output.ShedArmor = true;
                    Pose(7, 0);
                }
                else if (ShotsLeft != 0)
                {
                    State = StateId.Volley;
                    Pose(12, 5);
                    return;
                }
                State = StateId.WaitStart;
                break;
        }
    }

    private void Face(in ArmoredArmadilloInput input) => Facing = input.PlayerX >= input.X ? 1 : -1;

    private void Pose(int selector, int exposed = -1, bool ball = false)
    {
        Selector = ArmorLost && exposed >= 0 ? exposed : selector;
        PoseAge = 0;
        Ball = ball;
    }

    private void Move(ref ArmoredArmadilloResult output, bool horizontalOnly = false, bool gravity = true)
    {
        if (!horizontalOnly && gravity)
            VelocityY = (short) (VelocityY - 0x40);
        output.MoveX = VelocityX;
        output.MoveY = horizontalOnly ? 0 : VelocityY;
        output.ProbeTerrain = true;
    }
}
