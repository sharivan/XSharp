using XSharp.Engine.Parity;

namespace XSharp.Bosses.X2;

/// <summary>Magna Centipede's three magnetic projectiles, X2 USA $04:CE79.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagnaCentipedeProjectile
{
    public int Role { get; private set; }
    internal void Displace(int dx, int dy)
    {
        X256 = (X256 + (dx << 8)) & 0xFFFFFF;
        Y256 = (Y256 + (dy << 8)) & 0xFFFFFF;
    }

    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int Angle { get; private set; }
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool Right { get; private set; }
    public bool Inverted { get; private set; }
    public int Age { get; private set; }
    public int AnimationAge => System.Math.Max(0, Age - 2);
    public bool Retired { get; private set; }
    public bool Visible { get; private set; }
    public bool Contact => Age > 1 && !Retired;

    // $04:B404 copies only the integer coordinates. $06:E04D/E053 mirror
    // the muzzle offset and the initial fan about each axis independently.
    public static MagnaCentipedeProjectile Create(int x, int y, int role, bool right, bool inverted)
    {
        if ((uint)role > 2) throw new ArgumentOutOfRangeException(nameof(role));
        int dx = role == 0 ? 0 : 16;
        int dy = role == 2 ? 0 : 16;
        int angle = (inverted ? 128 : 384) + (right ^ inverted ? 64 : -64) * role;
        return new()
        {
            Role = role,
            X256 = ((x + (right ? dx : -dx)) & 65535) << 8,
            Y256 = ((y + (inverted ? dy : -dy)) & 65535) << 8,
            Right = right,
            Inverted = inverted,
            Angle = angle & 511
        };
    }

    public void Advance(int playerX, int playerY, int cameraX, int cameraY)
    {
        if (Retired) return;
        // $04:CF17 checks the preceding draw admission before dispatch.
        if (Age > 0 && !Visible)
        {
            Retired = true;
            return;
        }

        if (Age == 1)
            Project(); // $04:CF44 tail-calls projection, skipping movement.
        else if (Age > 1)
        {
            if (Age is >= 11 and <= 91)
            {
                int dx = playerX + (Role - 1) * 24 - (X256 >> 8);
                int dy = playerY - (Y256 >> 8);
                int aim = X2Cx4Geometry.Heading(dx, dy) & 511;
                // $04:CF5C tests an unsigned ten-unit window before masking.
                // The turn sign depends only on the inherited flips.
                if (aim - Angle is < -5 or >= 5)
                {
                    Angle = (Angle + (Right ^ Inverted ? 4 : -4)) & 511;
                    Project();
                }
            }
            X256 = (X256 + Horizontal) & 0xFFFFFF;
            Y256 = (Y256 - Upward) & 0xFFFFFF;
        }
        Age++;
        Visible = (ushort)((X256 >> 8) - cameraX + 32) < 320 &&
                  (ushort)((Y256 >> 8) - cameraY + 16) < 256;
    }

    private void Project()
    {
        var speed = X2Cx4Geometry.Velocity(Angle, 0x400);
        Horizontal = speed.X.RawValue >> 8;
        Upward = speed.Y.RawValue >> 8;
    }
}
