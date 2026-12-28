using System;

namespace XSharp.Bosses.X2;

/// <summary>X2 USA 03:B65D, placed body. One call updates the body once.
/// Coordinates use world pixels. Motion is signed 8.8 with positive velocity upward.
/// The caller supplies resolved collisions, the arena sample and common services.</summary>
[XSharp.Serialization.Serializable]
public sealed class WheelGatorControl
{
    public enum Phase
    {
        Entry, Load, IntroRise, IntroFall, Fill,
        Decide, Recoil, RecoilFall, RecoilWait,
        Dive, DiveWindup, Sink, WaitWave, Lure, LureWait,
        Ambush, Rise, Fall, PullDown, Bite, Escape, Retry,
        Volley, Throw, VolleyWait,
        Drill, DrillRise, DrillAlign, DrillWindup, Charge, Grind, Drop, DropFall, Recover,
        Guard, GuardWindup, Intercept, Swallow, Digest, Spit, Close,
        Defeat, Retired
    }

    public enum Attack { None, Dive, Volley, Drill, Guard }
    public enum ChildKind { Splash, Lure, FirstWheel, SecondWheel, SpitA, SpitB, Submerged }
    public readonly record struct Child(ChildKind Kind, int X, int Y, bool FacingRight);

    [Flags]
    public enum Signal
    {
        None = 0, LockPlayer = 1, StartRoom = 2, ReleasePlayer = 4, FillHealth = 8,
        StartWave = 16, Capture = 32, Bite = 64, Flinch = 128, FlipPlayer = 256,
        DrillWall = 512, Debris = 1024, StartDefeat = 2048, StageClear = 4096,
        RematchClear = 8192, ConsumeAttack = 16384, UpdateDrill = 32768
    }

    // Damage is the resolved result of the common weapon service, after its
    // availability and resistance checks. Interception precedes that service.
    [XSharp.Serialization.Serializable]
    public readonly record struct Hit(byte Weapon, byte Damage, bool FromRight);
    // Supply live samples at the instruction that consumes them. Isolated replays
    // may instead inject resolved values directly in Input.
    public interface ISensors
    {
        (int X256, int Y256, bool Ground, bool Wall) Terrain();
        byte WallMaterial();
        bool CanGrab();
        byte? Intercept();
        Hit? ResolveContacts(bool submerged);
    }

    public readonly record struct Input(
        int CameraLeft, int CameraTop, int PlayerX, int PlayerY,
        bool RoomReady = false, bool Rematch = false, bool PreviouslyCleared = false,
        bool Loading = false, bool WaveActive = false, byte? WaveSample = null,
        bool PlayerOnWall = false, bool PlayerAlive = true, bool CaptureContact = false,
        ushort Buttons = 0, bool ForceGuard = false, byte? InterceptedWeapon = null,
        bool DrillBlocked = false, bool DrillBusy = false, byte DrillTile = 0, byte Frame = 0,
        bool Ground = false, bool Wall = false, int? CorrectedX = null, int? CorrectedY = null,
        Hit? ResolvedHit = null, bool DefeatComplete = false, ISensors? Sensors = null);

    public struct Result
    {
        public Signal Signals { get; internal set; }
        public bool OrdinaryHit { get; internal set; }
        public bool GuardColors { get; internal set; }
        public Child? Spawn { get; internal set; }
        public int? PlayerX { get; internal set; }
        public int? PlayerY { get; internal set; }
        public int RandomDraws { get; internal set; }
    }

