using XSharp.Engine.Parity;

namespace XSharp.Bosses.X2;

/// <summary>Shared $1F53, $1F54, $1F56 handshake, scoped to a single boss.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagnaCentipedeTailVolley
{
    public int Mask { get; private set; }
    public int Ready { get; private set; }
    public int Delay { get; private set; }
    public bool Complete => Mask == 0xF0;
    private int missing;
    private int orbiters;

    public void Begin(int allocated, bool lowHealth)
    {
        // Rejected slots must never leave the owner waiting on a nonexistent part.
        missing = ~allocated & 15;
        Mask = missing;
        Ready = Delay = 0;
        orbiters = (lowHealth ? 7 : 3) & allocated;
        if (orbiters == 0) Recall();
    }

    internal void Outside(int role) => Mask |= 1 << role;
    internal void Arrive(int role) => Ready |= 1 << role;
    internal bool CanOrbit => Ready == orbiters;
    internal int StartDelay(int frame) => Delay == 0 ? Delay = (frame & 63) + 60 : Delay;
    internal void Recall() => Mask = 255 & ~missing;
    internal void Returned(int role) => Mask &= ~(1 << role);
    internal bool Returning => Mask >= 0xF0;
}

/// <summary>Projectile $16 at $04:D018. Horizontal and downward velocities are signed Q8.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagnaCentipedeTailControl
{
    public enum Phase
    {
        Launch, Outside, Approach, Align, Seek, Standby, Surround, WaitForOthers,
        Orbit, Aim, Rush, Hold, Return, Attached, Broken, Removed
    }
    public Phase State { get; private set; }
    public int Role { get; private set; }
    public int Script => Role == 3 ? 0x19 : 0x18;
    public int Age { get; private set; }
    public int Health { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Downward { get; private set; }
    public int Angle { get; private set; }
    public int Speed { get; private set; }
    public int Delay { get; private set; }
    public bool Visible { get; private set; }
    public bool Collision { get; private set; }
    public byte Cue { get; private set; }
    public bool Right { get; private set; }
    public bool Inverted { get; private set; }
    private bool low;
    private int previousX, previousY, aimX, aimY, turn;
    private int OffsetX => (Right ? -1 : 1) * (Role switch { 0 => 2, 1 => 7, 2 => 11, _ => 13 });
    private int OffsetY => (Inverted ? 1 : -1) * (Role switch { 0 => 16, 1 => 18, 2 => 24, _ => 30 });

    public void Begin(int role, int x, int y, bool right, bool inverted, bool lowHealth, int left, int top)
    {
        Role = role;
        Right = right;
        Inverted = inverted;
        low = lowHealth;
        Health = 6;
        Angle = role * 128;
        Speed = 1024;
        Place(x + OffsetX, y + OffsetY);
        Visible = OnScreen(left, top);
    }

    private void Place(int x, int y)
    {
        X256 = ((x & 65535) << 8) | (X256 & 255);
        Y256 = ((y & 65535) << 8) | (Y256 & 255);
    }

    private void Move()
    {
        X256 = (X256 + Horizontal) & 0xFFFFFF;
        Y256 = (Y256 + Downward) & 0xFFFFFF;
    }

    private void Project()
    {
        var v = X2Cx4Geometry.Velocity(Angle, Speed);
        Horizontal = v.X.RawValue >> 8;
        Downward = -(v.Y.RawValue >> 8);
    }

    private void Aim(int dx, int dy)
    {
        double length = System.Math.Sqrt(dx * dx + dy * dy);
        Horizontal = length == 0 ? 0 : (int)(dx * 1024 / length);
        Downward = length == 0 ? 1024 : (int)(dy * 1024 / length);
    }

    private bool OnScreen(int left, int top) =>
        (ushort)(X - left + 32) < 320 && (ushort)(Y - top + 16) < 256;

    public void Break(int draw)
    {
        State = Phase.Broken;
        Horizontal = (draw & 1023) - 512;
        Downward = -1024;
        Collision = false;
    }

    public void Advance(MagnaCentipedeTailVolley volley, int frame, int bossX, int bossY,
        int playerX, int playerY, int left, int top)
    {
        Cue = 0;
        int targetX = bossX + OffsetX, targetY = bossY + OffsetY;
        int dx = playerX + (Role switch { 0 => -32, 1 => 32, _ => 0 }) - X;
        int dy = playerY - (Role == 2 ? 32 : 0) - Y;
        bool animate = false;
        switch (State)
        {
            case Phase.Launch:
                Health = 0;
                if (!Visible)
                {
                    Health = 1;
                    State = Phase.Outside;
                    break;
                }
                Project();
                Move();
                Angle = (Angle + 4) & 511;
                Speed = System.Math.Min(2048, Speed + 64);
                animate = true;
                break;
            case Phase.Outside:
                volley.Outside(Role);
                State = Role == 3 || Role == 2 && !low ? Phase.Standby : Phase.Approach;
                break;
            case Phase.Approach:
                if (volley.Mask != 15) break;
                // CMP #$0F leaves carry set for the first ADC at $04:D135.
                Place(playerX + (Role switch { 0 => -256, 1 => 256, _ => 0 }) + 1,
                    playerY - (Role == 2 ? 256 : 0));
                Angle = Role switch { 0 => 416, 1 => 160, _ => 96 };
                Speed = 1024;
                Project();
                State = Phase.Align;
                break;
            case Phase.Align:
            case Phase.Seek:
                Place(X + playerX - previousX, Y + playerY - previousY);
                dx -= playerX - previousX;
                dy -= playerY - previousY;
                int heading = X2Cx4Geometry.Heading(dx, dy) & 511;
                if (State == Phase.Align)
                {
                    if ((ushort)(heading - Angle + 5) < 10)
                    {
                        State = Phase.Seek;
                        break;
                    }
                    Angle = (Angle + 4) & 511;
                }
                else if (dx * dx + dy * dy < 144)
                {
                    Place(X + dx, Y + dy);
                    Angle = Role switch { 0 => 256, 1 => 0, _ => 384 };
                    Speed = 8192;
                    State = Phase.Surround;
                    break;
                }
                else Angle = heading;
                Project();
                Move();
                animate = true;
                break;
            case Phase.Surround:
                volley.Arrive(Role);
                State = Phase.WaitForOthers;
                break;
            case Phase.WaitForOthers:
                if (volley.CanOrbit)
                {
                    Delay = volley.StartDelay(frame);
                    turn = 8;
                    State = Phase.Orbit;
                }
                Place(X + playerX - previousX, Y + playerY - previousY);
                animate = true;
                break;
            case Phase.Orbit:
                if (--Delay == 0)
                {
                    State = Phase.Aim;
                    break;
                }
                if ((Delay & 15) == 0) Cue = 0x52;
                Project();
                Place(playerX + (Horizontal >> 8), playerY - ((-Downward) >> 8));
                Angle = (Angle + turn) & 511;
                if ((frame & 3) == 0 && turn < 16) turn++;
                animate = true;
                break;
            case Phase.Aim:
                if (Delay == 0)
                {
                    aimX = playerX;
                    aimY = playerY;
                    Delay = 30;
                }
                if (--Delay == 0)
                {
                    Delay = 7;
                    Aim(aimX - X, aimY - Y);
                    State = Phase.Rush;
                }
                animate = true;
                break;
            case Phase.Rush:
                if (--Delay == 0)
                {
                    Cue = 0x53;
                    Delay = 30;
                    State = Phase.Hold;
                }
                Move();
                animate = true;
                break;
            case Phase.Standby:
                if (volley.Returning) State = Phase.Return;
                break;
            case Phase.Hold:
                if (--Delay == 0)
                {
                    volley.Recall();
                    State = Phase.Return;
                }
                else animate = true;
                break;
            case Phase.Return:
                Aim(targetX - X, targetY - Y);
                Move();
                int rx = targetX - X, ry = targetY - Y;
                if (rx * rx + ry * ry < 144)
                {
                    Cue = 0x53;
                    Place(targetX, targetY);
                    volley.Returned(Role);
                    State = Phase.Attached;
                }
                else animate = true;
                break;
            case Phase.Attached:
                if (volley.Complete) State = Phase.Removed;
                break;
            case Phase.Broken:
                if (!Visible) State = Phase.Removed;
                Downward += 64;
                Move();
                animate = true;
                break;
        }
        previousX = playerX;
        previousY = playerY;
        if (animate) Age++;
        Collision = Visible && Health > 0 && State is not (Phase.Broken or Phase.Removed);
        Visible = State != Phase.Removed && OnScreen(left, top);
    }
}
