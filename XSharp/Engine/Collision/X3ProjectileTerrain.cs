using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Collision;

/// <summary>Projectile contact flags from X3 $04:C0F7. Special surfaces can require
/// additional collider work for a projectile that survives the impact.</summary>
public readonly record struct X3ProjectileTerrain(Vector Position, byte Flags, bool NeedsCollider)
{
    public static X3ProjectileTerrain Probe(Layout layout, Vector previous, Vector requested,
        Box box, int inset, bool risingOnEqualY = false) =>
        Probe(layout, previous, requested, box, inset, risingOnEqualY, floorLookahead: 4);

    public static X3ProjectileTerrain Probe(Layout layout, Vector previous, Vector requested,
        Box box, int inset, bool risingOnEqualY, int floorLookahead) =>
        ProbeCore(layout, previous, requested, box, inset, risingOnEqualY, floorLookahead, bothAxes: false);

    /// <summary>$04:C0F7 checks the vertical axis at the corrected X even after a wall hit.
    /// At rest $04:C117 branches to the floor check because the dispatcher cleared $14.</summary>
    public static X3ProjectileTerrain ProbeBothAxes(Layout layout, Vector previous, Vector delta,
        Box box, int inset, int floorLookahead = 4) =>
        ProbeCore(layout, previous, previous + delta, box, inset, delta.Y < 0, floorLookahead, bothAxes: true);

    private static X3ProjectileTerrain ProbeCore(Layout layout, Vector previous, Vector requested,
        Box box, int inset, bool risingOnEqualY, int floorLookahead, bool bothAxes)
    {
        bool needsCollider = false;
        int floorHeight = 0;
        bool Solid(int x, int y, bool floor = false, bool center = false)
        {
            var material = layout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData ?? CollisionData.NONE;
            // $04:C1B0 clears bit 7 after the first floor sample. The
            // slope routines ($04:C627..C7B0) require it, and compare
            // the surface to a one-based Y. Sides and ceilings pass through.
            if (SnesSlopeSurface.TryGetHeight(material, x & 15, out int height))
            {
                if (!center || !floor || (y & 15) < height) return false;
                floorHeight = height;
                return true;
            }
            // Flat responses shared by $04:C296, C3E9 and C553.
            int kind = (int)material & 0x3F;
            if (kind is >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3F) return true;
            if (kind is >= 0x37 and <= 0x3A)
            {
                // Conveyor push and slope bases require a full collider for the corrected position.
                if (floor) needsCollider = true;
                return true;
            }
            if (kind == (int)CollisionData.TOP_LADDER) return floor;
            if (material != CollisionData.NONE && !material.IsWater()) needsCollider = true;
            return false;
        }

        int x = requested.X.Floor(), y = requested.Y.Floor();
        int left = x + box.Left.Floor(), right = x + box.Right.Floor();
        int top = y + box.Top.Floor(), bottom = y + box.Bottom.Floor();
        byte flags = 0;
        bool west = x < previous.X.Floor();
        int side = west ? left : right;
        if (x != previous.X.Floor() && (Solid(side, y) || Solid(side, top + inset) || Solid(side, bottom - inset)))
        {
            int dx = west ? 16 - (side & 15) : -1 - (side & 15);
            flags = (byte)(west ? 2 : 1);
            requested += (dx, 0);
            if (!bothAxes) return new(requested, flags, needsCollider);
            x += dx;
            left += dx;
            right += dx;
        }

        // $04:C126 branches back to $04:C11E for equal integer words.
        // $04:C17B uses four pixels normally and zero when +2F is set.
        // $04:C5EB subtracts that same lookahead from the penetration.
        int oldY = previous.Y.Floor();
        bool rising = y < oldY || y == oldY && risingOnEqualY;
        int edge = rising ? top : bottom + floorLookahead;
        if (Solid(x, edge, !rising, center: true) || Solid(left, edge, !rising) || Solid(right, edge, !rising))
        {
            int dy = (rising ? 16 : floorLookahead - 1 + floorHeight) - (edge & 15);
            return new(requested + (0, dy), (byte)(flags | (rising ? 8 : 4)), needsCollider);
        }
        return new(requested, flags, needsCollider);
    }
}