    public Phase Current { get; private set; }
    public Attack LastChoice { get; private set; }
    public bool Rematch { get; private set; }
    public bool Captured { get; private set; }
    public bool FacingRight { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public int Health { get; private set; }
    public int ContactDamage { get; private set; }
    public int Timer { get; internal set; }
    public int Flash { get; private set; }
    public int Selector { get; private set; }
    public int AnimationAge { get; private set; }
    public int Count { get; private set; }
    public bool Drilling => Current is Phase.Charge or Phase.Grind or Phase.Drop;
    public WheelGatorShape Shape { get; private set; }
    public byte CaughtWeapon => caughtWeapon;
    public int ResistanceRow => Flash != 0 ? 5 : Current is >= Phase.Guard and <= Phase.Close ? 16 : 15;

    private bool belowSurface;
    private byte caughtWeapon;
    [XSharp.Serialization.NamedSnapshotOnly] private bool savedGuardColors;

    // $03:BED8 discards the hit status. Only the later $03:B806 result
    // can set the hurt timer and start recoil. Keep terminal hits on
    // the common defeat path so an empty health bar cannot trap the room.
    internal void ApplyMouthDamage(int remaining) => Health = remaining;

    // 2F:BFD8 selector 0 has two one-tick throw flags. Its ending loop
    // resumes at tick 85. Only marker clocks are needed for decisions.
    public bool ThrowMarker => !Drilling && Selector == 0 && AnimationAge is 126 or 170;
    public bool EndMarker => AnimationAge >= (Drilling ? 3 : Selector switch
    {
        0 => 172, 1 => 53, 2 => 35, 3 => 79, 4 => 22, 5 => 26, 6 or 7 or 8 => 8,
        9 => 92, 10 => 40, 16 => 0, 17 => 15, _ => int.MaxValue
    });

    public Result Advance(Input input, Func<byte> nextRandom)
    {
        Result result = default;
        if (Current == Phase.Retired)
            return result;
        if (Current == Phase.Defeat)
        {
            if (input.DefeatComplete)
                Complete(ref result);
            else
                Animate();
            return result;
        }
        if (Current is <= Phase.Fill)
        {
            Enter(input, ref result);
            return result;
        }

        // $03:B7E1 merges the previous +$36 into +$11 before the action.
        // Guard may toggle the saved bit for the next visit.
        result.GuardColors = savedGuardColors;
        bool submerged = Current == Phase.Sink && Timer > 1;
        switch (Current)
        {
            case Phase.Decide:
                ContactDamage = 3;
                Attack choice = input.ForceGuard ? Attack.Guard : Attack.None;
                while (choice == Attack.None || choice == LastChoice)
                    choice = Pick(Draw(nextRandom, ref result), Rematch || Health < 16);
                LastChoice = choice;
                Shape = WheelGatorShape.Normal;
                Current = choice switch
                {
                    Attack.Dive => Phase.Dive, Attack.Volley => Phase.Volley,
                    Attack.Drill => Phase.Drill, _ => Phase.Guard
                };
                break;
            case Phase.Recoil:
                result.GuardColors = savedGuardColors = false; // $03:B8E5..B8EF
                ContactDamage = 3;
                Release(ref result);
                FacingRight = X < input.PlayerX;
                Horizontal = FacingRight ? -256 : 256;
                Upward = 0x221;
                Select(10);
                Current = Phase.RecoilFall;
                goto case Phase.RecoilFall;
            case Phase.RecoilFall:
                Move(true);
                if (Landed(ref input))
                {
                    Upward = 0;
                    Current = Phase.RecoilWait;
                }
                else if (input.Wall)
                    Horizontal = 0;
                Animate();
                break;
            case Phase.RecoilWait:
                if (EndMarker)
                    Current = Phase.Dive;
                Animate();
                break;
            case >= Phase.Dive and <= Phase.LureWait:
                Dive(input, ref result);
                break;
            case >= Phase.Ambush and <= Phase.Retry:
                Ambush(input, ref result);
                break;
            case >= Phase.Volley and <= Phase.VolleyWait:
                Volley(input, nextRandom, ref result);
                break;
            case >= Phase.Drill and <= Phase.Recover:
                Drill(input, ref result);
                break;
            case >= Phase.Guard and <= Phase.Close:
                Guard(input, nextRandom, ref result);
                break;
        }

        var resolved = input.Sensors == null ? input.ResolvedHit : input.Sensors.ResolveContacts(submerged);
        if (!submerged && input.PlayerAlive && resolved is { Damage: > 0 } hit)
        {
            result.OrdinaryHit = true;
            Health = System.Math.Max(0, Health - hit.Damage);
            if (Health == 0)
            {
                result.GuardColors = savedGuardColors = false; // $03:B84F..B855
                Captured = false;
                FacingRight = hit.FromRight; // $03:B840..B847 replaces bit 6 from the accepted hit.
                Current = Phase.Defeat;
                result.Signals |= Signal.StartDefeat | Signal.LockPlayer;
                Select(10);
                return result;
            }
            Flash = 60;
            if (hit.Weapon is 0x0C or 0x15)
            {
                FacingRight = hit.FromRight;
                Current = Phase.Recoil;
            }
        }
        if (Flash > 0)
        {
            // $03:BFE4 repeats the merge after the action, including on
            // the visit that restores the row as the hit timer expires.
            result.GuardColors = savedGuardColors;
            Flash--;
        }
        return result;
    }

    // 03:B67E..B7DC. The load boundary falls directly into the first jump tick.
    private void Enter(Input input, ref Result result)
    {
        switch (Current)
        {
            case Phase.Entry:
                if (!input.Rematch && !input.RoomReady)
                    return;
                Rematch = input.Rematch;
                if (!Rematch && input.PreviouslyCleared)
                {
                    Complete(ref result);
                    return;
                }
                result.Signals |= Signal.LockPlayer;
                if (!Rematch)
                    result.Signals |= Signal.StartRoom;
                Current = Phase.Load;
                return;
            case Phase.Load:
                if (input.Loading)
                    return;
                ContactDamage = 3;
                X256 = (input.CameraLeft + 184) << 8;
                Y256 = (input.CameraTop + 240) << 8;
                Upward = 0x800;
                Select(5);
                Current = Phase.IntroRise;
                goto case Phase.IntroRise;
            case Phase.IntroRise:
                Move(true);
                if (Upward < 0)
                {
                    Current = Phase.IntroFall;
                    Select(7);
                }
                CheckSurface(input, ref result);
                break;
            case Phase.IntroFall:
                Move(true);
                if (Landed(ref input))
                {
                    result.Spawn = Emit(ChildKind.Splash);
                    Current = Phase.Fill;
                    Select(9);
                    Timer = 60;
                }
                break;
            case Phase.Fill:
                if (--Timer == 0)
                {
                    Timer = 2;
                    if (Health < 32)
                    {
                        Health++;
                        result.Signals |= Signal.FillHealth;
                        return;
                    }
                    Current = Phase.Dive;
                    result.Signals |= Signal.ReleasePlayer;
                }
                break;
        }
        Animate();
    }

    // 03:B88A and 06:D3CC. A repeated forced guard falls back to normal draws.
    private static Attack Pick(byte value, bool alternate) => (value & 15) switch
    {
        < 3 => Attack.Dive,
        3 when !alternate => Attack.Dive,
        < 8 => Attack.Volley,
        _ when alternate => Attack.Drill,
        < 12 => Attack.Volley,
        _ => Attack.Guard
    };

    private void Dive(Input input, ref Result result)
    {
        switch (Current)
        {
            case Phase.Dive:
                Select(4);
                result.Signals |= Signal.StartWave;
                FacingRight = X < input.PlayerX;
                Current = Phase.DiveWindup;
                goto case Phase.DiveWindup;
            case Phase.DiveWindup:
                if (EndMarker)
                {
                    Horizontal = 0;
                    Upward = -320;
                    result.Spawn = Emit(ChildKind.Splash, -16);
                    Timer = 224;
                    Current = Phase.Sink;
                }
                Animate();
                break;
            case Phase.Sink:
                Move(false);
                if (--Timer == 0)
                {
                    result.Spawn = Emit(ChildKind.Submerged);
                    Current = Phase.WaitWave;
                }
                break;
            case Phase.WaitWave:
                if (!input.WaveActive)
                    Current = input.PlayerOnWall && input.PlayerY <= input.CameraTop + 160
                        ? Phase.Lure : Phase.Ambush;
                break;
            case Phase.Lure:
                result.Spawn = Emit(ChildKind.Lure);
                Timer = 112;
                Current = Phase.LureWait;
                break;
            case Phase.LureWait:
                if (--Timer == 0)
                    Current = Phase.Ambush;
                break;
        }
    }

    // 03:BA1F..BC29. The first jump moves immediately. The retry only
    // repositions on its setup tick, keeping both coordinate fractions.
    private void Ambush(Input input, ref Result result)
    {
        switch (Current)
        {
            case Phase.Ambush:
                SetY(input.CameraTop + 256);
                StartJump(input.PlayerX);
                goto case Phase.Rise;
            case Phase.Rise:
                Move(true);
                if (Upward < 0)
                {
                    Current = Phase.Fall;
                    if (!Captured)
                        Select(7);
                }
                else
                    TryCapture(input, ref result);
                PinPlayer(ref result);
                CheckSurface(input, ref result);
                break;
            case Phase.Fall:
                Move(true);
                if (Landed(ref input))
                {
                    result.Spawn = Emit(ChildKind.Splash);
                    if (!Captured)
                        Current = Phase.Decide;
                    else
                    {
                        Upward = -256;
                        Current = Phase.PullDown;
                    }
                }
                else
                    TryCapture(input, ref result);
                PinPlayer(ref result);
                break;
            case Phase.PullDown:
                Move(false);
                if (Y > input.CameraTop + 224)
                {
                    Count = 0;
                    Timer = 80;
                    Current = Phase.Bite;
                }
                PinPlayer(ref result);
                break;
            case Phase.Bite:
                if (--Timer == 0)
                {
                    Timer = 64;
                    result.Signals |= Signal.Bite;
                }
                if (input.PlayerAlive)
                {
                    if (Timer == 38)
                        result.Signals |= Signal.Flinch;
                    if ((input.Buttons & 0x0300) != 0)
                        result.Signals |= Signal.FlipPlayer;
                    if ((input.Buttons & 0xCFF0) != 0 && ++Count >= 36)
                    {
                        Current = Phase.Escape;
                        result.Signals |= Signal.Flinch;
                    }
                }
                PinPlayer(ref result);
                break;
            case Phase.Escape:
                result.PlayerY = input.PlayerY - 1;
                if (result.PlayerY > input.CameraTop + 184)
                    return;
                Release(ref result);
                Timer = 96;
                Current = Phase.Retry;
                goto case Phase.Retry;
            case Phase.Retry:
                if (--Timer == 0)
                {
                    int x = input.PlayerX + 96;
                    if ((ushort)(x - input.CameraLeft - 32) >= 192)
                        x -= 192;
                    StartJump(x);
                }
                return;
        }
        Animate();
    }

    private void StartJump(int x)
    {
        Shape = WheelGatorShape.Jump;
        SetX(x);
        Horizontal = 0;
        Upward = 0x800;
        ContactDamage = 0;
        Captured = false;
        Select(5);
        Current = Phase.Rise;
    }

    private void TryCapture(Input input, ref Result result)
    {
        if (Captured || !input.PlayerAlive || !(input.Sensors?.CanGrab() ?? input.CaptureContact))
            return;
        Captured = true;
        result.Signals |= Signal.Capture;
        Select(6);
    }

    private void PinPlayer(ref Result result)
    {
        if (!Captured)
            return;
        result.PlayerX = X;
        result.PlayerY = Y - 26;
    }

    public void CancelCapture()
    {
        if (!Captured) return;
        Captured = false;
        Current = Phase.Retry;
        Timer = 96;
    }

    private void Release(ref Result result)
    {
        Captured = false;
        result.Signals |= Signal.ReleasePlayer;
    }

    private void Volley(Input input, Func<byte> random, ref Result result)
    {
        if (Current == Phase.Volley)
        {
            Select(0);
            Timer = 2 + (Draw(random, ref result) & 2);
            Count = 0;
            Current = Phase.Throw;
        }
        if (Current == Phase.Throw)
        {
            FacingRight = X < input.PlayerX;
            if (ThrowMarker)
            {
                result.Spawn = (Count & 1) == 0
                    ? Emit(ChildKind.FirstWheel) : Emit(ChildKind.SecondWheel, -16);
                if (++Count == Timer)
                {
                    Timer = 60;
                    Current = Phase.VolleyWait;
                }
            }
        }
        else if (--Timer == 0)
            Current = Phase.Decide;
        Animate();
    }

    // 03:BCE8..BE58. The drill changes assembly. Its terrain sample is
    // taken 37 pixels ahead of the moved origin, before the wall edit.
    private void Drill(Input input, ref Result result)
    {
        switch (Current)
        {
            case Phase.Drill:
                Select(8);
                if (input.DrillBlocked)
                    return;
                Horizontal = 0;
                Shape = WheelGatorShape.Jump;
                Upward = 0x640;
                FacingRight = X < input.PlayerX;
                if ((ushort)(X + (FacingRight ? 56 : -56) - input.CameraLeft - 16) >= 224)
                    FacingRight = !FacingRight;
                Current = Phase.DrillRise;
                return;
            case Phase.DrillRise:
                Move(true);
                if (Upward < 0)
                {
                    Upward = 0;
                    Current = Phase.DrillAlign;
                }
                break;
            case Phase.DrillAlign:
                Move(true);
                if (Y >= input.CameraTop + 184 || Y >= input.PlayerY)
                {
                    Upward = 0;
                    Shape = WheelGatorShape.Drill;
                    Current = Phase.DrillWindup;
                }
                break;
            case Phase.DrillWindup:
                if (EndMarker)
                {
                    if (!input.DrillBusy)
                    {
                        Horizontal = FacingRight ? 896 : -896;
                        Current = Phase.Charge;
                        Select(0);
                        result.Signals |= Signal.UpdateDrill;
                    }
                    return;
                }
                break;
            case Phase.Charge:
                Move(false);
                byte tile = input.Sensors?.WallMaterial() ?? input.DrillTile;
                if (tile != 0)
                {
                    Horizontal = 0;
                    if (tile == 0x3E)
                        Current = Phase.Drop;
                    else
                    {
                        Current = Phase.Grind;
                        Timer = 60;
                    }
                }
                UpdateDrill(input, ref result);
                return;
            case Phase.Grind:
                if (--Timer == 0)
                {
                    Current = Phase.Drop;
                    result.Signals |= Signal.DrillWall;
                }
                if ((input.Frame & 3) == 0)
                    result.Signals |= Signal.Debris;
                UpdateDrill(input, ref result);
                return;
            case Phase.Drop:
                Current = Phase.DropFall;
                Select(16);
                goto case Phase.DropFall;
            case Phase.DropFall:
                Move(true);
                if (Landed(ref input))
                {
                    Current = Phase.Recover;
                    Select(17);
                }
                break;
            case Phase.Recover:
                if (EndMarker)
                    Current = Phase.Decide;
                break;
        }
        Animate();
    }

    private void UpdateDrill(Input input, ref Result result)
    {
        result.Signals |= Signal.UpdateDrill;
        if (!input.DrillBusy)
            Animate();
    }

    // 03:BE6C..BFAE. Catching a projectile and resolving a weapon hit
    // are distinct host services. Only the former starts the swallow.
    private void Guard(Input input, Func<byte> random, ref Result result)
    {
        switch (Current)
        {
            case Phase.Guard:
                Select(1);
                FacingRight = X < input.PlayerX;
                Current = Phase.GuardWindup;
                goto case Phase.GuardWindup;
            case Phase.GuardWindup:
                if (EndMarker)
                {
                    Timer = 60;
                    Current = Phase.Intercept;
                }
                break;
            case Phase.Intercept:
                if (--Timer < 0)
                {
                    Current = Phase.Close;
                    Select(2);
                    Timer = 4;
                    break;
                }
                FacingRight = X < input.PlayerX;
                Shape = WheelGatorShape.Guard;
                if ((input.Sensors?.Intercept() ?? input.InterceptedWeapon) is byte weapon)
                {
                    caughtWeapon = weapon;
                    result.Signals |= Signal.ConsumeAttack;
                    Current = Phase.Swallow;
                    Select(2);
                }
                break;
            case Phase.Swallow:
                Shape = WheelGatorShape.Digest;
                if (EndMarker)
                {
                    Current = Phase.Digest;
                    Select(3);
                }
                break;
            case Phase.Digest:
                if (EndMarker)
                {
                    // Nonzero entries of 06:D444 for X2 weapon rows 0..39.
                    if (caughtWeapon is 0 or 1 or 5 or 6 or 9 or 11 or 13 or 27 or 28)
                    {
                        Current = Phase.Spit;
                        Select(1);
                        Count = 0;
                        Timer = 1;
                    }
                    else
                        Current = Phase.Decide;
                }
                break;
            case Phase.Spit:
                if (!EndMarker)
                    break;
                FacingRight = X < input.PlayerX;
                if (--Timer != 0)
                    break;
                Timer = 40;
                if (++Count == 5)
                {
                    Current = Phase.Close;
                    Select(2);
                }
                else
                    result.Spawn = Emit((Draw(random, ref result) & 2) == 0 ? ChildKind.SpitA : ChildKind.SpitB, -32);
                break;
            case Phase.Close:
                if (EndMarker)
                    Current = Phase.Decide;
                break;
        }
        // $03:BF33/BF9C clear +$36 on either exit instead of calling C150.
        if (Current == Phase.Decide)
            savedGuardColors = false;
        else if ((input.Frame & 1) != 0)
            savedGuardColors = !savedGuardColors;
        Animate();
    }

    private void Complete(ref Result result)
    {
        Current = Phase.Retired;
        result.Signals |= Rematch ? Signal.RematchClear : Signal.StageClear;
    }

    private void CheckSurface(Input input, ref Result result)
    {
        if (input.WaveSample is not byte sample)
            return;
        bool below = (byte)(sample + 192) < (byte)Y;
        if (below != belowSurface)
            result.Spawn = Emit(ChildKind.Splash);
        belowSurface = below;
    }

    private Child Emit(ChildKind kind, int offset = 0)
        => new(kind, X + (FacingRight ? -offset : offset), Y, FacingRight);

    private static byte Draw(Func<byte> random, ref Result result)
    {
        result.RandomDraws++;
        return random();
    }

    private void SetX(int x) => X256 = (x << 8) | (X256 & 255);
    private void SetY(int y) => Y256 = (y << 8) | (Y256 & 255);

    private void Move(bool gravity)
    {
        if (gravity)
            Upward = unchecked((short)(Upward - 64));
        X256 += Horizontal;
        Y256 -= Upward;
    }

    private bool Landed(ref Input input)
    {
        if (input.Sensors != null)
        {
            var hit = input.Sensors.Terrain();
            X256 = hit.X256;
            Y256 = hit.Y256;
            input = input with { Ground = hit.Ground, Wall = hit.Wall };
        }
        if (input.CorrectedX is int x)
            SetX(x);
        if (input.CorrectedY is int y)
            SetY(y);
        return input.Ground || Y > input.CameraTop + 181;
    }

    private void Select(int selector)
    {
        Selector = selector;
        AnimationAge = 0;
    }

    private void Animate()
    {
        if (Drilling)
            AnimationAge = (AnimationAge + 1) & 3;
        else if (Selector == 0)
            AnimationAge = AnimationAge == 208 ? 85 : AnimationAge + 1;
        else if (Selector == 5)
            AnimationAge = AnimationAge == 41 ? 0 : AnimationAge + 1;
        else if (!EndMarker)
            AnimationAge++;
    }

    /// <summary>Companion 45 at 05:8639. Advance in the host's assigned object
    /// slot. Pass the body's StartWave signal once, then feed WaveActive and
    /// Sample(bodyX) back to the body. The host owns movement suppression.</summary>
    [XSharp.Serialization.Serializable]
    public sealed class Arena
    {
        private enum Step { Initialize, StartIdle, LoadIdle, IdleOut, ReturnIdle, IdleBack,
            StartPulse, LoadPulse, PulseOut, ReturnPulse, PulseBack }

        private Step step;
        private byte[] samples = new byte[128];
        private int start, remaining;
        public int Profile { get; private set; }
        public bool WaveActive { get; private set; }
        public int Height256 { get; private set; }
        public int Velocity { get; private set; }

        public byte Sample(int x) => samples[(start + (x >> 1)) & 127];

        public int AdjustPlayerY(int x, int y, bool captured)
        {
            if (captured)
                return y;
            int surface = (Sample(x) + 208) & 255;
            return surface < ((y + 20) & 255) ? (y & ~255) | ((surface - 16) & 255) : y;
        }

        public void Advance(bool requestWave = false, bool suppressMovement = false)
        {
            if (step == Step.Initialize)
            {
                Height256 = 256 << 8;
                step = Step.StartIdle;
                return;
            }
            WaveActive |= requestWave;
            if (suppressMovement)
                return;

            switch (step)
            {
                case Step.StartIdle:
                    Profile = 5;
                    // 05:8684 and 8687 increment absolute scratch 0001.
                    // Only 86E4 advances the object's direct-page state here.
                    step = Step.LoadIdle;
                    Velocity = InitialSpeed;
                    goto case Step.IdleOut;
                case Step.LoadIdle:
                    step = Step.IdleOut;
                    Velocity = InitialSpeed;
                    goto case Step.IdleOut;
                case Step.IdleOut:
                    MoveSample(false);
                    if (Height256 < 65536)
                        step = Step.ReturnIdle;
                    break;
                case Step.ReturnIdle:
                    Velocity = -InitialSpeed;
                    step = Step.IdleBack;
                    goto case Step.IdleBack;
                case Step.IdleBack:
                    MoveSample(true);
                    if (Height256 >= 65536)
                    {
                        if (WaveActive)
                        {
                            Profile = 0;
                            step = Step.StartPulse;
                        }
                        else
                            step = Step.LoadIdle;
                    }
                    break;
                case Step.StartPulse:
                    remaining = Profile is 1 or 3 ? 2 : 1;
                    goto case Step.LoadPulse;
                case Step.LoadPulse:
                    step = Step.PulseOut;
                    Velocity = InitialSpeed;
                    goto case Step.PulseOut;
                case Step.PulseOut:
                    MoveSample(false);
                    if (Height256 < 65536)
                        step = Step.ReturnPulse;
                    break;
                case Step.ReturnPulse:
                    step = Step.PulseBack;
                    Velocity = -InitialSpeed;
                    goto case Step.PulseBack;
                case Step.PulseBack:
                    MoveSample(true);
                    if (Height256 < 65536)
                        break;
                    if (--remaining != 0)
                        step = Step.LoadPulse;
                    else if (++Profile < 5)
                        step = Step.StartPulse;
                    else
                    {
                        step = Step.StartIdle;
                        WaveActive = false;
                    }
                    break;
            }
        }

        // 06:D591 paired speeds and accelerations. 05:8788 clears carry
        // before subtracting, so the outward half subtracts one extra unit.
        private int InitialSpeed => Profile switch { 1 => 448, 2 => 256, 3 => 384, 5 => 48, _ => 128 };
        private int Acceleration => Profile switch { 1 => 32, 2 => 16, 3 => 24, 5 => 2, _ => 4 };

        private void MoveSample(bool returning)
        {
            Velocity += returning ? Acceleration : -Acceleration - 1;
            Height256 += Velocity;
            for (int i = 0; i < 2; i++)
            {
                start = (start - 1) & 127;
                samples[start] = (byte)(Height256 >> 8);
            }
        }
    }
}
