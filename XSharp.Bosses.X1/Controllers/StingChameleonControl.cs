using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;

namespace XSharp.Bosses.X1;

/// <summary>X1 USA $88:853E. Positions use 256 units per pixel, Y grows down,
/// and the native signed vertical velocity is positive upwards.</summary>
[XSharp.Serialization.Serializable]
internal sealed class StingChameleonControl
{
    internal enum Phase
    {
        Admission, Delay, Hover, Descend, Appear, EntryFall, EntryLand, Pose, Fill, ResumePose, Release,
        Choose, Fall, Land, RainJump, VolleyJump, Hang,
        StartRain, RainWait, Rain, RainRest,
        StartVolley, Volley, VolleyRest,
        StartCloak, CloakWait, Fade, HiddenWait, ChooseRoute,
        Diagonal, RevealForVolley, VolleyWait, PursuitWait, Pursuit, RevealForTongue,
        TongueWait, RevealToFall, EndCloak,
        StartTongue, GroundTongue, AirTongue,
        StartRecoil, Recoil, Recovery, Defeat, Removed
    }

    // Offsets are already mirrored by the caller for the player's current pose.
    internal readonly record struct PlayerBox(int OffsetX, int OffsetY, int RadiusX, int RadiusY);

    // Collision positions, when supplied, are the resolved subpixel coordinates
    // after this tick's movement. Weapon damage is the shared hit service's result.
    internal readonly record struct Input(
        int PlayerX, int PlayerY, int CameraLeft = 0, int CameraTop = 0,
        PlayerBox? Hurtbox = null, bool OddFrame = false, bool Grounded = false,
        bool Blocked = false, int? ResolvedX = null, int? ResolvedY = null,
        byte WeaponDamage = 0, bool BoomerangCutter = false, bool PlayerAlive = true,
        int FreeProjectileSlots = 0, bool AlreadyCleared = false, bool Refight = false,
        bool DefeatComplete = false);

    internal struct Result
    {
        public bool LockPlayer;
        public bool ReleasePlayer;
        public bool BeginDefeat;
        public bool EndRefight;
        public bool BodyContact;
        public int TongueContact;
        public int ShotAttempts;
        public ShotBatch Shots;
    }

