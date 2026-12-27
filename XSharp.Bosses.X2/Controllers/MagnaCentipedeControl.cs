using System;

namespace XSharp.Bosses.X2;

public enum MagnaCentipedeState
{
    Inactive, Arriving, Waiting, Posing, FillingGauge, Idle, Jump, Landing, Flip,
    Volley, TailVolley, Recoil, TailBreak, Grab, Teleport, Defeat, Retired
}

/// <summary>Marker is the current animation byte. Contact flags come from the preceding terrain pass.
/// HitHealth is the result of a resolved hit, with zero denoting defeat.</summary>
public readonly record struct MagnaCentipedeInput(
    int PlayerX = 0, int PlayerY = 0, byte Marker = 0, bool Ground = false, bool Ceiling = false,
    byte? HitHealth = null, byte Weapon = 0, bool OddFrame = false, bool TailVolleyComplete = false,
    bool CaptiveArrived = false, bool Struggle = false, int CameraLeft = 0, int CameraTop = 0,
    bool DefeatComplete = false)
{
    public bool HitFacingRight { get; init; }
}

/// <summary>One update's requests. The host owns allocation, collision, animation scripts and sound.</summary>
public sealed class MagnaCentipedeStep
{
    public bool SetAnimation { get; internal set; }
    public bool AdvanceAnimation { get; internal set; }
    public bool AdvanceAfterSet { get; internal set; }
    public bool Transform { get; internal set; }
    public int TransformScaleX { get; internal set; }
    public int TransformScaleY { get; internal set; }
    public bool SpawnTail { get; internal set; }
    public int ProjectileCount { get; internal set; }
    public int TailPartCount { get; internal set; }
    public bool BreakTail { get; internal set; }
    public bool SpawnPull { get; internal set; }
    public bool SpawnThrow { get; internal set; }
    public bool Capture { get; internal set; }
    public bool PositionCaptive { get; internal set; }
    public bool Release { get; internal set; }
    public bool FillGauge { get; internal set; }
    public bool BeginFight { get; internal set; }
    public bool BeginDefeat { get; internal set; }
    public bool CompleteStage { get; internal set; }
    public bool CompleteRematch { get; internal set; }
    public bool SkipEncounter { get; internal set; }
    public byte? Sound { get; internal set; }
    public bool HitSound { get; internal set; }
}

