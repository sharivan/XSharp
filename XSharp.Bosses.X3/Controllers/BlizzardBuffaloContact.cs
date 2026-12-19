using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Native X3 event $52 body contact. The caller owns slot order, visibility and weapon effects.</summary>
public static class BlizzardBuffaloContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;
    private const int HalfWidth = 34, HalfHeight = 32;

    // $04:CBA2. These terminate the active-slot scan even before an overlap test.
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;

    /// <summary>Raw receiver response. Zero preserves HP and Reflect requests a projectile reaction.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        // $04:CEDC uses offsets relative to $06:E4A5. Beam and flash masks differ.
        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x13 => column switch
            {
                0x0C or 0x15 or 0x25 => 0,
                0x0B or 0x0E or 0x17 or 0x1C => Reflect,
                0x02 => 16,
                0x04 => 8,
                0x05 or 0x1E => 4,
                0x08 or 0x11 or 0x1A or 0x1F => 3,
                0x03 or 0x12 or 0x19 or 0x1D or 0x20 or 0x22 => 2,
                _ => 1
            },
            _ => 0
        };
    }

    /// <summary>Resolve one overlapping native weapon before any host HP deduction.</summary>
    public static BlizzardBuffaloControl.AcceptedHit? ResolveHit(int health, int receiver, byte column)
    {
        byte response = Response(receiver, column);
        if (health <= 0 || response is 0 or Reflect)
            return null;

        return new BlizzardBuffaloControl.AcceptedHit(System.Math.Max(0, health - response), column);
    }

    // $03:CA5F. Consult only for accepted, nonlethal hits.
    public static bool Staggers(int column) => column is 0x08 or 0x11 or 0x1E;

    // $06:EA8D. The body center stays at the origin on either facing.
    public static Box Hitbox => new(Vector.NULL_VECTOR,
        new Vector(-HalfWidth, -HalfHeight), new Vector(HalfWidth, HalfHeight));

    /// <summary>Compare the body with an already oriented world-space box. Native edges are inclusive.</summary>
    public static bool Overlaps(Vector origin, Box target)
    {
        if (!target.IsValid())
            return false;

        // $04:CC5C compares integer coordinates, dropping subpixels before subtraction.
        int x = origin.X.Floor(), y = origin.Y.Floor();
        return target.Left.Floor() <= x + HalfWidth && target.Right.Floor() >= x - HalfWidth &&
               target.Top.Floor() <= y + HalfHeight && target.Bottom.Floor() >= y - HalfHeight;
    }

    // $03:CC42..CC67. GrabRun checks the proposed position before wall resolution.
    public static bool CanGrab(Vector proposedOrigin, Box player, bool playerDefeated) =>
        !playerDefeated && Overlaps(proposedOrigin, player);
}
