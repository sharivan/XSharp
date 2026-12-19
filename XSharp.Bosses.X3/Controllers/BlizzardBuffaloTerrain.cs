using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Body contacts for Blizzard Buffalo's flat arenas. Map points use native world pixels.</summary>
public static class BlizzardBuffaloTerrain
{
    public readonly record struct Contact(Vector Position, bool SideContact);

    // $06:EA8D + 5..9. The terrain center coincides with the body origin.
    private const int RadiusX = 34, RadiusY = 32, Inset = 8;

    /// <param name="proposed">Position after this dispatch's movement.</param>
    /// <param name="movement">Actual displacement, including the backwards step during stagger.</param>
    /// <param name="materialAt">Foreground material at an integer world point.</param>
    public static Contact Resolve(Vector proposed, Vector movement, Func<int, int, CollisionData> materialAt)
    {
        int x = proposed.X.Floor(), y = proposed.Y.Floor();
        int previousX = (proposed.X - movement.X).Floor();
        int dx = 0, dy = 0;

        // $04:C1E5..C23F, C296, C316. Resolve the leading side before the floor.
        if (x != previousX)
        {
            bool left = x < previousX;
            int edge = x + (left ? -RadiusX : RadiusX);
            if (Wall(edge, y) || Wall(edge, y - RadiusY + Inset) || Wall(edge, y + RadiusY - Inset))
            {
                dx = (left ? 16 : -1) - (edge & 15);
                x += dx;
            }
        }

        // $04:C126, C4F7, C5EB. The body moves horizontally with a four-pixel floor probe.
        // Correct only the integer words and do not turn a floor hit into a charge impact.
        int foot = y + RadiusY + 4;
        if (Floor(x, foot) || Floor(x - RadiusX, foot) || Floor(x + RadiusX, foot))
            dy = 3 - (foot & 15);

        return new(proposed + (dx, dy), dx != 0);

        bool Wall(int px, int py) => ((int)materialAt(px, py) & 0x3F) is >= 0x33 and <= 0x3D;
        bool Floor(int px, int py) => ((int)materialAt(px, py) & 0x3F) is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D;
    }
}
