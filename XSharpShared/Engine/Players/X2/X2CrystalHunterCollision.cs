using System;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Integer probes for X2's frozen weapon rectangle at $06:B69C.</summary>
public static class X2CrystalHunterCollision
{
    private const int RadiusX = 16, RadiusY = 21;

    // $01:8E98 calls $08:CD5E even when no motion has been requested.
    // Formation and the vertical bounce keep X fixed. Probe the center first,
    // then the two edges. Only the center follows a slope.
    public static X2CrystalContact Terrain(Vector origin, bool rising, Func<int, int, CollisionData> materialAt)
    {
        int x = origin.X.Floor(), y = origin.Y.Floor();
        int probe = rising ? y - RadiusY : y + RadiusY + 4;
        for (int index = 0; index < 3; index++)
        {
            int sample = index switch { 1 => x - RadiusX, 2 => x + RadiusX, _ => x };
            var material = materialAt(sample, probe);
            int type = (int)material & 63;
            if (rising)
            {
                if (type >= 0x33)
                    return new(origin + new Vector(0, 16 - (probe & 15)), 8);
                continue;
            }

            int surface = probe & ~15;
            if (type < 0x33 && type != 0x13)
            {
                if (index != 0 || !SnesSlopeSurface.TryGetHeight(material, x & 15, out int height))
                    continue;
                surface += height;
                if (probe < surface)
                    continue;
            }
            // $08:D242 writes only the integer word. The last solid-facing
            // pixel of the crystal is one pixel above the first floor pixel.
            return new(origin + new Vector(0, surface - RadiusY - 1 - y), 4);
        }
        return new(origin, 0);
    }

    public static (Direction Side, int X, int Y) PlayerContact(int dx, int dy, bool dash) =>
        PlayerContact(dx, dy, dash, out _);

    // $01:8F8E requests both the low contact bits and the separate wall test.
    public static (Direction Side, int X, int Y) PlayerContact(int dx, int dy, bool dash, out Direction wall) =>
        X2SolidCollision.Resolve(dx, dy, RadiusX, RadiusY, dash, out wall);
}
