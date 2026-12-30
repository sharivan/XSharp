using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>The stage-five replacement, $29:BA44. A single actor changes
/// roles in the reunion. The projection in projectile $2E is independent.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class X2FinalZeroControl
{
    public enum Phase
    {
        Waiting, Lock, Load, Projection, Drop, Restart, Arrival, Speech, Withdrawal,
        Gauge, Fight, Shattered, WaitForGround, StepBack, WaitForX, Brace, Approach,
        Stagger, Recover, Apology, Cut, Break, Fragments, Chase, Greeting, Draw,
        Turn, Explanation, Cross, Aim, Strike, Debris, Farewell, Leave, Done
    }

    public readonly record struct Input(int PlayerX, int PlayerY, int CameraX, bool Grounded,
        bool AllParts, Func<int, int, CollisionData> MaterialAt)
    {
        public bool GraphicsBusy { get; init; }
        public bool MessageOpen { get; init; }
        public bool Printing { get; init; }
        public byte Mouth { get; init; }
        public bool PlayerReady { get; init; }
        public bool PlayerDead { get; init; }
        public bool Shooting { get; init; }
        public int Clock { get; init; }
    }

    public struct Output
    {
        public byte? Message, Music, Sound;
        public bool Seal, Align, Load, Project, Release, Freeze, HideMeter;
        public int? Shot, CarryX, Incoming;
        public int Wave;
        public bool Low, Grab, Slam;
        public bool OpenLeft, OpenRight, OpenFloor, ClearFloor, Explode, Tremor;
    }

    public Phase State { get; private set; }
    public int X256 { get; private set; } = 3704 << 8;
    public int Y256 { get; private set; } = 392 << 8;
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public int Timer { get; private set; }
    public int Health { get; private set; }
    public bool Right { get; private set; }
    public bool Copy { get; private set; }
    public bool Cleared { get; private set; }
    public int Step { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }
    private byte mouth;
    private bool printing;

    private void Talk(Input input, X2HunterAnimation bank)
    {
        // $29:C6D6 and C70B react to transitions, not elapsed time.
        int idle = State == Phase.Apology ? 10 : 0;
        if (input.Printing ? !printing : mouth != input.Mouth)
        {
            int next = !input.Printing && input.Mouth == 1 ? idle + 1 : idle;
            Cursor = bank.Select(next);
        }
        Cursor = bank.Advance(Cursor);
        mouth = input.Mouth;
        printing = input.Printing;
    }

    private void Run(int speed, X2HunterAnimation bank)
    {
        Right = speed > 0;
        Horizontal = speed;
        Cursor = bank.Select(6);
    }

    public Output Advance(Input input, X2HunterAnimation bank)
    {
        Output result = default;
        switch (State)
        {
            case Phase.Waiting:
                if (input.PlayerX < 3648) break;
                result.Seal = true;
                State = Phase.Lock;
                break;
            case Phase.Lock:
                if (!input.Grounded || input.CameraX != 3584) break;
                result.Align = result.Load = true;
                State = Phase.Load;
                break;
            case Phase.Load:
                if (input.GraphicsBusy) break;
                X256 = 3760 << 8;
                Y256 = 224 << 8;
                Cursor = bank.Select(0);
                result.Project = true;
                Timer = 200;
                State = Phase.Projection;
                break;
            case Phase.Projection:
                if (--Timer != 0) break;
                Copy = input.AllParts;
                Horizontal = Upward = -0x600;
                Timer = 7;
                State = Phase.Drop;
                break;
            case Phase.Drop:
                int previous = Y256;
                Y256 -= Upward;
                if (Y >= 336)
                {
                    var hit = X2FlatTerrain.Resolve(X256, Y256, X256, previous, Upward,
                        0, 0, 13, 22, 8, input.MaterialAt);
                    Y256 = hit.Y256;
                    if (hit.Floor)
                    {
                        if (--Timer < 0)
                        {
                            State = Phase.Arrival;
                            break;
                        }
                        State = Phase.Restart;
                    }
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Restart:
                // The word store resets only the integer part.
                Y256 = (224 << 8) | (Y256 & 255);
                Horizontal = Upward -= 0x180;
                State = Phase.Drop;
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Arrival:
                Copy = input.AllParts;
                result.Message = 0x31;
                State = Phase.Speech;
                break;
            case Phase.Speech:
                if (Copy)
                {
                    if (!input.MessageOpen)
                    {
                        result.OpenLeft = true;
                        result.Incoming = 16;
                        Cursor = bank.Select(12);
                        State = Phase.Cut;
                        Timer = 20;
                    }
                }
                else if (!input.MessageOpen)
                {
                    Timer = 100;
                    State = Phase.Withdrawal;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Withdrawal:
                if (Timer == 0)
                {
                    result.Music = 0x21;
                    Timer = 60;
                    State = Phase.Gauge;
                    break;
                }
                Timer--;
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Gauge:
                if (--Timer != 0) break;
                Timer = 2;
                if (Health < 32) Health++;
                else
                {
                    Cursor = bank.Select(9);
                    State = Phase.Fight;
                    result.Release = true;
                }
                break;
            case Phase.Fight:
                AdvanceFight(input, bank, ref result);
                break;
            case Phase.Shattered:
                if (Timer == 60) result.Freeze = true;
                if (--Timer >= 0) break;
                State = Phase.WaitForGround;
                break;
            case Phase.WaitForGround:
                if (input.Grounded)
                {
                    result.Align = true;
                    Upward = 0;
                    if (X < 3776)
                    {
                        State = Phase.StepBack;
                        Run(0x580, bank);
                    }
                    else WaitForPlayer(bank);
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.StepBack:
                X256 += Horizontal;
                if (X >= 3792) WaitForPlayer(bank);
                break;
            case Phase.WaitForX:
                if (--Timer != 0) break;
                Timer = 1;
                if (input.PlayerReady)
                {
                    State = Phase.Brace;
                    Cursor = bank.Select(4);
                }
                break;
            case Phase.Brace:
                if (Cursor.Flags == 0)
                {
                    State = Phase.Approach;
                    Run(-0x580, bank);
                }
                break;
            case Phase.Approach:
                X256 += Horizontal;
                if (X >= 3680) break;
                result.Explode = true;
                Cursor = bank.Select(13);
                State = Phase.Stagger;
                break;
            case Phase.Stagger:
                if (Cursor.Marker)
                {
                    result.HideMeter = true;
                    Timer = 40;
                    State = Phase.Recover;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Recover:
                if (--Timer == 0)
                {
                    result.Sound = 0x5B;
                    result.Message = 0x34;
                    State = Phase.Apology;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Apology:
                if (input.MessageOpen) Talk(input, bank);
                else Cross(bank);
                break;
            case Phase.Cut:
                if (--Timer == 0)
                {
                    result.Incoming = 16;
                    Timer = 20;
                    State = Phase.Break;
                }
                break;
            case Phase.Break:
                if (--Timer == 0)
                {
                    result.Incoming = 17;
                    Timer = 48;
                    State = Phase.Fragments;
                }
                break;
            case Phase.Fragments:
                if (--Timer != 0) break;
                result.Explode = true;
                X256 = 3520 << 8;
                Horizontal = 0x380;
                Y256 = (442 << 8) | (Y256 & 255);
                Upward = 0;
                Timer = 60;
                State = Phase.Chase;
                break;
            case Phase.Chase:
                if (Timer > 0)
                {
                    if (--Timer == 0)
                    {
                        Copy = false;
                        result.Music = 0x21;
                        Run(0x380, bank);
                    }
                    break;
                }
                X256 += Horizontal;
                if (X < 3696) break;
                result.Message = 0x32;
                State = Phase.Greeting;
                Cursor = bank.Select(0);
                break;
            case Phase.Greeting:
                if (input.MessageOpen) Talk(input, bank);
                else
                {
                    Cursor = bank.Select(3);
                    State = Phase.Draw;
                    Step = 0;
                }
                break;
            case Phase.Draw:
                if ((Cursor.Flags & 64) != 0)
                {
                    Step++;
                    result.Shot = Step == 3 ? 4 : 2;
                    result.Low = Step == 2;
                    if (Step == 3)
                    {
                        State = Phase.Turn;
                        Timer = 60;
                    }
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Turn:
                if (--Timer == 0)
                {
                    Right = false;
                    result.Message = 0x33;
                    State = Phase.Explanation;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Explanation:
                if (input.MessageOpen) Talk(input, bank);
                else Cross(bank);
                break;
            case Phase.Cross:
                X256 += Horizontal;
                if (X < 3752) break;
                State = Phase.Aim;
                Timer = 30;
                Right = false;
                Cursor = bank.Select(0);
                break;
            case Phase.Aim:
                if (--Timer != 0) break;
                State = Phase.Strike;
                Cursor = bank.Select(8);
                result.Music = 0x19;
                break;
            case Phase.Strike:
                if ((Cursor.Flags & 64) != 0)
                {
                    result.ClearFloor = !Cleared;
                    result.OpenFloor = result.Tremor = true;
                    Cleared = true;
                    Timer = 60;
                    State = Phase.Debris;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Debris:
                if (--Timer < 0)
                {
                    result.OpenRight = true;
                    result.Message = 0x14;
                    State = Phase.Farewell;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Farewell:
                if (input.MessageOpen) Talk(input, bank);
                else
                {
                    Run(0x380, bank);
                    State = Phase.Leave;
                }
                break;
            case Phase.Leave:
                X256 += Horizontal;
                if (X > input.CameraX + 319)
                {
                    result.Release = true;
                    State = Phase.Done;
                }
                break;
        }
        return result;
    }

    public bool DashEffects => State is Phase.StepBack or Phase.Approach or Phase.Cross or Phase.Leave ||
        State == Phase.Chase && Timer == 0 || State == Phase.Fight && Rushing;

    private void Cross(X2HunterAnimation bank)
    {
        State = Phase.Cross;
        Run(0x380, bank);
    }

    private void WaitForPlayer(X2HunterAnimation bank)
    {
        Right = false;
        State = Phase.WaitForX;
        Cursor = bank.Select(9);
        Timer = 30;
    }
}
