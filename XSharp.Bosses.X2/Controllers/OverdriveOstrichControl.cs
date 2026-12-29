using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>X2 USA event 35, primary body at 08:E708. One call per admitted actor update.</summary>
[XSharp.Serialization.Serializable]
public sealed class OverdriveOstrichControl
{
    public enum State
    {
        AwaitPlayer, AwaitRoom, Approach, Fall, Land, Turn, Call, Hold, Fill,
        Decide, Recoil, Run, Hop, Single, Volley, Leave, Return, Dying, Finished
    }

    public readonly record struct Handoff(int X, int Y, bool Right);
    public readonly record struct Terrain(Vector Position, bool Grounded, bool Blocked = false);
    public readonly record struct Hit(int RemainingHealth, bool FromRight, bool CrystalHunter);
    public readonly record struct Input(
        int PlayerX, int PlayerY, int CameraLeft, int CameraTop, int LogicCounter,
        bool Grounded = false, bool PlayerBusy = false, bool GraphicsBusy = false, bool RoomBusy = false,
        bool AlreadyCleared = false, bool MusicEnabled = false, bool Outside = false,
        Handoff? ApproachResult = null, Hit? AcceptedHit = null, bool DefeatComplete = false);

    public enum Request { None, LockPlayer, LoadIntro, StartBattle, FinishStage, FinishRematch }
    public enum Emission { None, OpeningRunner, ReturningRunner, SingleBlade, FiveBlades, IceShards }
    public struct Output
    {
        public Request Room;
        public Emission Spawn;
        public Vector SpawnOrigin;
        public bool SpawnRight;
        public int Sound;
        public int Music;
        public int? DustOffsetX;
        public bool CrystalImpact;
        public Vector CrystalOrigin;
        public bool BeginDefeat;
    }

