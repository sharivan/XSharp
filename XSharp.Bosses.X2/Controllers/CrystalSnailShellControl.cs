using XSharp.Engine.Collision;
using Motion = XSharp.Bosses.X2.CrystalSnailControl.Motion;

namespace XSharp.Bosses.X2;

/// <summary>$02:DC2D, projectile $0D. One call per scheduled projectile update.</summary>
[XSharp.Serialization.Serializable]
public sealed class CrystalSnailShellControl
{
    public enum Phase { Initialize, Slide, Bounce, Rest, Kick }

    public Phase State { get; private set; }
    public Motion Position => new(x, y, horizontal, upward);
    public CrystalSnailControl.Shell Status => new((ushort)(x >> 8), floor);
    public bool Right { get; private set; }
    public int Animation { get; private set; } = 0x14;
    public int Bounces { get; private set; }
    public int Cooldown { get; private set; }
    public bool Shake { get; private set; }

    private int x, y;
    private short horizontal, upward;
    private bool floor, wall, kickRight;
    private bool flight = true;

    public static CrystalSnailShellControl At(Motion origin, bool right) => At(origin, right, 0, 0);

    // $07:BFC0 overwrites only the integer words of the reserved slot.
    internal static CrystalSnailShellControl At(Motion origin, bool right, byte fractionX, byte fractionY) =>
        new() { x = (origin.X & 0xFFFF00) | fractionX, y = (origin.Y & 0xFFFF00) | fractionY, Right = right };

    public readonly record struct Player(int X, int Y, int RadiusX, int RadiusY, int Speed, bool Right);
    public readonly record struct Push(int X, int Y);

    // $08:CC7F displaces the player before $02:DD65 uses the lower box.
    public Push Displacement(Player player)
    {
        int dx = player.X - ((x >> 8) + (Right ? -2 : 2));
        int dy = player.Y - ((y >> 8) - 2);
        int depthX = 19 + player.RadiusX - System.Math.Abs(dx);
        int depthY = 20 + player.RadiusY - System.Math.Abs(dy);
        if (depthX <= 0 || depthY <= 0) return default;
        if (depthY >= 8) return new((dx > 0 ? 1 : -1) * (System.Math.Min(depthX, 7) - 1), 0);
        int amount = System.Math.Min(depthY, 3);
        return new(0, dy > 0 ? amount : 1 - amount);
    }

    // Returns the number of $73 requests. Floor and side can issue one each.
    public int Advance(Func<int, int, CollisionData> materialAt, Func<Player?>? resolvePlayer = null)
    {
        Shake = false;
        if (State == Phase.Initialize)
        {
            horizontal = (short)(Right ? -1024 : 1024);
            State = Phase.Slide;
            return 0;
        }

        int priorX = x, priorY = y;
        int cues = 0;
        switch (State)
        {
            case Phase.Slide:
                if (wall)
                {
                    State = Phase.Bounce;
                    Shake = true;
                    cues++;
                    Bounces = 3;
                    horizontal = (short)(horizontal < 0 ? 256 : -256);
                    upward = 1024;
                }
                x = (x + horizontal) & 0xFFFFFF;
                break;
            case Phase.Bounce:
                if (floor)
                {
                    cues++;
                    Animation = 0x15;
                    if (--Bounces == 0)
                    {
                        State = Phase.Rest;
                        break;
                    }
                    upward = (short)(-upward - 512);
                    if (upward < 0) upward = 256;
                }
                if (wall)
                {
                    cues++;
                    horizontal = (short)-horizontal;
                }
                upward -= 64;
                x = (x + horizontal) & 0xFFFFFF;
                y = (y - upward) & 0xFFFFFF;
                if (upward < -1280) upward = (short)(-1280 + (upward & 255));
                break;
            case Phase.Kick:
                State = Phase.Bounce;
                horizontal = (short)(kickRight ? 512 : -512);
                upward = 1536;
                Bounces = 3;
                Animation = 0x14;
                cues++;
                break;
        }

        Player? contact = resolvePlayer?.Invoke();
        if (Cooldown > 0) Cooldown--;
        else if (contact is { } p && (p.Speed >> 8) is < -2 or >= 2 &&
            System.Math.Abs(p.X - ((x >> 8) + (Right ? -2 : 2))) <= 18 + p.RadiusX &&
            System.Math.Abs(p.Y - ((y >> 8) + 4)) <= 19 + p.RadiusY)
        {
            State = Phase.Kick;
            kickRight = p.Right;
            Cooldown = 30;
        }

        // $06:DF17+5 and +$2F=2. Contact bits feed the next dispatch.
        var hit = X2FlatTerrain.Resolve(x, y, priorX, priorY, upward, Right ? -2 : 2, -2, 18, 19, 5,
            materialAt, flight);
        x = hit.X256 & 0xFFFFFF;
        y = hit.Y256 & 0xFFFFFF;
        wall = hit.Wall;
        floor = hit.Floor;
        // $08:D265 clears +$2F on first contact. Subsequent sweeps include
        // four pixels below the shell, even on the stationary rest dispatch.
        if (floor) flight = false;
        return cues;
    }
}
