using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Collision;

/// <summary>Terrain side of the X2 actor and weapon descriptors at $08:CD5E.
/// The integer reference is the position saved before integration. Both
/// fractions survive a snap, including the extra slope displacement.</summary>
public readonly record struct X2TerrainSweep(int OffsetX, int OffsetY, int RadiusX, int RadiusY, int Inset)
{
    public static bool InView(Vector origin, int left, int top) =>
        (uint)(origin.X.Floor() - left + 32) < 320 && (uint)(origin.Y.Floor() - top + 16) < 256;

    public Vector Resolve(Vector previous, Vector requested, int vy, Func<int, int, CollisionData> material,
        out byte contacts, bool airborne = false)
    {
        contacts = 0;
        if (material == null) return requested;
        int offset = OffsetX, radius = RadiusX, center = requested.Y.Floor() + OffsetY;
        int reach = RadiusY - Inset;
        byte flags = 0;
        CheckSide();
        int x = requested.X.Floor() + offset;
        int dy = requested.Y.Floor() - previous.Y.Floor();
        if (dy < 0 || dy == 0 && vy < 0)
        {
            int head = center - RadiusY;
            if (Solid(x, head) || Solid(x - radius, head) || Solid(x + radius, head))
            {
                requested += new Vector(0, 16 - (head & 15));
                flags |= 8;
            }
        }
        else
        {
            int bottom = center + RadiusY;
            int probe = bottom + (airborne ? 0 : 4);
            for (int i = 0; i < 3; i++)
            {
                int px = x + (i == 0 ? 0 : i == 1 ? -radius : radius);
                var data = material(px, probe);
                int type = (int)data & 63;
                int surface = probe & ~15;
                if (i == 0 && type is 0x39 or 0x3A)
                {
                    data = material(px, probe - 16);
                    type = (int)data & 63;
                    surface -= 16;
                }
                bool slope = type is >= 1 and <= 12;
                if (slope)
                {
                    if (i != 0 || !SnesSlopeSurface.TryGetHeight(data, px & 15, out int height)) continue;
                    surface += height;
                    if (probe < surface) continue;
                }
                else if (type < 0x33 && type != 0x13) continue;
                requested += new Vector(0, surface - 1 - bottom);
                flags |= 4;
                if (slope && ((int)data & 64) != 0)
                {
                    int drift = type switch { <= 2 => -288, <= 4 => 288, <= 8 => -256, _ => 256 };
                    requested += new Vector(FixedSingle.FromSubpixels(drift), 0);
                    CheckSide();
                }
                break;
            }
        }
        contacts = flags;
        return requested;

        bool Solid(int px, int py) => ((int)material(px, py) & 63) >= 0x33;

        void CheckSide()
        {
            int dx = requested.X.Floor() - previous.X.Floor();
            if (dx == 0) return;
            int side = requested.X.Floor() + offset + (dx < 0 ? -radius : radius);
            byte mask = (byte)(dx < 0 ? 2 : 1);
            flags &= (byte)~mask;
            if (!Solid(side, center) && !Solid(side, center - reach) && !Solid(side, center + reach)) return;
            requested += new Vector((dx < 0 ? 16 : -1) - (side & 15), 0);
            flags |= mask;
        }
    }
}
