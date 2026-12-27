using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

/// <summary>Shared $02:A4CA drive and $08:CD5E probes for the Cheval
/// and Road Rider. Signed speeds use subpixels per update, upward positive.</summary>
public static class RideChaserDrive
{
    public static Vector Advance(Vector origin, int grade, Direction facing, bool boost,
        ref int horizontal, int upward, out bool uphill)
    {
        int sign = facing == Direction.RIGHT ? 1 : -1;
        uphill = grade != 4 && ((grade & 1) == 0) == (sign > 0);
        if (grade == 4)
        {
            horizontal += sign * 32;
            origin += (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
            horizontal = sign * System.Math.Min(sign * horizontal, boost ? 0x600 : 0x400);
            return origin;
        }

        if (uphill)
        {
            int threshold = boost ? 0x600 : grade < 2 ? 0x380 : 0x3C0;
            horizontal += horizontal < sign * threshold ? 32 : -32;
        }
        else
        {
            // Limit minus velocity uses BMI on the negative descent
            // and BPL on the positive one. Only the former clamps ties.
            int limit = boost ? 0x600 : grade < 2 ? 0x480 : 0x440;
            if (sign < 0 ? horizontal <= -limit : horizontal > limit)
            {
                horizontal = sign * limit;
                return origin + (FixedSingle.FromSubpixels(horizontal), 0);
            }
            horizontal += sign * 32;
        }
        return origin + (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    }

    public static int CrestSpeed(int previousGrade, int horizontal)
    {
        // $02:A381, Cx4 command 05. The input divisor comes from $06:B324.
        int divisor = previousGrade < 2 ? 236 : 251;
        return (0x10000 / divisor * System.Math.Abs(horizontal)) >> 8;
    }

    // $06:B2F3, terrain center (0,0), half extents (12,12), side inset 11.
    // CD5E resolves sides before the vertical probes and retains both subpixels.
    public static Vector ResolveTerrain(Vector origin, Vector before, int upward, bool airborne,
        Func<Vector, CollisionData> terrain, out bool side, out bool onFloor, out bool ceiling, out int grade)
    {
        int x = origin.X.Floor(), y = origin.Y.Floor();
        var fraction = origin - origin.RoundToFloor();
        side = onFloor = ceiling = false;
        grade = 4;
        if (x != before.X.Floor())
        {
            int edge = x > before.X.Floor() ? 12 : -12;
            int probe = x + edge;
            if (Solid(probe, y) || Solid(probe, y - 1) || Solid(probe, y + 1))
            {
                x += edge < 0 ? 16 - (probe & 15) : -(probe & 15) - 1;
                side = true;
            }
        }

        int dy = y - before.Y.Floor();
        if (dy < 0 || dy == 0 && upward > 0)
        {
            int top = y - 12;
            if (Solid(x, top) || Solid(x - 12, top) || Solid(x + 12, top))
            {
                y += 16 - (top & 15);
                ceiling = true;
            }
        }
        else
        {
            int probe = y + 12 + (airborne ? 0 : 4);
            ReadOnlySpan<int> offsets = [0, -12, 12];
            foreach (int offset in offsets)
            {
                int sample = probe;
                var tile = terrain((x + offset, sample));
                int material = (int) tile & 63;
                // A slope base redirects the center sample to the map above it.
                bool slopeBase = material is 0x39 or 0x3A;
                if (slopeBase && offset == 0)
                {
                    sample -= 16;
                    tile = terrain((x, sample));
                    material = (int) tile & 63;
                }
                int height = 0;
                if (material is >= 1 and <= 12)
                {
                    if (offset != 0 || !SnesSlopeSurface.TryGetHeight(tile, x & 15, out height) ||
                        !slopeBase && (sample & 15) < height)
                        continue;
                    grade = material switch { <= 2 => 0, <= 4 => 1, <= 8 => 2, _ => 3 };
                }
                else if (material != (int) CollisionData.TOP_LADDER && material < 0x33)
                    continue;
                y = (sample & ~15) + height - 13;
                onFloor = true;
                break;
            }
        }
        return new Vector(x, y) + fraction;

        bool Solid(int px, int py) => ((int) terrain((px, py)) & 63) >= 0x33;
    }
}
