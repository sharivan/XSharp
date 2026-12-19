namespace XSharp.Bosses.X2;

/// <summary>
/// X2 USA $07:C09D. Run the body and its linked barrier on their respective host turns.
/// Positions are unsigned 16.8 and stored velocities are signed 8.8, positive upward.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class BubbleCrabControl
{
    public enum Phase { Entry, Waiting, Drop, Landing, Challenge, Delay, Fill, Battle, Defeat, Removed }
    public enum Action : byte
    {
        Decide, WalkCenter = 2, WalkLeft = 4, WalkRight = 6, JumpCenter = 8, JumpVertical = 10,
        JumpLeft = 12, JumpRight = 14, Guard = 16, GuardJump = 18, Hurt = 20, Special = 22, RaiseBarrier = 24
    }
    public enum Special : byte { Choose, Shot = 2, LongDash = 4, ShortDash = 6, Summon = 8 }
    public enum BarrierMode : byte { Hidden, Rest = 2, Land = 4, Rise = 6, Fall = 8, Form = 10, Burst = 12 }
    public enum Event
    {
        LockPlayer, StageEntry, ReleasePlayer, InitializeBarrier, EntryEffect, LandingEffect,
        ChallengeCue, HealthCue, GuardCue, ShotCue, BarrierCue, HitCue, StartDefeat,
        FinishStage, FinishRematch, ClearSummons, CancelClear, SummonEffect
    }

    public readonly record struct Input(ushort CameraX, ushort CameraY, ushort PlayerX, ushort Waterline,
        byte Frame, bool Waiting = false, bool PlayerAlive = true, bool ShotDetached = false,
        byte ActiveSummons = 0, bool DefeatComplete = false);
    public readonly record struct Terrain(int X, int Y, byte Contacts);
    public readonly record struct Hit(byte HealthAfter, bool FaceRight, byte Weapon);
    public readonly record struct Receiver(int X, int Y, bool Barrier, bool Expanded, bool Right,
        byte Health, byte Resistance, byte Damage);

    /// <summary>All allocation, sound, collision and shared scene work stays outside this controller.</summary>
    public interface IHost
    {
        byte NextRandom();
        Terrain Resolve(int previousX, int previousY, int movedX, int movedY, short upward, bool right);
        bool TouchPlayer(Receiver receiver);
        Hit? ReceiveWeapon(Receiver receiver);
        void Notify(Event signal);
        bool TryLinkedShot();
        void RequestSpreadShot(short horizontal, short upward);
        void RequestSummon(byte pattern, byte index);
    }

    public Phase State { get; private set; }
    public Action Current { get; private set; }
    public Special Attack { get; private set; }
    public int Substate { get; private set; }
    public int Timer { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte Gravity { get; private set; }
    public byte Health { get; private set; }
    public bool Right { get; private set; }
    public bool Expanded { get; private set; }
    public byte HitTimer { get; private set; }
    public byte Contacts { get; private set; }
    public bool BodyProtected { get; private set; }
    public bool BarrierActive { get; private set; }
    public bool BarrierEffect { get; private set; }
    public BarrierMode Barrier { get; private set; }
    public byte BarrierHealth { get; private set; }
    public byte Animation { get; private set; }
    public byte Remaining { get; private set; }
    public byte Frame => Scripts[Animation][pose].Frame;
    public bool Marker => pose == Scripts[Animation].Length - 1;
    public bool Rematch { get; private set; }
    private bool stageCleared, airborne, touched;
    private byte lastWeapon, pattern;
    private int pose, left, barrierTimer;

    public static BubbleCrabControl Start(bool rematch = false, bool cleared = false, bool right = false,
        byte fractionX = 0, byte fractionY = 0) =>
        new() { Rematch = rematch, stageCleared = cleared, Right = right, X = fractionX, Y = fractionY };

    // $2F:A099 -> $2F:E045. Only used program timing and pose indices. All final
    // entries carry the end marker. Program 14 also has an earlier activation marker.
    private readonly record struct Pose(byte Duration, byte Frame);
    private static readonly Dictionary<byte, Pose[]> Scripts = new()
    {
        [0] = [new(16, 0)],
        [1] = [new(4, 1), new(4, 2), new(4, 3), new(4, 4)],
        [2] = [new(2, 10), new(2, 11), new(2, 12)],
        [3] = [new(2, 0), new(2, 10), new(2, 11), new(2, 12), new(2, 10), new(2, 11), new(2, 12),
            new(2, 10), new(2, 11), new(2, 12), new(10, 10), new(6, 0), new(12, 8), new(6, 9),
            new(12, 7), new(5, 0), new(4, 5), new(5, 6), new(36, 5), new(1, 5)],
        [4] = [new(16, 0), new(6, 10), new(1, 10)],
        [5] = [new(16, 13)],
        [6] = [new(16, 14)],
        [7] = [new(3, 10), new(4, 5), new(3, 6), new(15, 5), new(1, 5)],
        [8] = [new(2, 13), new(2, 15), new(2, 16)],
        [9] = [new(2, 17), new(2, 18), new(2, 14)],
        [10] = [new(16, 0), new(8, 8), new(4, 9), new(5, 7), new(4, 21), new(3, 7),
            new(5, 19), new(31, 20), new(1, 20)],
        [11] = [new(7, 20), new(7, 22)],
        [12] = [new(9, 20), new(9, 19), new(11, 7), new(3, 9), new(15, 0), new(1, 0)],
        [14] = [new(8, 10), new(7, 23), new(31, 24), new(1, 24)],
        [15] = [new(16, 0), new(5, 9), new(8, 23), new(9, 24), new(14, 6), new(8, 5), new(13, 6), new(1, 6)],
        [17] = [new(8, 25), new(9, 26), new(1, 26)],
        [18] = [new(9, 5), new(5, 6)],
        [26] = [new(6, 61), new(8, 62), new(1, 62)]
    };

    private void Select(byte script)
    {
        Animation = script;
        pose = 0;
        Remaining = Scripts[script][0].Duration;
    }

    private void Animate()
    {
        if (--Remaining != 0)
            return;
        if (!Marker)
            pose++;
        else if (Animation is 1 or 2 or 8 or 9 or 11 or 18)
            pose = 0;
        Remaining = Scripts[Animation][pose].Duration;
    }

    private void Move(IHost host, bool gravity = true, bool ascending = false)
    {
        if (gravity)
            Upward = unchecked((short) (Upward - Gravity));
        int movedX = (X + Horizontal) & 0xFFFFFF, movedY = (Y - Upward) & 0xFFFFFF;
        // $07:C5BF skips terrain on the first negative ascent velocity.
        if (ascending && Upward < 0)
        {
            X = movedX;
            Y = movedY;
            return;
        }
        var result = host.Resolve(X, Y, movedX, movedY, Upward, Right);
        X = result.X & 0xFFFFFF;
        Y = result.Y & 0xFFFFFF;
        Contacts = result.Contacts;
    }

    public void Advance(Input input, IHost host)
    {
        switch (State)
        {
            case Phase.Entry:
                if (!Rematch && stageCleared)
                {
                    Finish(host);
                    return;
                }
                State = Phase.Waiting;
                host.Notify(Event.LockPlayer);
                if (!Rematch)
                    host.Notify(Event.StageEntry);
                return;
            case Phase.Waiting:
                if (input.Waiting)
                    return;
                X |= ((input.CameraX & 0x1F00) + 208) << 8;
                Y |= ((input.CameraY & 0x1F00) + (Rematch ? 64 : 0)) << 8;
                Gravity = 96;
                Timer = 20;
                Select(6);
                State = Phase.Drop;
                host.Notify(Event.InitializeBarrier);
                host.Notify(Event.EntryEffect);
                return;
            case Phase.Drop:
                Move(host);
                if ((Contacts & 4) != 0 && Timer == 0)
                {
                    Upward = 0;
                    Select(7);
                    State = Phase.Landing;
                }
                if (Timer > 0)
                    Timer--;
                break;
            case Phase.Landing:
                if (Marker)
                {
                    State = Phase.Challenge;
                    Select(3);
                }
                break;
            case Phase.Challenge:
                if (Marker)
                {
                    State = Phase.Delay;
                    Timer = 80;
                    host.Notify(Event.ChallengeCue);
                    host.Notify(Event.LandingEffect);
                }
                break;
            case Phase.Delay:
                if (--Timer == 0)
                {
                    State = Phase.Fill;
                    Timer = 2;
                }
                break;
            case Phase.Fill:
                if (--Timer != 0)
                    return;
                Timer = 2;
                if (Health != 32)
                {
                    Health++;
                    host.Notify(Event.HealthCue);
                    return;
                }
                State = Phase.Battle;
                left = (input.CameraX + 16) & 0xFFFF;
                host.Notify(Event.ReleasePlayer);
                Select(0);
                return;
            case Phase.Battle:
                Battle(input, host);
                return;
            case Phase.Defeat:
                if (input.DefeatComplete)
                    Finish(host);
                else
                    Animate();
                return;
            case Phase.Removed:
                return;
        }
        Animate();
    }

    private void Finish(IHost host)
    {
        State = Phase.Removed;
        host.Notify(Rematch ? Event.FinishRematch : Event.FinishStage);
    }

    private void SetAction(Action action)
    {
        Current = action;
        Attack = Special.Choose;
        Substate = 0;
    }

    private void Battle(Input input, IHost host)
    {
        if (!input.PlayerAlive)
            BodyProtected = true;
        switch (Current)
        {
            case Action.Decide:
                SetAction(ChooseAction((X >> 8) - left, host.NextRandom()));
                break;
            case Action.WalkCenter:
            case Action.WalkLeft:
            case Action.WalkRight:
                Walk(host);
                break;
            case Action.Guard:
                Guard(input, host);
                break;
            case Action.Hurt:
                Hurt(host);
                break;
            case Action.Special:
                SpecialAttack(input, host);
                break;
            case Action.RaiseBarrier:
                RaiseBarrier(host);
                break;
            default:
                Jump(input, host);
                break;
        }
        // $07:C2A8 samples water after this update's movement.
        Gravity = unchecked((short) (input.Waterline - (Y >> 8))) < 0 ? (byte) 48 : (byte) 96;
        int distance = System.Math.Abs((int) unchecked((short) (input.PlayerX - (X >> 8))));
        if (input.PlayerAlive && distance < 24 &&
            ((byte) Current < 8 || Current == Action.Special || ((byte) Current < 16 && Substate is 2 or 8)))
            SetAction(Action.Guard);

        var receiver = new Receiver(X, Y, false, Expanded, Right, Health, (byte) (HitTimer == 0 ? 8 : 5), 3);
        if (host.TouchPlayer(receiver))
            touched = true;
        if (!BodyProtected && host.ReceiveWeapon(receiver) is Hit hit)
        {
            lastWeapon = hit.Weapon;
            Right = hit.FaceRight;
            Health = hit.HealthAfter;
            host.Notify(Event.HitCue);
            if (Health == 0)
            {
                State = Phase.Defeat;
                host.Notify(Event.StartDefeat);
                Select((byte) (airborne ? 26 : 17));
                return;
            }
            HitTimer = 60;
            SetAction(Action.Hurt);
        }
        if (HitTimer != 0)
            HitTimer--;
    }

    // $07:C38D and $06:C658. $08:CB42 restores the caller's carry. At the right
    // edge the low nibble plus that carry can select the first inner-table entry.
    public static Action ChooseAction(int offset, byte draw)
    {
        int dx = offset & 0xFFFF;
        bool before = unchecked((short) (dx - 32)) < 0;
        bool inner = !before && unchecked((short) (dx - 192)) < 0;
        int index = (inner ? 16 : 0) + (draw & 15) + (dx >= (before ? 32 : 192) ? 1 : 0);
        return index switch
        {
            <= 2 => Action.WalkCenter,
            <= 5 => Action.JumpCenter,
            <= 7 => Action.WalkLeft,
            <= 15 => Action.Special,
            <= 17 => Action.WalkRight,
            <= 19 => Action.WalkLeft,
            <= 21 => Action.JumpRight,
            <= 23 => Action.JumpLeft,
            24 => Action.JumpVertical,
            _ => Action.Special
        };
    }

    private void Walk(IHost host)
    {
        int center = (left + 112) & 0xFFFF;
        if (Substate == 0)
        {
            Right = Current == Action.WalkRight ||
                Current == Action.WalkCenter && unchecked((short) (center - (X >> 8))) >= 0;
            StartWalk(64, 256);
        }
        ContinueWalk(host, center);
    }

    private void StartWalk(int duration, int speed)
    {
        airborne = Expanded = false;
        Horizontal = (short) (Right ? speed : -speed);
        Upward = 0;
        Select(1);
        Timer = duration;
        Substate = 2;
        BarrierEffect = true;
    }

    private void ContinueWalk(IHost host, int? stopX)
    {
        if (--Timer != 0)
            Move(host, false);
        if (Timer == 0 || (Contacts & 3) != 0 || (X >> 8) == stopX)
        {
            SetAction(Action.Decide);
            BarrierEffect = false;
        }
        Animate();
    }

    private void Jump(Input input, IHost host)
    {
        bool guard = Current == Action.GuardJump;
        if (Substate == 0)
        {
            airborne = true;
            Expanded = guard;
            if (Current is Action.JumpCenter or Action.JumpLeft or Action.JumpRight)
            {
                Right = Current == Action.JumpRight ||
                    Current == Action.JumpCenter && unchecked((short) (left + 96 - (X >> 8))) >= 0;
                Horizontal = (short) (Right ? 512 : -512);
            }
            else
                Horizontal = 0;
            Upward = 0x630;
            Substate = 2;
            Select(4);
        }
        bool playCue = guard && Substate != 8 && (input.Frame & 1) == 0;
        switch (Substate)
        {
            case 2:
                if (guard || Marker)
                {
                    Select((byte) (guard ? 8 : 5));
                    Substate = 4;
                    if (!guard)
                        Command(BarrierMode.Rise);
                }
                break;
            case 4:
                Move(host, ascending: true);
                if (Upward < 0 || (Contacts & 8) != 0)
                    Upward = 0;
                else if ((Contacts & 3) != 0)
                    Horizontal = 0;
                else
                    break;
                Expanded = false;
                Select((byte) (guard ? 9 : 6));
                Substate = 6;
                if (!guard)
                    Command(BarrierMode.Fall);
                break;
            case 6:
                Move(host);
                if ((Contacts & 4) != 0)
                {
                    Upward = 0;
                    Select(7);
                    Substate = 8;
                    BarrierEffect = true;
                    Command(BarrierMode.Land);
                }
                if ((Contacts & 3) != 0)
                    Horizontal = 0;
                break;
            case 8:
                if (Marker)
                {
                    Command(BarrierMode.Hidden);
                    BarrierEffect = false;
                    SetAction(Action.Decide);
                }
                break;
        }
        Animate();
        if (playCue)
            host.Notify(Event.GuardCue);
    }

    private void Guard(Input input, IHost host)
    {
        if (Substate == 0)
        {
            airborne = touched = false;
            Expanded = true;
            Timer = 30;
            Substate = 4;
            Select(2);
            Command(BarrierMode.Burst);
        }
        else
        {
            if (--Timer == 0)
                SetAction(touched ? Action.Decide : Action.GuardJump);
            if (Current != Action.Decide && (input.Frame & 1) == 0)
                host.Notify(Event.GuardCue);
        }
        Animate();
    }

    private void Hurt(IHost host)
    {
        if (Substate == 0)
        {
            Substate = 2;
            Horizontal = (short) (Right ? -256 : 256);
            Upward = 0x221;
            Expanded = false;
            Select((byte) (airborne ? 26 : 17));
        }
        if (Substate == 2)
        {
            Move(host);
            if ((Contacts & 4) != 0)
            {
                Upward = 0;
                Substate = 4;
            }
            else if ((Contacts & 3) != 0)
                Horizontal = 0;
        }
        else if (Marker)
        {
            if (lastWeapon == 10)
                BeginSpecial(Special.LongDash);
            else
                SetAction(Action.Decide);
        }
        Animate();
    }

    private void BeginSpecial(Special attack)
    {
        SetAction(Action.Special);
        Attack = attack;
    }

    private void SpecialAttack(Input input, IHost host)
    {
        switch (Attack)
        {
            case Special.Choose:
                int roll = host.NextRandom() & 15;
                Attack = roll switch
                {
                    <= 2 => Special.Shot,
                    <= 7 => Special.LongDash,
                    8 or 9 or 12 or 13 => Special.ShortDash,
                    _ => Special.Summon
                };
                if (!BarrierActive)
                    SetAction(Action.RaiseBarrier);
                return;
            case Special.Shot:
                LinkedShot(input, host);
                return;
            case Special.LongDash:
            case Special.ShortDash:
                if (Substate == 0)
                {
                    Right = unchecked((short) (input.PlayerX - (X >> 8))) >= 0;
                    StartWalk(Attack == Special.LongDash ? 32 : 21, 768);
                }
                ContinueWalk(host, null);
                return;
            case Special.Summon:
                Summon(input, host);
                return;
        }
    }

    private void LinkedShot(Input input, IHost host)
    {
        if (Substate == 0)
        {
            Substate = 2;
            Right = unchecked((short) ((X >> 8) - input.PlayerX)) < 0;
            Select(10);
        }
        if (Substate == 2 && Marker)
        {
            Substate = 4;
            Select(11);
            if (host.TryLinkedShot())
                host.Notify(Event.ShotCue);
            else
                EndShot();
        }
        else if (Substate == 4 && input.ShotDetached)
            EndShot();
        else if (Substate == 6 && Marker)
            SetAction(Action.Decide);
        Animate();
    }

    private void EndShot()
    {
        Select(12);
        Substate = 6;
    }

    private void Summon(Input input, IHost host)
    {
        if (Substate == 0)
        {
            if (input.ActiveSummons >= 3)
            {
                BeginSpecial(Special.Shot);
                return;
            }
            Select(15);
            Substate = Health < 8 ? 10 : 2;
            if (Substate == 10)
                host.Notify(Event.ClearSummons);
        }
        switch (Substate)
        {
            case 2 when Marker:
                host.Notify(Event.ClearSummons);
                if (input.ActiveSummons == 0)
                {
                    host.Notify(Event.CancelClear);
                    Substate = 4;
                    pattern = (byte) (host.NextRandom() & 3);
                    Timer = 0;
                }
                break;
            case 4 when (input.Frame & 15) == 0:
                host.Notify(Event.SummonEffect);
                host.RequestSummon(pattern, (byte) Timer);
                if (++Timer == 3)
                    FinishVolley(6);
                break;
            case 10 when Marker:
                // $07:C989 attempts five allocations, even though the source has a sixth vector.
                host.RequestSpreadShot(-672, 320);
                host.RequestSpreadShot(-448, 608);
                host.RequestSpreadShot(-160, 744);
                host.RequestSpreadShot(160, 744);
                host.RequestSpreadShot(448, 608);
                FinishVolley(12);
                break;
            case 6:
            case 12:
                // $07:C963 and C9DD branch to the same instruction as fallthrough.
                Timer--;
                SetAction(Action.Decide);
                break;
        }
        Animate();
    }

    private void FinishVolley(int step)
    {
        Timer = 60;
        Select(18);
        Substate = step;
    }

    private void RaiseBarrier(IHost host)
    {
        if (Substate == 0)
        {
            Substate = 2;
            Select(14);
        }
        if (Substate == 2 && pose == 2)
        {
            Substate = 4;
            BodyProtected = BarrierActive = BarrierEffect = true;
            Command(BarrierMode.Form);
            host.Notify(Event.BarrierCue);
        }
        else if (Substate == 4 && Marker)
        {
            BarrierEffect = false;
            SetAction(Action.Decide);
        }
        Animate();
    }

    private void Command(BarrierMode mode)
    {
        if (!BarrierActive || Barrier == BarrierMode.Burst && barrierTimer > 0)
            return;
        Barrier = mode;
        barrierTimer = 0;
    }

    /// <summary>Role 2 follows the body's integer origin. The host chooses its dispatch order.</summary>
    public void AdvanceBarrier(IHost host)
    {
        if (!BarrierActive)
            return;
        var receiver = new Receiver(X & 0xFFFF00, Y & 0xFFFF00, true, false, Right, BarrierHealth, 11, 2);
        if (BarrierHealth > 0)
        {
            host.TouchPlayer(receiver);
            if (host.ReceiveWeapon(receiver) is Hit hit)
            {
                BarrierHealth = hit.HealthAfter;
                if (BarrierHealth == 0)
                    Command(BarrierMode.Burst);
            }
        }
        if (Barrier == BarrierMode.Form)
        {
            if (barrierTimer == 0)
            {
                barrierTimer = 46;
                BarrierHealth = 35;
                BodyProtected = true;
            }
            if (--barrierTimer == 1)
                Command(BarrierMode.Hidden);
        }
        else if (Barrier == BarrierMode.Burst)
        {
            if (barrierTimer == 0)
                barrierTimer = 2;
            barrierTimer += 4;
            if (barrierTimer >= 48)
            {
                Barrier = BarrierMode.Hidden;
                BarrierActive = BodyProtected = false;
                barrierTimer = 0;
            }
        }
    }
}
