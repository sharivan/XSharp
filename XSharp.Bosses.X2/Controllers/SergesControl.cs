using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>Serges in a roaming Hunter room. The platform and its
/// shield have their own turns, even while the body is in the air.</summary>
[XSharp.Serialization.Serializable]
public sealed class SergesControl
{
    public enum Phase
    {
        Arrival, Hold, OpeningText, Opening, Fill, Fight, Lethal, Frozen,
        Fall, Farewell, Exit, Retiring, Finished
    }

    public enum Attack { Choose, Travel, Plant, Recoil, Wait, Spin, Delay }

    public readonly record struct Input(int PlayerX, Func<byte> NextRandom, Func<int, int, CollisionData> MaterialAt)
    {
        public bool FirePressed { get; init; }
        public bool MessageOpen { get; init; }
        public bool WasVisible { get; init; } = true;
        public Action? Scan { get; init; }
        public Action? Contact { get; init; }
    }

    public struct Output
    {
        public byte? Message;
        public int? Mine, ShotAngle;
        public bool OpeningShot, StartFight, Freeze, Recover, Release, Done;
        public int ProjectedAngle, ProjectedSlice;
        public bool Project, Publish;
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
    public int Acceleration { get; private set; }
    public bool FacingRight { get; private set; }
    public int Health { get; private set; }
    public int Flash { get; private set; }
    public int Receiver { get; private set; } = 9;
    public int Timer { get; private set; }
    public int Angle { get; private set; }
    public int Slice { get; private set; }
    public int Armed { get; internal set; }
    public int Mines { get; private set; }
    public int MineAnchor { get; private set; }
    public bool Grounded { get; private set; }
    public bool AtWall { get; private set; }
    public bool PlatformLocked { get; private set; }
    public bool PlatformTravel { get; private set; }
    public bool PlatformDeploy { get; private set; }
    public bool Rotating { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }

    private bool firstMeeting;
    private int left, top;

    public void Enter(int cameraX, int cameraY, bool firstMeeting, X2HunterAnimation bank)
    {
        left = cameraX;
        top = cameraY;
        this.firstMeeting = firstMeeting;
        X256 = (left + 208) << 8;
        Y256 = top << 8;
        Upward = -2048;
        Acceleration = 64;
        PlatformLocked = true;
        Cursor = bank.Select(0);
    }