    public Phase State { get; private set; }
    public int RawX { get; private set; }
    public int RawY { get; private set; }
    public int X => RawX >> 8;
    public int Y => RawY >> 8;
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte Gravity { get; private set; }
    public byte Script { get; private set; }
    public int ScriptTicks { get; private set; }
    public byte Timer { get; private set; }
    public byte Health { get; private set; }
    public byte HitTimer { get; private set; }
    public bool Hidden { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public byte DistortionPhase { get; private set; }
    public bool UsesSubscreen => State is Phase.Hover or Phase.Descend or Phase.Appear || Hidden;
    public bool Airborne { get; private set; }
    public bool FacingRight { get; private set; }
    public int RepeatCount { get; private set; }
    private int tongueDirection;
    private bool refight;

    public StingChameleonControl() { }

    public StingChameleonControl(int x, int y)
    {
        RawX = x << 8;
        RawY = y << 8;
    }

    private void Select(byte script)
    {
        Script = script;
        ScriptTicks = 0;
    }

    private void Wait(Phase state, byte ticks)
    {
        State = state;
        Timer = ticks;
    }

    private void Move(in Input input, bool gravity, bool resolve = true)
    {
        if (gravity)
            Upward = unchecked((short) (Upward - Gravity));
        RawX = (RawX + Horizontal) & 0xFFFFFF;
        RawY = (RawY - Upward) & 0xFFFFFF;
        if (resolve)
        {
            RawX = input.ResolvedX ?? RawX;
            RawY = input.ResolvedY ?? RawY;
        }
    }

    internal interface IFrame
    {
        Input AfterMotion(in Input input, in Result result, bool checkWeapons);
    }

    public Result Step(Input input, Func<byte> nextRandom, IFrame? frame = null)
    {
        Result result = default;
        if (State == Phase.Removed)
            return result;
        if (State == Phase.Defeat)
        {
            if (input.DefeatComplete)
            {
                State = Phase.Removed;
                result.EndRefight = refight;
            }
            else
                ScriptTicks++;
            return result;
        }
        // $88:85D1 primes the list on the last delay tick. The entrance
        // and cloak dispatchers refresh it even while the palette is
        // stationary. Hidden travel retains the previous phase until a
        // reveal or the volley/tongue hold rebuilds the table.
        if (State == Phase.Delay && Timer == 1 ||
            State is >= Phase.Hover and <= Phase.Release or >= Phase.StartCloak and <= Phase.HiddenWait
                or Phase.RevealForVolley or Phase.VolleyWait or Phase.RevealForTongue or Phase.TongueWait or Phase.RevealToFall)
            DistortionPhase = (byte)((DistortionPhase + 1) & 31);
        if ((int) State < (int) Phase.Choose)
        {
            Enter(input, ref result);
            return result;
        }

        Act(input, nextRandom, ref result);
        // $88:8713 tests the updated cloak byte. $873B clears the old
        // suppression before the weapon scan on the reveal update itself.
        if (frame != null)
            input = frame.AfterMotion(input, result, !Hidden);
        // Only column $1B resolves to $7F in both rows ($86:EFB6 and $86:F02E).
        // $88:874A handles the lethal result before the recovery check at $88:877B.
        bool bypassesRecovery = input.WeaponDamage == 0x7F;
        if (!Hidden && (HitTimer == 0 || bypassesRecovery) && input.PlayerAlive && input.WeaponDamage != 0)
        {
            if (input.WeaponDamage >= Health)
            {
                Health = 0;
                FacingRight = input.PlayerX >= X;
                State = Phase.Defeat;
                Select(0x15);
                result.BeginDefeat = true;
                return result;
            }
            Health -= input.WeaponDamage;
            HitTimer = 60;
            if (input.BoomerangCutter)
                State = Phase.StartRecoil;
        }
        if (HitTimer != 0)
            HitTimer--;
        // $88:87A5 tests the decremented timer. A fresh hit leaves 59,
        // so the next possible body-contact call is at 56.
        result.BodyContact = !Hidden && (HitTimer & 3) == 0;
        return result;
    }

    // $88:854B..8709. The admission tick consumes the first delay count.
    private void Enter(in Input input, ref Result result)
    {
        switch (State)
        {
            case Phase.Admission:
                refight = input.Refight;
                if (!refight && input.AlreadyCleared)
                {
                    State = Phase.Removed;
                    return;
                }
                result.LockPlayer = true;
                Airborne = true;
                Wait(Phase.Delay, 60);
                goto case Phase.Delay;
            case Phase.Delay:
                if (--Timer == 0)
                {
                    Select(3);
                    Wait(Phase.Hover, 30);
                }
                break;
            case Phase.Hover:
                if (--Timer == 0)
                {
                    Upward = -0x80;
                    Wait(Phase.Descend, 60);
                }
                break;
            case Phase.Descend:
                RawY = (RawY - Upward) & 0xFFFFFF;
                ScriptTicks++;
                if (--Timer == 0)
                    Wait(Phase.Appear, 90);
                break;
            case Phase.Appear:
                if (--Timer == 0)
                {
                    Horizontal = Upward = 0;
                    Gravity = 0x40;
                    Select(0x11);
                    State = Phase.EntryFall;
                }
                break;
            case Phase.EntryFall:
                Move(input, true);
                ScriptTicks++;
                if (input.Grounded)
                {
                    Airborne = false;
                    Select(6);
                    State = Phase.EntryLand;
                }
                break;
            case Phase.EntryLand:
                if (++ScriptTicks == 16)
                {
                    Select(5);
                    State = Phase.Pose;
                }
                break;
            case Phase.Pose:
                if (++ScriptTicks == 172)
                    State = Phase.Fill;
                break;
            case Phase.Fill:
                if ((++Timer & 1) != 0 && ++Health == 32)
                    State = Phase.ResumePose;
                break;
            case Phase.ResumePose:
                if (++ScriptTicks == 188)
                    Wait(Phase.Release, 30);
                break;
            case Phase.Release:
                // $86F1 branches to return on zero. The initial 30 becomes 29.
                if (--Timer != 0)
                {
                    State = Phase.Choose;
                    Select(0);
                    result.ReleasePlayer = true;
                }
                break;
        }
    }

    private void Act(in Input input, Func<byte> nextRandom, ref Result result)
    {
        switch (State)
        {
            case Phase.Choose:
                if (!Airborne)
                    Jump(input.CameraLeft, nextRandom());
                else
                {
                    Select(1);
                    Horizontal = Upward = 0;
                    Gravity = 0x40;
                    State = Phase.Fall;
                }
                break;
            case Phase.Fall:
                Move(input, true);
                if (input.Grounded)
                {
                    Airborne = false;
                    Select(6);
                    State = Phase.Land;
                }
                break;
            case Phase.Land:
                if (++ScriptTicks == 16)
                    Jump(input.CameraLeft, nextRandom());
                else if (GroundTarget(input))
                    State = Phase.StartTongue;
                break;
            case Phase.RainJump:
            case Phase.VolleyJump:
                Move(input, true);
                if (Upward < 0)
                {
                    if (State == Phase.RainJump)
                        State = Phase.StartRain;
                    else
                    {
                        Select(0x12);
                        State = Phase.Hang;
                    }
                }
                break;
            case Phase.Hang:
                if (++ScriptTicks == 12)
                    State = Phase.StartVolley;
                break;

            // $88:8AF4..8B5E. Script 4 changes frames every eight updates.
            // Its first frame is already marked on the first live advance.
            case Phase.StartRain:
                Select(4);
                Wait(Phase.RainWait, 32);
                break;
            case Phase.RainWait:
                if (--Timer == 0)
                    Wait(Phase.Rain, (byte) (60 + (nextRandom() & 127)));
                break;
            case Phase.Rain:
                ScriptTicks++;
                if (Timer == 0)
                {
                    if ((ScriptTicks & 31) < 8)
                        Wait(Phase.RainRest, 32);
                }
                else
                {
                    Timer--;
                    if (ScriptTicks == 1 || (ScriptTicks & 7) == 0)
                    {
                        result.ShotAttempts = 1;
                        if (input.FreeProjectileSlots > 0)
                            result.Shots = new(1, true, 0, 0, 0);
                    }
                }
                break;
            case Phase.RainRest:
                if (--Timer == 0)
                    State = Phase.StartCloak;
                break;
            case Phase.StartVolley:
                RepeatCount = 0;
                FacingRight = input.PlayerX >= X;
                Select(8);
                State = Phase.Volley;
                break;
            case Phase.Volley:
                if (++ScriptTicks == 8)
                    Fire(input, ref result);
                if (ScriptTicks == 24)
                    Wait(Phase.VolleyRest, 32);
                break;
            case Phase.VolleyRest:
                if (--Timer == 0)
                {
                    if ((nextRandom() & 15) < 12 && ++RepeatCount < 3)
                    {
                        Select(8);
                        State = Phase.Volley;
                    }
                    else
                        State = (nextRandom() & 15) < 3 ? Phase.Choose : Phase.StartCloak;
                }
                break;

            case Phase.StartTongue:
                RepeatCount = 0;
                if (!Airborne)
                {
                    FacingRight = input.PlayerX >= X;
                    Select(7);
                    State = Phase.GroundTongue;
                }
                else
                {
                    Select((byte) (11 + tongueDirection));
                    State = Phase.AirTongue;
                }
                break;
            case Phase.GroundTongue:
                if (++ScriptTicks == 56)
                {
                    if (++RepeatCount < 3 && GroundTarget(input))
                        Select(7);
                    else
                        State = Phase.Choose;
                }
                else if (ScriptTicks is >= 17 and < 21)
                    result.TongueContact = 1;
                break;
            case Phase.AirTongue:
                if (++ScriptTicks == 22)
                {
                    if (++RepeatCount < 3 && AimTongue(input))
                        Select((byte) (11 + tongueDirection));
                    else
                        State = (nextRandom() & 15) < 8 ? Phase.Choose : Phase.StartCloak;
                }
                else if (ScriptTicks is >= 8 and < 14)
                    result.TongueContact = 2 * tongueDirection - (ScriptTicks < 10 ? 1 : 0);
                break;
            case Phase.StartRecoil:
                Horizontal = (short) (FacingRight ? -256 : 256);
                Upward = 512;
                Gravity = 64;
                Airborne = true;
                Select(2);
                State = Phase.Recoil;
                break;
            case Phase.Recoil:
                Move(input, true);
                ScriptTicks++;
                if (input.Grounded)
                {
                    Airborne = false;
                    State = Phase.Recovery;
                }
                break;
            case Phase.Recovery:
                if (++ScriptTicks >= 20)
                    State = Phase.Choose;
                break;
            default:
                Cloak(input, nextRandom);
                break;
        }
    }

    // $88:87F7 selects opposite sides of the room. At $886F the second
    // store targets the low byte of vertical speed and leaves gravity intact.
    private void Jump(int left, byte random)
    {
        Select(1);
        Airborne = true;
        FacingRight = left + 128 >= X;
        bool volley = (random & 15) < 4;
        int target = left + (FacingRight ? (volley ? 208 : 192) : (volley ? 48 : 64));
        Horizontal = unchecked((short) ((target - X) << 3));
        if (volley)
        {
            Upward = 0x740;
            State = Phase.VolleyJump;
        }
        else
        {
            Gravity = 0x30;
            Upward = 0x593;
            State = Phase.RainJump;
        }
    }

    private void Cloak(in Input input, Func<byte> nextRandom)
    {
        switch (State)
        {
            case Phase.StartCloak:
                Hidden = true;
                Wait(Phase.CloakWait, 32);
                break;
            case Phase.CloakWait:
                if (--Timer == 0)
                    Wait(Phase.Fade, 32);
                break;
            case Phase.Fade:
                if (input.OddFrame && --Timer == 0)
                    Wait(Phase.HiddenWait, 60);
                break;
            case Phase.HiddenWait:
                if (--Timer == 0)
                {
                    State = Phase.ChooseRoute;
                    Select(3);
                }
                break;
            case Phase.ChooseRoute:
                RepeatCount = 0;
                Select(3);
                if ((nextRandom() & 15) < 6)
                {
                    int x = input.CameraLeft + (input.CameraLeft + 128 >= X ? 208 : 48);
                    int y = input.CameraTop + 48;
                    byte aim = Aim(X, Y, x, y);
                    Horizontal = X1JammingerData.Horizontal(aim);
                    Upward = X1JammingerData.Upward(aim);
                    FacingRight = Horizontal >= 0;
                    Wait(Phase.Diagonal, TravelTimer(x - X, y - Y));
                }
                else
                    Pursue(input);
                break;
            case Phase.Diagonal:
                // $8A29 skips collision resolution when the timer expires.
                Move(input, false, Timer != 1);
                ScriptTicks++;
                if (--Timer == 0 || input.Blocked || input.Grounded)
                    Wait(Phase.RevealForVolley, 32);
                break;
            case Phase.RevealForVolley:
                if (--Timer == 0)
                    Wait(Phase.VolleyWait, 32);
                break;
            case Phase.VolleyWait:
                if (--Timer == 0)
                {
                    Hidden = false;
                    State = Phase.StartVolley;
                }
                break;
            case Phase.PursuitWait:
                if (--Timer == 0)
                    Wait(Phase.Pursuit, 32);
                break;
            case Phase.Pursuit:
                Move(input, false);
                if (AimTongue(input))
                    Wait(Phase.RevealForTongue, 32);
                else
                {
                    ScriptTicks++;
                    if (--Timer == 0)
                    {
                        if (++RepeatCount == 3)
                            Wait(Phase.RevealToFall, 32);
                        else
                            Pursue(input);
                    }
                }
                break;
            case Phase.RevealForTongue:
                // $88:8AB1 selects +$03 = $0C directly. $88:8AC6
                // counts down while the palette returns, then aims once.
                // Keep the old phase value readable in existing save states.
            case Phase.TongueWait:
                if (--Timer == 0)
                {
                    AimTongue(input); // A miss preserves the last successful direction.
                    Hidden = false;
                    State = Phase.StartTongue;
                }
                break;
            case Phase.RevealToFall:
                if (--Timer == 0)
                    Wait(Phase.EndCloak, 32);
                break;
            case Phase.EndCloak:
                Hidden = false;
                State = Phase.Choose;
                break;
            default:
                throw new InvalidOperationException("Invalid Sting Chameleon state.");
        }
    }

    private void Pursue(in Input input)
    {
        FacingRight = X < input.PlayerX;
        Horizontal = (short) (FacingRight ? 512 : -512);
        Upward = unchecked((short) ((Y - input.CameraTop - 128) << 3));
        Wait(Phase.PursuitWait, 32);
    }

    // $80:CEB0 scales the longer axis down to one byte. The square
    // comparison is strict. The caller increments only the low result byte.
    internal static byte TravelTimer(int dx, int dy) => unchecked((byte)(X1BossCombat.Distance(dx, dy) + 1));

    private bool GroundTarget(in Input input)
    {
        FacingRight = input.PlayerX >= X;
        return Overlaps(input, 46, -2, 33, 4);
    }

    // $88:8E4F tests four boxes in order and exits on the first overlap.
    private bool AimTongue(in Input input)
    {
        FacingRight = input.PlayerX >= X;
        int direction = Overlaps(input, 29, 32, 10, 22) ? 1
            : Overlaps(input, 43, 24, 18, 14) ? 2
            : Overlaps(input, 52, 11, 30, 10) ? 3
            : Overlaps(input, 52, -12, 30, 8) ? 4 : 0;
        if (direction == 0)
            return false;
        tongueDirection = direction;
        return true;
    }

    private bool Overlaps(in Input input, int forward, int dy, int rx, int ry) =>
        input.Hurtbox is PlayerBox box
        && System.Math.Abs(X + (FacingRight ? forward : -forward) - input.PlayerX - box.OffsetX) <= rx + box.RadiusX
        && System.Math.Abs(Y + dy - input.PlayerY - box.OffsetY) <= ry + box.RadiusY;

    private static byte Aim(int x, int y, int targetX, int targetY) =>
        NativeAim32.SelectX1((ushort) x, (ushort) y, (ushort) targetX, (ushort) targetY);

    private void Fire(in Input input, ref Result result)
    {
        int center = System.Math.Clamp((Aim(X, Y + 48, input.PlayerX, input.PlayerY) >> 1) - 4, 1, 7);
        int count = System.Math.Clamp(input.FreeProjectileSlots, 0, 3);
        result.ShotAttempts = System.Math.Min(3, count + 1);
        // $8EF0 allocates from the last direction towards the first, aborting on failure.
        result.Shots = new(count, false, X, Y + 48, 2 * center + 10);
    }

    internal readonly record struct ShotBatch(int Count, bool FallingSpike, int X, int Y, int FirstAngle)
    {
        // $87:8328 checks the parent's remaining HP before initializing a slot.
        public Shot? Spawn(int index, bool parentAlive, int cameraLeft, int cameraTop, Func<byte> nextRandom,
            byte fractionX = 0, byte fractionY = 0)
        {
            if ((uint) index >= (uint) Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (!parentAlive)
                return null;
            if (FallingSpike)
            {
                int x = cameraLeft + nextRandom();
                byte cue = (byte)(0x7A + (nextRandom() & 1));
                return new Shot(x, cameraTop + 8, 0, 512, 16, true, fractionX, fractionY, cue);
            }
            byte angle = (byte) (FirstAngle - 2 * index);
            byte script = (byte) (System.Math.Abs(angle - 16) switch
            {
                8 => 9, 6 => 10, 4 => 11, 2 => 20, _ => 19
            });
            return new Shot(X, Y, X1SnowShooterData.Horizontal(angle), X1SnowShooterData.Upward(angle), script, false, fractionX, fractionY, 0);
        }
    }

    [XSharp.Serialization.Serializable]
    internal sealed class Shot
    {
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public short Horizontal { get; private set; }
        public short Upward { get; private set; }
        public byte Script { get; private set; }
        public bool FallingSpike { get; private set; }
        public byte Cue { get; private set; }
        public int NextRawX => (RawX + Horizontal) & 0xFFFFFF;
        public int NextRawY => (RawY - unchecked((short)(Upward - (FallingSpike ? 64 : 0)))) & 0xFFFFFF;
        public bool Removed { get; private set; }
        public const int Damage = 2;

        public Shot() { }

        internal Shot(int x, int y, short horizontal, short upward, byte script, bool fallingSpike,
            byte fractionX, byte fractionY, byte cue)
        {
            RawX = (x << 8) | fractionX;
            RawY = (y << 8) | fractionY;
            Cue = cue;
            Horizontal = horizontal;
            Upward = upward;
            Script = script;
            FallingSpike = fallingSpike;
        }

        // Returns whether to check player contact. The viewport check follows contact.
        public bool Step(bool parentAlive, bool visibleAfterMovement)
        {
            if (Removed || !parentAlive)
            {
                Removed = true;
                return false;
            }
            RawX = NextRawX;
            RawY = NextRawY;
            if (FallingSpike)
                Upward = unchecked((short) (Upward - 64));
            Removed = !visibleAfterMovement;
            return true;
        }
    }
}
