using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Collision;

/// <summary>Body and projectile contacts from X3 $04:C0F7. Special surfaces
/// can require additional collider work for actors that survive impact.</summary>
public readonly record struct X3ProjectileTerrain(Vector Position, byte Flags, bool NeedsCollider)
{
    public static X3ProjectileTerrain Probe(Layout layout, Vector previous, Vector requested,
        Box box, int inset, bool risingOnEqualY = false) =>
        Probe(layout, previous, requested, box, inset, risingOnEqualY, floorLookahead: 4);

    public static X3ProjectileTerrain Probe(Layout layout, Vector previous, Vector requested,
        Box box, int inset, bool risingOnEqualY, int floorLookahead) =>
        ProbeCore(layout, previous, requested, box, inset, risingOnEqualY, floorLookahead, bothAxes: false, out _);

    /// <summary>$04:C0F7 checks the vertical axis at the corrected X even after a wall hit.
    /// At rest $04:C117 branches to the floor check because the dispatcher cleared $14.</summary>
    public static X3ProjectileTerrain ProbeBothAxes(Layout layout, Vector previous, Vector delta,
        Box box, int inset, int floorLookahead = 4) =>
        ProbeCore(layout, previous, previous + delta, box, inset, delta.Y < 0, floorLookahead, bothAxes: true, out _);

    /// <summary>$04:C126 tests the stored speed when integer Y is unchanged.
    /// A surface follower can advance only X while retaining a vertical speed.</summary>
    public static X3ProjectileTerrain ProbeBothAxes(Layout layout, Vector previous, Vector delta,
        Box box, int inset, bool risingOnEqualY) =>
        ProbeCore(layout, previous, previous + delta, box, inset, risingOnEqualY, 4, bothAxes: true, out _);

    /// <summary>$04:C0E6 sets $14 before both probes. A hit leaves the
    /// penetrated position intact and the second axis sees the original X.</summary>
    public static byte CheckContacts(Layout layout, Vector previous, Vector delta, Box box, int inset) =>
        ProbeCore(layout, previous, previous + delta, box, inset, delta.Y < 0, 0,
            bothAxes: true, out _, flagsOnly: true).Flags;

    // $04:C92A/C938. The material handler acts on whichever record
    // actually took the floor branch. Slope bit 6 selects $C691/$C6FC
    // or the corresponding quarter slopes. The speed word is unchanged.
    internal static int ConveyorDisplacement(CollisionData material)
    {
        int kind = (int)material & 0x3F;
        if (kind == 0x37) return -128;
        if (kind == 0x38) return 128;
        if (((int)material & 0x40) == 0) return 0;
        return kind switch
        {
            1 or 2 => -288,
            3 or 4 => 288,
            >= 5 and <= 8 => -256,
            >= 9 and <= 12 => 256,
            0x39 => -128,
            0x3A => 128,
            _ => 0
        };
    }

    // Vehicle motion already performs its own solid and object sweeps.
    // Feed only the terrain-driven horizontal correction back into the chassis.
    internal static Vector ApplyConveyor(Layout layout, Vector before, Vector current, Box box, int inset)
    {
        var result = ProbeCore(layout, before, current, box, inset, false, 4, true, out int push);
        return push == 0 ? current : (result.Position.X, current.Y);
    }

    private static X3ProjectileTerrain ProbeCore(Layout layout, Vector previous, Vector requested,
        Box box, int inset, bool risingOnEqualY, int floorLookahead, bool bothAxes, out int push, bool flagsOnly = false)
    {
        bool needsCollider = false;
        int floorHeight = 0;
        CollisionData support = CollisionData.NONE;
        bool Solid(int x, int y, bool floor = false, bool center = false)
        {
            var material = layout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData ?? CollisionData.NONE;
            if (floor) support = material;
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
            if (kind is >= 0x33 and <= 0x38 or >= 0x3B and <= 0x3F) return true;
            if (kind is 0x39 or 0x3A)
            {
                // $04:C7FF samples one row higher. Only a center visit
                // redispatches there with $0E=$80. At the edges $C87D
                // instead uses the original base's direction and bit 6.
                if (floor && center)
                {
                    var above = layout.GetMapAtCell((y >> 4) - 1, x >> 4)?.CollisionData ?? CollisionData.NONE;
                    if (SnesSlopeSurface.TryGetHeight(above, x & 15, out int upperHeight))
                    {
                        floorHeight = upperHeight - 16;
                        support = above;
                    }
                    else
                    {
                        // Non-slope stacks need the full terrain dispatcher.
                        needsCollider = true;
                        support = CollisionData.NONE;
                    }
                }
                return true;
            }
            if (kind == (int)CollisionData.TOP_LADDER) return floor;
            if (material != CollisionData.NONE && !material.IsWater()) needsCollider = true;
            return false;
        }

        // $04:C1E5 compares against the saved pre-movement X both
        // initially and after the belt. Neither pass discards the fraction.
        byte ResolveSide(ref Vector position)
        {
            int current = position.X.Floor();
            int previousX = previous.X.Floor();
            if (current == previousX) return 0;
            bool west = current < previousX;
            int side = current + (west ? box.Left : box.Right).Floor();
            int y = position.Y.Floor();
            if (!Solid(side, y + box.Center.Y.Floor()) &&
                !Solid(side, y + box.Top.Floor() + inset) &&
                !Solid(side, y + box.Bottom.Floor() - inset))
                return 0;
            int dx = west ? 16 - (side & 15) : -1 - (side & 15);
            if (!flagsOnly) position += (dx, 0);
            return (byte)(west ? 2 : 1);
        }

        push = 0;
        byte flags = ResolveSide(ref requested);
        if (flags != 0 && !bothAxes) return new(requested, flags, needsCollider);
        int x = requested.X.Floor(), y = requested.Y.Floor();
        int left = x + box.Left.Floor(), right = x + box.Right.Floor();
        int top = y + box.Top.Floor(), bottom = y + box.Bottom.Floor();

        // $04:C126 branches back to $04:C11E for equal integer words.
        // $04:C17B uses four pixels normally and zero when +2F is set.
        // $04:C5EB subtracts that same lookahead from the penetration.
        int oldY = previous.Y.Floor();
        if (flagsOnly && requested.Y == previous.Y) return new(requested, flags, needsCollider);
        bool rising = y < oldY || y == oldY && risingOnEqualY;
        int edge = rising ? top : bottom + floorLookahead;
        // A miss at $04:C54D or $04:C3E3 returns the Z flag from
        // $04:C241. In the flags-only pass its last LDY reloads the
        // saved world Y. A nonzero word skips both vertical corners.
        bool checkCorners = !flagsOnly || y == 0;
        if (Solid(x + box.Center.X.Floor(), edge, !rising, center: true) ||
            checkCorners && (Solid(left, edge, !rising) || Solid(right, edge, !rising)))
        {
            if (flagsOnly) return new(requested, (byte)(flags | (rising ? 8 : 4)), needsCollider);
            int dy = (rising ? 16 : floorLookahead - 1 + floorHeight) - (edge & 15);
            requested += (0, dy);
            if (!rising)
            {
                push = ConveyorDisplacement(support);
                if (push != 0)
                {
                    requested += (FixedSingle.FromSubpixels(push), 0);
                    flags |= ResolveSide(ref requested);
                }
            }
            return new(requested, (byte)(flags | (rising ? 8 : 4)), needsCollider);
        }
        return new(requested, flags, needsCollider);
    }
}