    public Output Advance(Input input, X2HunterAnimation bank)
    {
        Output output = default;
        int oldX = X256, oldY = Y256;
        switch (State)
        {
            case Phase.Arrival:
                Rise();
                Upward = System.Math.Min(-256, Upward);
                Resolve(oldX, oldY, input);
                if (Grounded)
                {
                    State = Phase.Hold;
                    Timer = 30;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Hold:
                if (--Timer != 0) break;
                State = firstMeeting ? Phase.OpeningText : Phase.Opening;
                Cursor = bank.Select(1);
                if (firstMeeting) output.Message = 0x1E;
                break;
            case Phase.OpeningText:
                if (!input.MessageOpen) State = Phase.Opening;
                break;
            case Phase.Opening:
                if ((Cursor.Flags & 64) != 0) output.OpeningShot = true;
                if (Cursor.Marker)
                {
                    State = Phase.Fill;
                    PlatformLocked = false;
                    Timer = 2;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Fill:
                if (--Timer != 0) break;
                if (Health < 32)
                {
                    Timer = 2;
                    Health++;
                }
                else
                {
                    State = Phase.Fight;
                    Begin(Attack.Delay);
                    Timer = 20;
                    output.StartFight = true;
                }
                break;
            case Phase.Fight:
                Fight(input, bank, ref output);
                if (Flash > 0 && --Flash == 0) Receiver = 9;
                Resolve(oldX, oldY, input);
                // The shield runs later in the type-three scan. Its last
                // write at $29:9FE0 inhibits this visit to the body.
                if (Armed == 0) input.Scan?.Invoke();
                if (State != Phase.Fight) break;
                if (Action is Attack.Choose or Attack.Travel && input.FirePressed) Begin(Attack.Wait);
                input.Contact?.Invoke();
                break;
            case Phase.Lethal:
                State = Phase.Frozen;
                Timer = 60;
                output.Recover = output.Freeze = true;
                break;
            case Phase.Frozen:
                if (--Timer != 0) break;
                output.Release = true;
                Rotating = false;
                Cursor = bank.Select(2);
                if (Grounded) Farewell(input, ref output);
                else State = Phase.Fall;
                break;
            case Phase.Fall:
                Fall();
                Resolve(oldX, oldY, input);
                if (Grounded) Farewell(input, ref output);
                break;
            case Phase.Farewell:
                if (!input.MessageOpen)
                {
                    State = Phase.Exit;
                    PlatformLocked = true;
                    Horizontal = Upward = 0;
                    Acceleration = 64;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Phase.Exit:
                if (!input.WasVisible) State = Phase.Retiring;
                Rise();
                break;
            case Phase.Retiring:
                State = Phase.Finished;
                output.Done = true;
                break;
        }
        return output;
    }

    private void Farewell(Input input, ref Output output)
    {
        FacingRight = input.PlayerX >= X;
        State = Phase.Farewell;
        output.Message = 0x1F;
    }

    public bool ReceiveAppliedDamage(int amount)
    {
        if (State != Phase.Fight || amount <= 0 || Receiver is not (5 or 9)) return false;
        Health = System.Math.Max(0, Health - amount);
        if (Health == 0)
        {
            State = Phase.Lethal;
            return true;
        }
        if (Action != Attack.Spin) Begin(Attack.Recoil);
        Flash = 60;
        Receiver = 5;
        return false;
    }

    private void Resolve(int oldX, int oldY, Input input)
    {
        // $29:9B62 sets the no-lookahead flag for the arrival sweep.
        // Combat and the last fall leave the normal four-pixel probe.
        var contact = X2FlatTerrain.Resolve(X256, Y256, oldX, oldY, Upward, 0, 15, 15, 33, 8,
            input.MaterialAt, flight: State == Phase.Arrival);
        X256 = contact.X256;
        Y256 = contact.Y256;
        Grounded = contact.Floor;
        AtWall = contact.Wall;
    }

    private void Rise()
    {
        Upward += Acceleration;
        Y256 -= Upward;
    }

    private void Fall()
    {
        X256 += Horizontal;
        Upward -= Acceleration;
        Y256 -= Upward;
    }

    private void Begin(Attack action)
    {
        Action = action;
        Step = 0;
    }

    // $29:9E7B tests (anchor - X + 4) as an unsigned word.
    public static int FindAnchor(int x, int cameraX, int occupied)
    {
        for (int i = 4; i >= 0; i--)
            if ((ushort)(AnchorX(i, cameraX) - x + 4) < 8)
                return (occupied & (1 << i)) == 0 ? i : -1;
        return -1;
    }

    public static int AnchorX(int index, int cameraX) => cameraX + 32 + 48 * index;

    public void ReleaseMine(int index) => Mines &= ~(1 << index);

    private void Fight(Input input, X2HunterAnimation bank, ref Output output)
    {
        switch (Action)
        {
            case Attack.Delay:
                if (--Timer == 0) Begin(Attack.Choose);
                break;
            case Attack.Choose:
                Begin((input.NextRandom() & 3) == 0 ? Attack.Spin : Attack.Travel);
                PlatformTravel = false;
                break;
            case Attack.Travel:
                if (Step == 0)
                {
                    Step = 1;
                    FacingRight = input.PlayerX >= X;
                    Horizontal = FacingRight ? 256 : -256;
                    Timer = (input.NextRandom() & 63) + 16;
                    PlatformTravel = true;
                    Cursor = bank.Select(3);
                    break;
                }
                if (--Timer == 0) Begin(Attack.Choose);
                X256 += Horizontal;
                int anchor = FindAnchor(X, left, Mines);
                if (anchor >= 0)
                {
                    MineAnchor = anchor;
                    Begin(Attack.Plant);
                }
                break;
            case Attack.Plant:
                if (Step == 0)
                {
                    Step = 1;
                    PlatformDeploy = true;
                    Cursor = bank.Select(4);
                    break;
                }
                PlatformDeploy = false;
                if ((Cursor.Flags & 64) != 0)
                {
                    // Occupancy is latched before the allocator runs.
                    Mines |= 1 << MineAnchor;
                    output.Mine = MineAnchor;
                }
                if (Cursor.Marker)
                {
                    Begin(Attack.Travel);
                    PlatformTravel = true;
                }
                Cursor = bank.Advance(Cursor);
                break;
            case Attack.Recoil:
                if (Step == 0)
                {
                    Step = 1;
                    PlatformTravel = true;
                    Cursor = bank.Select(5);
                    break;
                }
                if (Cursor.Marker) Begin(Attack.Spin);
                Cursor = bank.Advance(Cursor);
                break;
            case Attack.Wait:
                if (Step == 0)
                {
                    Step = 1;
                    PlatformTravel = true;
                    Timer = 60;
                    Cursor = bank.Select(2);
                    break;
                }
                if (--Timer == 0) Begin(Attack.Choose);
                Cursor = bank.Advance(Cursor);
                break;
            case Attack.Spin:
                Spin(input, bank, ref output);
                break;
        }
    }

    // The gate runs after the slice counter wraps and before a positive
    // wait is spent. A missed projectile allocation is not retried.
    public static bool CanFire(int y, int cameraY, int slice, int wait) => wait == 0 && slice == 0 && y <= cameraY + 96;

    private void Spin(Input input, X2HunterAnimation bank, ref Output output)
    {
        if (Step == 0)
        {
            Step = 1;
            PlatformTravel = Rotating = true;
            FacingRight = input.PlayerX >= X;
            Horizontal = FacingRight ? 256 : -256;
            Upward = 1152;
            Acceleration = 24;
            Slice = Angle = 0;
            Timer = 30;
            Grounded = false;
        }
        Armed = 0; // $29:9D60, including continuing spin visits.
        if (Grounded)
        {
            Begin(Attack.Choose);
            Rotating = false;
            Cursor = bank.Select(2);
        }
        Fall();
        output.Project = true;
        output.ProjectedAngle = Angle;
        output.ProjectedSlice = Slice;
        if (++Slice == 3)
        {
            Slice = 0;
            Angle = (Angle - 32) & 511;
            output.Publish = true;
        }
        if (CanFire(Y, top, Slice, Timer)) output.ShotAngle = Angle;
        if (Timer > 0) Timer--;
    }
}