/// <summary>X2 USA event 34, body role. Positions wrap at 16.8 bits. Positive vertical speed is upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagnaCentipedeControl
{
    public MagnaCentipedeState State { get; private set; }
    public byte Phase { get; private set; }
    public byte Assembly { get; private set; }
    public byte Animation { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public short SpeedX { get; private set; }
    public short Upward { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Inverted { get; private set; }
    public bool Rematch { get; private set; }
    public int Health { get; private set; }
    public int ScaleX { get; private set; }
    public int ScaleY { get; private set; }
    public int Delay { get; private set; }
    public int JumpWait { get; private set; }
    public int AttackWait { get; private set; }
    public int HitWait { get; private set; }
    public int DrainCount { get; private set; }
    public int EscapeTarget { get; private set; }
    public int StruggleCount { get; private set; }
    public int Pulse { get; private set; }
    public bool Captive { get; private set; }
    public bool TailBroken { get; private set; }
    public bool TailHidden { get; private set; }
    public bool WeaponGateClosed => Assembly == 0x42;
    public bool Hidden => State == MagnaCentipedeState.Teleport && Phase == 6;
    public int PullX => (X + (FacingRight ? -24 : 24)) & 0xFFFF;
    public int PullY => (Y + (Inverted ? 43 : -43)) & 0xFFFF;
    private int pulseDelta;

    public MagnaCentipedeStep Begin(int x, int y, int stage, bool defeated)
    {
        Rematch = stage == 12;
        X256 = (x & 0xFFFF) << 8;
        Y256 = (y & 0xFFFF) << 8;
        Phase = Assembly = Animation = 0;
        SpeedX = Upward = 0;
        Health = ScaleX = ScaleY = Delay = JumpWait = AttackWait = HitWait = 0;
        DrainCount = EscapeTarget = StruggleCount = Pulse = pulseDelta = 0;
        FacingRight = Inverted = Captive = TailBroken = TailHidden = false;

        if (defeated && !Rematch)
        {
            State = MagnaCentipedeState.Retired;
            return new() { SkipEncounter = true };
        }

        State = MagnaCentipedeState.Arriving;
        Assembly = 0x42;
        ScaleX = 0x808;
        ScaleY = 0xAD8;
        var step = new MagnaCentipedeStep { SetAnimation = true, Sound = 0x70 };
        Transform(step);
        return step;
    }

    // $04:ACC0..ACCA takes bit 6 from $1F2D, independently of inversion.
    internal void ApplyDefeatDirection(bool right) => FacingRight = right;

    internal void ApplyTerrain(int x256, int y256)
    {
        X256 = x256 & 0xFFFFFF;
        Y256 = y256 & 0xFFFFFF;
    }

    /// <summary>Random bytes are read on demand. Provide a deterministic stream to replay decisions.</summary>
    public MagnaCentipedeStep Advance(MagnaCentipedeInput input, Func<byte>? nextRandom = null,
        Func<(byte Health, byte Weapon)?>? resolveContacts = null)
    {
        var step = new MagnaCentipedeStep();
        switch (State)
        {
            case MagnaCentipedeState.Inactive:
            case MagnaCentipedeState.Retired:
                return step;
            case MagnaCentipedeState.Defeat:
                if (input.DefeatComplete)
                {
                    State = MagnaCentipedeState.Retired;
                    step.CompleteStage = !Rematch;
                    step.CompleteRematch = Rematch;
                }
                return step;
            case MagnaCentipedeState.Arriving:
                if (Shrink()) Transform(step);
                else
                {
                    Assembly = 0x3F;
                    step.SpawnTail = true;
                    State = MagnaCentipedeState.Waiting;
                    Delay = 60;
                    Select(0, step);
                }
                return step;
            case MagnaCentipedeState.Waiting:
                if (--Delay == 0)
                {
                    State = MagnaCentipedeState.Posing;
                    Select(8, step);
                }
                return step;
            case MagnaCentipedeState.Posing:
                if ((input.Marker & 0x80) == 0) step.AdvanceAnimation = true;
                else
                {
                    State = MagnaCentipedeState.FillingGauge;
                    Delay = 2;
                    Select(9, step);
                }
                return step;
            case MagnaCentipedeState.FillingGauge:
                if (--Delay == 0)
                {
                    Delay = 2;
                    if (Health == 32)
                    {
                        Enter(MagnaCentipedeState.Idle);
                        JumpWait = 60;
                        AttackWait = 20;
                        step.BeginFight = true;
                        return step;
                    }
                    Health++;
                    step.FillGauge = true;
                    step.Sound = 0x15;
                }
                step.AdvanceAnimation = true;
                return step;
        }

        Combat(input, step, nextRandom);
        // $04:ACAE probes terrain and weapons at the new position, before the hurt timer ticks.
        if (resolveContacts?.Invoke() is { } hit)
            Hit(hit.Health, hit.Weapon, step);
        else if (input.HitHealth is byte health)
        {
            if (health == 0) ApplyDefeatDirection(input.HitFacingRight);
            Hit(health, input.Weapon, step);
        }
        if (State != MagnaCentipedeState.Defeat && HitWait > 0) HitWait--;
        return step;
    }

    private void Combat(MagnaCentipedeInput input, MagnaCentipedeStep step, Func<byte>? nextRandom)
    {
        bool end = (input.Marker & 0x80) != 0;
        bool cue = (input.Marker & 0x40) != 0;
        switch (State)
        {
            case MagnaCentipedeState.Idle:
                if (Phase == 0)
                {
                    Phase = 1;
                    Select(0, step);
                }
                else if (HitWait != 0)
                {
                    Delay = 30;
                    Enter(MagnaCentipedeState.Teleport);
                }
                else if (--JumpWait == 0)
                {
                    JumpWait = 60;
                    bool below = (ushort)input.PlayerY > ((Y & 0xFF00) + 0xB0);
                    Enter(below != Inverted ? MagnaCentipedeState.Flip : MagnaCentipedeState.Jump);
                }
                else if (--AttackWait == 0)
                {
                    AttackWait = 20;
                    Enter(TailBroken ? MagnaCentipedeState.Volley : ChooseAttack(RandomByte(nextRandom)));
                }
                break;

            case MagnaCentipedeState.Jump:
            case MagnaCentipedeState.Flip:
                bool flip = State == MagnaCentipedeState.Flip;
                if (Phase == 0)
                {
                    Phase = 2;
                    Face(input.PlayerX);
                    Select(1, step);
                }
                else if (Phase == 2)
                {
                    if (!end) step.AdvanceAnimation = true;
                    else
                    {
                        Phase = 4;
                        int speed = flip ? 0x200 : AttackWait == 20 ? 0 : 0x400;
                        Launch(FacingRight ? speed : -speed, 0x800);
                        Select(flip ? 5 : 2, step);
                    }
                }
                else if (flip)
                {
                    if (end)
                    {
                        Inverted = !Inverted;
                        Enter(MagnaCentipedeState.Landing);
                    }
                    else
                    {
                        Move(true);
                        step.AdvanceAnimation = true;
                    }
                }
                else
                {
                    Move(true);
                    if (Upward < 0) Enter(MagnaCentipedeState.Landing);
                }
                break;

            case MagnaCentipedeState.Landing:
                if (Phase == 0)
                {
                    Phase = 2;
                    Select(3, step);
                }
                else if (Phase == 2 && (input.Ground || input.Ceiling))
                {
                    Phase = 4;
                    step.Sound = 9;
                    Select(4, step);
                }
                else if (Phase == 4 && end)
                {
                    Face(input.PlayerX);
                    Enter(MagnaCentipedeState.Idle);
                }
                else
                {
                    if (Phase == 2) Move(true);
                    step.AdvanceAnimation = true;
                }
                break;

            case MagnaCentipedeState.Volley:
                if (Phase == 0)
                {
                    Phase = 1;
                    Face(input.PlayerX);
                    Select(6, step);
                }
                else if (end) Enter(MagnaCentipedeState.Idle);
                else
                {
                    if (cue)
                    {
                        step.Sound = 0x7B;
                        step.ProjectileCount = 3;
                    }
                    step.AdvanceAnimation = true;
                }
                break;

            case MagnaCentipedeState.TailVolley:
                if (Phase == 0)
                {
                    Phase = 2;
                    Select(10, step);
                }
                else if (Phase == 6)
                {
                    if (input.TailVolleyComplete)
                    {
                        TailHidden = false;
                        Phase = 8;
                        Select(13, step);
                    }
                    else step.AdvanceAnimation = true;
                }
                else if (!end) step.AdvanceAnimation = true;
                else if (Phase == 8) Enter(MagnaCentipedeState.Idle);
                else
                {
                    Phase += 2;
                    if (Phase == 6)
                    {
                        step.Sound = 0x51;
                        step.TailPartCount = 4;
                        TailHidden = true;
                    }
                    Select(Phase == 4 ? 11 : 12, step);
                }
                break;

            case MagnaCentipedeState.Recoil:
            case MagnaCentipedeState.TailBreak:
                if (Phase == 0)
                {
                    Phase = 2;
                    Face(input.PlayerX);
                    Launch(FacingRight ? -0x100 : 0x100, 0x331);
                    Select(0x12, step);
                }
                else if (State == MagnaCentipedeState.Recoil && end)
                {
                    if (input.OddFrame) JumpWait = 1;
                    else AttackWait = 1;
                    Enter(MagnaCentipedeState.Landing);
                }
                else if (Phase == 4)
                {
                    if (HitWait != 0) break;
                    if (!TailHidden)
                    {
                        step.BreakTail = true;
                        TailHidden = TailBroken = true;
                    }
                    Enter(MagnaCentipedeState.Landing);
                }
                else
                {
                    if (State == MagnaCentipedeState.TailBreak && Upward < 0) Phase = 4;
                    Move(true);
                    step.AdvanceAnimation = true;
                }
                break;

            case MagnaCentipedeState.Grab:
                Grab(input, step, end, cue);
                break;
            case MagnaCentipedeState.Teleport:
                Teleport(input, step, nextRandom);
                break;
        }
    }

    // 86:CED6 has two 16-way rows indexed by the low random nibble.
    private MagnaCentipedeState ChooseAttack(byte random)
    {
        int bit = 1 << (random & 15);
        if (((Health < 16 ? 0x1002 : 0x5052) & bit) != 0) return MagnaCentipedeState.TailVolley;
        if (DrainCount < 4 && ((Health < 16 ? 0xEBDD : 0xA284) & bit) != 0) return MagnaCentipedeState.Grab;
        return MagnaCentipedeState.Volley;
    }

    private void Hit(byte health, byte weapon, MagnaCentipedeStep step)
    {
        Health = health;
        step.HitSound = true; // Both hit paths call $04:B2EB for cue $21.
        if (health == 0)
        {
            Enter(MagnaCentipedeState.Defeat);
            Inverted = false;
            Select(0x12, step);
            step.BeginDefeat = true;
            step.BreakTail = !TailHidden && !TailBroken;
            TailBroken = true;
            return;
        }

        HitWait = 90;
        if (!TailBroken && weapon is 0x1B or 0x20)
        {
            Enter(MagnaCentipedeState.TailBreak);
            HitWait = 120;
            if (Captive)
            {
                Captive = false;
                step.Release = true;
            }
            if (TailHidden) TailBroken = true;
        }
        else if (State is not (MagnaCentipedeState.Grab or MagnaCentipedeState.TailVolley))
            Enter(MagnaCentipedeState.Recoil);
    }

    private void Grab(MagnaCentipedeInput input, MagnaCentipedeStep step, bool end, bool cue)
    {
        switch (Phase)
        {
            case 0:
                Phase = 2;
                Select(14, step);
                break;
            case 2 when end:
                Phase = 12;
                step.Sound = 0x72;
                Select(0x13, step);
                break;
            case 12 when end:
                Phase = 4;
                Delay = 120;
                step.SpawnPull = true;
                Select(16, step);
                break;
            case 4 when input.CaptiveArrived:
                Phase = 6;
                Delay = 60;
                StruggleCount = 0;
                EscapeTarget = 33 - Health;
                Captive = true;
                step.Capture = true;
                break;
            case 4:
                if (--Delay == 0)
                {
                    Phase = 10;
                    Select(15, step);
                    step.AdvanceAfterSet = true;
                }
                step.AdvanceAnimation = true;
                break;
            // The player may have gained immunity or lost capture ownership after the grip.
            case 6 or 8 when !Captive:
                Phase = 10;
                Pulse = 0;
                Select(15, step);
                break;
            case 6:
                if (--Delay == 0)
                {
                    Phase = 8;
                    Delay = 60;
                    Pulse = 0;
                    pulseDelta = 16;
                    DrainCount = System.Math.Min(4, DrainCount + 1);
                    Select(17, step);
                }
                else
                {
                    step.AdvanceAnimation = step.PositionCaptive = true;
                    if (input.Struggle) StruggleCount++;
                    if (StruggleCount >= EscapeTarget)
                    {
                        Phase = 10;
                        Select(15, step);
                        Captive = false;
                        step.Release = true;
                    }
                }
                break;
            case 8:
                if (--Delay == 0)
                {
                    Phase = 14;
                    Pulse = 0;
                    Select(20, step);
                }
                else
                {
                    Pulse += pulseDelta;
                    if (Pulse == 0) pulseDelta = 16;
                    if (Pulse == 112)
                    {
                        pulseDelta = -16;
                        step.Sound = 0x73;
                    }
                    step.AdvanceAnimation = step.PositionCaptive = true;
                }
                break;
            case 14 when end:
                Phase = 10;
                Select(15, step);
                break;
            case 14:
                if (cue) step.SpawnThrow = true;
                step.AdvanceAnimation = step.PositionCaptive = true;
                break;
            case 10 when end:
                Enter(MagnaCentipedeState.Idle);
                break;
            default:
                step.AdvanceAnimation = true;
                break;
        }
    }

    // Role 3 owns release after the throw. The host reports its completion.
    public void NotifyThrowReleased() => Captive = false;

    private void Teleport(MagnaCentipedeInput input, MagnaCentipedeStep step, Func<byte>? nextRandom)
    {
        switch (Phase)
        {
            case 0:
                Phase = 2;
                Assembly = 0x42;
                HitWait = 1;
                ScaleX = ScaleY = 0x100;
                Select(TailBroken ? 1 : 0, step);
                TailHidden = true;
                Transform(step);
                goto case 2;
            case 2:
                if (--Delay == 0)
                {
                    Phase = 4;
                    step.Sound = 0x71;
                }
                break;
            case 4:
                Transform(step);
                ScaleX += 30;
                ScaleY += 42;
                if (ScaleX < 0x800) break;
                Phase = 6;
                X256 = (((input.CameraLeft + 128) << 8) | (X256 & 255)) & 0xFFFFFF;
                Y256 = (((input.CameraTop + 112) << 8) | (Y256 & 255)) & 0xFFFFFF;
                SpeedX = (short)((RandomByte(nextRandom) & 2) == 0 ? 0x400 : -0x400);
                Upward = (short)((RandomByte(nextRandom) & 2) == 0 ? 0x400 : -0x400);
                break;
            case 6:
                if (input.Ground || input.Ceiling)
                {
                    Inverted = !input.Ground;
                    Phase = 8;
                    step.Sound = 0x70;
                }
                else Move(false);
                break;
            case 8:
                if (Shrink()) Transform(step);
                else if ((RandomByte(nextRandom) & 3) == 0)
                {
                    Phase = 0;
                    Delay = 1;
                }
                else
                {
                    Assembly = 0x3F;
                    AttackWait = 1;
                    TailHidden = false;
                    Enter(MagnaCentipedeState.Idle);
                }
                break;
        }
    }

    private void Transform(MagnaCentipedeStep step)
    {
        step.Transform = true;
        step.TransformScaleX = ScaleX;
        step.TransformScaleY = ScaleY;
    }

    private bool Shrink()
    {
        ScaleX -= 60;
        ScaleY -= 84;
        return ScaleX >= 0x100;
    }

    private static byte RandomByte(Func<byte>? nextRandom)
        => (nextRandom ?? throw new InvalidOperationException("Magna Centipede requires a random byte for this decision."))();

    private void Face(int playerX) => FacingRight = (ushort)playerX >= X;

    private void Launch(int vx, int upward)
    {
        SpeedX = (short)vx;
        Upward = (short)(Inverted ? -upward : upward);
    }

    private void Move(bool gravity)
    {
        if (gravity) Upward = unchecked((short)(Upward + (Inverted ? 0x60 : -0x60)));
        X256 = (X256 + SpeedX) & 0xFFFFFF;
        Y256 = (Y256 - Upward) & 0xFFFFFF;
    }

    private void Enter(MagnaCentipedeState state)
    {
        State = state;
        Phase = 0;
    }

    private void Select(int selector, MagnaCentipedeStep step)
    {
        Animation = (byte)selector;
        step.SetAnimation = true;
    }
}
