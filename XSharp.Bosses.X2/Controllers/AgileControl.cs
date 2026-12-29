using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>The sword fight in the roaming type-three $36 slot. Speeds
/// are in 1/256 pixel per visit, positive upward for vertical motion.</summary>
[XSharp.Serialization.Serializable]
public sealed class AgileControl
{
    public enum Phase
    {
        Arrival, Landing, OpeningText, Opening, Drawing, Fill, Fight, Lethal,
        Frozen, WaitForFloor, Farewell, Exit, Finished
    }

    public enum Attack { Choose, Dash = 2, Blade = 4, Wait = 6, Turn = 8, Celebrate = 10 }

    public readonly record struct Input(int PlayerX, int PlayerY, int Frame,
        Func<byte> NextRandom, Func<int, int, CollisionData> MaterialAt)
    {
        public bool PlayerDead { get; init; }
        public bool MessageOpen { get; init; }
        public bool WasVisible { get; init; } = true;
        public Func<int, int, bool>? Dust { get; init; }
        public Action<bool>? Scan { get; init; }
    }

    public struct Output
    {
        public byte? Message;
        public bool? LowBlade;
        public bool StartFight, Freeze, Recover, Release, Echoes, Done, DashCue;
    }

    public Phase State { get; private set; }
    public Attack Action { get; private set; }
    public int Step { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool FacingRight { get; private set; }
    public int Health { get; private set; }
    public int Flash { get; private set; }
    public int Receiver { get; private set; } = 7;
    public int Timer { get; private set; }
    public int DustCount { get; private set; }
    public bool Grounded { get; private set; }
    public bool AtWall { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }
    private bool firstMeeting;
    private ushort[] heights = new ushort[128];
    private int head;

    public void Enter(int cameraX, int cameraY, bool firstMeeting, X2HunterAnimation bank)
    {
        this.firstMeeting = firstMeeting;
        X256 = (cameraX + 208) << 8;
        Y256 = cameraY << 8;
        Timer = 20;
        ResetTrail();
        Cursor = bank.Select(0);
    }

    private void ResetTrail()
    {
        Array.Fill(heights, (ushort)Y);
        head = 0;
    }

    private void Remember()
    {
        heights[head] = (ushort)Y;
        head = (head + 1) & 127;
    }

    // $04:BB81 advances the ring on every remaining departure
    // visit, including the one that requests the part message.
    internal void DrainTrail()
    {
        if (State == Phase.Finished) head = (head + 1) & 127;
    }

    // $04:BC92. The two children read eight and sixteen words behind
    // the cursor. Neither one tests the parent's current height.
    public int? Afterimage(int role)
    {
        if (role is not (1 or 2)) throw new ArgumentOutOfRangeException(nameof(role));
        int y = heights[(head - 8 * role) & 127];
        return y == ushort.MaxValue ? null : y;
    }

    public Output Advance(Input input, X2HunterAnimation bank)
    {
        Output output = default;
        int oldX = X256, oldY = Y256;
        switch (State)
        {
            case Phase.Arrival:
                Fall();
                if (Timer > 0) Timer--;
                else Resolve(input, oldX, oldY);
                if (Grounded)
                {
                    heights[head] = ushort.MaxValue;
                    State = Phase.Landing;
                    Timer = 32;
                }
                else Remember();
                break;
            case Phase.Landing:
                head = (head + 1) & 127;
                if (--Timer != 0) break;
                State = firstMeeting ? Phase.OpeningText : Phase.Opening;
                if (firstMeeting) output.Message = 0x1A;
                break;
            case Phase.OpeningText:
                if (!input.MessageOpen) State = Phase.Opening;
                break;
            case Phase.Opening:
                if (Cursor.Marker)
                {
                    State = Phase.Drawing;
                    Cursor = bank.Select(1);
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Drawing:
                if (Cursor.Marker)
                {
                    Timer = 2;
                    State = Phase.Fill;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Fill:
                if (--Timer != 0) break;
                Timer = 2;
                if (Health < 32) Health++;
                else
                {
                    State = Phase.Fight;
                    output.StartFight = true;
                }
                break;
            case Phase.Fight:
                Fight(input, bank, ref output);
                if (Flash > 0 && --Flash == 0) Receiver = 7;
                input.Scan?.Invoke(false);
                Resolve(input, oldX, oldY);
                break;
            case Phase.Lethal:
                State = Phase.Frozen;
                Timer = 60;
                output.Recover = output.Freeze = true;
                break;
            case Phase.Frozen:
                if (--Timer != 0) break;
                output.Release = true;
                if (Grounded) SayFarewell(input, bank, ref output);
                else State = Phase.WaitForFloor;
                break;
            case Phase.WaitForFloor:
                Fall();
                Resolve(input, oldX, oldY);
                if (Grounded) SayFarewell(input, bank, ref output);
                break;
            case Phase.Farewell:
                if (!input.MessageOpen)
                {
                    State = Phase.Exit;
                    ResetTrail();
                    output.Echoes = true;
                    Upward = 2048;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Exit:
                if (input.WasVisible)
                {
                    Y256 -= Upward;
                    Remember();
                }
                else
                {
                    heights[head] = ushort.MaxValue;
                    Timer = 32;
                    State = Phase.Finished;
                    output.Done = true;
                }
                break;
        }
        return output;
    }

    public bool ReceiveAppliedDamage(int amount)
    {
        if (State != Phase.Fight || amount <= 0 || Receiver is not (5 or 7)) return false;
        Health = System.Math.Max(0, Health - amount);
        if (Health == 0)
        {
            State = Phase.Lethal;
            return true;
        }
        Flash = 60;
        Receiver = 5;
        return false;
    }

    private void SayFarewell(Input input, X2HunterAnimation bank, ref Output output)
    {
        State = Phase.Farewell;
        Cursor = bank.Select(0);
        FacingRight = input.PlayerX >= X;
        output.Message = 0x1B;
    }

    private void Fall()
    {
        Upward -= 64;
        X256 += Horizontal;
        Y256 -= Upward;
    }

    private void Resolve(Input input, int oldX, int oldY)
    {
        var contact = X2FlatTerrain.Resolve(X256, Y256, oldX, oldY, Upward, 0, 3, 10, 27, 4, input.MaterialAt);
        X256 = contact.X256;
        Y256 = contact.Y256;
        Grounded = contact.Floor;
        AtWall = contact.Wall;
    }

    // $04:BD6F gives the equality at either side to a different row.
    public static Attack Choose(int dx, int dy, bool facingRight, bool playerDead, Func<byte> nextRandom)
    {
        if (playerDead) return Attack.Celebrate;
        int column = nextRandom() & 7;
        if (dx is > -16 and <= 16) return column < 2 ? Attack.Blade : Attack.Wait;
        if ((dx <= -16) == facingRight) return Attack.Turn;
        if (dy <= -32) return column < 6 ? Attack.Blade : Attack.Wait;
        if (column >= 6) return Attack.Blade;
        return (column & 1) != 0 ? Attack.Dash : Attack.Wait;
    }

    private void Begin(Attack action)
    {
        Action = action;
        Step = 0;
    }

    private void Fight(Input input, X2HunterAnimation bank, ref Output output)
    {
        switch (Action)
        {
            case Attack.Choose:
                Cursor = bank.Select(2);
                Begin(Choose(input.PlayerX - X, input.PlayerY - Y, FacingRight, input.PlayerDead, input.NextRandom));
                break;
            case Attack.Dash:
                if (Step == 0)
                {
                    Step = 1;
                    Horizontal = FacingRight ? 1280 : -1280;
                    DustCount = 0;
                    Cursor = bank.Select(7);
                    break;
                }
                output.DashCue = (input.Frame & 7) == 0;
                if (DustCount < 6 && (input.Frame & 3) == 0 && input.Dust?.Invoke(X, Y + 28) == true)
                    DustCount++;
                // The leading strike has its own box and resistance row.
                // It still runs when the previous sweep stopped the body.
                int row = Receiver;
                Receiver = 0;
                input.Scan?.Invoke(true);
                Receiver = row;
                if (AtWall) Begin(Attack.Choose);
                else
                {
                    X256 += Horizontal;
                    Cursor = bank.Advance(Cursor);
                }
                break;
            case Attack.Blade:
                Blade(input, bank, ref output);
                break;
            case Attack.Wait:
                if (Step == 0)
                {
                    Step = 1;
                    Cursor = bank.Select(2);
                    Timer = 64;
                }
                else if (--Timer == 0) Begin(Attack.Choose);
                else Cursor = bank.Advance(Cursor);
                break;
            case Attack.Turn:
                FacingRight = input.PlayerX >= X;
                Begin(Attack.Choose);
                break;
            case Attack.Celebrate:
                if (Step == 0)
                {
                    Step = 1;
                    FacingRight = input.PlayerX >= X;
                    Cursor = bank.Select(0);
                }
                else Cursor = bank.Advance(Cursor);
                break;
        }
    }

    private void Blade(Input input, X2HunterAnimation bank, ref Output output)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Cursor = bank.Select(3);
                break;
            case 2:
                if (Cursor.Marker)
                {
                    Step = 4;
                    Timer = 15;
                    Upward = 2048;
                    output.LowBlade = input.PlayerY > Y - 32;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case 4:
                if (--Timer == 0)
                {
                    Step = 6;
                    Cursor = bank.Select(5);
                    Horizontal = 0;
                    Upward = 512;
                }
                Y256 -= Upward;
                break;
            case 6:
                // $04:BA28 reads the preceding support bit, then still
                // integrates once after installing the landing pose.
                if (Grounded)
                {
                    Step = 8;
                    Cursor = bank.Select(6);
                }
                Fall();
                break;
            case 8:
                if (Cursor.Marker) Begin(Attack.Choose);
                else Cursor = bank.Advance(Cursor);
                break;
        }
    }
}
