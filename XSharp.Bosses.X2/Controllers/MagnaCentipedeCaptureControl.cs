using XSharp.Engine;
using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>Motion of invisible roles 2 and 3. The body consumes the previous
/// arrival latch before the pull advances again. All raw positions are Q8.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagnaCentipedeCaptureControl
{
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int SpeedX { get; private set; }
    public int SpeedY { get; private set; }
    public bool Pulling { get; private set; }
    public bool Throwing { get; private set; }
    public bool Arrived { get; private set; }
    public int Remaining { get; private set; }
    private int targetX, targetY;
    private Keys previous;

    public bool Struggle(Keys keys)
    {
        bool edge = (keys & ~previous) != 0;
        previous = keys;
        return edge;
    }

    public void BeginPull(int x, int y, int pullX, int pullY)
    {
        X256 = x << 8;
        Y256 = y << 8;
        targetX = pullX;
        targetY = pullY;
        SpeedX = SpeedY = 0;
        Remaining = 120;
        Pulling = true;
        Arrived = Throwing = false;
    }

    // $04:B247. The helper follows the initial target, not a live bone.
    // $04:B538 publishes the helper coordinates before the distance checks.
    public bool Pull(int resistance, Keys keys)
    {
        if (!Pulling) return false;
        int dx = targetX - (X256 >> 8), dy = targetY - (Y256 >> 8);
        double length = System.Math.Sqrt(dx * dx + dy * dy);
        SpeedX = length == 0 ? 0 : (int)(dx * 1024 / length);
        SpeedY = length == 0 ? 0 : (int)(dy * 1024 / length);
        X256 += SpeedX + (keys.HasRight() ? resistance : keys.HasLeft() ? -resistance : 0);
        Y256 += SpeedY;
        if (--Remaining == 0)
            Pulling = false;
        else if (!Outside(targetX, targetY))
        {
            Pulling = false;
            Arrived = true;
        }
        return true;
    }

    private bool Outside(int x, int y)
    {
        long dx = x - (X256 >> 8), dy = y - (Y256 >> 8);
        return dx * dx + dy * dy >= 64;
    }

    // $06:CEF6 is indexed by byte offset, not by pair number.
    public void Grip(int x, int y, byte marker, bool right, bool inverted)
    {
        if ((marker & 0x10) != 0) return;
        ReadOnlySpan<sbyte> offsets = [26, -43, 24, -43, 13, -47, -2, -34];
        int index = marker & 15;
        if (index + 1 >= offsets.Length) return;
        X256 = (x + (right ? -1 : 1) * offsets[index]) << 8;
        Y256 = (y + (inverted ? -1 : 1) * offsets[index + 1]) << 8;
        SpeedX = SpeedY = 0;
    }

    public void BeginThrow(bool right)
    {
        Remaining = 60;
        SpeedX = right ? 1024 : -1024;
        SpeedY = 0;
        Throwing = true;
        contact = false;
    }

    // $04:B2BB ends the throw on a side/floor contact or expiry. X's
    // contact flags are read on the next tick, after publishing the pose.
    private bool contact;
    public bool Throw(Func<int, int, CollisionData> materialAt)
    {
        if (!Throwing) return false;
        if (contact || --Remaining == 0)
        {
            Throwing = false;
            contact = false;
            return false;
        }
        SpeedY += 64;
        var collision = X2FlatTerrain.Resolve(X256 + SpeedX, Y256 + SpeedY, X256, Y256, -SpeedY,
            0, -1, 6, 17, 5, materialAt, flight: true);
        X256 = collision.X256;
        Y256 = collision.Y256;
        contact = collision.Wall || collision.Floor;
        return true;
    }

    public void Cancel()
    {
        Pulling = Throwing = Arrived = contact = false;
        Remaining = 0;
        SpeedX = SpeedY = 0;
    }
}
