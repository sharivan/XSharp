using System;

namespace XSharp.Engine.Parity;

/// <summary>X3 event 26. Positive travel is downward. Positions use 1/256 pixels.</summary>
public static class X3VerticalLiftControl
{
    public const int Speed = 0xF0;
    public const int EndpointDelay = 0x90;

    // $06:C1DC is a signed table of home Y minus destination Y.
    public static bool IsPlacement(int value) => value is 0 or 1 or 2 or 3 or 0x84;

    public static int Travel(int route) => route switch
    {
        0 => -640, 1 => -624, 2 => -656, 3 => -528, 4 => 280,
        _ => throw new ArgumentOutOfRangeException(nameof(route))
    };

    public static bool CanStart(bool restricted, int acquiredWeapons, bool locked) =>
        !restricted || !locked && acquiredWeapons is >= 2 and < 8;

    // $07:E450 calls $02:D636 for submission, then $02:D58A for retirement.
    public static bool CanDraw(int x, int y) =>
        unchecked((ushort)(x + 32)) < 320 && unchecked((ushort)(y + 32)) < 288;

    public static bool Outside(int x, int y) =>
        unchecked((ushort)(x + 64)) >= 384 || unchecked((ushort)(y + 64)) >= 352;

    // $07:E4F8 and $07:E57E test integer Y before integration. On the return
    // trip the original checks for crossing home, keeping subpixel overshoot.
    public static bool Reached(int y, int home, int travel, bool returning) =>
        returning ? travel > 0 ? y < home : y >= home :
            travel > 0 ? y > home + travel : y <= home + travel;

    // $04:CC5C, $04:BFCF. The 65816 computes inclusive penetration before
    // selecting which axis to resolve. Offsets preserve the player's fractions.
    public static (Direction Side, int X, int Y) Contact(int dx, int dy, int halfWidth, bool dash)
        => Resolve(dx, dy, halfWidth, 6, dash ? 8 : 14);

    // $06:BCC3 is the first, narrower box used by $04:BFAE. $04:CA30
    // also sets lateral contact flags but cannot start a trip by itself.
    public static (Direction Side, int X, int Y) ShaftContact(int dx, int dy, bool dash)
        => Resolve(dx, dy - 14, 48, 6, dash ? 8 : 14, 16, pushTieLeft: true);

    // $04:BF72 temporarily selects the second box (+5) of $06:B50D
    // when empty or $06:B503 when piloted. Both feet end at origin +32.
    public static (Direction Side, int X, int Y) VehicleContact(int dx, int dy, int halfWidth, bool piloted)
        => Resolve(dx, dy + (piloted ? -1 : 9), halfWidth, 15, piloted ? 33 : 23);

    // $06:C5E8. Both boxes on a falling fortress block have half-extent 7.
    public static (Direction Side, int X, int Y) FloorContact(int dx, int dy, bool dash)
        => Resolve(dx, dy, 7, 6, dash ? 8 : 14, 7);

    // $06:C51E and $06:C528. Only one of the two decks can be in reach.
    public static (Direction Side, int X, int Y) FortressContact(int dx, int dy, bool dash)
        => Resolve(dx, dy - (dy >= 0 ? 28 : -30), 32, 6, dash ? 8 : 14, 6);

    // $08:CBC1 probes the floor first. On a floor hit it explicitly sets
    // grounded and skips the upper housing ($06:D403, $06:D40D).
    public static (Direction Side, int X, int Y) TransportContact(int dx, int dy, bool dash)
    {
        int height = dash ? 8 : 14;
        var lower = Resolve(dx, dy - 27, 17, 6, height, 11);
        return lower.Side != Direction.NONE ? lower : Resolve(dx, dy + 39, 17, 6, height, 15);
    }

    private static (Direction Side, int X, int Y) Resolve(int dx, int dy, int halfWidth, int width, int height, int halfHeight = 8, bool pushTieLeft = false)
    {
        int gapX = halfWidth + width - System.Math.Abs(dx);
        int gapY = halfHeight + height - System.Math.Abs(dy);
        if (gapX < 0 || gapY < 0) return default;
        if (gapY >= 7)
        {
            int push = System.Math.Min(gapX, 6);
            // $04:CCEC leaves $10 clear for equal centers. $04:CD02 then
            // negates the overlap and $04:BFFA takes the leftward push.
            return dx < 0 || dx == 0 && pushTieLeft ? (Direction.RIGHT, -push, 0) : (Direction.LEFT, push, 0);
        }
        return dy < 0 ? (Direction.DOWN, 0, -System.Math.Min(gapY, 2))
                      : (Direction.UP, 0, System.Math.Min(gapY + 1, 3));
    }
}
