using static XSharp.Bosses.X2.MechaniloidArt;

namespace XSharp.Bosses.X2;

/// <summary>X2 $07:937B. The moving BG2 owner drives six separate roles.
/// Velocities use 8.8 pixels per visit and positive upward is subtracted.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class MechaniloidControl
{
    public enum Phase { Loading = -1, Entry = 0, Wait, Assemble, Intro, Fill, Battle, Lethal, Hold, Drop, Pulse, Parity, Window, Scatter, Fade, Delay, Victory }
    public enum Move { Fall = 2, WalkLeft = 4, Stomp = 6, Crouch = 8, Cross = 10, Turn = 12, Jump = 14, Swing = 16, Punch = 18, Watch = 20, Open = 22 }

    public Phase State { get; private set; }
    public Move Action { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public int Gauge { get; private set; }
    public int Health { get; private set; } = 32;
    public int Flash { get; private set; }
    public int HeadX => State < Phase.Scatter ? X + headOffset : debrisX >> 8;
    public int HeadY => State < Phase.Scatter ? Y - 103 : debrisY >> 8;
    public int Pose { get; private set; }
    public bool FacingRight { get; private set; }
    public int EyePose { get; private set; } = 1;
    public int Cue { get; private set; }
    public int Shake { get; private set; }
    public int Brightness { get; private set; }
    public bool White { get; private set; }
    public int WindowRadius { get; private set; }
    public int WindowCenter { get; private set; }
    public bool Assembled => State >= Phase.Intro && State < Phase.Scatter;
    public bool Defeated => State >= Phase.Lethal;
    private Move next;
    private int motion, eyes, headAction, headClock, headOffset, headSpeed, spacing, growth;
    private bool respond;

    public void RequestEntry() => RequestEntry(false);

    // $07:9362 posts set $0A. A live loader owns the entire wait.
    // Preloaded stages have no decoder. At the hatch the first $1E
    // visit is index zero, and the owner polls before slot one releases.
    // The two measured paths first pass the poll at +46 and +47.
    internal void RequestEntry(bool streamed, byte? hatchPaletteLevel = null)
    {
        State = Phase.Loading;
        Timer = streamed ? 0 : hatchPaletteLevel switch
        {
            null => 46, // Direct entry, without the floor-panel handoff.
            2 => 47 + 1, // Sustained charge on the second resource.
            _ => 46 + 1
        };
    }

    public void Enter(int playerX)
    {
        X256 = (playerX + 120) << 8;
        Y256 = 688 << 8;
        Timer = 33;
        State = Phase.Wait;
    }

    public void Advance(int playerX, bool inReach, int cameraX, bool odd, Func<byte> random, int cameraY = 0)
        => Advance(playerX, inReach, cameraX, odd, random, cameraY, false);

    internal void Advance(int playerX, bool inReach, int cameraX, bool odd, Func<byte> random,
        int cameraY, bool graphicsBusy)
    {
        Cue = Shake = 0;
        int oldX = X, oldY = Y;
        if (Defeated)
        {
            Defeat(cameraX, odd);
            if (State >= Phase.Scatter) ScatterHead(cameraX, cameraY, odd, random);
            return;
        }
        if (Flash > 0) Flash--;
        switch (State)
        {
            case Phase.Entry: Enter(playerX); return;
            case Phase.Loading:
                // $07:937B reads $0040 before slot one runs. The last
                // decoder poll and even the last upload can precede its
                // release. Read X only on the first free actor visit.
                if (Timer > 0) Timer--;
                if (Timer == 0 && !graphicsBusy) Enter(playerX);
                return;
            case Phase.Wait:
                if (--Timer == 0) State = Phase.Assemble;
                return;
            case Phase.Assemble:
                // $07:93E5 spends one admission before the outer allocation.
                if (Step++ == 0) return;
                Assemble();
                State = Phase.Intro;
                Change(Move.Fall);
                return;
        }
        switch (Action)
        {
            case Move.Fall: Fall(playerX, inReach, random); break;
            case Move.Open: Open(); break;
            case Move.WalkLeft: case Move.Crouch: case Move.Cross: Walk(playerX); break;
            case Move.Stomp: Stomp(); break;
            case Move.Turn: Turn(playerX, inReach, random); break;
            case Move.Jump: Jump(playerX); break;
            case Move.Punch: case Move.Swing: case Move.Watch: Attack(playerX, inReach, random); break;
        }
        AdvanceLinks(X - oldX, Y - oldY, playerX);
    }

    private void Change(Move action)
    {
        Action = action;
        Step = 0;
    }

    private void StartMotion(int selector, int row)
    {
        motion = Program(selector) + 3 + row * 8;
        ReadMotion();
    }

    // $07:A33E reads the owner velocity from one of the four foot rows,
    // then advances by the full 35-byte block, even past the last motion.
    private void ReadMotion()
    {
        Timer = Read(motion);
        Horizontal = Word(motion + 4);
        Upward = Word(motion + 6);
        motion += 35;
    }

    private void ContinueMotion()
    {
        if (Timer == 0) Timer = 255;
        else if (--Timer == 0) ReadMotion();
    }

    private int Confine()
    {
        int flags = 0;
        if (X >= 7536) { X256 = 7536 * 256 + (X256 & 255); flags |= 1; }
        if (X < 6800) { X256 = 6800 * 256 + (X256 & 255); flags |= 2; }
        if (Y >= 1200) { Y256 = 1200 * 256 + (Y256 & 255); flags |= 4; }
        return flags;
    }

    private int Gravity(int limit)
    {
        Upward -= 64;
        X256 += Horizontal;
        Y256 -= Upward;
        // Only the signed high byte is capped, after movement.
        if (Upward < -limit * 256) Upward = -limit * 256 + (Upward & 255);
        return Confine();
    }

    private void Fall(int playerX, bool inReach, Func<byte> random)
    {
        if (Step == 0)
        {
            Step = 2;
            Completed = 0;
            Follow &= 127;
            Upward = 0;
        }
        else if (Step == 2)
        {
            if ((Gravity(8) & 4) == 0) return;
            Step = 4;
            Cue = 0x25;
            Shake = 72;
            Request(2, 12);
            StartMotion(0, 3);
        }
        else
        {
            Follow |= 0x83;
            if ((Completed & 12) == 12)
            {
                if (State == Phase.Intro)
                {
                    Change(Move.Open);
                    eyes = 0;
                    return;
                }
                Choose(playerX, inReach, random);
            }
            Y256 -= Upward;
            ContinueMotion();
        }
    }

    private void Open()
    {
        if (Step == 0)
        {
            if (++eyes < 104)
            {
                EyePose = eyes switch { < 20 => 1, < 42 => 2, < 48 => 9, < 54 => 3, _ => 9 };
                if (eyes == 43) Cue = 0x74;
                if (eyes == 103) EyePose = 0;
                return;
            }
            State = Phase.Fill;
            Step = 1;
            Timer = 2;
        }
        else if (--Timer == 0)
        {
            Timer = 2;
            if (Gauge < 32) { Gauge++; Cue = 0x15; }
            else { State = Phase.Battle; Change(Move.WalkLeft); }
        }
    }

    private void Walk(int playerX)
    {
        if (Action == Move.Crouch)
        {
            // $07:983F compresses the legs in place, then launches at X.
            if (Step == 0)
            {
                Step = 1;
                Follow &= 127;
                Request(8, 15);
                StartMotion(9, 3);
                return;
            }
            Follow |= 128;
            if ((Completed & 12) == 12) Change(Move.Jump);
            Y256 -= Upward;
            ContinueMotion();
            return;
        }
        if (Step == 0)
        {
            Step = 1;
            Follow &= 127;
            Request((int)Action, Action == Move.WalkLeft ? 63 : 15);
            StartMotion(3, 0);
            X256 &= ~255;
            Horizontal = -Horizontal;
            X256 += Horizontal;
            return;
        }
        if ((Completed & 12) == 12)
        {
            next = Action == Move.WalkLeft ? Move.Cross :
                playerX < X ? Move.Swing : 0;
            Change(Move.Stomp);
            if (next == Move.Cross) return;
        }
        X256 += Horizontal;
        Confine();
        if (Timer == 1)
        {
            ReadMotion();
            Horizontal = -Horizontal;
        }
        else Timer = (Timer - 1) & 255;
    }

    private void Stomp()
    {
        if (Step == 0)
        {
            Step = 2;
            Follow &= 127;
            Request(6, 12);
            Cue = 0x25;
            Shake = 60;
            StartMotion(4, 3);
        }
        else if (Step == 2)
        {
            Follow |= 128;
            if ((Completed & 12) == 12) Step = 4;
            Y256 -= Upward;
            ContinueMotion();
        }
        else if ((Follow & 63) == 0) Change(next == 0 ? Move.Turn : next);
    }

    private void Turn(int playerX, bool inReach, Func<byte> random)
    {
        if (Step == 0)
        {
            Step = 1;
            Follow &= 127;
            Request(12, 63);
            StartMotion(24, 3);
            X256 += Horizontal;
            return;
        }
        Follow |= 128;
        if ((Completed & 19) == 19) Choose(playerX, inReach, random);
        else { X256 += Horizontal; ContinueMotion(); }
    }

    private void Jump(int playerX)
    {
        if (Step == 0)
        {
            Step = 2;
            Follow &= 127;
            Request(14, 15);
            StartMotion(11, 3);
        }
        else if (Step == 2)
        {
            Follow |= 128;
            Y256 -= Upward;
            if ((Completed & 12) != 12) { ContinueMotion(); return; }
            Step = 4;
            int delta = (playerX - X) >> 6;
            Horizontal = delta == 0 ? 128 : (short)((delta << 8) | (delta < 0 ? 255 : 0));
            Upward = 2560;
        }
        else
        {
            Follow &= 127;
            Gravity(8);
            if (Upward < 0) Change(Move.Fall);
        }
    }

    private void Choose(int playerX, bool inReach, Func<byte> random)
    {
        var move = inReach && (uint)(playerX - X) >= 128 ? Move.Punch :
            X >= 6816 && playerX < X ? Move.WalkLeft : Move.Crouch;
        Change((random() & 1) == 0 ? Move.Watch : move);
    }

    private void Attack(int playerX, bool inReach, Func<byte> random)
    {
        int mask = Action == Move.Watch ? 16 : Action == Move.Swing ? 3 : 1;
        if (Step == 0) { Step = 1; Request((int)Action, mask); return; }
        if ((Completed & mask) != mask) return;
        if (Action == Move.Watch)
        {
            Choose(playerX, inReach, random);
            if (Action == Move.Watch) Action = Move.Punch;
        }
        else if (Action == Move.Swing) Change(Move.Turn);
        else Choose(playerX, inReach, random);
    }
}
