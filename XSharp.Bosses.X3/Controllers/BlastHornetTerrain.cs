using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $53 against the flat tiles of the stage and rematch rooms.</summary>
public static class BlastHornetTerrain
{
    public readonly record struct Contact(Vector Position, bool Side, bool Floor, bool Ceiling)
    {
        public bool Any => Side || Floor || Ceiling;
    }

    /// <summary>Probe the initial centered descriptor before the first landing.</summary>
    public static Vector? Resolve(Vector proposed, Vector velocity, bool floorOnly, Func<int, int, CollisionData> materialAt)
    {
        var contact = Probe(proposed, velocity, false, false, false, materialAt);
        return (floorOnly ? contact.Floor : contact.Any) ? contact.Position : null;
    }

    /// <summary>Use actual movement, the saved incoming weapon descriptor and the pre-probe landing flag.</summary>
    public static Contact Probe(Vector proposed, Vector velocity, bool split, bool facingRight, bool landedOnFloor,
        Func<int, int, CollisionData> materialAt)
    {
        // $06:EAC7/$06:EAD1 + 5. The lower player-only descriptor never reaches the terrain pass.
        int offsetX = split ? (facingRight ? -2 : 2) : 0;
        int radiusX = split ? 18 : 14, radiusY = split ? 18 : 24;
        int x = proposed.X.Floor() + offsetX;
        int y = proposed.Y.Floor() + (split ? -6 : 0);
        int dx = 0, dy = 0;

        // $04:C1E5 checks the moving side only if the integer X changed, center first.
        int previousX = (proposed.X - velocity.X).Floor() + offsetX;
        if (x != previousX)
        {
            bool left = x < previousX;
            int side = x + (left ? -radiusX : radiusX);
            if (Solid(side, y) || Solid(side, y - radiusY + 4) || Solid(side, y + radiusY - 4))
            {
                dx = (left ? 16 : -1) - (side & 15);
                x += dx;
            }
        }

        // $04:C126..C1E4 checks the center, then left and right at the corrected X.
        // $39:9CDF sets +$2F. The first floor correction at $04:C622 clears it.
        bool rising = velocity.Y < 0;
        int lookahead = landedOnFloor && !rising ? 4 : 0;
        int edge = y + (rising ? -radiusY : radiusY + lookahead);
        bool vertical = Touches(x) || Touches(x - radiusX) || Touches(x + radiusX);
        if (vertical)
            dy = (rising ? 16 : lookahead - 1) - (edge & 15);

        return new(proposed + (dx, dy), dx != 0, vertical && !rising, vertical && rising);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 0x3F) is >= 0x33 and <= 0x3D;
        bool Touches(int px) => rising
            ? Solid(px, edge)
            : ((int)materialAt(px, edge) & 0x3F) is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D;
    }
}
