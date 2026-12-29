using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>Projectile $0B ($02:D9AD). Q8 positions and velocities. Positive Y speed is upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class CrystalSnailProjectile
{
    public enum Phase { New, Flight, Floor, Wall, Capture, Grow, Bounce, Hold, Shatter, Retire, Removed }

    public Phase State { get; private set; }
    internal void Displace(int dx, int dy)
    {
        X = (X + (dx << 8)) & 0xFFFFFF;
        Y = (Y + (dy << 8)) & 0xFFFFFF;
    }

    public int X { get; private set; }
    public int Y { get; private set; }
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool Right { get; private set; }
    public int Timer { get; private set; }
    public int Script { get; private set; }
    public int Age { get; private set; }
    public bool Grounded { get; private set; }
    public bool Holding => State is >= Phase.Capture and <= Phase.Hold;
    public bool Shake { get; private set; }
    public bool Sound { get; private set; }
    private int wall;

    public static CrystalSnailProjectile Create(int x, int y, bool right, int direction)
        => Create(x, y, right, direction, 0, 0);

    internal static CrystalSnailProjectile Create(int x, int y, bool right, int direction,
        byte fractionX, byte fractionY)
    {
        int speed = direction switch { 0 => 256, 1 => 512, 2 => 768, 3 => 1280, _ => throw new ArgumentOutOfRangeException(nameof(direction)) };
        return new()
        {
            X = (x << 8) | fractionX, Y = (y << 8) | fractionY, Right = right, Horizontal = right ? speed : -speed,
            Upward = (4 - direction) << 8, Timer = 240
        };
    }

    public void Capture()
    {
        if (State == Phase.Flight)
            State = Phase.Capture;
    }

    public void Advance(Func<int, int, CollisionData> materialAt, int playerX = 0, int playerY = 0,
        bool playerRight = false, bool released = false, bool pressed = false)
        => Advance(materialAt, playerX, playerY, playerRight, released, pressed, null);

    internal void Advance(Func<int, int, CollisionData> materialAt, int playerX, int playerY,
        bool playerRight, bool released, bool pressed, Action? flightContact)
    {
        Sound = Shake = false;
        if (Holding && released)
        {
            State = Phase.Shatter;
            return;
        }
        switch (State)
        {
            case Phase.New:
                State = ((int)materialAt(X >> 8, Y >> 8) & 255) >= 0x33 ? Phase.Removed : Phase.Flight;
                return;
            case Phase.Flight:
                if (Grounded || wall != 0)
                {
                    State = Grounded ? Phase.Floor : Phase.Wall;
                    return;
                }
                Move(materialAt, false, flightContact);
                Age++;
                if (--Timer == 0) State = Phase.Retire;
                return;
            case Phase.Floor:
            case Phase.Wall:
                if (Script == 0)
                {
                    if (State == Phase.Floor)
                    {
                        Script = 2;
                        Y += 8 << 8;
                    }
                    else
                    {
                        Script = 3;
                        // The splash faces into the wall, eight pixels
                        // beyond the corrected center, on either side.
                        Right = wall > 0;
                        X += wall * (8 << 8);
                    }
                    Age = 0;
                }
                else if (Age++ >= 24)
                    State = Phase.Retire;
                return;
            case Phase.Capture:
                int priorX = X, priorY = Y;
                Right = playerRight;
                X = (playerX << 8) | (X & 255);
                Y = (playerY << 8) | (Y & 255);
                Script = 1;
                Age = 0;
                State = Phase.Grow;
                Sweep(materialAt, priorX, priorY, true);
                return;
            case Phase.Grow:
                if (Age++ == 9)
                {
                    Sound = true;
                    if (Grounded) Hold();
                    else
                    {
                        Horizontal = Upward = 0;
                        Timer = 2;
                        State = Phase.Bounce;
                    }
                }
                // $02:DA44 still runs $08:CD5E until +$37 is set. With
                // stationary Y, $08:CD85 selects a probe using retained speed.
                if (State != Phase.Hold)
                    Sweep(materialAt, X, Y, true);
                return;
            case Phase.Bounce:
                if (Grounded)
                {
                    Shake = true;
                    Upward = -Upward >> 1;
                    if (--Timer == 0) Hold();
                }
                Move(materialAt, true);
                return;
            case Phase.Hold:
                X = (playerX << 8) | (X & 255);
                if (pressed)
                {
                    X += 256;
                    if (--Timer == 0)
                        State = Phase.Shatter;
                }
                return;
            case Phase.Shatter:
                State = Phase.Retire;
                return;
            case Phase.Retire:
                State = Phase.Removed;
                return;
        }
    }

    private void Hold()
    {
        Timer = 50;
        State = Phase.Hold;
    }

    private void Move(Func<int, int, CollisionData> materialAt, bool trapped, Action? flightContact = null)
    {
        int priorX = X, priorY = Y;
        Upward -= trapped ? 64 : 16;
        X += Horizontal;
        Y -= Upward;
        if (trapped && Upward < -1280)
            Upward = -1280 + (Upward & 255);
        // $02:DA29 checks the moved hitbox before $08:CD5E resolves terrain.
        flightContact?.Invoke();
        Sweep(materialAt, priorX, priorY, trapped);
    }

    private void Sweep(Func<int, int, CollisionData> materialAt, int priorX, int priorY, bool trapped)
    {
        var result = X2FlatTerrain.Resolve(X, Y, priorX, priorY, Upward,
            0, trapped ? -1 : 0, trapped ? 6 : 10, trapped ? 17 : 10, trapped ? 8 : 4, materialAt);
        X = result.X256;
        Y = result.Y256;
        wall = result.Wall ? Right ? 1 : -1 : 0;
        Grounded = result.Floor;
    }
}