    public State Mode { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int Health { get; private set; }
    public int HitTimer { get; private set; }
    public bool Rematch { get; private set; }
    public bool Right { get; private set; }
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public int Script { get; private set; }
    public int Remaining { get; private set; }
    public int Frame => Scripts[Script][pose].Frame;
    public int Flags => Scripts[Script][pose].Flags;
    public Vector Origin => new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public enum Posture { Standing, Running, Airborne }
    // $2F remains set if a Crystal Hunter catches the hop in midair.
    [XSharp.Serialization.NamedSnapshotOnly] private bool recoilFlight;
    internal bool HopInFlight => Mode == State.Hop && hopStep != 0 || Mode == State.Recoil && recoilFlight;
    public enum Tint { Ordinary, Ice, Flash }
    [field: XSharp.Serialization.NamedSnapshotOnly] public Tint DisplayTint { get; private set; }
    public Posture Shape { get; private set; }
    public int ReceiverRow => protectedPose ? 0 : HitTimer != 0 ? 5 : 13;
    private bool End => (Flags & 128) != 0;
    private int X => Origin.X.Floor();
    private int Y => Origin.Y.Floor();
    private int x, y, pose, acceleration, hopStep, hopCount, repeats, volleys;
    private bool grounded, protectedPose;
    private State previousChoice;
    private int returnY;

    // Duration, image index and event bits from the reviewed group 49 programs.
    private static readonly (int Duration, int Frame, int Flags)[][] Scripts =
    [
        [(1,5,64),(6,5,0),(5,6,0),(6,1,0),(1,2,64),(7,2,0),(5,3,0),(6,4,128)],
        [(3,13,0),(3,15,0),(1,15,128)],
        [(3,16,0),(4,17,0),(5,18,0),(1,18,128)],
        [(3,19,0),(3,21,0),(1,21,128)],
        [(3,10,0),(4,11,0),(5,11,0),(11,12,0),(1,12,128)],
        [(16,0,0),(6,22,0),(1,23,64),(19,23,0),(1,23,128)],
        [(16,24,128)],
        [(6,7,0),(8,8,0),(9,9,0),(1,9,128)],
        [(16,25,128)],
        [(11,26,0),(1,27,64),(3,27,0),(2,28,0),(9,29,0),(1,29,128)],
        [(16,30,128)],
        [(8,8,0),(6,7,0),(4,31,0),(6,7,0),(1,7,128)],
        [(16,0,128)],
        [(6,32,0),(6,33,0),(6,34,0),(1,34,128)],
        [(16,35,0),(7,36,0),(15,37,0),(1,37,128)],
        [(16,38,128)],
        [(19,39,0),(2,40,0),(1,40,64),(15,41,0),(1,41,128)],
        [(16,42,0),(15,37,0),(1,37,128)],
        [(4,36,0),(21,43,0),(16,35,0),(20,35,64),(1,35,128)],
        [(3,44,0),(3,45,128)],
        [(11,44,0),(7,46,0),(13,47,0),(11,48,0),(16,32,128)],
        [(5,49,0),(14,50,0),(1,50,128)]
    ];

    public void Initialize(Vector origin, bool rematch = false)
    {
        x = origin.X.RawValue >> 8;
        y = origin.Y.RawValue >> 8;
        Rematch = rematch;
        Right = grounded = protectedPose = recoilFlight = false;
        DisplayTint = Tint.Ordinary;
        Step = Timer = Health = HitTimer = Horizontal = Upward = acceleration = 0;
        hopStep = hopCount = repeats = 0;
        volleys = -1;
        previousChoice = State.Decide;
        returnY = 0;
        Shape = Posture.Standing;
        Mode = State.AwaitPlayer;
        Select(12);
    }

    public Output Advance(Input input, Func<Vector, Terrain> terrain, Func<byte> random, Action? resolveContacts = null)
    {
        Output output = default;
        if (Mode == State.Finished) return output;
        if (Mode == State.Dying)
        {
            if (input.DefeatComplete) Finish(ref output);
            else Animate();
            return output;
        }
        if ((int)Mode < (int)State.Decide)
        {
            Open(input, terrain, random, ref output);
            return output;
        }

        switch (Mode)
        {
            case State.Decide:
                Choose(input, random);
                break;
            case State.Run:
            case State.Hop:
                Charge(input, terrain, ref output);
                break;
            case State.Single:
            case State.Volley:
                Shoot(input, terrain, random, ref output);
                break;
            case State.Recoil:
                Recoil(input, terrain, ref output);
                break;
            case State.Leave:
                if (Step == 0)
                {
                    Emit(ref output, Emission.ReturningRunner, X, Y);
                    SetPosition(input.CameraLeft + 128, input.CameraTop - 128);
                    Step = 2;
                }
                else if (input.ApproachResult is { } signal)
                {
                    returnY = signal.Y;
                    Mode = State.Return;
                }
                break;
            case State.Return:
                Select(17);
                SetPosition(input.PlayerX, returnY);
                Horizontal = 0;
                Upward = -1280;
                Face(input.PlayerX);
                Enter(State.Volley, 10);
                break;
        }

        // Hit acceptance and HP debit are supplied by the host after the activity.
        resolveContacts?.Invoke();
        if (input.AcceptedHit is { } hit) AcceptHit(hit);
        output.BeginDefeat = Mode == State.Dying;
        // $08:F47F skips the flash during recoil but still reaches DEC $35.
        // On expiry $08:F498 restores the ordinary row for this one draw.
        if (Mode == State.Recoil)
        {
            if (Step != 0) DisplayTint = Tint.Ice;
        }
        else
            DisplayTint = HitTimer > 0 && (input.LogicCounter & 2) != 0 && !output.BeginDefeat
                ? Tint.Flash : Tint.Ordinary;
        if (HitTimer > 0 && !output.BeginDefeat && --HitTimer == 0)
            DisplayTint = Tint.Ordinary;
        return output;
    }

    // The scene resolves contacts after movement, using the updated origin and pose.
    internal void AcceptHit(Hit hit)
    {
        if (protectedPose || Mode is < State.Decide or >= State.Dying) return;
        Health = hit.RemainingHealth;
        if (Health == 0)
        {
            Right = hit.FromRight;
            Enter(State.Dying);
            Select(21);
            return;
        }

        HitTimer = 60;
        if (hit.CrystalHunter && Mode != State.Recoil)
        {
            Right = hit.FromRight;
            Shape = Posture.Standing;
            recoilFlight = HopInFlight;
            Enter(State.Recoil);
        }
    }

    private void Open(Input input, Func<Vector, Terrain> terrain, Func<byte> random, ref Output output)
    {
        switch (Mode)
        {
            case State.AwaitPlayer:
                if (!input.Grounded || Rematch && input.PlayerBusy) return;
                Mode = State.AwaitRoom;
                output.Room = Request.LockPlayer;
                return;
            case State.AwaitRoom:
                if (input.GraphicsBusy) return;
                // 08:E757 skips the ownership test on stage 0C.
                if (!Rematch && input.AlreadyCleared) { Finish(ref output); return; }
                if (input.RoomBusy) return;
                output.Room = Request.LoadIntro;
                if (input.MusicEnabled) output.Music = 0x27;
                SetPosition(input.CameraLeft - 128, input.CameraTop + 128);
                Emit(ref output, Emission.OpeningRunner, X, Y);
                Timer = 20;
                Mode = State.Approach;
                return;
            case State.Approach:
                if (input.ApproachResult is not { } runner) return;
                SetPosition(runner.X, runner.Y);
                Right = runner.Right;
                Horizontal = 0;
                Upward = -768;
                Mode = State.Fall;
                Select(17);
                return;
            case State.Fall:
                Move();
                if (Resolve(terrain).Grounded)
                {
                    Mode = State.Land;
                    Select(18);
                }
                break;
            case State.Land:
                if (Flags == 0) Dust(input, random, -3, ref output);
                if (End)
                {
                    Mode = State.Turn;
                    Select(13);
                    output.Sound = 0x71;
                }
                break;
            case State.Turn:
                if (End)
                {
                    Mode = State.Call;
                    Right = !Right;
                    Select(5);
                }
                break;
            case State.Call:
                if ((Flags & 64) != 0) output.Sound = 0x7B;
                if (End) { Mode = State.Hold; Timer = 60; }
                break;
            case State.Hold:
                if (--Timer != 0) return;
                Mode = State.Fill;
                Timer = 2;
                break;
            case State.Fill:
                if (--Timer != 0) return;
                Timer = 2;
                if (Health < 32)
                {
                    Health++;
                    output.Sound = 0x15;
                    return;
                }
                Enter(State.Run);
                Select(12);
                output.Room = Request.StartBattle;
                if (input.MusicEnabled) output.Music = 0x1A;
                return;
        }
        Animate();
    }

    // 08:EA62 draws first, even on the forced low-health volley path.
    private void Choose(Input input, Func<byte> random)
    {
        if (input.Outside) { Enter(State.Leave); return; }
        while (true)
        {
            int roll = random() & 15;
            bool low = Health < 11;
            if (low && volleys < 0)
            {
                volleys = 3;
                previousChoice = State.Volley;
                repeats = 0;
                Enter(State.Volley);
                return;
            }
            if (low && previousChoice == State.Volley && volleys > 0)
            {
                volleys--;
                repeats = 3;
                Enter(State.Volley);
                return;
            }
            State choice = roll < 4 ? State.Run : roll < 8 ? State.Hop :
                roll < (low ? 11 : 13) ? State.Single : State.Volley;
            if (choice == previousChoice)
            {
                if (++repeats >= (Rematch ? 4 : 3)) continue;
            }
            else
            {
                previousChoice = choice;
                repeats = 0;
            }
            if (choice == State.Volley) volleys = 3;
            if (choice == State.Single && Negative(input.PlayerY - Y)) choice = State.Volley;
            Enter(choice);
            return;
        }
    }

    private void Charge(Input input, Func<Vector, Terrain> terrain, ref Output output)
    {
        bool hop = Mode == State.Hop;
        switch (Step)
        {
            case 0:
                Horizontal = Upward = acceleration = 0;
                Timer = 45;
                PrepareFacing(input.PlayerX, 5);
                return;
            case 2:
                TurnIfReady(5);
                break;
            case 4:
                protectedPose = true;
                if ((Flags & 64) != 0) output.Sound = 0x7B;
                if (End)
                {
                    protectedPose = false;
                    int speed = 896 - 40 * System.Math.Max(0, (Health / 4 - 1) / 2);
                    Horizontal = Right ? speed : -speed;
                    Upward = 0;
                    Step = 6;
                    if (hop) hopStep = 0;
                    else { Shape = Posture.Running; Select(0); output.Sound = 0x71; }
                }
                break;
            case 16:
                Footfall(input, ref output);
                Horizontal += Right ? -acceleration : acceleration;
                Move();
                if (Right ? Horizontal < 0 : Horizontal >= 0)
                {
                    Step = 18;
                    Select(20);
                }
                if (Resolve(terrain).Grounded) Upward = 0;
                break;
            case 18:
                if (End) { Enter(State.Decide); Select(12); }
                break;
            default:
                Accelerate();
                if (hop) Hop(input, ref output);
                else Footfall(input, ref output);
                Horizontal += Right ? acceleration : -acceleration;
                Move();
                if (Resolve(terrain).Grounded && !hop) Upward = 0;
                int passed = Right ? X - input.PlayerX : input.PlayerX - X;
                if (!Negative(passed - 32))
                {
                    // $08:ED0E restores the standing box even when braking has to wait for landing.
                    Shape = Posture.Standing;
                    if (hop && hopStep != 0) break;
                    if (hop) Upward = 0;
                    Step = 16;
                    acceleration = 36;
                    Select(19);
                    output.Sound = 0x72;
                }
                break;
        }
        Animate();
    }

    private void Accelerate()
    {
        switch (Step)
        {
            case 6:
                if (--Timer == 0) { Step = 8; Timer = 32; acceleration = 8; }
                break;
            case 8:
                if (--Timer == 0) { Step = 10; Timer = 60; acceleration = 0; }
                break;
            case 10:
                if (--Timer == 0) { Step = 12; acceleration = 8; }
                break;
            case 12:
                if (Right ? Horizontal >= 1280 : Horizontal < -1280)
                { Step = 14; acceleration = 0; }
                break;
        }
    }

    private void Hop(Input input, ref Output output)
    {
        switch (hopStep)
        {
            case 0:
                Upward = 1280;
                hopCount++;
                Select((hopCount & 1) == 0 ? 1 : 3);
                hopStep = 2;
                goto case 2;
            case 2:
                Footfall(input, ref output);
                if (End) { Shape = Posture.Airborne; Select((hopCount & 1) == 0 ? 2 : 4); hopStep = 4; }
                break;
            case 4:
                if (Upward < 0) hopStep = 6;
                break;
            case 6:
                if (grounded) { Shape = Posture.Standing; Upward = 0; hopStep = 0; output.Sound = 0x70; }
                break;
        }
    }

    private void Shoot(Input input, Func<Vector, Terrain> terrain, Func<byte> random, ref Output output)
    {
        bool volley = Mode == State.Volley;
        switch (Step)
        {
            case 0:
                Horizontal = acceleration = 0;
                Upward = volley ? 0x70D : 0x500;
                PrepareFacing(input.PlayerX, volley ? 14 : 7);
                return;
            case 2:
                TurnIfReady(volley ? 14 : 7);
                break;
            case 4:
                if (End)
                {
                    Step = 6;
                    Select(volley ? 15 : 8);
                    if (volley)
                    {
                        int delta = unchecked((short)(input.PlayerX - X));
                        int speed = ((System.Math.Abs(delta) & 255) << 8) / 48;
                        Horizontal = delta < 0 ? -speed : speed;
                    }
                }
                break;
            case 6:
                Move();
                if (Upward < (volley ? 0 : 768))
                {
                    if (volley) HitTimer = 0;
                    Step = 8;
                    Select(volley ? 16 : 9);
                }
                break;
            case 8:
                if (!volley) Move();
                if ((Flags & 64) != 0)
                {
                    int offset = volley ? 3 : 26;
                    Emit(ref output, volley ? Emission.FiveBlades : Emission.SingleBlade,
                        X + (Right ? offset : -offset), Y - (volley ? 12 : 5));
                    output.Sound = volley ? 0x3C : 0x3B;
                }
                if (End) { Step = 10; Select(volley ? 17 : 10); }
                break;
            case 10:
                Move();
                if (Resolve(terrain).Grounded)
                {
                    Step = 12;
                    Select(volley ? 18 : 11);
                    output.Sound = 0x71;
                }
                break;
            case 12:
                if (!volley || Flags == 0) Dust(input, random, volley ? -3 : 10, ref output);
                if (End) Enter(State.Decide);
                break;
        }
        Animate();
    }

    private void Recoil(Input input, Func<Vector, Terrain> terrain, ref Output output)
    {
        switch (Step)
        {
            case 0:
                Face(input.PlayerX);
                Horizontal = Right ? -256 : 256;
                Upward = acceleration = 0;
                Step = 2;
                Select(21);
                output.CrystalImpact = true;
                output.CrystalOrigin = Origin;
                // $08:EFCC falls through to $08:F01F on this visit.
                goto case 2;
            case 2:
                Move();
                var contact = Resolve(terrain);
                if (contact.Grounded)
                {
                    Upward = 0;
                    recoilFlight = false;
                    Timer = 65;
                    Step = 4;
                }
                else if (contact.Blocked) Horizontal = 0;
                break;
            case 4:
                if (--Timer == 0)
                {
                    Emit(ref output, Emission.IceShards, X, Y);
                    HitTimer = 60;
                    Enter(State.Volley);
                }
                break;
        }
        Animate();
    }

    private static bool Negative(int difference) => unchecked((short)difference) < 0;
    private void Face(int playerX) => Right = Negative(X - playerX);
    private void PrepareFacing(int playerX, int script)
    {
        bool turn = Negative(X - playerX) != Right;
        Step = turn ? 2 : 4;
        Select(turn ? 13 : script);
    }

    private void TurnIfReady(int script)
    {
        if (!End) return;
        Step = 4;
        Right = !Right;
        Select(script);
    }

    private void Footfall(Input input, ref Output output)
    {
        if ((Flags & 64) != 0) output.Sound = 0x70;
        if ((input.LogicCounter & 3) == 0) output.DustOffsetX = Right ? -10 : 10;
    }

    private void Dust(Input input, Func<byte> random, int basis, ref Output output)
    {
        if ((input.LogicCounter & 7) != 0) return;
        int offset = basis + (random() & 31) - 16;
        output.DustOffsetX = Right ? -offset : offset;
    }

    private void Emit(ref Output output, Emission type, int px, int py)
    {
        output.Spawn = type;
        output.SpawnOrigin = new Vector(px, py);
        output.SpawnRight = Right;
    }

    private void Finish(ref Output output)
    {
        output.Room = Rematch ? Request.FinishRematch : Request.FinishStage;
        Enter(State.Finished);
    }

    private void Enter(State mode, int step = 0)
    {
        Mode = mode;
        Step = step;
    }

    private void SetPosition(int px, int py)
    {
        x = (px << 8) | (x & 255);
        y = (py << 8) | (y & 255);
    }

    private void Move()
    {
        Upward = unchecked((short)(Upward - 64));
        x = unchecked(x + Horizontal);
        y = unchecked(y - Upward);
    }

    private Terrain Resolve(Func<Vector, Terrain> resolve)
    {
        Terrain result = resolve(Origin);
        x = result.Position.X.RawValue >> 8;
        y = result.Position.Y.RawValue >> 8;
        grounded = result.Grounded;
        return result;
    }

    private void Select(int script)
    {
        Script = script;
        pose = 0;
        Remaining = Scripts[Script][0].Duration;
    }

    private void Animate()
    {
        if (--Remaining != 0) return;
        if (!End) pose++;
        else if (Script is 0 or 19 or 20) pose = 0;
        Remaining = Scripts[Script][pose].Duration;
    }
}
