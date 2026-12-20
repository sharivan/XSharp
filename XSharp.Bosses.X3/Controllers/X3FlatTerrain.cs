using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 $04:C0F7 on flat 16-pixel tiles. Pass the terrain descriptor center
/// after movement, independently of any offset used by the combat box.</summary>
internal static class X3FlatTerrain
{
    internal static (Vector Position, byte Flags) Probe(Vector proposed, Vector velocity, int radiusX, int radiusY, int inset,
        bool jumping, Func<int, int, CollisionData> materialAt)
    {
        int x = proposed.X.Floor(), y = proposed.Y.Floor();
        int previousX = (proposed.X - velocity.X).Floor();
        int flags = 0, dx = 0, dy = 0;

        // $04:C1E5..C23F. Only integer motion can select a side. Test the center first.
        if (x != previousX)
        {
            bool left = x < previousX;
            int edge = x + (left ? -radiusX : radiusX);
            int spread = radiusY - inset;
            if (Solid(edge, y) || (spread != 0 && (Solid(edge, y - spread) || Solid(edge, y + spread))))
            {
                flags = left ? 2 : 1;
                dx = (left ? 16 : -1) - (edge & 15);
                x += dx;
            }
        }

        // $04:C126..C1E4 uses the corrected X. A stationary actor still probes downward.
        bool rising = velocity.Y < 0;
        int lookahead = jumping || rising ? 0 : 4;
        int vertical = y + (rising ? -radiusY : radiusY + lookahead);
        if (Touches(x) || Touches(x - radiusX) || Touches(x + radiusX))
        {
            flags |= rising ? 8 : 4;
            dy = (rising ? 16 : lookahead - 1) - (vertical & 15);
        }

        // $04:C316/C481/C5EB correct only the integer words. Keep both flags on corners.
        return (proposed + (dx, dy), (byte)flags);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 0x3F) is >= 0x33 and <= 0x3D;
        bool Touches(int px) => rising
            ? Solid(px, vertical)
            : ((int)materialAt(px, vertical) & 0x3F) is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D;
    }
}
