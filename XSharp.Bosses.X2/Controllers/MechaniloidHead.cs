namespace XSharp.Bosses.X2;

public sealed partial class MechaniloidControl
{
    public bool Freeze { get; private set; }
    public bool Release { get; private set; }
    public bool Detached { get; private set; }
    public bool DrawDebris { get; private set; }
    public int DisplayRadius { get; private set; }
    private int debrisX, debrisY, debrisSpeedX, debrisSpeedY;
    private bool bounced, retired;
    public int Receiver => Flash == 0 ? 3 : 5;
    public byte Response(int column) => Flash != 0 ? WireSpongeContact.Response(5, column) : MechaniloidArt.Response(column);

    // The target is the independent $0A role, never the meter owner.
    public bool Hit(int remaining)
    {
        if (State != Phase.Battle || remaining >= Health) return false;
        Health = System.Math.Max(0, remaining);
        if (Health == 0)
        {
            Flash = 0;
            State = Phase.Lethal;
            Step = 0;
        }
        else
        {
            respond = headAction == 20;
            Flash = respond ? 60 : 59;
        }
        return true;
    }

    private void UpdateHead(int playerX)
    {
        if (headAction == 0) return;
        if (respond)
        {
            respond = false;
            FacingRight = playerX >= X;
            headSpeed = FacingRight ? -1 : 1;
            int command = FacingRight ? 20 : 22;
            // The shoulder controller has already run on this visit.
            groups[2].Command = groups[3].Command = groups[4].Command = command;
            headClock = 0;
            Pose = 4;
            return;
        }
        headClock++;
        switch (headAction)
        {
            case 4:
                Pose = headClock switch { < 32 => 4, < 64 => 5, _ => 6 };
                if (headClock == 65) FinishHead();
                break;
            case 12:
                Pose = headClock switch { < 21 => 6, < 42 => 5, < 63 => 4, _ => 0 };
                if (headClock == 64) FinishHead();
                break;
            case 20 when headSpeed == 0:
                if (headClock == 60) FinishHead();
                break;
            case 20:
                if (headClock == 33)
                {
                    headOffset = headSpeed = Pose = 0;
                    FacingRight = false;
                    FinishHead();
                    break;
                }
                if (headClock == 16) headSpeed = -headSpeed;
                headOffset += headSpeed;
                Pose = headClock switch { < 8 => 4, < 16 => 7, < 24 => 8, < 32 => 7, _ => 4 };
                break;
        }
    }

    private void FinishHead()
    {
        headAction = 0;
        Completed |= 16;
    }

    private void ScatterHead(int left, int top, bool odd, Func<byte> random)
    {
        if (retired) return;
        if (Detached)
        {
            // $07:A12C. The second draw is a speed in subpixels. Unlike
            // the hands, the head doesn't swap the two accumulator bytes.
            debrisX = (left + random()) << 8;
            debrisY = (top - 32) << 8;
            debrisSpeedY = random() & 7;
            Pose = 10;
            FacingRight = false;
            return;
        }
        if (bounced && (HeadX < left - 32 || HeadX >= left + 288 || HeadY < top - 32 || HeadY >= top + 256))
        {
            retired = true;
            DrawDebris = false;
            return;
        }
        DrawDebris = odd;
        if (Brightness != 0) return;
        debrisSpeedY -= 64;
        debrisX += debrisSpeedX;
        debrisY -= debrisSpeedY;
        if (bounced) return;
        if (debrisSpeedY < -5 * 256) debrisSpeedY = -5 * 256 + (debrisSpeedY & 255);
        if (HeadY <= 1456) return;
        bounced = true;
        debrisY = (1456 << 8) | (debrisY & 255);
        debrisSpeedX = ((random() & 7) - 4) << 8;
        debrisSpeedY = 5 << 8;
        Cue = 0x34;
        Shake = 16;
    }

    // $07:989D moves through an accelerating palette pulse train, a
    // screen-relative expansion and independent falling parts. The timing
    // depends on both the death altitude and the actual camera position.
    private void Defeat(int cameraX, bool odd)
    {
        Freeze = Release = Detached = false;
        switch (State)
        {
            case Phase.Lethal:
                if (Step++ == 0) break;
                State = Phase.Hold;
                Freeze = true;
                Timer = 60;
                break;
            case Phase.Hold:
                if (--Timer != 0) break;
                Release = true;
                Horizontal = Upward = 0;
                State = Y < 1200 ? Phase.Drop : Phase.Pulse;
                Timer = spacing = 20;
                break;
            case Phase.Drop:
                if (Gravity(5) == 0) break;
                Cue = 0x25;
                Shake = 60;
                State = Phase.Pulse;
                break;
            case Phase.Pulse:
                White = --Timer == 0;
                if (!White) break;
                Timer = spacing;
                Cue = 0x75;
                if (--spacing > 0) break;
                State = Phase.Parity;
                Timer = 60;
                break;
            case Phase.Parity:
                White = odd;
                if (odd) Cue = 0x75;
                if (--Timer > 0) break;
                WindowCenter = System.Math.Clamp(X - cameraX, 0, 255);
                growth = 1;
                WindowRadius = 0;
                State = Phase.Window;
                Cue = 0x29;
                break;
            case Phase.Window:
                DisplayRadius = WindowRadius;
                if (WindowRadius > WindowCenter && WindowCenter + WindowRadius >= 255)
                {
                    State = Phase.Scatter;
                    Detached = true;
                    Timer = 120;
                }
                WindowRadius += growth;
                growth = System.Math.Min(16, growth + 2);
                Brightness = System.Math.Min(31, Brightness + 2);
                break;
            case Phase.Scatter:
                if (--Timer == 0) State = Phase.Fade;
                break;
            case Phase.Fade:
                if (--Brightness > 0) break;
                State = Phase.Delay;
                Timer = 255;
                break;
            case Phase.Delay:
                if (--Timer == 0) State = Phase.Victory;
                break;
        }
    }
}
